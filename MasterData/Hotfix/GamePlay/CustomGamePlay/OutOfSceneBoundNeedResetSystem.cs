#define LOG_WARNING
#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using Entitas;

namespace CustomGamePlay;

public class OutOfSceneBoundNeedResetSystem : ReactiveSystemBase<Game>, IInitializeSystem, ISystem, ICleanupSystem
{
	private const int CheckInterval = 5;

	private const float CheckBoundsSide = 0.1f;

	private bool IsCheckOutOfBoundThisFrame;

	private int CheckTimes;

	private bool isActiveCheck;

	private (float3, float3) _bounds;

	private List<uint> _waitingResetOverRoles = new List<uint>();

	private float3 mSceneBoundsMin = new float3(-1000f, -200f, -1000f);

	private float3 mSceneBoundsMax = new float3(1000f, 200f, 1000f);

	protected IMatcher m_RoleMatcher;

	private bool isServer;

	private List<Entity> _cachedEntities = new List<Entity>();

	public void Initialize()
	{
		World world = GetWorld();
		if (world.IsRunningDedicatedServer())
		{
			_bounds = GameConfigManager.GetSceneBounds(world);
			monitors += GetContext<Game>().GetGroup(Matcher.AllOfTags(44).AnyOfTags(1001)).OnAdded(OnPayloadEntityCreate);
		}
		else
		{
			_bounds = (mSceneBoundsMin, mSceneBoundsMax);
			monitors += GetContext<Game>().GetGroup(Matcher.AllOfTags(44)).OnAdded(OnPayloadEntityCreate);
		}
		if (math.length(_bounds.Item1) > 0.1f && math.length(_bounds.Item2) > 0.1f)
		{
			isActiveCheck = true;
		}
	}

	private void OnPayloadEntityCreate(List<Entity> _entities)
	{
		foreach (Entity _entity in _entities)
		{
			if (!_cachedEntities.Contains(_entity))
			{
				_cachedEntities.Add(_entity);
			}
		}
	}

	protected override void OnExecute()
	{
		if (isActiveCheck)
		{
			World world = GetWorld();
			CheckTimes++;
			if (CheckTimes > 5)
			{
				CheckTimes = 0;
				ExecuteCheckOutOfBound(world, isServer);
			}
			ExecuteCheckRoleResetOutOfBound(world, isServer);
		}
	}

	private void ExecuteCheckRoleResetOutOfBound(World world, bool isServer)
	{
		if (!IsCheckOutOfBoundThisFrame)
		{
			return;
		}
		if (_waitingResetOverRoles.Count > 0)
		{
			for (int num = _waitingResetOverRoles.Count - 1; num >= 0; num--)
			{
				uint waitingResetOverRole = _waitingResetOverRoles[num];
				ResetRoleOnInBound(waitingResetOverRole, world);
			}
		}
		if (_waitingResetOverRoles.Count == 0)
		{
			IsCheckOutOfBoundThisFrame = false;
		}
	}

	private void ResetRoleOnInBound(uint waitingResetOverRole, World world)
	{
		Entity entity = world.GetEntity(waitingResetOverRole);
		if (entity == null)
		{
			_waitingResetOverRoles.Remove(waitingResetOverRole);
			Log.Warning($"[Bound]:role {waitingResetOverRole} Reset 异常");
			return;
		}
		TransformPositionComponent component = entity.GetComponent<TransformPositionComponent, Game>();
		float3 logicPosition = component.LogicPosition;
		if (IsInsideBoundingBox(logicPosition, _bounds.Item1, _bounds.Item2))
		{
			_waitingResetOverRoles.Remove(waitingResetOverRole);
			entity.GetComponent<VelocityComponent, Game>().ActualVelocity = float3.zero;
			(entity.GetComponent<BaseCombatActorComponent>()?.BaseCombatActor as CombatActorRole)?.ReSetRoleShowVisualTagPawnKccEnable(visable: true);
			component.EnableInterpolate = true;
		}
	}

	private void ExecuteCheckOutOfBound(World world, bool isServer)
	{
		for (int i = 0; i < _cachedEntities.Count; i++)
		{
			Entity entity = _cachedEntities[i];
			TransformPositionComponent component = entity.GetComponent<TransformPositionComponent, Game>();
			if (component != null)
			{
				float3 logicPosition = component.LogicPosition;
				if (!IsInsideBoundingBox(logicPosition, _bounds.Item1, _bounds.Item2))
				{
					TriggerResetEntityPosByOutOfBounds(world, entity, logicPosition);
					IsCheckOutOfBoundThisFrame = true;
				}
			}
		}
	}

	private bool IsInsideBoundingBox(float3 position, float3 boxMin, float3 boxMax)
	{
		if (position.x >= boxMin.x && position.x <= boxMax.x && position.y >= boxMin.y && position.y <= boxMax.y && position.z >= boxMin.z)
		{
			return position.z <= boxMax.z;
		}
		return false;
	}

	private void TriggerResetEntityPosByOutOfBounds(World world, Entity entity, float3 logicPosition)
	{
		Log.Warning($"[Bound]:ResetEntityPosByBounds:{entity.ID},logicPosition:{logicPosition}  出现在不正常的范围外");
		if (entity.HasTag(1001))
		{
			CombatActorRole combatActorRole = entity.GetComponent<BaseCombatActorComponent>()?.BaseCombatActor as CombatActorRole;
			combatActorRole?.ReSetRoleShowVisualTagPawnKccEnable(visable: false);
			if (!_waitingResetOverRoles.Contains(entity.ID))
			{
				_waitingResetOverRoles.Add(entity.ID);
			}
			if (world.IsRunningDedicatedServer())
			{
				Entity entity2 = world.GetEntity(entity.GetComponent<RoleAvatarInfoComponent, Game>().PlayerEntityId);
				GameConfigManager.GetOriginalSceneConfig<SpawnPointConfigs>(world, EModuleCfgType.Pawn).TryGetSpawnPointByMode(world, entity2, out SingalPlayerConfig point);
				float3 float5 = point.PlayerSpawnPoint.ToFloat3();
				float3 float6 = point.PlayerSpawnRotation.ToFloat3();
				combatActorRole?.ForceSetPositionAndRotation(float5, float6);
				Log.Publish($"[OutOfBound]: {entity.ID} RespawnPoint By ResetEntityPosByBounds at respawnPos:{float5},rotation:{float6} ,curPos:{logicPosition}!! commandFrame：{world.CommandFrame} ");
			}
			else
			{
				Log.Publish($"[OutOfBound]: {entity.ID} waiting RespawnPoint By ResetEntityPosByBounds!! commandFrame：{world.CommandFrame}");
			}
		}
		else if (entity.HasTag(1003) && entity.GetEntityActor<IEntityActor>() is ITeleport2BirthPoint teleport2BirthPoint)
		{
			teleport2BirthPoint.Teleport2BirthPoint();
		}
	}

	public void Cleanup()
	{
		_cachedEntities.Clear();
		_waitingResetOverRoles?.Clear();
		isActiveCheck = false;
		CheckTimes = 0;
	}
}
