#define LOG_PUBLISH
#define LOG_WARNING
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using Entitas;
using cfg;
using cfg.common;

namespace CustomGamePlay;

public class CombatRoleEntityFactory : EntityFactory
{
	public CombatRoleEntityFactory()
	{
		SpawnParametersType = typeof(CombatRoleSpawnParameters);
	}

	protected override void InitEntityFullArchetype()
	{
		EntityArchetype = EntityTypeNameToArchetype("Role");
	}

	protected override void OnInitComponent_Common(World world, Entity entity)
	{
		base.OnInitComponent_Common(world, entity);
		entity.AddTag(1001);
		entity.AddTag(44);
		entity.AddTag(21);
		entity.AddTag(37);
		InitPlayerFSMComponent(world, entity);
		MoveUtil.InitMovementFSMComponent(world, entity);
		MoveUtil.InitAdditiveMovementFSMComponent(world, entity);
		InitEntranceStageFsmComponent(world, entity);
		InitSpecialMoveComponent(world, entity);
		InitCombatActorPlayerComponent(world, entity);
		InitBuffAndSkillComponent(world, entity);
		InitWeaponComponent(world, entity);
		InitGamePlayTagComponent(world, entity);
		entity.AddComponent<SubordinationComponent>(1);
		entity.AddComponent<HandlingInteractComponent>(1);
		entity.AddComponent<EnergyProgressComponent, Game>(1);
		entity.AddComponent<EnergyProgressNetRepInfoComponent, Game>(1);
		entity.AddComponent<EnergyProgressNetAutonomousInfoComponent, Game>(1);
		entity.AddComponent<EnergyProgressNetInitRepInfoComponent, Game>(1);
		entity.AddComponent<LockOnComponent, Game>(1);
		entity.AddComponent<AdvantageScoreComponent, Game>(1);
	}

	protected override void OnInitComponent_Authority(World world, Entity entity)
	{
		base.OnInitComponent_Authority(world, entity);
		CombatRoleSpawnParameters spawnparam = m_SpawnParameter as CombatRoleSpawnParameters;
		if (spawnparam == null)
		{
			Log.Error($"--------------------[CombatRoleSpawnParameters]:{entity?.ID} ->OnInitComponent_Authority Error Type--------------------");
			return;
		}
		if (spawnparam.roleData == null)
		{
			spawnparam.Init();
			Log.Warning($"--------------------[CombatRoleSpawnParameters]: OnInitComponent_Authority {entity?.ID} ->{m_SpawnParameter.ToString()} create new roleInfo Ref {spawnparam.roleData.GetHashCode()}--------------------");
		}
		entity.AddComponent<TransformPositionComponent, Game>(0, (TransformPositionComponent comp) =>
		{
			comp.LogicPosition = ((spawnparam != null) ? spawnparam.SpawnPosition : float3.zero);
			comp.EnableInterpolate = true;
		});
		entity.AddComponent<TransformRotationComponent, Game>(0, (TransformRotationComponent comp) =>
		{
			comp.LogicRotation = ((spawnparam != null) ? spawnparam.SpawnRotation : float3.zero);
			comp.EnableInterpolate = true;
		});
		uint BotTag = 0u;
		uint spawnparamPlayerEntityId = spawnparam.PlayerEntityId;
		Entity entity2 = world.GetEntity(spawnparamPlayerEntityId);
		if (entity2 != null && entity2.HasTag(35))
		{
			BotTag = 1u;
			entity.AddTag(35);
			entity.AddComponent<BotPerceptionComponent, Game>(1).InitComp();
			entity.AddComponent<BotTagComponent, Game>(1);
		}
		EGameMode gameMode = world.GetSingletonComponent<GameStateComponent>().GameMode;
		InitializationRoleResult initResult = Initialize(world, gameMode, entity);
		if (initResult.roleData == null)
		{
			Log.Error("--------------------[CombatRoleSpawnParameters]:OnInitComponent_Authority initResult.roleData Error Type--------------------");
			return;
		}
		float3 compLogicAimRotation = spawnparam.aimFloat3;
		uint compMPlayerRoleId = initResult.roleData.RoleId;
		uint spawnparamPlayerId = spawnparam.PlayerId;
		uint spawnparamPlayerGroupId = spawnparam.PlayerGroupId;
		int roleDataAiId = initResult.roleData.AiId;
		Log.Publish($"[CombatRoleEntityFactory] entity = {entity.ID}, aiId = {roleDataAiId}");
		entity.AddComponent(0, (RoleAvatarInfoComponent comp) =>
		{
			comp.m_PlayerRoleId = compMPlayerRoleId;
			comp.PlayerEntityId = spawnparamPlayerEntityId;
			comp.PlayerId = spawnparamPlayerId;
			comp.GroupId = spawnparamPlayerGroupId;
			comp.BotTag = BotTag;
			comp.AiId = roleDataAiId;
			SubInitAIRoleAvatarInfo(world, entity, comp);
		});
		PlayerPermanentStaticsDetail playerPermanentStaticsDetail = world.GetSingletonComponent<GameStaticsDetailComponent>().TryGetPlayerPermanentStaticsDetail(spawnparamPlayerEntityId, create: true);
		if (!playerPermanentStaticsDetail.RoleEntityIds.Contains(spawnparamPlayerEntityId))
		{
			playerPermanentStaticsDetail.RoleEntityIds.Add(entity.ID);
		}
		if (!playerPermanentStaticsDetail.RoleIds.Contains(spawnparam.roleData.RoleId))
		{
			playerPermanentStaticsDetail.RoleIds.Add(spawnparam.roleData.RoleId);
		}
		entity.AddComponent<VelocityComponent, Game>(1);
		entity.AddComponent<AccelerationComponent, Game>(1);
		entity.AddComponent<AdditiveMovementComponent, Game>(1);
		entity.AddComponent<PlayerWeaponComponent>(1);
		entity.AddComponent<PlayerCurrentWeaponComponent>(1);
		entity.AddComponent<PlayerAimViewComponent, Game>(1, (PlayerAimViewComponent comp) =>
		{
			comp.LogicAimRotation = compLogicAimRotation;
		});
		entity.AddComponent<RoleAvatarStateComponent, Game>(1);
		entity.AddComponent<ActorEventComponent>(1);
		entity.AddComponent<PlayerInitWeaponComponent, Game>(1, (PlayerInitWeaponComponent comp) =>
		{
			comp.InitWeaponData = initResult.weaponData;
		});
		entity.AddTag(30);
		entity.AddTag(8);
		entity.AddComponent<DeathTagComponent, Game>(1);
		entity.AddComponent<GameStatisticDataComponent, Game>(1);
		entity.AddComponent<RoleDerivativeBindComponent, Game>(1);
		InitRoleAndWeaponSkinComponent(world, entity);
	}

	private static void SubInitAIRoleAvatarInfo(World world, Entity entity, RoleAvatarInfoComponent comp)
	{
		if (comp == null)
		{
			Log.Warning($"[Config][CombatRoleSpawnParameters]:OnInitComponent_Authority {entity?.ID} SubInitAIRoleAvatarInfo RoleAvatarInfoComponent null 配置存在问题,无法生成AI角色信息");
		}
		else if (comp.AiId > 0)
		{
			AiAttr aiAttr = GameConfigManager.GetIConfigData<AiRoleAttrTableInterface>(world)?.GetAIRoleAttrConfigWithAiID(comp.AiId);
			PropertyComponent component = entity.GetComponent<PropertyComponent>();
			if (aiAttr != null)
			{
				if (aiAttr.CombatShootRange != null && aiAttr.CombatShootRange.Count >= 2)
				{
					int num = aiAttr.CombatShootRange[1];
					component.RegisterProperty(world, EPropertyEnum.CombatShootRange, num);
				}
				component.RegisterProperty(world, EPropertyEnum.TimidRate, aiAttr.TimidRate);
				component.RegisterProperty(world, EPropertyEnum.PutDeath, aiAttr.PutDeath);
			}
			BotTagComponent component2 = entity.GetComponent<BotTagComponent, Game>();
			if (component2 != null)
			{
				component2.aiAttr = aiAttr;
				if (component2.aiAttr == null)
				{
					Log.Error($"[Config][CombatRoleSpawnParameters]:OnInitComponent_Authority {entity?.ID} AiId :{comp.AiId} AiRoleAttrTableInterface/AiRoleTableInterface 配置存在问题,无法生成AI角色信息");
				}
			}
		}
		else
		{
			Log.Warning($"[Config][CombatRoleSpawnParameters]:OnInitComponent_Authority {entity?.ID} SubInitAIRoleAvatarInfo Not AI");
		}
	}

	protected override void OnInitComponent_OnlyClient(World world, Entity entity)
	{
		PropertyComponent component = entity.GetComponent<PropertyComponent>();
		if (component != null)
		{
			component.Initialize(world);
		}
		else
		{
			Log.Error($"Entity {entity.ID} not have PropertyComponent");
		}
		IPbConfigService service = world.GetService<IPbConfigService>(EServiceType.PbConfig);
		PlayerPawnPersistenceConfig pawnPersistenceConfig = service.GetTables().TbPlayerPawnPersistenceConfig.Get(0);
		if (pawnPersistenceConfig == null)
		{
			Log.Error("[RoleEntityFactory]  tPlayerPawnPersistenceConfig = null");
			return;
		}
		OnInitComponent_OnlyClient_FrontRole(entity);
		entity.AddComponent<AnimationDataComponent, Game>(1);
		entity.AddComponent<TakenDamageInfoComponent, Game>(1);
		entity.AddComponent<RoleVFXControllerComponent, Game>(1);
		entity.AddComponent<RenderSettingComponent, Game>(1);
		entity.AddComponent<RolePresentationComponent, Game>(0, (RolePresentationComponent comp) =>
		{
			comp.lerpMode = ((!entity.IsAutonomousEntity(world)) ? ELerpMode.ForceBind : ELerpMode.SmoothDamp);
		});
		entity.AddComponent<CameraControllerComponent, Game>(1, (CameraControllerComponent comp) =>
		{
			comp.WorldCameraFoV = pawnPersistenceConfig.CameraDefaultFOV;
		});
		entity.AddComponent<WeaponShareFireLogicComponent, Game>(1);
		if (entity.IsAutonomousEntity(world))
		{
			entity.AddComponent<PlayerAimAssistDataComponent, Game>(1);
			entity.AddComponent<PlayerAutoAimDataComponent, Game>(1);
			entity.AddComponent<PlayerAutoFireDataComponent, Game>(1);
			entity.AddComponent<RotationTempInputComponent, Game>(1);
		}
		entity.AddComponent<PlayerMovementSubIntegralComponent, Game>(1);
		Log.Publish($"[Entity][Spawn]:{entity.ID}:OnInitComponent_OnlyClient SpawnPoint not null " + $"{entity.GetComponent<TransformPositionComponent, Game>()?.LogicPosition}");
		entity.AddComponent<WeaponShareFireLogicLerpComponent, Game>(1);
		entity.AddComponent<TransformPosition4LerpComponent, Game>(1);
		ClientInitRoleAndWeaponSkinComponent(world, entity);
		ClientInitRoleAvatarInfoComponent(world, entity);
		entity.AddComponent<RoleFireForwardComponent, Game>(1);
	}

	private static void ClientInitRoleAvatarInfoComponent(World world, Entity entity)
	{
		RoleAvatarInfoComponent roleAvatarInfoComponent = entity.AddComponent<RoleAvatarInfoComponent, Game>(1);
		if (roleAvatarInfoComponent != null)
		{
			if (roleAvatarInfoComponent.BotTag == 1)
			{
				entity.AddTag(35);
			}
			int playerSoundEffectIndex = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbRoleBase.Get((int)roleAvatarInfoComponent.m_PlayerRoleId).PlayerSoundEffectIndex;
			roleAvatarInfoComponent.PlayerSoundEffectIndex = playerSoundEffectIndex;
		}
		else
		{
			Log.Error($"[ClientInitRoleAvatarInfoComponent]:{entity.ID}  RoleAndWeaponSkinComponent  null ");
		}
	}

	private void OnInitComponent_OnlyClient_FrontRole(Entity entity)
	{
		if (entity.GetComponent<RoleAvatarStateComponent>() != null && entity.GetComponent<RoleAvatarStateComponent>().visualState == 1 && !entity.HasTag(36))
		{
			entity.AddTag(36);
		}
	}

	protected override void OnInitComponent_OnlyServer(World world, Entity entity)
	{
		base.OnInitComponent_OnlyServer(world, entity);
		entity.AddComponent<PropertyComponent, Game>(0, (PropertyComponent comp) =>
		{
			comp.OwnerId = entity.ID;
		}).Initialize(world);
		entity.AddTag(6);
		entity.AddComponent<AIPerceptionSourceComponent, Game>(1);
		entity.AddComponent<PawnAoeSpawnLimitComponent, Game>(1);
		entity.AddComponent<PawnSetupParamComponent, Game>(1);
		entity.AddComponent<RoleDamageTargetComponent, Game>(1);
	}

	protected override void OnClientInitReplicationNetRole(World world, Entity entity)
	{
		if (IsEntityReplicated(entity))
		{
			if (entity.GetComponent<EntityReplicationDataComponent, Game>().BelongedPlayerId == GlobalDatastore.LocalPlayerId)
			{
				entity.GetComponent<ENetRoleComponent, Game>().NetRoleType = ENetRoleType.kRoleAutonomousProxy;
			}
			else
			{
				entity.GetComponent<ENetRoleComponent, Game>().NetRoleType = ENetRoleType.kRoleSimulateProxy;
			}
		}
	}

	private void InitBuffAndSkillComponent(World world, Entity entity)
	{
		entity.AddComponent<BuffComponent, Game>(1).Initialize();
		entity.AddComponent<PassiveSkillComponent, Game>(1).Initialize();
		entity.AddComponent<PassiveCommandIDComponent, Game>(0, (PassiveCommandIDComponent comp) =>
		{
			comp.OwnerEntityId = entity.ID;
			comp.initialize();
		});
		entity.AddComponent<RepPropertyComponent, Game>(1);
		entity.AddComponent<StatusEffectComponent, Game>(0, (StatusEffectComponent comp) =>
		{
			comp.OwnerEntityId = entity.ID;
		});
		entity.AddComponent<AbilityComponent, Game>(1).Initialize();
		entity.AddComponent<AbilitySlotComponent, Game>(1).Initialize();
	}

	private void InitPlayerFSMComponent(World world, Entity entity)
	{
		FSMComponent fSMComponent = entity.GetComponent<FSMComponent, Game>();
		if (fSMComponent == null)
		{
			fSMComponent = entity.AddComponent<FSMComponent, Game>(1);
		}
		if (fSMComponent.CustomFSM == null)
		{
			fSMComponent.CustomFSM = new RoleStateFSM();
			fSMComponent.CustomFSM.EnableLog(CustomFSMCfg.EnableFSMLOG, entity.ID);
		}
	}

	private void InitEntranceStageFsmComponent(World world, Entity entity)
	{
		EntranceStageFsmComponent entranceStageFsmComponent = entity.GetComponent<EntranceStageFsmComponent>();
		if (entranceStageFsmComponent == null)
		{
			entranceStageFsmComponent = entity.AddComponent<EntranceStageFsmComponent>(1);
			BaseGameModeConfigData curModeConfigData = GameConfigManager.GetCurModeConfigData(world);
			entranceStageFsmComponent.OpenEntranceVFX = curModeConfigData.OpenEntranceVFX;
		}
		if (entranceStageFsmComponent.CustomFSM == null)
		{
			entranceStageFsmComponent.CustomFSM = new EEntranceStageFSM();
			entranceStageFsmComponent.CustomFSM.EnableLog(CustomFSMCfg.EnableFSMLOG, entity.ID);
		}
	}

	private void InitSpecialMoveComponent(World world, Entity entity)
	{
		if (entity.GetComponent<SpecialMoveComponent>() == null)
		{
			entity.AddComponent<SpecialMoveComponent>(1);
		}
	}

	private void InitCombatActorPlayerComponent(World world, Entity entity)
	{
		BaseCombatActorComponent baseCombatActorComponent = entity.GetComponent<BaseCombatActorComponent>();
		if (baseCombatActorComponent == null)
		{
			baseCombatActorComponent = entity.AddComponent<BaseCombatActorComponent>(1);
		}
		if (baseCombatActorComponent.BaseCombatActor == null)
		{
			baseCombatActorComponent.BaseCombatActor = new CombatActorRole(world, entity);
		}
	}

	private void InitWeaponComponent(World world, Entity entity)
	{
	}

	private void InitGamePlayTagComponent(World world, Entity entity)
	{
		entity.AddComponent<GamePlayTagComponent>(1);
	}

	private InitializationRoleResult Initialize(World world, EGameMode mode, Entity entity)
	{
		InitializationRoleResult result = new InitializationRoleResult
		{
			roleData = new RoleInfo(),
			weaponData = new GameModeInitWeaponData()
		};
		TbRoleBase tbRoleBase = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbRoleBase;
		if (tbRoleBase != null)
		{
			if (m_SpawnParameter is CombatRoleSpawnParameters combatRoleSpawnParameters)
			{
				result.roleData = combatRoleSpawnParameters.roleData;
				if (result.roleData != null)
				{
					List<uint> list = new List<uint>();
					uint num = 0u;
					if (result.roleData.WeaponSkin.Count > 0)
					{
						num = (uint)result.roleData.WeaponSkin.get_Item(0).id;
						list.Add(num);
					}
					if (num == 0)
					{
						Log.Warning("[RoleEntityFactory] roleData.WeaponSkin为空 进行保底处理");
						RoleBaseConfig roleBaseConfig = tbRoleBase.Get((int)result.roleData.RoleId);
						if (roleBaseConfig == null)
						{
							Log.Error($"[RoleEntityFactory] RoleBase表中找不到RoleId={result.roleData.RoleId} 将完全阻塞流程!");
						}
						else if (roleBaseConfig.InitEquip == null || roleBaseConfig.InitEquip.Count == 0)
						{
							Log.Error($"[RoleEntityFactory] RoleId={result.roleData.RoleId} InitEquip不允许为空!!!至少需要一把武器! 将完全阻塞流程!");
						}
						foreach (int item in roleBaseConfig.InitEquip)
						{
							list.Add((uint)item);
						}
						num = list[0];
					}
					if (num == 0)
					{
						Log.Error($"---------[CombatRoleEntityFactory]初始化时未找到weaponIdConfig = 0,将会完全阻塞死流程，roleId{result.roleData.RoleId}，initWeaponID：{num}weaponSkin is null:{result.roleData.WeaponSkin == null},weaponSkinCount{result.roleData.WeaponSkin?.Count}");
					}
					else
					{
						foreach (uint item2 in list)
						{
							result.weaponData.CanRetainWeaponsID.Add(item2);
							Log.Publish($"[Role][Weapon]: Role's Weapon, RoleEntityId:{entity?.ID}, weaponData.CanRetainWeaponsID.Add {item2}");
						}
						result.weaponData.m_firstWeaponID = num;
						Log.Publish($"[Role][Weapon]: Role's Weapon, RoleEntityId:{entity?.ID}, weaponData.m_firstWeaponID={num}");
					}
				}
				else
				{
					Log.Error("[RoleEntityFactory] Not IsDirectTest roleData null");
				}
			}
			else
			{
				Log.Error("[RoleEntityFactory]  CombatRoleSpawnParameters null,unload ");
			}
		}
		else
		{
			Log.Error("[RoleEntityFactory]  TbRoleBase config null,unload ");
		}
		Log.Publish($"-------------------- [SpawnParameters]:Role's Weapon,EntityId:{entity?.ID},initWeapon:{result.weaponData.m_firstWeaponID}--------------------");
		return result;
	}

	private void ClientInitRoleAndWeaponSkinComponent(World world, Entity entity)
	{
		IPbConfigService service = world.GetService<IPbConfigService>(EServiceType.PbConfig);
		RoleAndWeaponSkinComponent component = entity.GetComponent<RoleAndWeaponSkinComponent, Game>();
		if (component != null)
		{
			int weaponSkinId = component.WeaponSkinId;
			int roleSkinId = component.RoleSkinId;
			int meleeWeaponSkinId = component.MeleeWeaponSkinId;
			Tables tables = service.GetTables();
			component.RoleSkin = tables.TbRoleSkin.Get(roleSkinId);
			component.WeaponSkin = tables.TbWeaponSkin.Get(weaponSkinId);
			component.MeleeWeaponSkin = tables.TbWeaponSkin.Get(meleeWeaponSkinId);
		}
		else
		{
			Log.Error($"[ClientInitRoleAndWeaponSkinComponent]:{entity.ID}  RoleAndWeaponSkinComponent  null ");
		}
	}

	private void InitRoleAndWeaponSkinComponent(World world, Entity entity)
	{
		if (m_SpawnParameter is CombatRoleSpawnParameters combatRoleSpawnParameters)
		{
			RoleInfo roleData = combatRoleSpawnParameters.roleData;
			if (roleData == null)
			{
				Log.Error($"--------------------[CombatRoleSpawnParameters]:OnInitComponent_Authority {entity?.ID} InitRoleAndWeaponSkinComponent roleData null--------------------");
				return;
			}
			InitRoleAndWeaponSkinComponentWithRoleInfo(world, entity, roleData);
		}
		Tables tables = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables();
		RoleAndWeaponSkinComponent component = entity.GetComponent<RoleAndWeaponSkinComponent, Game>();
		component.RoleSkin = tables.TbRoleSkin.Get(component.RoleSkinId);
		component.WeaponSkin = tables.TbWeaponSkin.Get(component.WeaponSkinId);
		component.MeleeWeaponSkin = tables.TbWeaponSkin.Get(component.MeleeWeaponSkinId);
	}

	private void InitRoleAndWeaponSkinComponentWithRoleInfo(World world, Entity entity, RoleInfo roleData)
	{
		Log.Publish($"[Entity][Spawn]:{entity.ID}:OnInitComponent_Authority InitRoleAndWeaponSkinComponent,roleSkinId:{roleData.RoleSkinID}  weaponSkinCount:{roleData.WeaponSkin.Count},meleeSkinCount:{roleData.MeleeWeaponSkin.Count},level:{roleData.Level}");
		if (roleData.WeaponSkin != null && roleData.WeaponSkin.Count > 0)
		{
			for (int i = 0; i < roleData.WeaponSkin.Count; i++)
			{
				PWeaponSkin pWeaponSkin = roleData.WeaponSkin.get_Item(i);
				Log.Publish($"[Skin]:WeaponSkin idx {i} ,id is {pWeaponSkin.id},SkinVariantID :{pWeaponSkin.SkinVariantID} ");
			}
		}
		if (roleData.MeleeWeaponSkin != null && roleData.MeleeWeaponSkin.Count > 0)
		{
			for (int j = 0; j < roleData.MeleeWeaponSkin.Count; j++)
			{
				PWeaponSkin pWeaponSkin2 = roleData.MeleeWeaponSkin.get_Item(j);
				Log.Publish($"[Skin]:MeleeWeaponSkin idx {j} ,id is {pWeaponSkin2.id},SkinVariantID :{pWeaponSkin2.SkinVariantID} ");
			}
		}
		entity.AddComponent<RoleAvatarInfoComponent, Game>(1).level = roleData.Level;
		RoleAndWeaponSkinComponent roleAndWeaponSkinComponent = entity.AddComponent<RoleAndWeaponSkinComponent, Game>(1);
		roleAndWeaponSkinComponent.RoleSkinId = roleData.RoleSkinID;
		if (roleData.WeaponSkin.Count > 0)
		{
			roleAndWeaponSkinComponent.WeaponSkinId = roleData.WeaponSkin.get_Item(0).id;
			roleAndWeaponSkinComponent.WeaponSkinVariantId = roleData.WeaponSkin.get_Item(0).SkinVariantID;
		}
		if (roleData.MeleeWeaponSkin.Count > 0)
		{
			roleAndWeaponSkinComponent.MeleeWeaponSkinId = roleData.MeleeWeaponSkin.get_Item(0).id;
			roleAndWeaponSkinComponent.MeleeWeaponSkinVariantId = roleData.MeleeWeaponSkin.get_Item(0).SkinVariantID;
		}
		roleAndWeaponSkinComponent.WeaponSkinVariantMatList.AddRange(roleData.WeaponSkinVariantIdList);
		roleAndWeaponSkinComponent.MeleeWeaponSkinVariantMatList.AddRange(roleData.MeleeWeaponSkinVariantIdList);
		foreach (PDecorationInfo decorationInfo in roleData.DecorationInfos)
		{
			roleAndWeaponSkinComponent.DecorationList.Add(new DecorationInfo(decorationInfo));
		}
		roleAndWeaponSkinComponent.EmotesAnimList.AddRange(roleData.EmotesAnimList);
		roleAndWeaponSkinComponent.TrailingEffectId = roleData.TrailingEffectId;
	}

	private void InitBDDataComponentWithRoleInfo(World world, Entity entity)
	{
	}
}
