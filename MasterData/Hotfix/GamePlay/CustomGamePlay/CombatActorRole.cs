#define LOG_PUBLISH
#define LOG_WARNING
using System;
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using CustomGamePlay.Math;
using CustomGamePlay.MessageService;
using Entitas;
using cfg;
using cfg.GamePlay;
using cfg.common;

namespace CustomGamePlay;

public class CombatActorRole : CombatBasePawnActor, IPositionRecorder, ITeamAgentGetter
{
	private StatusEffectHandler _statusEffectHandler;

	private string stackTraceStr = string.Empty;

	[DontSerialize]
	public const float BaseAccuracy = 5f;

	[DontSerialize]
	public const float JumpAccuracy = 8f;

	[DontSerialize]
	public const float SprintAccuracy = 10f;

	private FRecordPositionOffset[] m_PastPositionOffset;

	private int m_RecordPointer;

	private int m_RecordLength;

	private float m_RecordTick;

	private float m_RemainDeltaTime;

	private float3 m_PreTickPosition;

	private EntranceStageFsmComponent entranceStageFsmComponent;

	public FRecordPositionOffset[] PastPositionOffset => m_PastPositionOffset;

	public List<uint> AllWeaponEntityID => AttachedEntity.GetComponent<PlayerWeaponComponent, Game>().WeaponEntityIds;

	public uint CurrentWeaponEntityID => AttachedEntity.GetComponent<PlayerCurrentWeaponComponent, Game>().CurrentWeaponEntityId;

	public void OnInitialize_Client(params object[] args)
	{
		AttachedEntity.GetComponent<PlayerCurrentWeaponComponent, Game>().OnRep_CurrentWeaponEntityId.AddOnRepListener(OnRepPlayerCurrentWeaponChanged);
		AttachedEntity.GetComponent<EnergyProgressNetRepInfoComponent, Game>()?.OnRep_NetRepInfos.AddOnRepListener(OnClientEnergyProgressNetRepNotify);
		if (AttachedEntity.GetComponent<DeathTagComponent, Game>()?.CurDead == 1)
		{
			AttachedEntity.HasComponent<PendingRespawnComponent, Game>();
			AttachedEntity.AddTag(17);
		}
		AttachedWorld.GetService<IMessageSystem>("MessageService").AddListenerCB<FBattleOnHitMD>(9000u, AttachedEntity.ID, OnHitAudio_AutonomousClient);
		AttachedWorld.GetService<IMessageSystem>("MessageService").AddListenerCB<FBattleOnDeath>(9002u, OnDeathAudio_AutonomousClient);
		InitializeRoleSetupParam_Client();
	}

	protected void OnPawnRespawn_Client(PendingRespawnComponent pendingRespawnComp)
	{
		RoleAvatarStateComponent component = AttachedEntity.GetComponent<RoleAvatarStateComponent, Game>();
		if (component != null)
		{
			component.HideTime = 0f;
			component.extendVisualState = 1;
			AttachedEntity.ModifyComponent<RoleAvatarStateComponent, Game>(1);
		}
		if (GetPlayerEntity().GetComponent<BaseCombatActorComponent, Game>().BaseCombatActor is CombatActorPlayer combatActorPlayer)
		{
			combatActorPlayer.AttachRevengeTagToTarget();
		}
	}

	private void OnHitAudio_AutonomousClient(FBattleOnHitMD fBattleOnHit)
	{
		if (fBattleOnHit.DamageWay == EDamageWay.RayBullet && CameraUtil.IsCameraOwnerEntity(AttachedWorld, AttachedEntity.ID))
		{
			PlayerCurrentWeaponComponent component = AttachedEntity.GetComponent<PlayerCurrentWeaponComponent, Game>();
			if (component == null)
			{
				Log.Error($"[Audio] owner={AttachedEntity?.ID} PlayerCurrentWeaponComponent == null");
				return;
			}
			Entity entity = AttachedWorld.GetEntity(component.CurrentWeaponEntityId);
			WeaponPersistenceConfigComponentData weaponPersistenceConfigData = WeaponConfigManager.Manager.GetWeaponPersistenceConfigData(AttachedWorld, entity);
			if (weaponPersistenceConfigData == null)
			{
				Log.Error($"[Audio] weapon={entity.ID} owner={AttachedEntity?.ID} wpConfigData == null");
				return;
			}
			string eventName = weaponPersistenceConfigData.HitTargetSound;
			if (HitTypeMask.HitMaskHasEnum(fBattleOnHit.HitTypeMask, EFireColliderHardness.Weak) && !BDUtils.ApproximatelyGreater(PropertyUtils.GetFinalPropertyValue(AttachedWorld, fBattleOnHit.TargetID, EPropertyEnum.Armor), 0f) && !string.IsNullOrEmpty(weaponPersistenceConfigData.HitTargetWeaknessSound))
			{
				eventName = weaponPersistenceConfigData.HitTargetWeaknessSound;
			}
			AudioUtil.PostEvent(AttachedWorld, AttachedEntity.ID, eventName);
		}
		else
		{
			_ = fBattleOnHit.DamageWay;
			_ = 1;
		}
	}

	private void OnDeathAudio_AutonomousClient(FBattleOnDeath fBattleOnDeath)
	{
		if (fBattleOnDeath.CasterID != AttachedEntity.ID || !CameraUtil.IsCameraOwnerEntity(AttachedWorld, AttachedEntity.ID))
		{
			return;
		}
		if (fBattleOnDeath.DamageInfo.DamageWay == EDamageWay.RayBullet)
		{
			PlayerCurrentWeaponComponent component = AttachedEntity.GetComponent<PlayerCurrentWeaponComponent, Game>();
			if (component == null)
			{
				Log.Error($"[Audio] owner={AttachedEntity?.ID} PlayerCurrentWeaponComponent == null");
				return;
			}
			Entity entity = AttachedWorld.GetEntity(component.CurrentWeaponEntityId);
			WeaponPersistenceConfigComponentData weaponPersistenceConfigData = WeaponConfigManager.Manager.GetWeaponPersistenceConfigData(AttachedWorld, entity);
			if (weaponPersistenceConfigData == null)
			{
				Log.Error($"[Audio] weapon={entity.ID} owner={AttachedEntity?.ID} wpConfigData == null");
				return;
			}
			string eventName = weaponPersistenceConfigData.KillTargetSound;
			if (HitTypeMask.HitMaskHasEnum(fBattleOnDeath.DamageInfo.HitTypeMask, EFireColliderHardness.Weak) && !string.IsNullOrEmpty(weaponPersistenceConfigData.KillTargetWeaknessSound))
			{
				eventName = weaponPersistenceConfigData.KillTargetWeaknessSound;
			}
			AudioUtil.PostEvent(AttachedWorld, AttachedEntity.ID, eventName);
		}
		else
		{
			_ = fBattleOnDeath.DamageInfo.DamageWay;
			_ = 1;
		}
	}

	public void OnPlayerNotifyAnimation(float3 oldVelocity, float3 newVelocity)
	{
		newVelocity.Equals(float3.zero);
	}

	public CombatActorRole(World world, Entity attachEntity)
		: base(world, attachEntity)
	{
		FSMComponent component = attachEntity.GetComponent<FSMComponent, Game>();
		if (component != null)
		{
			component.CustomFSM = new RoleStateFSM();
			component.CustomFSM.EnableLog(CustomFSMCfg.EnableFSMLOG, attachEntity.ID);
			component.CustomFSM.AddState(1, new PlayerFSMState_Idle(attachEntity, world), "PlayerFSMState_Idle");
			component.CustomFSM.AddState(2, new PlayerFSMState_Attack(attachEntity, world), "PlayerFSMState_Attack");
			component.CustomFSM.AddState(3, new PlayerFSMState_Skill(attachEntity, world), "PlayerFSMState_Skill");
			component.CustomFSM.AddState(4, new PlayerFSMState_Dead(attachEntity, world), "PlayerFSMState_Dead");
			if (IsAutonomousEntity())
			{
				component.CurrentState = 1;
			}
		}
	}

	private Entity GetPlayerEntity()
	{
		return AttachedWorld.GetEntity(AttachedEntity.GetComponent<RoleAvatarInfoComponent>().PlayerEntityId);
	}

	public override void OnInitialize(params object[] args)
	{
		base.OnInitialize(args);
		InitializePlayerProperty();
		InitializeRoleSkinProperty();
		InitPositionRecorder();
		InitEntranceStageComponent();
		if (AttachedWorld.IsRunningDedicatedServer() || AttachedWorld.IsRunningSimlateDedicatedServer())
		{
			GameStaticsDetailComponent singletonComponent = AttachedWorld.GetSingletonComponent<GameStaticsDetailComponent>();
			if (singletonComponent != null)
			{
				PlayerPermanentStaticsDetail playerPermanentStaticsDetail = singletonComponent.TryGetPlayerPermanentStaticsDetail(GetPlayerEntity().ID);
				if (playerPermanentStaticsDetail != null)
				{
					RoleAndWeaponSkinComponent component = AttachedEntity.GetComponent<RoleAndWeaponSkinComponent, Game>();
					for (int i = 0; i < playerPermanentStaticsDetail.TrackRoleBaseData.Count; i++)
					{
						TrackRoleBaseData value = playerPermanentStaticsDetail.TrackRoleBaseData[i];
						if (value.RoleSkinID == component.RoleSkinId)
						{
							value.DecorationId = ((component.DecorationList != null && component.DecorationList.Count != 0) ? component.DecorationList.get_Item(0).decorationId : 0);
							value.TrailingEffectId = component.TrailingEffectId;
							playerPermanentStaticsDetail.TrackRoleBaseData[i] = value;
							break;
						}
					}
				}
			}
		}
		_statusEffectHandler = CommonObjectPool.Instance().GetOneObject<StatusEffectHandler>();
		_statusEffectHandler.Initialize(AttachedWorld, AttachedEntity);
		if (IsAutonomousEntity())
		{
			AttachedWorld.GetService<IMessageSystem>("MessageService").AddListenerCB(5503u, OnPOIChange);
		}
		if (AttachedWorld.IsRunningDedicatedServer() || AttachedWorld.IsStandalone)
		{
			AttachedEntity.GetComponent<GameStatisticDataComponent, Game>().OnInit();
			RegisterComponentRemoveEvent(ComponentIndex<Game, ForceSetTRSNotifyTagComponent>.value, OnForceSetTRSNotifyTagComponentRemoved);
			InitializeRolePassiveSkill();
			OnInitialize_ServerOrStandalone(args);
		}
		if (AttachedWorld.IsRunningClient())
		{
			OnInitialize_Client(args);
		}
		if (AttachedWorld.IsRunningClient() && AttachedEntity.IsAutonomousEntity(AttachedWorld))
		{
			InitializeRoleVirtualAbility();
		}
	}

	public override void OnExecute()
	{
		base.OnExecute();
		PlayerInputComponent component = GetPlayerEntity().GetComponent<PlayerInputComponent>();
		if (AttachedWorld.IsRunningClient() && component.IsSwitchWeapon)
		{
			SwitchToNextWeapon();
		}
	}

	public override void OnMonoUpdate(float deltaTime)
	{
		base.OnMonoUpdate(deltaTime);
		UpdatePositionRecorder(deltaTime);
	}

	public override void OnShutDown()
	{
		if (_statusEffectHandler != null)
		{
			CommonObjectPool.Instance().RecycleToPool(ref _statusEffectHandler);
		}
		if (AttachedWorld.IsRunningDedicatedServer() || AttachedWorld.IsStandalone)
		{
			UnRegisterComponentRemoveEvent(ComponentIndex<Game, ForceSetTRSNotifyTagComponent>.value, OnForceSetTRSNotifyTagComponentRemoved);
		}
		if (AttachedWorld.IsRunningClient())
		{
			if (AttachedEntity == null)
			{
				Log.Error("CombatActorRole AttachedEntity == null");
				return;
			}
			FastToolComponent singletonComponent = AttachedWorld.GetSingletonComponent<FastToolComponent>();
			if (singletonComponent.LocalRoleEntityId == AttachedEntity.ID)
			{
				singletonComponent.LocalRoleEntityId = 0u;
				AttachedWorld.GetSingletonEntity().ModifyComponent<FastToolComponent>(1);
			}
		}
		else
		{
			AttachedWorld.IsRunningDedicatedServer();
		}
		if (AttachedEntity.IsAutonomousEntity(AttachedWorld))
		{
			AttachedWorld.GetService<IMessageSystem>("MessageService").RemoveListenerCB<uint, byte, byte>(8000u, ProcessMoveStateChange);
		}
		if (AttachedWorld.IsRunningClient())
		{
			AttachedWorld.GetService<IMessageSystem>("MessageService").RemoveListenerCB<FBattleOnHitMD>(9000u, AttachedEntity.ID, OnHitAudio_AutonomousClient);
			AttachedWorld.GetService<IMessageSystem>("MessageService").RemoveListenerCB<FBattleOnDeath>(9002u, OnDeathAudio_AutonomousClient);
		}
		if (AttachedEntity.IsAutonomousEntity(AttachedWorld))
		{
			AttachedWorld.GetService<IMessageSystem>("MessageService").RemoveListenerCB(5503u, OnPOIChange);
		}
		if (entranceStageFsmComponent != null)
		{
			entranceStageFsmComponent.OnRep_CurrentState.RemoveOnRepListener(OnRepEntranceStageFsmComponentStateChanged);
		}
		entranceStageFsmComponent = null;
		base.OnShutDown();
	}

	public override void PawnRespawn(PendingRespawnComponent pendingRespawnComp)
	{
		BaseGameModeConfigData curModeConfigData = GameConfigManager.GetCurModeConfigData(AttachedWorld);
		int num = 0;
		if (curModeConfigData.RespawnReset.Count > num && curModeConfigData.RespawnReset.get_Item(num))
		{
			ForceSetPositionAndRotation(pendingRespawnComp.Position, pendingRespawnComp.Rotation);
		}
		OnPawnRespawn(pendingRespawnComp);
	}

	protected override void OnPawnRespawn(PendingRespawnComponent pendingRespawnComp)
	{
		if (AttachedWorld.IsRunningClient())
		{
			OnPawnRespawn_Client(pendingRespawnComp);
		}
		if (AttachedWorld.IsRunningDedicatedServer())
		{
			if (AttachedEntity.HasTag(17))
			{
				InitAsAIPerceptionSource();
				AttachedEntity.GetComponent<DeathTagComponent, Game>().CurDead = 0;
				AttachedEntity.ModifyComponent<DeathTagComponent, Game>(1);
				GameRespawnEvent oneObject = CommonObjectPool.Instance().GetOneObject<GameRespawnEvent>();
				oneObject.EntityId = AttachedEntity.ID;
				oneObject.CurrencyId = GameConfigManager.GetCurModeConfigData(AttachedWorld).RespawnCostId;
				oneObject.AutoRespawn = pendingRespawnComp.AutoRespawn;
				oneObject.BeforeRespawnCurrency = pendingRespawnComp.BeforeRespawnCurrency;
				oneObject.AfterRespawnCurrency = pendingRespawnComp.AfterRespawnCurrency;
				GameStatisEventUtil.AddEvent(AttachedWorld, oneObject);
				GameRoleEvent oneObject2 = CommonObjectPool.Instance().GetOneObject<GameRoleEvent>();
				oneObject2.NewEntityId = AttachedEntity.ID;
				oneObject2.isRoleRespawnEvent = true;
				oneObject2.RoleRespawnTime = AttachedWorld.CommandFrameTime;
				GameStatisEventUtil.AddEvent(AttachedWorld, oneObject2);
			}
			if (pendingRespawnComp.InvincibleBuffId > 0)
			{
				PassiveSkillFromParams fromParams = PassiveSkillFromParams.Default();
				fromParams.targetEntity = AttachedEntity;
				fromParams.casterEntity = AttachedEntity;
				fromParams.skillId = pendingRespawnComp.InvincibleBuffId;
				PassiveSkillUtils.AddPassiveSkill(AttachedWorld, fromParams);
			}
			if (pendingRespawnComp.SkillID > 0)
			{
				PassiveGroupFromParams passiveGroupFromParams = new PassiveGroupFromParams();
				passiveGroupFromParams.CasterEntityId = AttachedEntity.ID;
				passiveGroupFromParams.TargetEntityID = AttachedEntity.ID;
				passiveGroupFromParams.PassiveGroupID = pendingRespawnComp.SkillID;
				PassiveGroupFromParams pParams = passiveGroupFromParams;
				PassiveSkillUtils.AddPassiveSkillGroup(AttachedWorld, pParams);
			}
		}
		if (IsAutonomousEntity())
		{
			AttachedWorld.GetService<IMessageSystem>("MessageService").DoBroadCast(9010u, AttachedEntity.ID);
		}
		AttachedWorld.GetService<IMessageSystem>("MessageService").DoBroadCast(9003u, AttachedEntity.ID);
		AttachedEntity.RemoveTag(17);
		BaseGameModeConfigData curModeConfigData = GameConfigManager.GetCurModeConfigData(AttachedWorld);
		bool flag = true;
		int num = 1;
		if (curModeConfigData.RespawnReset.Count > num)
		{
			flag = curModeConfigData.RespawnReset.get_Item(num);
		}
		if (flag)
		{
			if (pendingRespawnComp.RespawnHp > 0)
			{
				GamePlayStaticUtils.OverridePropertyNoCommand(AttachedWorld, AttachedEntity.ID, EPropertyEnum.Health, pendingRespawnComp.RespawnHp);
			}
			else
			{
				float finalPropertyValue = GamePlayStaticUtils.GetFinalPropertyValue(AttachedWorld, AttachedEntity.ID, EPropertyEnum.MaxHealth);
				GamePlayStaticUtils.OverridePropertyNoCommand(AttachedWorld, AttachedEntity.ID, EPropertyEnum.Health, finalPropertyValue);
			}
			if (pendingRespawnComp.RespawnArmor >= 0)
			{
				GamePlayStaticUtils.OverridePropertyNoCommand(AttachedWorld, AttachedEntity.ID, EPropertyEnum.Armor, pendingRespawnComp.RespawnArmor);
			}
			else
			{
				float finalPropertyValue2 = GamePlayStaticUtils.GetFinalPropertyValue(AttachedWorld, AttachedEntity.ID, EPropertyEnum.MaxArmor);
				GamePlayStaticUtils.OverridePropertyNoCommand(AttachedWorld, AttachedEntity.ID, EPropertyEnum.Armor, finalPropertyValue2);
			}
		}
		if (AttachedWorld.GetEntityActor<IEntityActor>(AttachedEntity) is IBeAttackAble beAttackAble)
		{
			beAttackAble.OnRespawn();
		}
		if (AttachedEntity.GetEntityActor<IEntityActor>() is IKccControllerProxy kccControllerProxy)
		{
			kccControllerProxy.SetKccTickable(tickable: true);
		}
		RoleAvatarStateComponent component = AttachedEntity.GetComponent<RoleAvatarStateComponent, Game>();
		if (component != null)
		{
			component.HideTime = 0f;
			component.extendVisualState = 1;
			AttachedEntity.ModifyComponent<RoleAvatarStateComponent, Game>(1);
		}
		if (IsAutonomousEntity())
		{
			WeaponResetUtil.ChangeWeaponChangedFlag(AttachedEntity);
		}
		if (AttachedWorld.IsRunningDedicatedServer() || AttachedWorld.IsStandalone)
		{
			MoveStateEnterCommandArgs oneObject3 = CommonObjectPool.Instance().GetOneObject<MoveStateEnterCommandArgs>();
			oneObject3.Init(5);
			PassiveSkillUtils.DoCommand(AttachedWorld, AttachedEntity.ID, AttachedEntity.ID, CommandID.EOnMoveStateEnter, oneObject3);
			TeamUtils.CheckTeamAliveOrDeadCount(AttachedWorld, AttachedEntity.ID);
		}
		if (AttachedWorld.IsRunningDedicatedServer() && !AttachedEntity.HasTag(35))
		{
			SkillRebuildUtil.ServerMarkPlayerEntitySkillRebuild(AttachedWorld, GetPlayerEntity());
		}
		base.OnPawnRespawn(pendingRespawnComp);
	}

	public override void OnKilled_Server(EntityDeathBroadData _broadData, BattleKillNotifyKeyMsg msg)
	{
		if (AttachedWorld.IsRunningDedicatedServer() || AttachedWorld.IsStandalone)
		{
			base.OnKilled_Server(_broadData, msg);
			if (AttachedWorld != null && AttachedEntity != null)
			{
				PawnUtil.ResetRoleEntityInput(AttachedEntity);
			}
			CheckNeedHide();
			if (AttachedEntity.HasTag(35))
			{
				BotPerceptionComponent component = AttachedEntity.GetComponent<BotPerceptionComponent, Game>();
				component.OnReset();
				component.InitComp();
			}
			PawnUtil.CheckTeamSpawnStateDeathPos(AttachedWorld, AttachedEntity);
			TeamUtils.CheckTeamAliveOrDeadCount(AttachedWorld, AttachedEntity.ID);
			GameRoleEvent oneObject = CommonObjectPool.Instance().GetOneObject<GameRoleEvent>();
			oneObject.NewEntityId = AttachedEntity.ID;
			oneObject.isRoleDeadEvent = true;
			oneObject.RoleDeadTime = AttachedWorld.CommandFrameTime;
			GameStatisEventUtil.AddEvent(AttachedWorld, oneObject);
		}
		RemoveAIPerceptionSource();
		Entity currentWeaponEntity = PawnUtil.GetCurrentWeaponEntity(AttachedEntity, AttachedWorld);
		if (currentWeaponEntity != null)
		{
			WeaponManagerUtil.SwitchWeaponState(AttachedWorld, currentWeaponEntity, EWeaponMainStateType.WS_DeadNoDrop);
			WeaponResetUtil.ResetWeaponAdditiveState(AttachedWorld, AttachedEntity);
		}
		DeathTagComponent component2 = AttachedEntity.GetComponent<DeathTagComponent, Game>();
		component2.CurDead = 1;
		component2.killInfo = msg.KillNotifyInfo;
		AttachedEntity.ModifyComponent<DeathTagComponent, Game>(1);
	}

	public override void OnKilled_Client(BattleKillNotifyKeyMsg msg)
	{
		base.OnKilled_Client(msg);
		if (AttachedWorld != null && AttachedEntity != null)
		{
			PawnUtil.ResetRoleEntityInput(AttachedEntity);
		}
		CheckNeedHide();
		Entity currentWeaponEntity = PawnUtil.GetCurrentWeaponEntity(AttachedEntity, AttachedWorld);
		if (currentWeaponEntity != null)
		{
			WeaponManagerUtil.SwitchWeaponState(AttachedWorld, currentWeaponEntity, EWeaponMainStateType.WS_DeadNoDrop);
			WeaponResetUtil.ResetWeaponAdditiveState(AttachedWorld, AttachedEntity);
		}
		if (GetPlayerEntity().GetComponent<BaseCombatActorComponent, Game>().BaseCombatActor is CombatActorPlayer combatActorPlayer)
		{
			combatActorPlayer.DetachRevengeTagFromTarget();
		}
	}

	protected override void OnTakeDamage_Server(ApplyDamageInfo damageInfo)
	{
		base.OnTakeDamage_Server(damageInfo);
		AttachedEntity.GetComponent<RoleAvatarStateComponent, Game>().LastTakeDamageFrame = AttachedWorld.CommandFrame;
		if (AttachedEntity.HasTag(35))
		{
			BotTagComponent component = AttachedEntity.GetComponent<BotTagComponent, Game>();
			component.attackedFrmae = AttachedWorld.CommandFrame;
			component.attackerId = damageInfo.HatredEntityID;
		}
	}

	public override int GetKillScore()
	{
		if (GameConfigManager.GetCurModeConfigData(AttachedWorld) != null)
		{
			return GameConfigManager.GetCurModeConfigData(AttachedWorld).MatchCampScoreMultiple[0];
		}
		return 0;
	}

	public override int GetKillCoinScore(bool _fullScore = true)
	{
		return GameConfigManager.GetCurModeConfigData(AttachedWorld)?.MatchCampScoreMultiple[0] ?? 0;
	}

	public override int GetAssCoinScore()
	{
		return GameConfigManager.GetGameModeConst(AttachedWorld).RoleAssCoinScore;
	}

	public override void PawnRefresh(float3 forceSetPos, float3 forceSetRot)
	{
		if (AttachedWorld.IsRunningDedicatedServer())
		{
			ForceSetPositionAndRotation(forceSetPos, forceSetPos);
		}
		else if (AttachedWorld.IsRunningClient())
		{
			ForceSetPositionAndRotation(forceSetPos, forceSetPos);
		}
	}

	public void ForceSetPositionAndRotation(float3? forceSetPos, float3? forceSetRot)
	{
		if (forceSetPos.HasValue)
		{
			AttachedEntity.GetComponent<TransformPositionComponent, Game>().LogicPosition = forceSetPos.Value;
			SetKccPosition(forceSetPos);
		}
		if (forceSetRot.HasValue)
		{
			AttachedEntity.GetComponent<TransformRotationComponent, Game>().LogicRotation = forceSetRot.Value;
			AttachedEntity.GetComponent<PlayerAimViewComponent, Game>().LogicAimRotation = forceSetRot.Value;
			SetAvatarRotation(forceSetRot.Value.ToQuaternion().ToQuaternion());
		}
		SetRoleInterpolateEnable(enableInterpolate: false);
		AttachedEntity.AddComponent<ForceSetTRSNotifyTagComponent, Game>(1);
		if (AttachedWorld.IsRunningDedicatedServer())
		{
			AttachedWorld.ForwardCommandVersion(AttachedEntity.GetComponent<RoleAvatarInfoComponent, Game>().PlayerId);
		}
		if (forceSetPos.HasValue)
		{
			AttachedEntity.ModifyComponent<TransformPositionComponent>(1);
		}
		if (forceSetRot.HasValue)
		{
			AttachedEntity.ModifyComponent<TransformRotationComponent>(1);
		}
		if (forceSetRot.HasValue)
		{
			AttachedEntity.ModifyComponent<PlayerAimViewComponent>(1);
		}
	}

	public void SetRoleInterpolateEnable(bool enableInterpolate, float interpolateValue = 5f)
	{
		TransformPositionComponent component = AttachedEntity.GetComponent<TransformPositionComponent, Game>();
		TransformRotationComponent component2 = AttachedEntity.GetComponent<TransformRotationComponent, Game>();
		float currentLogicPositionAccuracy = component.CurrentLogicPositionAccuracy;
		if (component.EnableInterpolate != enableInterpolate || component2.EnableInterpolate != enableInterpolate || !(math.abs(currentLogicPositionAccuracy - interpolateValue) < 0.1f))
		{
			component.EnableInterpolate = enableInterpolate;
		}
	}

	public override void PawnTeleport(float3 forceSetPos, float3 forceSetRot)
	{
		if (AttachedWorld.IsRunningDedicatedServer())
		{
			ForceSetPositionAndRotation(forceSetPos, forceSetRot);
		}
		else if (AttachedWorld.IsRunningClient())
		{
			ForceSetPositionAndRotation(forceSetPos, forceSetRot);
		}
	}

	protected void SetClientRoleShowVisualTagPawnInputEnable(bool visable)
	{
		if (AttachedWorld.IsRunningDedicatedServer())
		{
			Log.Error($"[Respawn][POI][Kcc][Input]:SetInput val = {visable}  {AttachedEntity.ID} without IsRunningDedicatedServer ");
			return;
		}
		Entity entity = PawnUtil.LocalRoleEntity(AttachedWorld);
		if ((entity != null) & (entity.ID == AttachedEntity.ID))
		{
			PawnUtil.ChangeInputState(AttachedWorld, visable);
		}
	}

	public void ReSetRoleShowVisualTagPawnKccEnable(bool visable)
	{
		SetRoleShowVisualTagPawnKccEnable(visable, null);
	}

	protected void SetAvatarRotation(quaternion? forceSetRotation)
	{
		if (AttachedWorld.GetEntityActor<IEntityActor>(AttachedEntity) is ITPSBaseActor iTPSBaseActor)
		{
			iTPSBaseActor.SetAvatarRotation(forceSetRotation.Value);
		}
	}

	protected void SetKccPosition(float3? _forceSetKccPos)
	{
		if (AttachedWorld.GetEntityActor<IEntityActor>(AttachedEntity) is ITPSBaseActor iTPSBaseActor)
		{
			iTPSBaseActor.SetPosition(_forceSetKccPos.Value);
		}
	}

	protected void SetRoleShowVisualTagPawnKccEnable(bool visable, float3? _forceSetKccPos)
	{
		if (AttachedEntity.HasTag(46))
		{
			uint num = 0u;
			if (visable)
			{
				RoleAvatarStateComponent component = AttachedEntity.GetComponent<RoleAvatarStateComponent, Game>();
				component.KccChangedForSnapShotFrame = AttachedWorld.CommandFrame;
				num = (uint)(AttachedWorld.GetSingletonComponent<ReplicationConfigBaseComponent>().ReplicateInterval * 2);
				component.KccWaitForSnapShotFrameOver = AttachedWorld.CommandFrame + num + 1;
			}
			if (AttachedWorld.GetEntityActor<IEntityActor>(AttachedEntity) is ITPSBaseActor iTPSBaseActor && _forceSetKccPos.HasValue)
			{
				iTPSBaseActor.SetPosition(_forceSetKccPos.Value);
			}
			if ((IBeAttackAble)AttachedWorld.GetEntityActor<IEntityActor>(AttachedEntity) is ICharacterControllerProxy characterControllerProxy)
			{
				characterControllerProxy.SetCharacterKccEnable(visable, visable ? num : 0u);
				Log.Publish($"[Respawn][POI][Kcc]:SetKCC val = {visable}  {AttachedEntity.ID}");
			}
		}
	}

	public void RefreshOnPositionForceChange(float3 forceSetPos, float3 forceSetRot)
	{
		InitAsAIPerceptionSource();
		ForceSetPositionAndRotation(forceSetPos, forceSetRot);
		ForceSetAimViewComponent(forceSetPos, forceSetRot);
		AttachedEntity.ModifyComponent<RoleAvatarStateComponent, Game>(1);
	}

	protected void OnPOIChange()
	{
		WeaponResetUtil.ChangeWeaponChangedFlag(AttachedEntity);
	}

	public virtual void RoleSwitchPOIBefore()
	{
		SetRoleShowVisualTagPawnKccEnable(visable: false, null);
		AttachedWorld.IsRunningClient();
	}

	public virtual void RoleSwitchPOIOver()
	{
		SetRoleShowVisualTagPawnKccEnable(visable: true, GetLogicPos());
		AttachedWorld.IsRunningClient();
	}

	protected void OnForceSetTRSNotifyTagComponentRemoved(Entity e, BaseComponent data)
	{
		SetRoleInterpolateEnable(enableInterpolate: true);
	}

	private void MoveRecordPointer(float3 offset)
	{
		m_PastPositionOffset[m_RecordPointer] = new FRecordPositionOffset
		{
			OffsetX = (short)offset.x,
			OffsetY = (short)offset.y,
			OffsetZ = (short)offset.z
		};
		m_RecordPointer++;
		m_RecordPointer %= m_RecordLength;
	}

	public void InitPositionRecorder(float recordLength = 2f, float recordTick = 0.1f)
	{
		m_RecordPointer = 0;
		m_RemainDeltaTime = 0f;
		m_RecordTick = recordTick;
		m_RecordLength = (int)math.ceil(recordLength / recordTick) + 1;
		m_PastPositionOffset = new FRecordPositionOffset[m_RecordLength];
		m_PreTickPosition = GetCurrentPosition();
	}

	public void UpdatePositionRecorder(float deltaTime)
	{
		float num = m_RemainDeltaTime + deltaTime;
		int num2 = (int)(num / m_RecordTick);
		m_RemainDeltaTime = num - (float)num2 * m_RecordTick;
		if (num2 <= 0)
		{
			return;
		}
		float3 currentPosition = GetCurrentPosition();
		float3 offset = m_PreTickPosition - currentPosition;
		if (num2 > 1)
		{
			offset /= (float)num2;
			while (num2 > 0)
			{
				MoveRecordPointer(offset);
				num2--;
			}
		}
		else
		{
			MoveRecordPointer(offset);
		}
		m_PreTickPosition = currentPosition;
	}

	private float3 GetCurrentPosition()
	{
		if (AttachedEntityActor is ITransformView transformView)
		{
			return transformView.GetPosition();
		}
		return AttachedEntity.GetComponent<TransformPositionComponent>()?.LogicPosition ?? float3.zero;
	}

	public float3 GetPastPosition(int pastDelta)
	{
		float3 zero = float3.zero;
		zero = GetCurrentPosition();
		pastDelta = math.abs(pastDelta);
		int recordPointer = m_RecordPointer;
		for (recordPointer -= pastDelta; recordPointer < 0; recordPointer += m_RecordLength)
		{
		}
		if (recordPointer < m_RecordPointer)
		{
			for (int i = recordPointer; i < m_RecordPointer; i++)
			{
				FRecordPositionOffset fRecordPositionOffset = m_PastPositionOffset[i];
				zero = new float3(zero.x + (float)fRecordPositionOffset.OffsetX, zero.y + (float)fRecordPositionOffset.OffsetY, zero.z + (float)fRecordPositionOffset.OffsetZ);
			}
		}
		else if (recordPointer >= m_RecordPointer)
		{
			int num = recordPointer;
			while (num != m_RecordPointer)
			{
				FRecordPositionOffset fRecordPositionOffset2 = m_PastPositionOffset[num];
				zero = new float3(zero.x + (float)fRecordPositionOffset2.OffsetX, zero.y + (float)fRecordPositionOffset2.OffsetY, zero.z + (float)fRecordPositionOffset2.OffsetZ);
				num++;
				if (num >= m_RecordLength)
				{
					num %= m_RecordLength;
				}
			}
		}
		return zero;
	}

	public uint GetTeamGroupID()
	{
		if (AttachedEntity == null)
		{
			return 0u;
		}
		return AttachedEntity.GetComponent<RoleAvatarInfoComponent, Game>()?.GroupId ?? 0;
	}

	public ECamp GetCampEnum()
	{
		return ECamp.Player;
	}

	public void SetCampEnum(ECamp value)
	{
	}

	public Entity CreateInventoryWeapon(World world, uint weaponId)
	{
		WeaponSpawnParameters weaponSpawnParameters = world.AcquireEntitySpawnParameters<WeaponEntityFactory, WeaponSpawnParameters>(0u);
		weaponSpawnParameters.WeaponId = weaponId;
		RoleAvatarInfoComponent roleAvatarInfoComponent = AttachedEntity?.GetComponent<RoleAvatarInfoComponent, Game>();
		if (roleAvatarInfoComponent != null)
		{
			weaponSpawnParameters.OwnerPlayerId = roleAvatarInfoComponent.PlayerId;
		}
		else
		{
			weaponSpawnParameters.OwnerPlayerId = 0u;
		}
		weaponSpawnParameters.OwnerEntityId = AttachedEntity.ID;
		return world.CreateEntity<Game>(EEntityUsage.Replicated, weaponSpawnParameters);
	}

	public void DestroyInventory(World world, uint weaponEntityID)
	{
		Entity entity = world.GetEntity(weaponEntityID);
		if (entity != null)
		{
			world.DestroyEntity(entity);
		}
	}

	public void ResetPlayerInputComponent()
	{
		if (AttachedEntity != null)
		{
			GetPlayerEntity().GetComponent<PlayerInputComponent, Game>()?.OnReset();
		}
	}

	public void AddNewInventoryWeapon(World world, uint weaponEntityID)
	{
		Log.Publish($"[Weapon state] AddNewInventory, roleEntity={AttachedEntity?.ID} weaponEntityID={weaponEntityID}");
		Entity entity = world.GetEntity(weaponEntityID);
		if (entity == null)
		{
			Log.Error($"[AddNewInventory] player entity {AttachedEntity?.ID} add weapon entity {weaponEntityID} failed! could not find this weapon entityId");
			return;
		}
		PlayerWeaponComponent playerWeaponComponent = AttachedEntity?.GetComponent<PlayerWeaponComponent, Game>();
		if (playerWeaponComponent != null)
		{
			if (!playerWeaponComponent.WeaponEntityIds.Contains(weaponEntityID))
			{
				playerWeaponComponent.WeaponEntityIds.Add(weaponEntityID);
				Log.Publish($"[Weapon] AddNewInventory, add to PlayerWeaponComponent succeed, roleEntity={AttachedEntity?.ID} weaponEntityID={weaponEntityID}");
				WeaponCurrentStateComponent component = entity.GetComponent<WeaponCurrentStateComponent, Game>();
				component.OwnerEntityID = AttachedEntity.ID;
				component.OwnerPlayerID = AttachedEntity.GetComponent<RoleAvatarInfoComponent, Game>().PlayerId;
				entity.GetComponent<BaseCombatActorComponent, Game>()?.BaseCombatActor.ChangedReplicationOwnerPlayerId(component.OwnerPlayerID);
				WeaponManagerUtil.SwitchWeaponState(AttachedWorld, entity, EWeaponMainStateType.WS_Inactive);
			}
			else
			{
				Log.Warning($"Player entity {AttachedEntity.ID} want add inventory ,but he already have this weapon {weaponEntityID}");
			}
		}
	}

	public void RemoveInventory(World world, uint weaponEntityID)
	{
		Entity entity = world.GetEntity(weaponEntityID);
		if (entity == null)
		{
			Log.Error($"[RemoveInventory] player entity {AttachedEntity.ID} add weapon entity {weaponEntityID} failed! could not find this weapon entityid");
		}
		Entity attachedEntity = AttachedEntity;
		PlayerWeaponComponent playerWeaponComponent = ((attachedEntity != null) ? attachedEntity.GetComponent<PlayerWeaponComponent>() : null);
		if (playerWeaponComponent == null)
		{
			return;
		}
		if (playerWeaponComponent.WeaponEntityIds.Contains(weaponEntityID))
		{
			playerWeaponComponent.WeaponEntityIds.Remove(weaponEntityID);
			if (entity != null)
			{
				WeaponCurrentStateComponent component = entity.GetComponent<WeaponCurrentStateComponent>();
				component.OwnerEntityID = 0u;
				component.OwnerPlayerID = 0u;
				entity.GetComponent<BaseCombatActorComponent>()?.BaseCombatActor.ChangedReplicationOwnerPlayerId(component.OwnerPlayerID);
				WeaponManagerUtil.SwitchWeaponState(AttachedWorld, entity, EWeaponMainStateType.WS_None);
				WeaponManagerUtil.SwitchWeaponState(AttachedWorld, entity, EWeaponUpperAdditiveStateType.None);
			}
		}
		else
		{
			Log.Warning($"Player entity {AttachedEntity.ID} want remove inventory ,but he did'nt have this weapon {weaponEntityID}");
		}
	}

	public void SwitchToNextWeapon()
	{
		PlayerWeaponComponent component = AttachedEntity.GetComponent<PlayerWeaponComponent, Game>();
		PlayerCurrentWeaponComponent component2 = AttachedEntity.GetComponent<PlayerCurrentWeaponComponent, Game>();
		if (component == null || component2 == null || component.WeaponEntityIds.Count < 2)
		{
			return;
		}
		for (int i = 0; i < component.WeaponEntityIds.Count; i++)
		{
			if (component.WeaponEntityIds.get_Item(i) == component2.CurrentWeaponEntityId)
			{
				int index = (i + 1) % component.WeaponEntityIds.Count;
				SwitchToInventory(AttachedWorld, component.WeaponEntityIds.get_Item(index));
				break;
			}
		}
	}

	public void SwitchToInventory(World world, uint weaponEntityID)
	{
		Entity attachedEntity = AttachedEntity;
		PlayerWeaponComponent playerWeaponComponent = ((attachedEntity != null) ? attachedEntity.GetComponent<PlayerWeaponComponent>() : null);
		if (playerWeaponComponent == null)
		{
			Log.Error($"[Weapon] [SwitchToInventory] Role {AttachedEntity?.ID} no PlayerWeaponComponent");
		}
		else
		{
			if (!IsAutonomousEntity())
			{
				return;
			}
			if (!playerWeaponComponent.WeaponEntityIds.Contains(weaponEntityID))
			{
				Log.Error($"[Weapon] [SwitchToInventory] Role {AttachedEntity?.ID} cannot switch to weapon {weaponEntityID},player has not this weapon");
				return;
			}
			if (world.GetEntity(weaponEntityID) == null)
			{
				Log.Error($"[Weapon] [SwitchToInventory] Role {AttachedEntity?.ID} cannot switch to weapon {weaponEntityID},could not find weapon entity");
				return;
			}
			if (CurrentWeaponEntityID != weaponEntityID)
			{
				Entity entity = world.GetEntity(CurrentWeaponEntityID);
				if (entity != null)
				{
					WeaponManagerUtil.SwitchWeaponState(AttachedWorld, entity, EWeaponMainStateType.WS_Inactive);
				}
			}
			Entity entity2 = world.GetEntity(weaponEntityID);
			if (entity2 == null)
			{
				Log.Error($"[Weapon] [SwitchToInventory] Role {AttachedEntity?.ID} cannot switch to weapon {weaponEntityID},could not find weapon entity 2!");
				return;
			}
			WeaponManagerUtil.SwitchWeaponState(AttachedWorld, entity2, EWeaponMainStateType.WS_TakeOut, AttachedEntity);
			if (IsAutonomousEntity() && world.IsRunningClient())
			{
				PlayerInputComponent component = GetPlayerEntity().GetComponent<PlayerInputComponent, Game>();
				if (component != null)
				{
					component.ReqSwitchToWeaponEntity = weaponEntityID;
				}
			}
			if (AttachedEntity != null)
			{
				PlayerCurrentWeaponComponent component2 = AttachedEntity.GetComponent<PlayerCurrentWeaponComponent>();
				if (component2 != null)
				{
					component2.LastWeaponEntityId = component2.CurrentWeaponEntityId;
					component2.CurrentWeaponEntityId = weaponEntityID;
				}
			}
		}
	}

	public void PlayerRequestSwitchToWeapon(uint oldValue, uint newValue)
	{
		(AttachedEntity.GetComponent<BaseCombatActorComponent>()?.BaseCombatActor as CombatActorRole).SwitchToInventory(AttachedWorld, newValue);
	}

	public void OnRepPlayerCurrentWeaponChanged(uint oldweaponEntityId, uint newWeaponEntityId)
	{
		if (AttachedEntity.IsAutonomousEntity(AttachedWorld))
		{
			Log.Warning($"Autonomous Entity {AttachedEntity?.ID} receive current weapon changed to {newWeaponEntityId},This can only used for simulation entity in client");
			return;
		}
		Entity entity = AttachedWorld.GetEntity(oldweaponEntityId);
		if (entity != null)
		{
			if (entity.GetComponent<BaseCombatActorComponent, Game>().BaseCombatActor is CombatActorWeapon { bDelayInitFsmWaitingForOwnerMark: not false } combatActorWeapon)
			{
				combatActorWeapon.bDelayInitFsmWaitingForOwnerMark = false;
				combatActorWeapon.InitWeaponFsmAfterOwnerEntityCreated();
			}
			WeaponManagerUtil.SwitchWeaponState(AttachedWorld, entity, EWeaponMainStateType.WS_Inactive);
			WeaponManagerUtil.SwitchWeaponState(AttachedWorld, entity, EWeaponUpperAdditiveStateType.None);
		}
		Entity entity2 = AttachedWorld.GetEntity(newWeaponEntityId);
		if (entity2 != null)
		{
			if (entity2.GetComponent<BaseCombatActorComponent, Game>().BaseCombatActor is CombatActorWeapon { bDelayInitFsmWaitingForOwnerMark: not false } combatActorWeapon2)
			{
				combatActorWeapon2.bDelayInitFsmWaitingForOwnerMark = false;
				combatActorWeapon2.InitWeaponFsmAfterOwnerEntityCreated();
			}
			WeaponManagerUtil.SwitchWeaponState(AttachedWorld, entity2, EWeaponMainStateType.WS_TakeOut, AttachedEntity);
			WeaponManagerUtil.SwitchWeaponState(AttachedWorld, entity2, EWeaponUpperAdditiveStateType.None);
		}
	}

	private void ProcessMoveStateChange(uint entityID, byte oldState, byte newState)
	{
		if (entityID == AttachedEntity.ID)
		{
			MoveStateExitCommandArgs oneObject = CommonObjectPool.Instance().GetOneObject<MoveStateExitCommandArgs>();
			oneObject.Init(100 + oldState);
			PassiveSkillUtils.DoCommand(AttachedWorld, AttachedEntity.ID, AttachedEntity.ID, CommandID.EOnMoveStateExit, oneObject);
			MoveStateEnterCommandArgs oneObject2 = CommonObjectPool.Instance().GetOneObject<MoveStateEnterCommandArgs>();
			oneObject2.Init(100 + newState);
			PassiveSkillUtils.DoCommand(AttachedWorld, AttachedEntity.ID, AttachedEntity.ID, CommandID.EOnMoveStateEnter, oneObject2);
		}
	}

	private void CheckNeedHide()
	{
		GamePlayStaticUtils.GetKillDissolveConfig(AttachedWorld, out var delay, out var duration);
		if (delay >= 0f && duration >= 0f)
		{
			RoleAvatarStateComponent component = AttachedEntity.GetComponent<RoleAvatarStateComponent, Game>();
			if (component != null)
			{
				component.HideTime = AttachedWorld.CommandFrameTime + (delay + duration);
				AttachedEntity.ModifyComponent<RoleAvatarStateComponent, Game>(1);
			}
		}
	}

	public void InitAsAIPerceptionSource()
	{
		if (AttachedWorld.IsRunningDedicatedServer() || AttachedWorld.IsStandalone)
		{
			AttachedEntity.GetComponent<AIPerceptionSourceComponent, Game>().SourceType = (PerceptionSourceType)24;
			_ = AIUtility.OpenAISensesDebug;
			AttachedEntity.ModifyComponent<AIPerceptionSourceComponent, Game>(1);
		}
	}

	private void ForceSetAimViewComponent(float3 setPos, float3 setRot)
	{
		AttachedEntity.GetComponent<PlayerAimViewComponent, Game>().LogicAimRotation = setRot;
		AttachedEntity.ModifyComponent<PlayerAimViewComponent, Game>(1);
	}

	public void RemoveAIPerceptionSource()
	{
		if (AttachedWorld.IsRunningDedicatedServer() || AttachedWorld.IsStandalone)
		{
			AttachedEntity.GetComponent<AIPerceptionSourceComponent, Game>().SourceType = PerceptionSourceType.kSenseNone;
			_ = AIUtility.OpenAISensesDebug;
			AttachedEntity.ModifyComponent<AIPerceptionSourceComponent, Game>(1);
		}
	}

	private void OnRep_DeathEnabledRepNotify(int oldValue, int newValue)
	{
		if (newValue < oldValue && AttachedEntity.HasTag(17) && !AttachedEntity.HasComponent<PendingRespawnComponent, Game>())
		{
			Log.Publish("[Respawn]  OnRep_DeathEnabledRepNotify entityId:" + AttachedEntity.ID);
			if (IsAutonomousEntity())
			{
				AttachedWorld.GetService<IMessageSystem>("MessageService").DoBroadCast(9010u, AttachedEntity.ID);
			}
			AttachedWorld.GetService<IMessageSystem>("MessageService").DoBroadCast(9003u, AttachedEntity.ID);
			AttachedEntity.RemoveTag(17);
		}
	}

	public void ClearRevengeTargetTag(World world)
	{
		if (GetPlayerEntity().GetComponent<BaseCombatActorComponent, Game>().BaseCombatActor is CombatActorPlayer combatActorPlayer)
		{
			combatActorPlayer.ClearRevengeTargetTag(world);
		}
	}

	public void MarkRevengeTarget(World world)
	{
		if (GetPlayerEntity().GetComponent<BaseCombatActorComponent, Game>().BaseCombatActor is CombatActorPlayer combatActorPlayer)
		{
			combatActorPlayer.MarkRevengeTarget(world);
		}
	}

	public void UpdateDamageTarget(World world, uint targetId)
	{
		AttachedEntity.GetComponent<RoleDamageTargetComponent, Game>().LastDamageTargetId = targetId;
		foreach (uint minionEntityId in AttachedEntity.GetComponent<RoleDerivativeBindComponent, Game>().MinionEntityIdList)
		{
			Entity entity = world.GetEntity(minionEntityId);
			if (entity != null)
			{
				(entity.GetComponent<BaseCombatActorComponent, Game>()?.BaseCombatActor as CombatActorMonster)?.UpdateMasterTarget();
			}
		}
	}

	public void InitializeRoleGradeProperty(out float hpMax, out float armorMax)
	{
		RoleAvatarInfoComponent component = AttachedEntity.GetComponent<RoleAvatarInfoComponent, Game>();
		int playerRoleId = (int)component.m_PlayerRoleId;
		IPbConfigService service = AttachedWorld.GetService<IPbConfigService>(EServiceType.PbConfig);
		Tables tables = service.GetTables();
		TbRoleBase tbRoleBase = tables.TbRoleBase;
		hpMax = 0f;
		armorMax = 0f;
		bool flag = false;
		TbRoleGrade tbRoleGrade = AttachedWorld.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbRoleGrade;
		if (!BotUtility.GetIsAiPlayer(AttachedWorld, AttachedEntity.ID))
		{
			RoleGrade roleGrade = tbRoleGrade.Get(playerRoleId, component.level);
			if (roleGrade != null)
			{
				hpMax = (float)roleGrade.MaxHealth * 0.001f;
				armorMax = (float)roleGrade.MaxArmor * 0.001f;
				Log.Publish($"[Role]:InitializePlayerProperty entity:{AttachedEntity.ID} Player roleId:{(int)component.m_PlayerRoleId} grade:{component.level} Init RoleGrade");
				flag = true;
			}
		}
		else
		{
			int aiId = component.AiId;
			AiAttr aiAttr = tables.TbAiAttr.Get(aiId);
			if (aiAttr != null)
			{
				hpMax = (float)aiAttr.MaxHealth * 0.001f;
				armorMax = (float)aiAttr.MaxArmor * 0.001f;
				Log.Publish($"[Role]:InitializePlayerProperty entity:{AttachedEntity.ID} Bot roleId:{(int)component.m_PlayerRoleId} grade:{component.level} AiId {aiId} Init AiAttr");
				flag = true;
			}
		}
		if (!flag)
		{
			RoleBaseConfig roleBaseConfig = tbRoleBase.Get(playerRoleId);
			if (roleBaseConfig == null)
			{
				Log.Error($"[Role]:InitializePlayerProperty  检查配置，roleId：{AttachedEntity.ID},roleBaseConfig == null by {playerRoleId} ");
			}
			else
			{
				int defaultProperty = roleBaseConfig.DefaultProperty;
				PlayerInitPropertyConfig playerInitPropertyConfig = service.GetTables().TBPlayerInitPropertyConfig.Get(defaultProperty);
				if (playerInitPropertyConfig == null)
				{
					Log.Error($"[Role]:InitializePlayerProperty 检查配置，roleId：{AttachedEntity.ID},propertyConfig == null by {playerRoleId} ");
				}
				else
				{
					hpMax = (float)playerInitPropertyConfig.MaxHealth * 0.001f;
					armorMax = (float)playerInitPropertyConfig.MaxArmor * 0.001f;
				}
			}
		}
		uint playerEntityId = component.PlayerEntityId;
		VersionList<RoleInfo> roleDatas = AttachedWorld.GetEntity(playerEntityId).GetComponent<PlayerRoleConfigComponent, Game>().RoleDatas;
		RoleInfo roleInfo = null;
		foreach (RoleInfo item in roleDatas)
		{
			if (item.RoleId == playerRoleId)
			{
				roleInfo = item;
				break;
			}
		}
		if (roleInfo == null)
		{
			return;
		}
		foreach (FRepPropertyInfo attr in roleInfo.Attrs)
		{
			if (attr.PropertyEnum == EPropertyEnum.MaxHealth)
			{
				hpMax = attr.CurrentValue;
			}
			else if (attr.PropertyEnum == EPropertyEnum.MaxArmor)
			{
				armorMax = attr.CurrentValue;
			}
		}
	}

	private void InitializePlayerProperty()
	{
		if (AttachedWorld.IsRunningClient() && !AttachedWorld.IsStandalone)
		{
			return;
		}
		if (AttachedWorld == null || AttachedEntity == null)
		{
			Log.Error($"[Role]:InitializePlayerProperty Error 时序有问题,AttachedWorld == null ?{AttachedWorld == null},AttachedEntity == null ?{AttachedEntity == null} ");
			return;
		}
		RoleAvatarInfoComponent component = AttachedEntity.GetComponent<RoleAvatarInfoComponent>();
		if (component == null)
		{
			Log.Error("[Role]:InitializePlayerProperty Error roleAvatarInfoComponent == null  ");
			return;
		}
		int playerRoleId = (int)component.m_PlayerRoleId;
		Tables tables = AttachedWorld.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables();
		TbRoleBase tbRoleBase = tables.TbRoleBase;
		int num = 0;
		if (tables.TbRoleBase.Get(playerRoleId) != null)
		{
			num = tbRoleBase.Get(playerRoleId).DefaultProperty;
			PlayerInitPropertyConfig playerInitPropertyConfig = tables.TBPlayerInitPropertyConfig.Get(num);
			PropertyComponent component2 = AttachedEntity.GetComponent<PropertyComponent>();
			if (playerInitPropertyConfig != null && component2 != null)
			{
				try
				{
					bool islog = false;
					PropertyUtils.RegisterProperty_Common(AttachedWorld, AttachedEntity);
					InitializeRoleGradeProperty(out var hpMax, out var armorMax);
					component2.RegisterProperty(AttachedWorld, EPropertyEnum.MaxHealth, hpMax, bIsNeedRep: true, isOverride: false, islog);
					component2.RegisterProperty(AttachedWorld, EPropertyEnum.MaxArmor, armorMax, bIsNeedRep: true, isOverride: false, islog);
					component2.RegisterProperty(AttachedWorld, EPropertyEnum.Level, playerInitPropertyConfig.Level, bIsNeedRep: true, isOverride: false, islog);
					component2.RegisterProperty(AttachedWorld, EPropertyEnum.Exp, playerInitPropertyConfig.Exp, bIsNeedRep: true, isOverride: false, islog);
					component2.RegisterProperty(AttachedWorld, EPropertyEnum.RoleBeHurtRateCoe, (float)playerInitPropertyConfig.RoleBeHurtRateCoe / 1000f, bIsNeedRep: true, isOverride: false, islog);
					component2.RegisterProperty(AttachedWorld, EPropertyEnum.DealMonsterDamageRate, (float)playerInitPropertyConfig.DealMonsterDamageRate / 1000f, bIsNeedRep: true, isOverride: false, islog);
					component2.RegisterProperty(AttachedWorld, EPropertyEnum.BeHurtTeammateDamageRate, (float)playerInitPropertyConfig.BeHurtTeamateDamageRate / 1000f, bIsNeedRep: true, isOverride: true, islog);
					component2.RegisterProperty(AttachedWorld, EPropertyEnum.FireRateRate, 1f, bIsNeedRep: true, isOverride: false, islog);
					component2.RegisterProperty(AttachedWorld, EPropertyEnum.ClipAmmoCountRate, 1f, bIsNeedRep: true, isOverride: false, islog);
					component2.RegisterProperty(AttachedWorld, EPropertyEnum.ClipMaxCarriedAmmoCountRate, 1f, bIsNeedRep: true, isOverride: false, islog);
					component2.RegisterProperty(AttachedWorld, EPropertyEnum.OverheatAddRate, 0f, bIsNeedRep: true, isOverride: false, islog);
					component2.RegisterProperty(AttachedWorld, EPropertyEnum.OverheatCanShoot, 0f, bIsNeedRep: true, isOverride: false, islog);
					component2.RegisterProperty(AttachedWorld, EPropertyEnum.ShotCostRate, 1f, bIsNeedRep: true, isOverride: false, islog);
					component2.RegisterProperty(AttachedWorld, EPropertyEnum.WeaponBaseDamageRate, 1f, bIsNeedRep: true, isOverride: false, islog);
					component2.RegisterProperty(AttachedWorld, EPropertyEnum.WeaponWeaknessDamageRate, 1f, bIsNeedRep: true, isOverride: false, islog);
					component2.RegisterProperty(AttachedWorld, EPropertyEnum.WeaponArmorDamageRate, 1f, bIsNeedRep: true, isOverride: false, islog);
					component2.RegisterProperty(AttachedWorld, EPropertyEnum.ReloadSpeedRate, 1f, bIsNeedRep: true, isOverride: false, islog);
					component2.RegisterProperty(AttachedWorld, EPropertyEnum.PenetrationDamageModifierRate, 1f, bIsNeedRep: true, isOverride: false, islog);
					component2.RegisterProperty(AttachedWorld, EPropertyEnum.SpreadRate, 1f, bIsNeedRep: true, isOverride: false, islog);
					component2.RegisterProperty(AttachedWorld, EPropertyEnum.OffsetAngleRate, 1f, bIsNeedRep: true, isOverride: false, islog);
					component2.RegisterProperty(AttachedWorld, EPropertyEnum.PunchAngleZoomFactorRate, 1f, bIsNeedRep: true, isOverride: false, islog);
					component2.RegisterProperty(AttachedWorld, EPropertyEnum.OverheatTotalRate, 1f, bIsNeedRep: true, isOverride: false, islog);
					component2.RegisterProperty(AttachedWorld, EPropertyEnum.OverheatDecreaseRate, 1f, bIsNeedRep: true, isOverride: false, islog);
					float value = (float)playerInitPropertyConfig.RecoveryInterval / 1000f;
					float value2 = (float)playerInitPropertyConfig.ShieldRecoveryAmount / 1000f;
					float value3 = (float)playerInitPropertyConfig.RecoveryCooldownAfterDamage / 1000f;
					component2.RegisterProperty(AttachedWorld, EPropertyEnum.ShieldRecoveryInterval, value, bIsNeedRep: true, isOverride: false, islog);
					component2.RegisterProperty(AttachedWorld, EPropertyEnum.ShieldRecoveryAmount, value2, bIsNeedRep: true, isOverride: false, islog);
					component2.RegisterProperty(AttachedWorld, EPropertyEnum.ShieldRecoveryCooldownAfterDamage, value3, bIsNeedRep: true, isOverride: false, islog);
					OverridePropertyFormDSA();
					RestoreHealthArmorToMax();
					return;
				}
				catch (Exception ex)
				{
					Log.Error($"[Role][Exception]:InitializePlayerProperty roleId：{playerRoleId},defaultPropertyId:{num}, Exception :{ex.Message},StackTrace:{Environment.StackTrace} ");
					return;
				}
			}
			Log.Error($"[Role]:InitializePlayerProperty Error initPropertyConfig == null  is {playerInitPropertyConfig == null}， or propertyComp == null is {component2 == null}，roleId：{playerRoleId},defaultPropertyId:{num} ");
		}
		else
		{
			Log.Error($"[Role]:InitializePlayerProperty Error initPropertyConfig == null，roleId：{playerRoleId},defaultPropertyId:{num} ");
		}
	}

	private void OverridePropertyFormDSA()
	{
		RoleAvatarInfoComponent component = AttachedEntity.GetComponent<RoleAvatarInfoComponent, Game>();
		if (component == null)
		{
			Log.Error("[Role]:OverridePropertyFormDSA Error roleAvatarInfoComponent == null");
			return;
		}
		int playerRoleId = (int)component.m_PlayerRoleId;
		uint playerEntityId = component.PlayerEntityId;
		VersionList<RoleInfo> roleDatas = AttachedWorld.GetEntity(playerEntityId).GetComponent<PlayerRoleConfigComponent, Game>().RoleDatas;
		RoleInfo roleInfo = null;
		foreach (RoleInfo item in roleDatas)
		{
			if (item.RoleId == playerRoleId)
			{
				roleInfo = item;
				break;
			}
		}
		if (roleInfo == null)
		{
			Log.Error($"[Role]:OverridePropertyFormDSA Error not found roleInfo for roleId {playerRoleId}");
			return;
		}
		foreach (FRepPropertyInfo attr in roleInfo.Attrs)
		{
			if (attr.PropertyEnum == EPropertyEnum.MaxArmor || attr.PropertyEnum == EPropertyEnum.MaxHealth)
			{
				PropertyUtils.OverridePropertyNoCommand(AttachedWorld, AttachedEntity.ID, attr.PropertyEnum, attr.CurrentValue);
				Log.Publish($"[OverridePropertyFormDSA] entity: {AttachedEntity.ID} Override Property {attr.PropertyEnum} to {attr.CurrentValue}");
			}
			else
			{
				Log.Publish($"[OverridePropertyFormDSA] entity: {AttachedEntity.ID} NOT use Property {attr.PropertyEnum} {attr.CurrentValue}");
			}
		}
	}

	private void RestoreHealthArmorToMax()
	{
		if (AttachedEntity.GetComponent<PropertyComponent>() != null)
		{
			float finalPropertyValue = PropertyUtils.GetFinalPropertyValue(AttachedWorld, AttachedEntity.ID, EPropertyEnum.MaxHealth);
			float finalPropertyValue2 = PropertyUtils.GetFinalPropertyValue(AttachedWorld, AttachedEntity.ID, EPropertyEnum.MaxArmor);
			PropertyUtils.OverridePropertyNoCommand(AttachedWorld, AttachedEntity.ID, EPropertyEnum.Health, finalPropertyValue);
			PropertyUtils.OverridePropertyNoCommand(AttachedWorld, AttachedEntity.ID, EPropertyEnum.Armor, finalPropertyValue2);
		}
	}

	public void OverrideSharedProperty(float hpMax, float armorMax)
	{
		PropertyUtils.OverridePropertyNoCommand(AttachedWorld, AttachedEntity.ID, EPropertyEnum.Health, hpMax);
		PropertyUtils.OverridePropertyNoCommand(AttachedWorld, AttachedEntity.ID, EPropertyEnum.Armor, armorMax);
		RestoreHealthArmorToMax();
		Log.Publish($"[SetRoleSharedProperty] roleEntityId:{AttachedEntity.ID} maxHealth:{hpMax} armor:{armorMax}");
	}

	private void InitializeRoleSkinProperty()
	{
		int num = 0;
		try
		{
			IPbConfigService service = AttachedWorld.GetService<IPbConfigService>(EServiceType.PbConfig);
			RoleAvatarInfoComponent component = AttachedEntity.GetComponent<RoleAvatarInfoComponent>();
			num = (int)component.m_PlayerRoleId;
			Tables tables = service.GetTables();
			int defaultProperty = tables.TbRoleBase.Get(num).DefaultProperty;
			if (tables.TBPlayerInitPropertyConfig.Get(defaultProperty) == null)
			{
				throw new Exception($"[配置问题][Role]:请检查新老号/角色资源ID/AI配置等数据丢失配置:initPropertyConfig is null for roleId: {num},defaultPropertyId: {defaultProperty},BotTag:{component?.BotTag}");
			}
		}
		catch (Exception ex)
		{
			Log.Error($"[配置问题][Role]:请检查新老号/角色资源ID/AI配置等数据: Exception in InitializeRoleSkinProperty for roleId: {num}. " + "Exception: " + ex.Message + "\nStackTrace: " + ex.StackTrace);
			throw;
		}
	}

	private void InitEntranceStageComponent()
	{
		entranceStageFsmComponent = EntranceStageUtil.InitEntranceStageComponent(AttachedWorld, AttachedEntity);
		if (entranceStageFsmComponent != null)
		{
			entranceStageFsmComponent.OnRep_CurrentState.AddOnRepListener(OnRepEntranceStageFsmComponentStateChanged);
		}
	}

	protected void OnRepEntranceStageFsmComponentStateChanged(byte oldstate, byte newstate)
	{
		entranceStageFsmComponent.CustomFSM.RequestStateChange(newstate);
	}

	public void OnInitialize_ServerOrStandalone(params object[] args)
	{
		GetPlayerEntity().GetComponent<PlayerInputComponent, Game>().OnRep_ReqSwitchToWeaponEntity.AddOnRepListener(PlayerRequestSwitchToWeapon);
		AttachedEntity.GetComponent<EnergyProgressNetAutonomousInfoComponent, Game>()?.OnRep_NetRepInfos.AddOnRepListener(OnServerEnergyProgressNetRepNotify);
		RoleAvatarInfoComponent component = AttachedEntity.GetComponent<RoleAvatarInfoComponent, Game>();
		PlayerPropertyAvartarComponent component2 = AttachedWorld.GetEntity(component.PlayerEntityId).GetComponent<PlayerPropertyAvartarComponent, Game>();
		uint playerId = component.PlayerId;
		DsaSyncBaseComponent singletonComponent = AttachedWorld.GetSingletonComponent<DsaSyncBaseComponent>();
		if (singletonComponent != null && singletonComponent.NormalPlayerSyncInfos.ContainsKey(playerId) && singletonComponent.NormalPlayerSyncInfos[playerId] is BattlePlayerSyncInfo)
		{
			foreach (RoleInfo roleInfo in (singletonComponent.NormalPlayerSyncInfos[playerId] as BattlePlayerSyncInfo).RoleInfos)
			{
				if (roleInfo.RoleId == component.m_PlayerRoleId)
				{
					_ = roleInfo.Level;
					_ = roleInfo.RoleSkinID;
					if (roleInfo.WeaponSkin.Count > 0)
					{
						roleInfo.WeaponSkin.get_Item(0);
					}
					break;
				}
			}
		}
		_ = AttachedWorld.GetSingletonComponent<NetworkBridge>().BattleId;
		uint groupId = component2?.GroupId ?? 0;
		AttachedWorld.GetSingletonComponent<GameStaticsDetailComponent>().RegisterRoleStatisDetail(AttachedEntity.ID, new RoleStatisDetail
		{
			EntityId = AttachedEntity.ID,
			RoleId = component.m_PlayerRoleId,
			PlayerId = component.PlayerId,
			GroupId = groupId,
			PlayerEntityId = component.PlayerEntityId
		});
		if (AttachedEntity.IsAutonomousEntity(AttachedWorld))
		{
			AttachedWorld.GetService<IMessageSystem>("MessageService").AddListenerCB<uint, byte, byte>(8000u, ProcessMoveStateChange);
		}
	}

	private void InitializeRolePassiveSkill()
	{
		if (AttachedWorld.IsRunningDedicatedServer() || AttachedWorld.IsStandalone)
		{
			RoleAvatarInfoComponent component = AttachedEntity.GetComponent<RoleAvatarInfoComponent, Game>();
			if (component == null)
			{
				Log.Error($"[CombatActorRole] {AttachedEntity.ID} RoleAvatarInfoComponent is null.");
			}
			uint playerId = component.PlayerId;
			uint playerRoleId = component.m_PlayerRoleId;
			int level = component.level;
			Log.Publish($"[CombatActorRole] 数据带入 {playerId}---{playerRoleId}---{level}.");
			RoleBaseConfig roleBaseConfig = AttachedWorld.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbRoleBase.Get((int)playerRoleId);
			if (roleBaseConfig == null)
			{
				Log.Error("无法获取RoleBaseConfig,ID:" + playerRoleId);
				return;
			}
			int abilityLevel = 1;
			RoleGrade roleGrade = AttachedWorld.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbRoleGrade.Get((int)playerRoleId, level);
			if (roleGrade != null)
			{
				abilityLevel = roleGrade.SkillLevel;
			}
			else
			{
				Log.Error("roleGradeConfig,ID:" + playerRoleId + "+" + level);
			}
			for (int i = 0; i < roleBaseConfig.DefaultSkill.Count; i++)
			{
				PassiveGroupFromParams passiveGroupFromParams = new PassiveGroupFromParams();
				passiveGroupFromParams.CasterEntityId = AttachedEntity.ID;
				passiveGroupFromParams.TargetEntityID = AttachedEntity.ID;
				passiveGroupFromParams.PassiveGroupID = roleBaseConfig.DefaultSkill[i];
				PassiveGroupFromParams pParams = passiveGroupFromParams;
				PassiveSkillUtils.AddPassiveSkillGroup(AttachedWorld, pParams, null, isServerPawnSetup: true);
			}
			if (component.BotTag != 0)
			{
				uint playerEntityId = component.PlayerEntityId;
				Entity entity = AttachedWorld.GetEntity(playerEntityId);
				_ = entity.GetComponent<PlayerRoleComponent, Game>().RoleEntityIds;
				PlayerRoleConfigComponent component2 = entity.GetComponent<PlayerRoleConfigComponent, Game>();
				if (component2 != null)
				{
					int num = -1;
					for (int j = 0; j < component2.RoleDatas.Count; j++)
					{
						if (component2.RoleDatas.get_Item(j).RoleId == playerRoleId)
						{
							num = j;
						}
					}
					if (num >= 0)
					{
						RoleInfo roleInfo = component2.RoleDatas.get_Item(num);
						for (int k = 0; k < roleInfo.BDIdList.Count; k++)
						{
							PassiveGroupFromParams passiveGroupFromParams = new PassiveGroupFromParams();
							passiveGroupFromParams.CasterEntityId = AttachedEntity.ID;
							passiveGroupFromParams.TargetEntityID = AttachedEntity.ID;
							passiveGroupFromParams.PassiveGroupID = roleInfo.BDIdList.get_Item(k);
							PassiveGroupFromParams pParams2 = passiveGroupFromParams;
							PassiveSkillUtils.AddPassiveSkillGroup(AttachedWorld, pParams2, null, isServerPawnSetup: true);
						}
						for (int l = 0; l < roleInfo.AIBDIdList.Count; l++)
						{
							PassiveGroupFromParams passiveGroupFromParams = new PassiveGroupFromParams();
							passiveGroupFromParams.CasterEntityId = AttachedEntity.ID;
							passiveGroupFromParams.TargetEntityID = AttachedEntity.ID;
							passiveGroupFromParams.PassiveGroupID = roleInfo.AIBDIdList.get_Item(l);
							PassiveGroupFromParams pParams3 = passiveGroupFromParams;
							PassiveSkillUtils.AddPassiveSkillGroup(AttachedWorld, pParams3, null, isServerPawnSetup: true);
						}
					}
				}
			}
			for (int m = 0; m < roleBaseConfig.DefaultSkill.Count; m++)
			{
				PassiveGroupFromParams passiveGroupFromParams = new PassiveGroupFromParams();
				passiveGroupFromParams.CasterEntityId = AttachedEntity.ID;
				passiveGroupFromParams.TargetEntityID = AttachedEntity.ID;
				passiveGroupFromParams.PassiveGroupID = roleBaseConfig.DefaultSkill[m];
				PassiveGroupFromParams pParams4 = passiveGroupFromParams;
				PassiveSkillUtils.AddPassiveSkillGroup(AttachedWorld, pParams4, null, isServerPawnSetup: true);
			}
			TbAbilityConfig tbAbilityConfig = AttachedWorld.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbAbilityConfig;
			for (int n = 0; n < roleBaseConfig.DefaultAbility.Count; n++)
			{
				AbilityConfig abilityConfig = tbAbilityConfig.Get(roleBaseConfig.DefaultAbility[n], 1);
				if (abilityConfig == null)
				{
					Log.Error("abilityConfig == null, ID:" + roleBaseConfig.DefaultAbility[n]);
					return;
				}
				if (abilityConfig.AbilitySlotType != 5)
				{
					AbilityUtils.AddAbilityToEntity(AttachedWorld, AttachedEntity.ID, AttachedEntity.ID, roleBaseConfig.DefaultAbility[n], 1, isServerPawnSetup: true);
				}
				else
				{
					AbilityUtils.AddAbilityToEntity(AttachedWorld, AttachedEntity.ID, AttachedEntity.ID, roleBaseConfig.DefaultAbility[n], abilityLevel, isServerPawnSetup: true);
				}
			}
		}
		BaseGameModeConfigData curModeConfigData = GameConfigManager.GetCurModeConfigData(AttachedWorld);
		if (curModeConfigData.InvincibleBuffId > 0)
		{
			PassiveSkillFromParams fromParams = PassiveSkillFromParams.Default();
			fromParams.targetEntity = AttachedEntity;
			fromParams.casterEntity = AttachedEntity;
			fromParams.skillId = curModeConfigData.InvincibleBuffId;
			PassiveSkillUtils.AddPassiveSkill(AttachedWorld, fromParams);
		}
		if (curModeConfigData.SpawnSkillGroupID > 0)
		{
			PassiveGroupFromParams passiveGroupFromParams = new PassiveGroupFromParams();
			passiveGroupFromParams.CasterEntityId = AttachedEntity.ID;
			passiveGroupFromParams.TargetEntityID = AttachedEntity.ID;
			passiveGroupFromParams.PassiveGroupID = curModeConfigData.SpawnSkillGroupID;
			PassiveGroupFromParams pParams5 = passiveGroupFromParams;
			PassiveSkillUtils.AddPassiveSkillGroup(AttachedWorld, pParams5, null, isServerPawnSetup: true);
		}
	}

	private void InitializeRoleVirtualAbility()
	{
		foreach (AbilityConfig data in AttachedWorld.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbAbilityConfig.DataList)
		{
			if (data.AbilityType == 4)
			{
				AbilityUtils.AddVirtualAbilityToEntity(AttachedWorld, AttachedEntity.ID, AttachedEntity.ID, data.Id, data.Level);
			}
		}
	}

	protected void OnEntityAbilityActive(FAbilityActiveEventParam param)
	{
		if (param.CarrierID == AttachedEntity.ID)
		{
			WeaponResetUtil.ResetWeaponIsAimingByRole(AttachedWorld, AttachedEntity);
			Entity currentWeaponEntity = PawnUtil.GetCurrentWeaponEntity(AttachedEntity, AttachedWorld);
			if (currentWeaponEntity != null && WeaponStateUtil.GetWeaponIsReloadState(currentWeaponEntity))
			{
				WeaponManagerUtil.SwitchWeaponState(AttachedWorld, currentWeaponEntity, EWeaponMainStateType.WS_Active, AttachedEntity);
			}
		}
	}

	private void OnClientEnergyProgressNetRepNotify(VersionList<FEnergyProgressNetRepInfo> oldValue, VersionList<FEnergyProgressNetRepInfo> newValue)
	{
		if (newValue.Count > 0)
		{
			EnergyProgressUtil.ClientReceiveEnergyProgressNetData(AttachedWorld, AttachedEntity.ID, newValue);
		}
	}

	private void OnServerEnergyProgressNetRepNotify(VersionList<FEnergyProgressNetRepInfo> oldValue, VersionList<FEnergyProgressNetRepInfo> newValue)
	{
		if (newValue.Count > 0)
		{
			EnergyProgressUtil.ServerReceiveEnergyProgressNetData(AttachedWorld, AttachedEntity.ID, newValue);
		}
	}

	public void OnTransitionCharacterEnter(World world)
	{
		if (world.IsRunningDedicatedServer() || world.IsStandalone)
		{
			AbilityUtils.TryTriggerAbilitySlot(world, AttachedEntity.ID, EAbilitySlotType.EntityEnterStage);
		}
	}

	private void InitializeRoleSetupParam_Client()
	{
		PawnSetupParamComponent component = AttachedEntity.GetComponent<PawnSetupParamComponent>();
		if (component == null)
		{
			Log.Error($"[CombatActorMonster] entity {AttachedEntity.ID} not found PawnSetupParamComponent");
			return;
		}
		foreach (PawnPassiveSetupParam setupPassive in component.SetupPassiveList)
		{
			PassiveSkillUtils.AddPassiveSkill_ClientEntitySetup(AttachedWorld, setupPassive);
		}
		foreach (PawnPassiveTriggerSetupParam setupPassiveTrigger in component.SetupPassiveTriggerList)
		{
			PassiveSkillUtils.TriggerPassiveSkill_ClientEntitySetup(AttachedWorld, setupPassiveTrigger);
		}
		component.SetupPassiveList.Clear();
		component.SetupPassiveTriggerList.Clear();
		foreach (PawnAbilitySetupParam setupAbility in component.SetupAbilityList)
		{
			AbilityUtils.AddAbilityToEntity_ClientEntitySetup(AttachedWorld, setupAbility);
		}
		component.SetupAbilityList.Clear();
	}
}
