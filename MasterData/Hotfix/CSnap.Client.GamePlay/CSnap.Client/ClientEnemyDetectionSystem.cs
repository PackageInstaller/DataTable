using System;
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Gameplay;
using CSnap.Math;
using CustomGamePlay;
using Entitas;
using UnityEngine;

namespace CSnap.Client;

public class ClientEnemyDetectionSystem : SystemBase, IMonoUpdateSystem, ISystem, IInitializeSystem
{
	private IMatcher enemyMatcher;

	private GameObject localRoleHeadSocket;

	private bool _isCastingRay;

	private RaycastHit[] cacheRaycastHits = new RaycastHit[3];

	private HashSet<uint> visibleEntityIds = new HashSet<uint>();

	protected override bool ExecuteRollback()
	{
		return false;
	}

	public void Initialize()
	{
		enemyMatcher = Matcher.AnyOfTags(1018, 1001);
	}

	public void MonoUpdate(float deltaTime)
	{
		if (_isCastingRay)
		{
			return;
		}
		World world = GetWorld();
		FastToolComponent singletonComponent = world.GetSingletonComponent<FastToolComponent>();
		if (singletonComponent == null)
		{
			return;
		}
		Entity entity = world.GetEntity(singletonComponent.LocalRoleEntityId);
		if (entity == null)
		{
			return;
		}
		EntityActor entityActor = world.GetEntityActor<IEntityActor>(entity) as EntityActor;
		Vector3? vector = null;
		if (entityActor != null && entityActor is IViewExtend viewExtend)
		{
			localRoleHeadSocket = viewExtend.GetByName("Head");
			if (localRoleHeadSocket != null)
			{
				vector = localRoleHeadSocket.transform.position;
			}
			else
			{
				GameObject logicGameObject = viewExtend.GetLogicGameObject();
				if (logicGameObject != null)
				{
					vector = logicGameObject.transform.position;
				}
			}
			HashSet<uint> enemyEntitiesInFrustum = viewExtend.GetEnemyEntitiesInFrustum();
			enemyEntitiesInFrustum.Clear();
			foreach (uint visibleEntityId in visibleEntityIds)
			{
				enemyEntitiesInFrustum.Add(visibleEntityId);
			}
		}
		(world.GetService<IVFXService>("VFXService") as VFXService)?.UpdateInsightHashSet(visibleEntityIds);
		visibleEntityIds.Clear();
		IAsyncRaycastService service = world.GetService<IAsyncRaycastService>("RaycastCommandService");
		ETeam teamGroupId = (ETeam)TeamUtils.GetTeamGroupId(world, entity.ID);
		Vector3 vector2 = CameraUtil.GetWorldCameraPosition(world).ToVector3();
		if (!vector.HasValue)
		{
			vector = vector2;
		}
		List<RaycastCommand> raycastCommands = CollectionPool<List<RaycastCommand>, RaycastCommand>.Get();
		List<uint> queryEntityIds = CollectionPool<List<uint>, uint>.Get();
		Entity[] entities = world.GetContexts().GetContext<Game>().GetEntities(enemyMatcher);
		foreach (Entity entity2 in entities)
		{
			if (entity2 == null || entity2.HasTag(1002) || entity2.HasTag(17))
			{
				continue;
			}
			bool flag = true;
			uint iD = entity2.ID;
			EntityActor entityActor2 = GetWorld().GetEntityActor<IEntityActor>(entity2) as EntityActor;
			if (entityActor2 != null)
			{
				if (entityActor2 is IVisibleProxy visibleProxy)
				{
					IVisibleProxy.VisibleState visibleState = visibleProxy.GetVisibleState();
					flag = visibleState == IVisibleProxy.VisibleState.Visible || ((Enum)visibleState).HasFlag((Enum)(object)IVisibleProxy.VisibleState.Translucent);
				}
				else if (entityActor2 is ICullingGroup cullingGroup)
				{
					flag = cullingGroup.CullingGroupVisible;
				}
			}
			if (!flag || (!TeamUtils.IsHostile(world, entity, entity2) && !entity2.HasComponent<TurretAvatarInfoComponent, Game>()) || !(entityActor2 != null) || !(entityActor2 is IViewExtend viewExtend2))
			{
				continue;
			}
			GameObject byName = viewExtend2.GetByName("Head");
			Vector3? vector3 = null;
			if (byName != null)
			{
				vector3 = byName.transform.position;
			}
			else
			{
				GameObject logicGameObject2 = viewExtend2.GetLogicGameObject();
				if (logicGameObject2 != null)
				{
					vector3 = logicGameObject2.transform.position;
				}
			}
			if (!vector3.HasValue)
			{
				continue;
			}
			Vector3 value = vector3.Value;
			int layerMask = UnityLayersUtil.GetLayerMask(PhysicsLayerDefine.GetEnemyDetectionCheckAllFlag(teamGroupId));
			if (vector.HasValue)
			{
				Vector3 direction = value - vector.Value;
				float magnitude = direction.magnitude;
				if (magnitude > 0.01f)
				{
					direction.Normalize();
					RaycastCommand item = new RaycastCommand(vector.Value, direction, magnitude, layerMask);
					raycastCommands.Add(item);
					queryEntityIds.Add(iD);
				}
			}
			Vector3 direction2 = value - vector2;
			float magnitude2 = direction2.magnitude;
			if (magnitude2 > 0.01f)
			{
				direction2.Normalize();
				RaycastCommand item2 = new RaycastCommand(vector2, direction2, magnitude2, layerMask);
				raycastCommands.Add(item2);
				queryEntityIds.Add(iD);
			}
		}
		if (raycastCommands.Count > 0)
		{
			_isCastingRay = true;
			service.BatchRaycastAsync(raycastCommands, (Action<List<(RaycastCommand, RaycastHit)>>)((List<(RaycastCommand, RaycastHit)> hits) =>
			{
				_isCastingRay = false;
				for (int j = 0; j < hits.Count; j++)
				{
					OnRaycastHitEvent(hits.get_Item(j).Item1, hits.get_Item(j).Item2, queryEntityIds.get_Item(j));
				}
				CollectionPool<List<RaycastCommand>, RaycastCommand>.Release(raycastCommands);
				CollectionPool<List<uint>, uint>.Release(queryEntityIds);
			}));
		}
		else
		{
			CollectionPool<List<RaycastCommand>, RaycastCommand>.Release(raycastCommands);
			CollectionPool<List<uint>, uint>.Release(queryEntityIds);
		}
	}

	public void OnRaycastHitEvent(RaycastCommand command, RaycastHit raycastHit, uint entityId)
	{
		Collider collider = raycastHit.collider;
		bool flag = false;
		if (collider != null)
		{
			GameObject gameObject = collider.gameObject;
			flag = !UnityLayersUtil.IsObstacleItem(gameObject.layer) || !gameObject.CompareTag(ObstacleItemHitTag.ObstacleItemTransparentTag) || ContinueCheckIsBlock(command, raycastHit);
		}
		if (flag)
		{
			return;
		}
		World world = GetWorld();
		if (world.WorldState != EWorldState.Running)
		{
			return;
		}
		FastToolComponent singletonComponent = world.GetSingletonComponent<FastToolComponent>();
		if (singletonComponent == null)
		{
			return;
		}
		Entity entity = world.GetEntity(singletonComponent.LocalRoleEntityId);
		if (entity != null)
		{
			EntityActor entityActor = GetWorld().GetEntityActor<IEntityActor>(entity) as EntityActor;
			if (entityActor != null && entityActor is IViewExtend)
			{
				visibleEntityIds.Add(entityId);
			}
		}
	}

	private bool ContinueCheckIsBlock(RaycastCommand command, RaycastHit hit)
	{
		Array.Clear(cacheRaycastHits, 0, cacheRaycastHits.Length);
		int num = Physics.RaycastNonAlloc(hit.point + command.direction * 0.1f, command.direction, cacheRaycastHits, math.max(command.distance - hit.distance - 0.1f, 0.1f), command.queryParameters.layerMask);
		if (num > 0)
		{
			Array.Sort(cacheRaycastHits, 0, num, RaycastHitDistanceComparer.Instance);
			for (int i = 0; i < num; i++)
			{
				RaycastHit raycastHit = cacheRaycastHits[i];
				if (!(raycastHit.collider != null) || !UnityLayersUtil.IsObstacleItem(raycastHit.collider.gameObject.layer) || !raycastHit.collider.gameObject.CompareTag(ObstacleItemHitTag.ObstacleItemTransparentTag))
				{
					return true;
				}
			}
		}
		return false;
	}
}
