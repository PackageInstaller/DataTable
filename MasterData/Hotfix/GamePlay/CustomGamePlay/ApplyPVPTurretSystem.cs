using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

public class ApplyPVPTurretSystem : ExecuteSystemBase<Game>, IInitializeSystem, ISystem
{
	private bool isConfigValid;

	private bool isGameModeValid;

	private IMatcher mRoleMather;

	private IMatcher mMonsterMather;

	protected GameModeLogicSystemBase _modeLogicSystemBase;

	private bool isFirstCheck;

	private float distance;

	private float distanceSqr;

	private Dictionary<uint, float3> TurretEntitiesPosition = new Dictionary<uint, float3>();

	private List<Entity> CheckEntities;

	protected override uint ExecuteFrameInterval => 2u;

	public ApplyPVPTurretSystem()
		: base((IMatcher)null)
	{
		m_Matcher = Matcher.AllOfTags(1018);
		mRoleMather = Matcher.AnyOfTags(1001);
		mMonsterMather = Matcher.AnyOfTags(1003);
		isFirstCheck = true;
	}

	public void Initialize()
	{
		World world = GetWorld();
		_modeLogicSystemBase = GameModeLogicSystemUtrl.SpawnNew(world, EGameModeLogicSystemType.ApplyPVPTurretSystem);
		if (_modeLogicSystemBase != null)
		{
			GameModeLogicSystemCfg systemCfg = _modeLogicSystemBase.SystemCfg;
			distance = ((systemCfg.ParamA.Count > 0) ? ((float)systemCfg.ParamA[0] / 1000f) : 0f);
			distanceSqr = distance * distance;
			EGameMode gameMode = LevelUtils.GetGameMode(world);
			isGameModeValid = systemCfg.ApplyModes.Count > 0 && systemCfg.ApplyModes.Contains((int)gameMode);
			isConfigValid = distanceSqr > 0.01f;
		}
	}

	public override void Execute()
	{
		if (!isConfigValid)
		{
			return;
		}
		Entity[] entities = m_Context.GetEntities(m_Matcher);
		if (entities.Length == 0)
		{
			return;
		}
		Entity[] entities2 = m_Context.GetEntities(mRoleMather);
		Entity[] entities3 = m_Context.GetEntities(mMonsterMather);
		World world = GetWorld();
		if (CheckEntities == null)
		{
			CheckEntities = CollectionPool<List<Entity>, Entity>.Get();
		}
		if (entities2.Length != 0)
		{
			CheckEntities.AddRange(entities2);
		}
		if (entities3.Length != 0)
		{
			CheckEntities.AddRange(entities3);
		}
		foreach (Entity entity in entities)
		{
			if (entity == null || !PawnUtil.IsAlive(entity))
			{
				continue;
			}
			uint iD = entity.ID;
			if (entity.HasComponent<TurretInvincibleStateComponent, Game>() && entity.GetComponent<TurretInvincibleStateComponent, Game>().CheckAtLogicFrame >= world.CommandFrame)
			{
				continue;
			}
			float3 value = float3.zero;
			if (!TurretEntitiesPosition.TryGetValue(iD, out value))
			{
				value = entity.GetComponent<TransformPositionComponent, Game>().LogicPosition;
				TurretEntitiesPosition[iD] = value;
			}
			bool flag = false;
			uint hasEnemyByEntityID = 0u;
			if (CheckEntities.Count > 0)
			{
				foreach (Entity checkEntity in CheckEntities)
				{
					if (flag)
					{
						break;
					}
					if (!PawnUtil.IsAlive(checkEntity) || checkEntity.ID == iD || !TeamUtils.IsHostile(world, entity, checkEntity))
					{
						continue;
					}
					TransformPositionComponent component = checkEntity.GetComponent<TransformPositionComponent, Game>();
					if (component != null)
					{
						float3 logicPosition = component.LogicPosition;
						if (math.distancesq(value, logicPosition) <= distanceSqr)
						{
							hasEnemyByEntityID = checkEntity.ID;
							flag = true;
							break;
						}
					}
				}
			}
			else
			{
				flag = false;
				hasEnemyByEntityID = 0u;
			}
			RefreshTowerState(world, entity, isFirstCheck, flag, iD, hasEnemyByEntityID);
		}
		CheckEntities.Clear();
		isFirstCheck = false;
	}

	private static void RefreshTowerState(World world, Entity turretEntity, bool isFirstCheck, bool hasEnemy, uint turretEntityID, uint hasEnemyByEntityID)
	{
		bool flag = turretEntity.HasComponent<TurretInvincibleStateComponent, Game>();
		CombatActor combatActor = turretEntity.GetComponent<BaseCombatActorComponent>()?.BaseCombatActor;
		if (combatActor != null && combatActor is CombatActorMonster combatActorMonster && combatActorMonster.IsPreviousTowerExists(world, turretEntity))
		{
			if (isFirstCheck | flag)
			{
				turretEntity.GetComponent<PropertyComponent, Game>().OverridePropertyOriginValue(world, EPropertyEnum.TurretInvinciblePropertyLabel, 1f);
			}
			return;
		}
		if (hasEnemy)
		{
			TurretInvincibleStateComponent turretInvincibleStateComponent;
			if (flag)
			{
				turretInvincibleStateComponent = turretEntity.GetComponent<TurretInvincibleStateComponent, Game>();
			}
			else
			{
				turretInvincibleStateComponent = turretEntity.AddComponent<TurretInvincibleStateComponent, Game>(1);
				turretEntity.GetComponent<PropertyComponent, Game>().OverridePropertyOriginValue(world, EPropertyEnum.TurretInvinciblePropertyLabel, 0f);
			}
			turretInvincibleStateComponent.CheckAtLogicFrame = world.CommandFrame;
			return;
		}
		bool flag2 = false;
		if (flag)
		{
			turretEntity.RemoveComponent<TurretInvincibleStateComponent, Game>(1);
			flag2 = true;
		}
		else if (isFirstCheck)
		{
			flag2 = true;
		}
		if (flag2)
		{
			turretEntity.GetComponent<PropertyComponent, Game>().OverridePropertyOriginValue(world, EPropertyEnum.TurretInvinciblePropertyLabel, 1f);
		}
	}
}
