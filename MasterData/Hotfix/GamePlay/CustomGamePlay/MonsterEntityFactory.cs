#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using Entitas;
using cfg;
using cfg.AI;
using cfg.common;

namespace CustomGamePlay;

public class MonsterEntityFactory : EntityFactory
{
	private MonsterSpawnParameters m_SpawnInfo;

	private uint currentMapId;

	private uint commandFrame;

	protected List<MonsterBaseComponent> m_ShouldInitComponents;

	protected virtual MonsterSpawnParameters RealSpawnInfo => m_SpawnInfo;

	public MonsterEntityFactory()
	{
		SpawnParametersType = typeof(MonsterSpawnParameters);
		m_ShouldInitComponents = new List<MonsterBaseComponent>();
	}

	protected override void OnPreInitializeEntity(World world, Entity entity)
	{
		m_SpawnInfo = m_SpawnParameter as MonsterSpawnParameters;
		m_ShouldInitComponents.Clear();
	}

	protected override void InitEntityFullArchetype()
	{
		EntityArchetype = EntityTypeNameToArchetype("Monster");
	}

	protected override void OnInitComponent_OnlyClient(World world, Entity entity)
	{
		base.OnInitComponent_OnlyClient(world, entity);
		PropertyComponent component = entity.GetComponent<PropertyComponent>();
		if (component != null)
		{
			component.Initialize(world);
		}
		else
		{
			Log.Error($"Entity {entity.ID} not have PropertyComponent");
		}
		InitTableInfo_Client(world, entity);
		entity.AddComponent<AnimationDataComponent, Game>(1);
		entity.AddComponent<RenderSettingComponent, Game>(1);
		entity.AddComponent<MonsterAudioComponent, Game>(1);
	}

	protected override void OnInitComponent_OnlyServer(World world, Entity entity)
	{
		base.OnInitComponent_OnlyServer(world, entity);
		InitTableInfo_Server(world, entity);
		entity.AddComponent<AIPerceptionComponent, Game>(1);
		entity.AddComponent<AIDispatchComponent, Game>(1).PatrolSplineIndex = RealSpawnInfo.SpawnInfo.PatrolSplineIndex;
		entity.AddComponent<AIPerceptionListenerComponent, Game>(0, (AIPerceptionListenerComponent com) =>
		{
			com.SourceType = m_SpawnInfo.SpawnInfo.PerceptionType;
		});
		entity.ModifyComponent<AIPerceptionListenerComponent, Game>(1);
		if (entity.HasTag(1021) && GameModeUtils.IsARAMorARAMRankMode(world))
		{
			entity.AddComponent<BlipComponent, Game>(1, (BlipComponent com) =>
			{
				com.blipype = BlipType.Monster;
			});
		}
		entity.AddComponent<PawnAoeSpawnLimitComponent, Game>(1);
		entity.AddComponent<PawnSetupParamComponent, Game>(1);
	}

	protected override void OnInitComponent_Common(World world, Entity entity)
	{
		base.OnInitComponent_Common(world, entity);
		entity.AddTag(1003);
		entity.AddTag(44);
		entity.AddTag(37);
		entity.AddTag(21);
		InitBuffAndSkill(world, entity);
		InitMonsterFSMComponent(world, entity);
		MoveUtil.InitMovementFSMComponent(world, entity);
		MoveUtil.InitAdditiveMovementFSMComponent(world, entity);
		InitGamePlayTagComponent(world, entity);
		entity.AddComponent<SubordinationComponent, Game>(1);
		entity.AddComponent<HandlingInteractComponent, Game>(1);
		entity.AddComponent<EnergyProgressComponent, Game>(1);
		entity.AddComponent<EnergyProgressNetInitRepInfoComponent, Game>(1);
		entity.AddComponent<AbilityComponent, Game>(1).Initialize();
		entity.AddComponent<AbilitySlotComponent, Game>(1).Initialize();
		InitCombatActorComponent(world, entity);
		if (IsAttackable(entity))
		{
			entity.AddTag(36);
		}
	}

	private void InitBuffAndSkill(World world, Entity entity)
	{
		entity.AddComponent<BuffComponent, Game>(1).Initialize();
		entity.AddComponent<PassiveSkillComponent, Game>(1).Initialize();
		PassiveCommandIDComponent passiveCommandIDComponent = entity.AddComponent<PassiveCommandIDComponent, Game>(1);
		passiveCommandIDComponent.OwnerEntityId = entity.ID;
		passiveCommandIDComponent.initialize();
		entity.AddComponent<RepPropertyComponent, Game>(1);
		entity.AddComponent<StatusEffectComponent, Game>(0, (StatusEffectComponent comp) =>
		{
			comp.OwnerEntityId = entity.ID;
		});
	}

	protected virtual void InitTableInfo_Server(World world, Entity entity)
	{
		entity.AddComponent<PropertyComponent, Game>(0, (PropertyComponent comp) =>
		{
			comp.OwnerId = entity.ID;
		}).Initialize(world);
		int monsterInstanceId = RealSpawnInfo.SpawnInfo.MonsterInstanceId;
		InitTableInfo_Internal(world, entity, monsterInstanceId);
	}

	protected virtual void InitTableInfo_Client(World world, Entity entity)
	{
		int instanceId = entity.GetComponent<MonsterInstanceIdComponent>().InstanceId;
		InitTableInfo_Internal(world, entity, instanceId);
	}

	private void InitTableInfo_Internal(World world, Entity entity, int instanceId)
	{
		Tables tables = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables();
		MonsterInfoComponent monsterInfoComponent = entity.AddComponent<MonsterInfoComponent>(1);
		MonsterInstance monsterInstance = tables.TbMonsterInstance.Get(instanceId);
		if (monsterInstance != null)
		{
			MonsterProperty monsterProperty = tables.TbMonsterProperty.Get(monsterInstance.MonsterPropertyId);
			MonsterType byId = tables.TbMonsterType.GetById(monsterInstance.MonsterTypeId);
			if (byId == null)
			{
				Log.Error($"[AI][Monster]怪物类型Id错误,无法根据{monsterInstance.MonsterTypeId}找到类型配置");
				return;
			}
			if (monsterProperty == null)
			{
				Log.Error($"[AI][Monster]怪物属性Id错误,无法根据{monsterInstance.MonsterPropertyId}找到属性配置");
				return;
			}
			monsterInfoComponent.TypeInfo = byId;
			monsterInfoComponent.BaseProperty = monsterProperty;
			bool flag = false;
			bool flag2 = false;
			MonsterGroupData monsterGroupData = tables.TbMonsterGroupData.Get(RealSpawnInfo.SpawnInfo.MonsterGroupId);
			int value;
			if (monsterGroupData != null)
			{
				int num = monsterGroupData.MonsterID.IndexOf(instanceId);
				if (num >= 0)
				{
					if (monsterGroupData.MonsterAttrConfig.Count >= num + 1)
					{
						value = monsterGroupData.MonsterAttrConfig[num];
						if (value != 0)
						{
							monsterInfoComponent.SpecialAttrId = value;
							flag = true;
						}
					}
					if (monsterGroupData.MonsterPassiveSkillConfig.Count >= num + 1)
					{
						int num2 = monsterGroupData.MonsterPassiveSkillConfig[num];
						if (num2 != 0)
						{
							monsterInfoComponent.SpecialPassiveSkill.AddRange(PassiveSkillUtils.GetRandomPassiveSkill(world, num2));
							flag2 = true;
						}
					}
				}
			}
			Dictionary<LevelType, int> dictionary = null;
			Dictionary<LevelType, int> dictionary2 = null;
			switch (LevelUtils.GetGameMode(world))
			{
			case EGameMode.GM_PVE_Tower:
				if (GameConfigManager.GetCurSingleGameConfigData(world).GetPVEStageConfig(EGameMode.GM_PVE_Tower) is PVETowerStageConfig pVETowerStageConfig)
				{
					dictionary = pVETowerStageConfig.CommonMonsterAttrConfig;
					dictionary2 = pVETowerStageConfig.CommonMonsterPassiveSkillConfig;
				}
				break;
			case EGameMode.GM_PVE_LITE:
				if (GameConfigManager.GetCurSingleGameConfigData(world).GetPVEStageConfig(EGameMode.GM_PVE_LITE) is PVEPOIStageConfig pVEPOIStageConfig2)
				{
					dictionary = pVEPOIStageConfig2.CommonMonsterAttrConfig;
					dictionary2 = pVEPOIStageConfig2.CommonMonsterPassiveSkillConfig;
				}
				break;
			default:
				if (GameConfigManager.GetCurSingleGameConfigData(world).GetPVEStageConfig(EGameMode.GM_PVE_POI) is PVEPOIStageConfig pVEPOIStageConfig)
				{
					dictionary = pVEPOIStageConfig.CommonMonsterAttrConfig;
					dictionary2 = pVEPOIStageConfig.CommonMonsterPassiveSkillConfig;
				}
				break;
			}
			if (!flag && dictionary != null && dictionary.TryGetValue(monsterInstance.LevelType, out value))
			{
				monsterInfoComponent.SpecialAttrId = value;
			}
			if (!flag2 && dictionary2 != null && dictionary2.TryGetValue(monsterInstance.LevelType, out var value2))
			{
				monsterInfoComponent.SpecialPassiveSkill.AddRange(PassiveSkillUtils.GetRandomPassiveSkill(world, value2));
			}
			monsterInfoComponent.InstanceInfo = monsterInstance;
			BodyPartConfig bodyPartConfig = tables.TbBodyPartConfig.Get(byId.BodyPartConfigIndex);
			if (bodyPartConfig == null)
			{
				Log.Error($"[AI][Monster]实例Id{instanceId}无法根据 怪物部位配置索引:{byId.BodyPartConfigIndex} 找到对应部位配置，请检查");
				return;
			}
			monsterInfoComponent.BodyPartConfig = bodyPartConfig;
			if (world.IsRunningClient())
			{
				if ((monsterInfoComponent.HitConfig = tables.TbHitEffectConfig.Get(bodyPartConfig.HitEffectConfigIndex)) == null)
				{
					Log.Error($"[AI][Monster]怪物受击配置Id错误,无法根据{bodyPartConfig.HitEffectConfigIndex}找到受击配置");
				}
				MonsterSoundEffectConfig soundConfig = tables.TbMonsterSoundEffectConfig.Get(monsterInstance.MonsterSoundEffectindex);
				monsterInfoComponent.SoundConfig = soundConfig;
			}
			if (world.IsRunningDedicatedServer() || world.IsStandalone)
			{
				monsterInfoComponent.SpawnInfo = RealSpawnInfo.SpawnInfo;
			}
			monsterInfoComponent.HasInitialized = true;
			InitMonsterTag(world, entity);
		}
		else
		{
			Log.Error($"[AI][Monster]怪物实例Id错误,无法根据{instanceId}找到实例配置");
		}
	}

	protected override void OnInitComponent_Authority(World world, Entity entity)
	{
		base.OnInitComponent_Authority(world, entity);
		MonsterInstanceIdComponent monsterInstanceIdComponent = entity.AddComponent<MonsterInstanceIdComponent, Game>(1);
		monsterInstanceIdComponent.InstanceId = RealSpawnInfo.SpawnInfo.MonsterInstanceId;
		monsterInstanceIdComponent.EventName = RealSpawnInfo.SpawnInfo.SpawnEventName;
		monsterInstanceIdComponent.FactionTeam = RealSpawnInfo.SpawnInfo.FactionTeam;
		monsterInstanceIdComponent.StaticSpawnPoint = RealSpawnInfo.SpawnInfo.bStaticSpawnPoint;
		MonsterInfoComponent component = entity.GetComponent<MonsterInfoComponent>();
		component.SpawnEventName = RealSpawnInfo.SpawnInfo.SpawnEventName;
		entity.AddComponent<TransformPositionComponent, Game>(0, (TransformPositionComponent comp) =>
		{
			comp.LogicPosition = ((RealSpawnInfo != null) ? RealSpawnInfo.SpawnInfo.SpawnPos : float3.zero);
			comp.EnableInterpolate = true;
		});
		entity.AddComponent<TransformRotationComponent, Game>(0, (TransformRotationComponent comp) =>
		{
			comp.LogicRotation = ((RealSpawnInfo != null) ? RealSpawnInfo.SpawnInfo.SpawnRot : float3.zero);
			comp.EnableInterpolate = true;
		});
		m_ShouldInitComponents.Add(entity.AddComponent<MonsterRotationDataComponent, Game>(1));
		m_ShouldInitComponents.Add(entity.AddComponent<MonsterMovementDataComponent, Game>(1));
		entity.AddComponent<VelocityComponent, Game>(1);
		entity.AddComponent<AccelerationComponent, Game>(1);
		entity.AddComponent<AdditiveMovementComponent, Game>(1);
		entity.AddComponent<AISpecialNavigationComponent, Game>(1);
		entity.AddComponent<AISpecialStateComponent, Game>(1);
		entity.GetComponent<AIPerceptionComponent, Game>();
		AICombatComponent aICombatComponent = entity.AddComponent<AICombatComponent, Game>(1);
		entity.AddComponent<AIReplicationStateComponent, Game>(1);
		if (component != null && component.HasInitialized)
		{
			aICombatComponent.HatredConfig = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbAIHatredConfig.Get(component.InstanceInfo.HatredConfigId);
			aICombatComponent.TauntMultiplier = ((RealSpawnInfo.SpawnInfo.TauntMultiplier == 0) ? 1 : RealSpawnInfo.SpawnInfo.TauntMultiplier);
		}
		entity.AddComponent<ActorEventComponent, Game>(1);
		AINetDataComponent aINetDataComponent = entity.AddComponent<AINetDataComponent, Game>(1);
		if (m_SpawnInfo.SpawnInfo.camp == ECamp.kObserver)
		{
			aINetDataComponent.TeamGroupID = (uint)m_SpawnInfo.SpawnInfo.team;
			aINetDataComponent.Camp = m_SpawnInfo.SpawnInfo.camp;
		}
		else if (m_SpawnInfo.SpawnInfo.team == ETeam.NoTeam)
		{
			if (MonsterUtility.IsGuardNPCType(entity))
			{
				aINetDataComponent.TeamGroupID = 1u;
				aINetDataComponent.Camp = ECamp.Player;
			}
			else
			{
				aINetDataComponent.TeamGroupID = 253u;
				aINetDataComponent.Camp = ECamp.Monster;
			}
		}
		else
		{
			aINetDataComponent.TeamGroupID = (uint)m_SpawnInfo.SpawnInfo.team;
			aINetDataComponent.Camp = m_SpawnInfo.SpawnInfo.camp;
		}
		if (GameModeUtils.IsARAMorARAMRankMode(world))
		{
			entity.Add<BlipPropertScouterComponent, Game>(1, (BlipPropertScouterComponent com) =>
			{
				com.SpottedFlag = 0;
			});
		}
		if (entity.HasTag(1024))
		{
			entity.AddComponent<MinionContextComponent, Game>(1, (MinionContextComponent com) =>
			{
				com.MasterId = m_SpawnInfo.SpawnInfo.MasterEntityId;
				com.BDSource = m_SpawnInfo.SpawnInfo.BDSource;
			});
		}
		if (m_SpawnInfo.SpawnInfo.Lifetime > 0.001f)
		{
			entity.AddComponent<MonsterLifetimeComponent, Game>(1, (MonsterLifetimeComponent com) =>
			{
				com.LifeTime = m_SpawnInfo.SpawnInfo.Lifetime;
			});
		}
	}

	private void InitMonsterFSMComponent(World world, Entity entity)
	{
		if (entity.GetComponent<AIBattleFsmComponent, Game>() == null)
		{
			entity.AddComponent<AIBattleFsmComponent, Game>(1);
		}
	}

	private void InitGamePlayTagComponent(World world, Entity entity)
	{
		entity.AddComponent<GamePlayTagComponent, Game>(1);
	}

	private void InitCombatActorComponent(World world, Entity entity)
	{
		BaseCombatActorComponent baseCombatActorComponent = entity.GetComponent<BaseCombatActorComponent, Game>();
		if (baseCombatActorComponent == null)
		{
			baseCombatActorComponent = entity.AddComponent<BaseCombatActorComponent, Game>(1);
		}
		using (new AutoProfiler("InitCombatActorComponent.NewCombatActorMonster"))
		{
			if (baseCombatActorComponent.BaseCombatActor == null)
			{
				baseCombatActorComponent.BaseCombatActor = new CombatActorMonster(world, entity);
			}
		}
	}

	protected override void OnPostInitializeEntity(World world, Entity entity)
	{
		MonsterInfoComponent component = entity.GetComponent<MonsterInfoComponent, Game>();
		if (component != null && component.HasInitialized)
		{
			foreach (MonsterBaseComponent shouldInitComponent in m_ShouldInitComponents)
			{
				shouldInitComponent?.Init(component);
			}
		}
		LevelUtils.GetModuleDataImpl<LevelModuleDataImpl_Ai>(world, EModuleCfgType.AI).RegisterEntity(entity);
		base.OnPostInitializeEntity(world, entity);
	}

	private void InitMonsterTag(World world, Entity entity)
	{
		MonsterInfoComponent component = entity.GetComponent<MonsterInfoComponent, Game>();
		if (component != null)
		{
			switch (component.InstanceInfo.LevelType)
			{
			case LevelType.Elite:
				entity.AddTag(1016);
				break;
			case LevelType.Boss:
				entity.AddTag(1017);
				entity.AddTag(50);
				entity.AddTag(49);
				break;
			case LevelType.Zako:
				entity.AddTag(1028);
				break;
			default:
				entity.AddTag(1015);
				break;
			}
			ProcessType processType = component.InstanceInfo.ProcessType;
			if (processType != ProcessType.Normal && processType == ProcessType.Special)
			{
				entity.AddTag(50);
				entity.AddTag(49);
			}
			switch (component.InstanceInfo.MonsterType)
			{
			case AvatarType.Turret:
				entity.AddTag(1018);
				break;
			case AvatarType.Soldier:
				entity.AddTag(1021);
				break;
			case AvatarType.Wild:
				entity.AddTag(47);
				break;
			case AvatarType.GuardNPC:
				entity.AddTag(48);
				break;
			case AvatarType.Minion:
				entity.AddTag(1024);
				break;
			case AvatarType.Car:
				entity.AddTag(1025);
				break;
			case AvatarType.NotAimed:
				entity.AddTag(60);
				break;
			case AvatarType.Dragon:
				entity.AddTag(1026);
				break;
			case AvatarType.SmallDragon:
				entity.AddTag(1027);
				break;
			}
		}
	}

	private bool IsAttackable(Entity entity)
	{
		BaseCombatActorComponent component = entity.GetComponent<BaseCombatActorComponent, Game>();
		if (component == null || component.BaseCombatActor == null)
		{
			return false;
		}
		ECamp eCamp = m_SpawnInfo.SpawnInfo.camp;
		if (entity.HasComponent<AINetDataComponent, Game>())
		{
			eCamp = (component.BaseCombatActor as CombatActorMonster).GetCampEnum();
		}
		return eCamp != ECamp.kObserver;
	}
}
