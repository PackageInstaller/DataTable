using System.Collections.Generic;
using CSnap.Client.Extension.V2;
using CSnap.Core;
using CSnap.Gameplay;
using CSnap.Math;
using CustomGamePlay;
using Entitas;
using UnityEngine;

namespace CSnap.Client;

public class ClientPreAbilityTargetSystem : MonoUpdateSystemBase<Game>
{
	private struct VFXLaserHolder
	{
		private List<VFXLaserExtension> _target;

		private VFXBase _vfx;

		public VFXLaserHolder(VFXBase vfx)
		{
			_vfx = vfx;
			_target = CollectionPool<List<VFXLaserExtension>, VFXLaserExtension>.Get();
			_vfx.GetVFXExtensionList(_target);
		}

		public void SetActive(bool value)
		{
			_vfx.gameObject.SetActive(value);
		}

		public void SetStartPointAndEndPoint(Vector3 start, Vector3 end)
		{
			if (_target == null)
			{
				return;
			}
			foreach (VFXLaserExtension item in _target)
			{
				item.SetStartPointAndEndPoint(start, end);
			}
		}

		public void OnShutdown()
		{
			_target.Clear();
			CollectionPool<List<VFXLaserExtension>, VFXLaserExtension>.Release(_target);
			_target = null;
		}
	}

	private enum State
	{
		Wait,
		Working
	}

	private long curEffectIndex;

	private long curLineEffectIndex;

	private State state;

	private const int lineEffectId = 601104;

	private VFXLaserHolder? _laserEffectHolder;

	public ClientPreAbilityTargetSystem()
		: base((IMatcher)null)
	{
	}

	public override void MonoUpdate(float deltaTime)
	{
		World world = GetWorld();
		LocalAbilityTargetPreSingletonComponent singletonComponent = world.GetSingletonComponent<LocalAbilityTargetPreSingletonComponent>();
		if (singletonComponent == null)
		{
			return;
		}
		if (state == State.Wait)
		{
			if (singletonComponent.Request.AbilityTargetType != EAbilityTargetChooseType.None)
			{
				InitByRequest(singletonComponent);
				SetDataTrans(singletonComponent);
				SpawnEffect(world, singletonComponent);
				SpawnLineEffect(world, singletonComponent);
				state = State.Working;
			}
		}
		else if (state == State.Working)
		{
			if (singletonComponent.AbilityTargetType == EAbilityTargetChooseType.None)
			{
				TryRecycleEffect();
				state = State.Wait;
			}
			else
			{
				SetDataTrans(singletonComponent);
				UpdateEffect(world, singletonComponent);
				UpdateLineEffect(world, singletonComponent);
			}
		}
	}

	private void InitByRequest(LocalAbilityTargetPreSingletonComponent preComponent)
	{
		preComponent.AbilityTargetType = preComponent.Request.AbilityTargetType;
		preComponent.Param = preComponent.Request.Param;
		preComponent.Request = default;
	}

	private void SetDataTrans(LocalAbilityTargetPreSingletonComponent comp)
	{
		World world = GetWorld();
		if (world == null || !(CameraUtil.GetCameraEntityActor(world) is CameraEntityActor4Client cameraEntityActor4Client))
		{
			return;
		}
		Entity entity = PawnUtil.LocalRoleEntity(world);
		if (entity == null)
		{
			return;
		}
		int obstacleFlag = PhysicsLayerDefine.GetObstacleFlag();
		ImpactInfo impactInfo = new ImpactInfo();
		CombatActor combatActor = entity.GetComponent<BaseCombatActorComponent>()?.BaseCombatActor;
		if (combatActor != null)
		{
			float3 worldCameraForward = cameraEntityActor4Client.GetWorldCameraForward();
			float3 x = new float3(worldCameraForward.x, 0f, worldCameraForward.z);
			x = math.normalize(x);
			if (MonoSingleton<GameSettingManager>.Instance.s_SkillReleasePosType == 0 || comp.Param.maxUpPitchDegree == 0f || comp.Param.maxDownPitchDegree == 0f)
			{
				float3 worldCameraPosition = cameraEntityActor4Client.GetWorldCameraPosition();
				bool flag = true;
				if (world.GetService<IPhysicsService>(EServiceType.PhysicsService).SingleLineCheck(world, worldCameraPosition, worldCameraPosition + worldCameraForward * 300f, obstacleFlag, ref impactInfo))
				{
					float3 hitLocation = impactInfo.HitLocation;
					if (math.abs(impactInfo.HitNormal.y) < 0.5f && math.lengthsq(x) > 0.001f)
					{
						hitLocation -= x * comp.Param.targetColliderRadius;
					}
					float3 x2 = hitLocation - worldCameraPosition;
					x2.y = 0f;
					float num = x2.x * x2.x + x2.z * x2.z;
					float num2 = comp.Param.minDistance * comp.Param.minDistance;
					float num3 = comp.Param.maxDistance * comp.Param.maxDistance;
					if (num > num3)
					{
						comp.Position = worldCameraPosition + math.normalize(x2) * comp.Param.maxDistance;
					}
					else if (num < num2)
					{
						comp.Position = worldCameraPosition + math.normalize(x2) * comp.Param.minDistance;
					}
					else
					{
						comp.Position = hitLocation;
						flag = false;
					}
				}
				else if (math.lengthsq(x) > 0.001f)
				{
					comp.Position = worldCameraPosition + x * comp.Param.maxDistance;
				}
				else
				{
					float3 logicForwardVector = combatActor.GetLogicForwardVector();
					logicForwardVector = new float3(logicForwardVector.x, 0f, logicForwardVector.z);
					logicForwardVector = math.normalize(logicForwardVector);
					comp.Position = worldCameraPosition + logicForwardVector * comp.Param.maxDistance;
				}
				if (flag)
				{
					TryCheckBlock(world, worldCameraPosition, comp.Position, x, comp.Param.targetColliderRadius, out var choosePos);
					comp.Position = choosePos;
				}
				if (CheckLand(world, worldCameraPosition.ToVector3(), comp.Position.ToVector3(), comp.Param.minDistance, out var landPos))
				{
					comp.Position = landPos;
				}
			}
			else if (MonoSingleton<GameSettingManager>.Instance.s_SkillReleasePosType == 1)
			{
				if (math.lengthsq(x) < 0.001f)
				{
					return;
				}
				float3 worldCameraPosition2 = cameraEntityActor4Client.GetWorldCameraPosition();
				float3 x3 = combatActor.GetLogicPos() - worldCameraPosition2;
				x3.y = 0f;
				float num4 = math.dot(x3, x);
				float num5 = math.degrees(math.atan(worldCameraForward.y / math.length(new float3(x.x, 0f, x.z))));
				float defaultDistance = comp.Param.defaultDistance;
				if (math.abs(num5) <= 1f)
				{
					defaultDistance = comp.Param.defaultDistance;
				}
				else if (num5 > 0f)
				{
					num5 = math.min(num5, comp.Param.maxUpPitchDegree);
					defaultDistance = math.lerp(comp.Param.defaultDistance, comp.Param.maxDistance, num5 / comp.Param.maxUpPitchDegree);
				}
				else
				{
					num5 = math.min(0f - num5, comp.Param.maxDownPitchDegree);
					defaultDistance = 0f - math.lerp(0f - comp.Param.defaultDistance, 0f - comp.Param.minDistance, num5 / comp.Param.maxDownPitchDegree);
				}
				defaultDistance += num4;
				float3 choosePos2 = worldCameraPosition2 + defaultDistance * x;
				TryCheckBlock(world, worldCameraPosition2, choosePos2, x, comp.Param.targetColliderRadius, out choosePos2);
				comp.Position = choosePos2;
				if (CheckLand(world, worldCameraPosition2.ToVector3(), choosePos2.ToVector3(), comp.Param.minDistance, out var landPos2))
				{
					comp.Position = landPos2;
				}
			}
		}
		comp.Rotation = quaternion.Euler(0f, cameraEntityActor4Client.GetWorldCameraRotationQuat().ToEular().y, 0f);
		if (MonoSingleton<GameSettingManager>.Instance.s_SkillReleasePosType == 1)
		{
			ApplyTargetFilterToAbilityPosition(world, entity, comp);
		}
		PlayerAimViewComponent playerAimViewComponent = entity?.GetComponent<PlayerAimViewComponent, Game>();
		if (playerAimViewComponent != null)
		{
			playerAimViewComponent.AbilityTargetPosition = comp.Position;
			playerAimViewComponent.AbilityTargetRotation = math.degrees(comp.Rotation.ToEular());
		}
	}

	private void ApplyTargetFilterToAbilityPosition(World world, Entity localEntity, LocalAbilityTargetPreSingletonComponent comp)
	{
		if (comp.Param.targetFilterId == 0)
		{
			return;
		}
		float3 forward = math.mul(comp.Rotation, float3.forward);
		TargetFilterContext targetFilterContext = new TargetFilterContext(world, localEntity.ID, localEntity.ID, comp.Position, forward);
		List<Entity> list = CollectionPool<List<Entity>, Entity>.Get();
		TargetFilterUtils.GetEntityWithFilterPrefab(world, comp.Param.targetFilterId, targetFilterContext, list);
		if (list.Count > 0)
		{
			Entity entity = null;
			Entity entity2 = list.get_Item(0);
			if (entity2 == null)
			{
				CollectionPool<List<Entity>, Entity>.Release(list);
				return;
			}
			BaseCombatActorComponent component = entity2.GetComponent<BaseCombatActorComponent>();
			if (component?.BaseCombatActor == null)
			{
				CollectionPool<List<Entity>, Entity>.Release(list);
				return;
			}
			float3 logicPos = component.BaseCombatActor.GetLogicPos();
			entity = entity2;
			if (entity != null)
			{
				component = entity.GetComponent<BaseCombatActorComponent>();
				if (component?.BaseCombatActor != null)
				{
					logicPos = component.BaseCombatActor.GetLogicPos();
					float3 position = comp.Position;
					comp.Position = logicPos;
					float3 x = logicPos - position;
					x.y = 0f;
					if (math.lengthsq(x) > 0.001f)
					{
						x = math.normalize(x);
						float x2 = math.degrees(math.atan2(x.x, x.z));
						comp.Rotation = quaternion.Euler(0f, math.radians(x2), 0f);
					}
				}
			}
		}
		CollectionPool<List<Entity>, Entity>.Release(list);
	}

	private void TryCheckBlock(World world, float3 camPos, float3 pos, float3 camFwdXZ, float colliderRadius, out float3 choosePos)
	{
		choosePos = pos;
		int obstacleFlag = PhysicsLayerDefine.GetObstacleFlag();
		ImpactInfo impactInfo = new ImpactInfo();
		if (world.GetService<IPhysicsService>(EServiceType.PhysicsService).SingleLineCheck(world, camPos, pos, obstacleFlag, ref impactInfo))
		{
			float3 hitLocation = impactInfo.HitLocation;
			if ((double)math.abs(impactInfo.HitNormal.y) < 0.5)
			{
				hitLocation -= camFwdXZ * colliderRadius;
			}
			choosePos = hitLocation;
		}
	}

	private bool CheckLand(World world, Vector3 SelfPos, Vector3 pos, float mindistance, out float3 landPos)
	{
		landPos = pos.ToFloat3();
		int obstacleFlag = PhysicsLayerDefine.GetObstacleFlag();
		ImpactInfo impactInfo = new ImpactInfo();
		for (int i = 0; i < 10; i++)
		{
			if (world.GetService<IPhysicsService>(EServiceType.PhysicsService).SingleLineCheck(world, (pos + Vector3.up * 0.05f).ToFloat3(), (pos + Vector3.down * 30f).ToFloat3(), obstacleFlag, ref impactInfo))
			{
				landPos = impactInfo.HitLocation;
				landPos.y += 0.05f;
				return true;
			}
			pos = Vector3.MoveTowards(pos, SelfPos, 0.2f);
			if ((SelfPos - pos).sqrMagnitude < mindistance * mindistance)
			{
				break;
			}
		}
		return false;
	}

	private void SpawnEffect(World world, LocalAbilityTargetPreSingletonComponent preComponent)
	{
		curEffectIndex = 0L;
		if (preComponent.Param.PreVfxId != 0)
		{
			uint localRoleEntityId = world.GetSingletonComponent<FastToolComponent>().LocalRoleEntityId;
			VFXBaseSpawnParam oneObject = CommonObjectPool.Instance().GetOneObject<VFXBaseSpawnParam>();
			oneObject.Position = preComponent.Position;
			oneObject.Rotation = math.mul(preComponent.Rotation, quaternion.Euler(preComponent.Param.VfxRotate));
			oneObject.ReceiverEntityId = localRoleEntityId;
			oneObject.Scale = new float3((preComponent.Param.VfxScale.x > 0f) ? preComponent.Param.VfxScale.x : 1f, (preComponent.Param.VfxScale.y > 0f) ? preComponent.Param.VfxScale.y : 1f, (preComponent.Param.VfxScale.z > 0f) ? preComponent.Param.VfxScale.z : 1f);
			oneObject.SpawnerEntityId = localRoleEntityId;
			oneObject.VFXIndexId = preComponent.Param.PreVfxId;
			float3 float5 = math.mul(preComponent.Rotation, float3.forward);
			oneObject.Position += preComponent.Param.VfxOffset.x * float5 + preComponent.Param.VfxOffset.y * float3.up + preComponent.Param.VfxOffset.z * math.cross(float5, float3.up);
			oneObject.DebugInfo = new VFXBaseSpawnDebugInfo
			{
				Source = EVFXSpawnSource.Ability
			};
			curEffectIndex = VFXUtils.SpawnVFX(world, oneObject);
		}
	}

	private void AfterSpawnLaserHolder(IVFX vfxObj)
	{
		if (vfxObj is VFXBase vfx)
		{
			_laserEffectHolder = new VFXLaserHolder(vfx);
		}
	}

	private void SpawnLineEffect(World world, LocalAbilityTargetPreSingletonComponent preComponent)
	{
		curLineEffectIndex = 0L;
		if (_laserEffectHolder.HasValue)
		{
			_laserEffectHolder.Value.OnShutdown();
			_laserEffectHolder = null;
		}
		uint localRoleEntityId = world.GetSingletonComponent<FastToolComponent>().LocalRoleEntityId;
		VFXLaserEffectSpawnParam oneObject = CommonObjectPool.Instance().GetOneObject<VFXLaserEffectSpawnParam>();
		oneObject.VFXTypeId = 6u;
		oneObject.VFXIndexId = 601104;
		oneObject.Position = float3.zero;
		oneObject.Rotation = quaternion.identity;
		oneObject.ReceiverEntityId = localRoleEntityId;
		oneObject.SpawnerEntityId = localRoleEntityId;
		oneObject.Scale = new float3(1f, 1f, 1f);
		oneObject.DebugInfo = new VFXBaseSpawnDebugInfo
		{
			Source = EVFXSpawnSource.Ability
		};
		((VFXBaseSpawnParam)oneObject).CompletedAction += AfterSpawnLaserHolder;
		curLineEffectIndex = VFXUtils.SpawnAsyncVFX(world, oneObject);
	}

	private void UpdateEffect(World world, LocalAbilityTargetPreSingletonComponent preComponent)
	{
		if (curEffectIndex > 0 && VFXUtils.GetVFX(world, curEffectIndex) is VFXBase vFXBase)
		{
			float3 position = preComponent.Position;
			float3 float5 = math.mul(preComponent.Rotation, float3.forward);
			position += preComponent.Param.VfxOffset.x * float5 + preComponent.Param.VfxOffset.y * float3.up + preComponent.Param.VfxOffset.z * math.cross(float5, float3.up);
			vFXBase.transform.position = position.ToVector3();
			vFXBase.transform.rotation = math.mul(preComponent.Rotation, quaternion.Euler(preComponent.Param.VfxRotate)).ToQuaternion();
		}
	}

	private void UpdateLineEffect(World world, LocalAbilityTargetPreSingletonComponent preComponent)
	{
		if (!_laserEffectHolder.HasValue || string.IsNullOrEmpty(preComponent.Param.LineVfxSocket))
		{
			return;
		}
		Entity entity = PawnUtil.LocalRoleEntity(world);
		if (entity == null)
		{
			return;
		}
		EntityActor entityActor = world.GetEntityActor<IEntityActor>(entity) as EntityActor;
		if (!(entityActor == null))
		{
			Transform transform = entityActor.FindLogicSocketWithInheritor<BaseMeshLoaderLogicSocket>()?.FindTransformFromAvatarMesh(preComponent.Param.LineVfxSocket);
			if (!(transform == null))
			{
				Vector3 start = transform.TransformPoint(preComponent.Param.LineVfxSocketBias.ToVector3());
				float3 position = preComponent.Position;
				float3 float5 = math.mul(preComponent.Rotation, float3.forward);
				Vector3 end = (position + (preComponent.Param.VfxOffset.x * float5 + preComponent.Param.VfxOffset.y * float3.up + preComponent.Param.VfxOffset.z * math.cross(float5, float3.up))).ToVector3();
				_laserEffectHolder.Value.SetStartPointAndEndPoint(start, end);
			}
		}
	}

	private void TryRecycleEffect()
	{
		if (curEffectIndex > 0)
		{
			VFXUtils.DeSpawnVFX(GetWorld(), curEffectIndex);
			curEffectIndex = 0L;
		}
		if (_laserEffectHolder.HasValue)
		{
			_laserEffectHolder.Value.OnShutdown();
			_laserEffectHolder = null;
		}
		if (curLineEffectIndex > 0)
		{
			VFXUtils.DeSpawnVFX(GetWorld(), curLineEffectIndex);
			curLineEffectIndex = 0L;
		}
	}
}
