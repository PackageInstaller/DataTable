#define LOG_WARNING
#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using System.Linq;
using CSnap.Core;
using CSnap.Math;
using CustomGamePlay.MessageService;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

public class CombatActorPlayer : CombatActor, ITeamAgentGetter
{
	private static float3 hideRoleAtPos = new float3(100f, 100f, 100f);

	private uint globleKillNum;

	private static int[] localTags = new int[1] { 1002 };

	private const int GROUP_ID_OFFSET = 1;

	public override bool IsAutonomousEntity()
	{
		if (AttachedWorld.IsStandalone)
		{
			EntityReplicationDataComponent component = AttachedEntity.GetComponent<EntityReplicationDataComponent, Game>();
			bool flag = component.BelongedPlayerId == GlobalDatastore.LocalPlayerId;
			if (!flag)
			{
				Log.Warning($"[IsAutonomousEntity]:IsStandalone,replicationComp.BelongedPlayerId {component.BelongedPlayerId} !=  GlobalDatastore.LocalPlayerId:{GlobalDatastore.LocalPlayerId}");
			}
			return flag;
		}
		return base.IsAutonomousEntity();
	}

	private void DoClientSwitchRolePawn(uint oldEntityID, uint newEntityID)
	{
		Log.Publish($"[Role Entity] DoClientSwitchRolePawn start oldEntityID:{oldEntityID}  newEntityID:{newEntityID} ");
		Entity andUpdateEntity = GetAndUpdateEntity(oldEntityID, isNewEntity: false);
		Entity andUpdateEntity2 = GetAndUpdateEntity(newEntityID, isNewEntity: true);
		AttachedWorld.GetService<IMessageSystem>("MessageService").DoBroadCast(5002u, oldEntityID, newEntityID, false);
		if (andUpdateEntity != null && andUpdateEntity2 != null)
		{
			CopyTransformData_Common(andUpdateEntity, andUpdateEntity2, isServer: false);
		}
		if (IsAutonomousEntity())
		{
			if (andUpdateEntity != null)
			{
				ResetRoleEntityMovement_Common(andUpdateEntity);
				andUpdateEntity.RemoveTags(localTags);
				if (andUpdateEntity.GetComponent<BaseCombatActorComponent>()?.BaseCombatActor is CombatActorRole combatActorRole)
				{
					combatActorRole.ResetPlayerInputComponent();
				}
				ResetWeaponEffect(AttachedWorld, andUpdateEntity);
				ResetWeaponAdditiveState_Common(AttachedWorld, andUpdateEntity);
			}
			if (andUpdateEntity2 != null)
			{
				if (!andUpdateEntity2.HasTags(localTags))
				{
					andUpdateEntity2.AddTags(localTags);
				}
				CameraUtil.SetCameraOwnerEntity(AttachedWorld, newEntityID);
			}
			FastToolComponent singletonComponent = AttachedWorld.GetSingletonComponent<FastToolComponent>();
			if (singletonComponent.LocalRoleEntityId != newEntityID)
			{
				singletonComponent.LocalRoleEntityId = newEntityID;
				AttachedWorld.GetSingletonEntity().ModifyComponent<FastToolComponent>(1);
			}
			AttachedWorld.GetService<IMessageSystem>("MessageService").DoBroadCast(5001u, oldEntityID, newEntityID, false);
			Log.Publish($"[Role Entity] DoClientSwitchRolePawn success. oldEntityID:{oldEntityID}  newEntityID:{newEntityID},fastToolComp.LocalRoleEntityId:{singletonComponent.LocalRoleEntityId} ");
		}
		else
		{
			Log.Warning($"[Role Entity] DoClientSwitchRolePawn fail Not IsAutonomousEntity. oldEntityID:{oldEntityID}  newEntityID:{newEntityID} ");
		}
		(andUpdateEntity2.GetComponent<BaseCombatActorComponent, Game>().BaseCombatActor as CombatActorRole)?.OnTransitionCharacterEnter(AttachedWorld);
		Entity currentWeaponEntity = PawnUtil.GetCurrentWeaponEntity(andUpdateEntity, AttachedWorld);
		if (currentWeaponEntity != null)
		{
			WeaponManagerUtil.SwitchWeaponState(AttachedWorld, currentWeaponEntity, EWeaponMainStateType.WS_Active, andUpdateEntity);
		}
	}

	public bool SwitchRolePawnController(uint roleId)
	{
		return false;
	}

	public bool ServerProcessSwitchRolePawn(uint roleId)
	{
		if (roleId == 0)
		{
			Log.Error("[Role Entity]  ServerProcessSwitchRolePawn SetRole id: " + roleId);
			return false;
		}
		PlayerCurrentRoleComponent component = AttachedEntity.GetComponent<PlayerCurrentRoleComponent, Game>();
		if (component.CurrentRoleEntityId == 0)
		{
			Log.Error("[Role Entity] SwitchRolePawn error, not CurrentRoleEntityId");
			return false;
		}
		if (SwitchExistingRole(roleId, component))
		{
			return true;
		}
		bool flag = CreateAndSwitchNewRole(roleId, component);
		if (flag)
		{
			PlayerPermanentStaticsDetail playerPermanentStaticsDetail = AttachedWorld.GetSingletonComponent<GameStaticsDetailComponent>().TryGetPlayerPermanentStaticsDetail(AttachedEntity.ID, create: true);
			if (playerPermanentStaticsDetail != null)
			{
				playerPermanentStaticsDetail.CurrentRoleId = roleId;
			}
		}
		return flag;
	}

	private void DoServerSwitchRolePawnImpl(Entity oldEntity, Entity newEntity)
	{
		if (oldEntity.ID == newEntity.ID)
		{
			Log.Error("[Role Entity] DoServerSwitchRolePawn Fail,切换角色时，新老ID一样");
		}
		else if (AttachedWorld.IsRunningDedicatedServer() || AttachedWorld.IsStandalone)
		{
			PlayerCurrentRoleComponent component = AttachedEntity.GetComponent<PlayerCurrentRoleComponent, Game>();
			if (AttachedWorld.IsStandalone)
			{
				component.SetAndSimulateOnRepCurrentRoleEntityId(AttachedWorld, newEntity.ID);
			}
			else
			{
				component.CurrentRoleEntityId = newEntity.ID;
			}
			PawnUtil.ChangeModelState(AttachedWorld, oldEntity, 0);
			ResetRoleEntityMovement_Common(oldEntity);
			ResetWeaponAdditiveState_Common(AttachedWorld, oldEntity);
			GetAndUpdateEntity(newEntity, oldEntity);
			SetVisualOnChangeRole_Server(oldEntity, newEntity);
			SetAISourceOnChangeRole_Server(oldEntity, newEntity);
			SetBDWhenChangeRole_Server(oldEntity, newEntity);
			SetStateWhenChangeRole_Server(oldEntity, newEntity);
			SendGameRoleEvent_Server(oldEntity, newEntity);
			Log.Publish($"[Role Entity] DoServerSwitchRolePawn success. oldEntityID:{oldEntity?.ID}  newEntityID:{newEntity?.ID} ");
			Entity currentWeaponEntity = PawnUtil.GetCurrentWeaponEntity(oldEntity, AttachedWorld);
			if (currentWeaponEntity != null)
			{
				WeaponManagerUtil.SwitchWeaponState(AttachedWorld, currentWeaponEntity, EWeaponMainStateType.WS_Active, oldEntity);
			}
		}
	}

	private void SendGameRoleEvent_Server(Entity oldEntity, Entity newEntity)
	{
		SwitchRoleCommandArgs oneObject = CommonObjectPool.Instance().GetOneObject<SwitchRoleCommandArgs>();
		oneObject.Init(newEntity.ID);
		PassiveSkillUtils.DoCommand(AttachedWorld, oldEntity.ID, newEntity.ID, CommandID.ESwitchRole, oneObject);
		GameRoleEvent oneObject2 = CommonObjectPool.Instance().GetOneObject<GameRoleEvent>();
		oneObject2.OldEntityId = oldEntity.ID;
		oneObject2.NewEntityId = newEntity.ID;
		oneObject2.isChangeRoleEvent = true;
		oneObject2.CurrentChangeRoleTime = AttachedWorld.CommandFrameTime;
		GameStatisEventUtil.AddEvent(AttachedWorld, oneObject2);
	}

	private void SetAISourceOnChangeRole_Server(Entity oldEntity, Entity newEntity)
	{
		CombatActorRole obj = newEntity.GetComponent<BaseCombatActorComponent, Game>().BaseCombatActor as CombatActorRole;
		obj.InitAsAIPerceptionSource();
		obj.OnTransitionCharacterEnter(AttachedWorld);
		(oldEntity.GetComponent<BaseCombatActorComponent, Game>().BaseCombatActor as CombatActorRole).RemoveAIPerceptionSource();
		AttachedWorld.GetSingletonComponent<AIPerceptionSingletonComponent>().ReplaceSourceSense(oldEntity.ID, newEntity.ID);
	}

	private void SetStateWhenChangeRole_Server(Entity oldEntity, Entity newEntity)
	{
		float finalPropertyValue = GamePlayStaticUtils.GetFinalPropertyValue(AttachedWorld, oldEntity.ID, EPropertyEnum.Health);
		GamePlayStaticUtils.OverridePropertyNoCommand(AttachedWorld, newEntity.ID, EPropertyEnum.Health, finalPropertyValue);
		float finalPropertyValue2 = GamePlayStaticUtils.GetFinalPropertyValue(AttachedWorld, oldEntity.ID, EPropertyEnum.Armor);
		GamePlayStaticUtils.OverridePropertyNoCommand(AttachedWorld, newEntity.ID, EPropertyEnum.Armor, finalPropertyValue2);
		PassiveSkillComponent component = oldEntity.GetComponent<PassiveSkillComponent>();
		PassiveSkillComponent newEntityPassiveSkillComponent = newEntity.GetComponent<PassiveSkillComponent>();
		Dictionary<int, PassiveSkillBase> dictionary = component.PassiveSkillComp.AllSkillDic.Where((KeyValuePair<int, PassiveSkillBase> kvp) => !newEntityPassiveSkillComponent.PassiveSkillComp.AllSkillDic.ContainsKey(kvp.Key)).ToDictionary((KeyValuePair<int, PassiveSkillBase> kvp) => kvp.Key, (KeyValuePair<int, PassiveSkillBase> kvp) => kvp.Value);
		TbPassiveSkill tbPassiveSkill = AttachedWorld.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbPassiveSkill;
		foreach (KeyValuePair<int, PassiveSkillBase> item in dictionary)
		{
			int id = item.Value.GetCfg().Id;
			Entity entity = AttachedWorld.GetEntity(item.Value.GetCasterId());
			if (entity == null)
			{
				Log.Publish("[SetStateWhenChangeRole]:casterEntity is null :" + item.Value.GetCfg().Id);
				continue;
			}
			PassiveSkill passiveSkill = tbPassiveSkill.Get(id);
			if (passiveSkill != null && !passiveSkill.ApplyScopeAavtar)
			{
				PassiveSkillFromParams fromParams = PassiveSkillFromParams.Default();
				fromParams.targetEntity = newEntity;
				fromParams.casterEntity = entity;
				fromParams.skillId = item.Value.GetCfg().Id;
				PassiveSkillUtils.AddPassiveSkill(AttachedWorld, fromParams);
				Log.Publish("[SetStateWhenChangeRole]:AddPassiveSkillGroup id :" + item.Value.GetCfg().Id);
			}
		}
		NotifyPassiveSkillSwitchRole(oldEntity, newEntity);
	}

	private void NotifyPassiveSkillSwitchRole(Entity oldEntity, Entity newEntity)
	{
		PassiveSkillComponent component = oldEntity.GetComponent<PassiveSkillComponent>();
		if (component != null)
		{
			for (int i = 0; i < component.PassiveSkillComp.AllSkillList.Count; i++)
			{
				component.PassiveSkillComp.AllSkillList[i].OnRoleEnterStage();
			}
		}
		PassiveSkillComponent component2 = newEntity.GetComponent<PassiveSkillComponent>();
		if (component2 != null)
		{
			for (int j = 0; j < component2.PassiveSkillComp.AllSkillList.Count; j++)
			{
				component2.PassiveSkillComp.AllSkillList[j].OnRoleExitStage();
			}
		}
	}

	private void SetVisualOnChangeRole_Server(Entity oldEntity, Entity newEntity)
	{
		oldEntity.GetComponent<RoleAvatarStateComponent, Game>().visualState = 0;
		if (oldEntity.GetEntityActor<IEntityActor>() is ITransformView transformView)
		{
			transformView.SetVisual(value: false);
		}
		oldEntity.ModifyComponent<RoleAvatarStateComponent, Game>(1);
		newEntity.GetComponent<RoleAvatarStateComponent, Game>().visualState = 1;
		if (newEntity.GetEntityActor<IEntityActor>() is ITransformView transformView2)
		{
			transformView2.SetVisual(value: true);
		}
	}

	[Obsolete]
	private void SetBDWhenChangeRole_Server(Entity oldEntity, Entity newEntity)
	{
	}

	private bool CreateAndSwitchNewRole(uint roleId, PlayerCurrentRoleComponent currentRoleComp)
	{
		VersionList<RoleInfo> roleDatas = AttachedEntity.GetComponent<PlayerRoleConfigComponent, Game>().RoleDatas;
		int num = FindRoleIndex(roleId, roleDatas);
		if (num < 0)
		{
			Log.Error("[Role Entity] SwitchRolePawn error, not find roleId: " + roleId);
			return false;
		}
		PlayerIdComponent component = AttachedEntity.GetComponent<PlayerIdComponent, Game>();
		Entity entity = AttachedWorld.GetEntity(currentRoleComp.CurrentRoleEntityId);
		TransformPositionComponent component2 = entity.GetComponent<TransformPositionComponent, Game>();
		TransformRotationComponent component3 = entity.GetComponent<TransformRotationComponent, Game>();
		entity.GetComponent<PlayerAimViewComponent, Game>();
		PlayerPropertyAvartarComponent component4 = AttachedEntity.GetComponent<PlayerPropertyAvartarComponent, Game>();
		RoleInfo roleInfo = roleDatas.get_Item(num);
		if (EntitySpawnUtil.SpawnRoleEntity(AttachedWorld, roleInfo, AttachedEntity.ID, component4.GroupId, component.PlayerId, component2.LogicPosition, component3.LogicRotation, component3.LogicRotation, isShow: true, out Entity roleEntity))
		{
			Log.Publish($"[Role Entity] SwitchRolePawn for roleID:{roleId} ");
			PlayerRoleComponent component5 = AttachedEntity.GetComponent<PlayerRoleComponent, Game>();
			if (num >= component5.RoleEntityIds.Count)
			{
				component5.RoleEntityIds.Add(roleEntity.ID);
				AttachedEntity.GetComponent<PlayerBDDataComponent, Game>().RoleBDGrooveList.Add(0);
			}
			else
			{
				component5.RoleEntityIds.set_Item(num, roleEntity.ID);
			}
			DoServerSwitchRolePawnImpl(entity, roleEntity);
			return true;
		}
		return false;
	}

	private bool SwitchExistingRole(uint newRoleId, PlayerCurrentRoleComponent currentRoleComp)
	{
		Entity entity = AttachedWorld.GetEntity(currentRoleComp.CurrentRoleEntityId);
		foreach (uint roleEntityId in AttachedEntity.GetComponent<PlayerRoleComponent, Game>().RoleEntityIds)
		{
			Entity entity2 = AttachedWorld.GetEntity(roleEntityId);
			if (entity2 != null && entity2.GetComponent<RoleAvatarInfoComponent, Game>().m_PlayerRoleId == newRoleId)
			{
				CopyTransformData_Common(entity, entity2, isServer: true);
				DoServerSwitchRolePawnImpl(entity, entity2);
				return true;
			}
		}
		if (!GameModeUtils.IsFiringRangeMode(AttachedWorld))
		{
			Log.Error($"[Role Entity] DoServerSwitchRolePawn SwitchExistingRole ,newRoleId:{newRoleId} fail because not Exist");
		}
		return false;
	}

	private void ResetRoleEntityMovement_Common(Entity entity)
	{
		MovementFSMComponent component = entity.GetComponent<MovementFSMComponent, Game>();
		if (component != null)
		{
			component.CustomFSM.RequestStateChange(0, forceInstantly: true);
			component.MoveState = EMoveState.Idle;
		}
		entity.GetComponent<VelocityComponent, Game>()?.OnReset();
		entity.GetComponent<AdditiveMovementComponent, Game>()?.OnReset();
		entity.GetComponent<SpecialMoveComponent, Game>()?.OnReset();
	}

	private void ResetWeaponEffect(World world, Entity oldRoleEntity)
	{
		if (oldRoleEntity == null)
		{
			return;
		}
		PlayerCurrentWeaponComponent component = oldRoleEntity.GetComponent<PlayerCurrentWeaponComponent, Game>();
		if (component != null)
		{
			uint currentWeaponEntityId = component.CurrentWeaponEntityId;
			Entity entity = world.GetEntity(currentWeaponEntityId);
			if (entity != null)
			{
				entity.GetEntityActor<IWeaponActor>()?.StopPersistEffect();
			}
		}
	}

	private void ResetWeaponAdditiveState_Common(World world, Entity oldRoleEntity)
	{
		WeaponResetUtil.ResetWeaponAdditiveState(world, oldRoleEntity);
	}

	private void CopyTransformData_Common(Entity oldRoleEntity, Entity newRoleEntity, bool isServer)
	{
		TransformPositionComponent component = oldRoleEntity.GetComponent<TransformPositionComponent, Game>();
		TransformRotationComponent component2 = oldRoleEntity.GetComponent<TransformRotationComponent, Game>();
		PlayerAimViewComponent component3 = oldRoleEntity.GetComponent<PlayerAimViewComponent, Game>();
		SpecialMoveComponent component4 = oldRoleEntity.GetComponent<SpecialMoveComponent, Game>();
		VelocityComponent component5 = oldRoleEntity.GetComponent<VelocityComponent, Game>();
		MovementFSMComponent component6 = oldRoleEntity.GetComponent<MovementFSMComponent, Game>();
		TransformPositionComponent component7 = newRoleEntity.GetComponent<TransformPositionComponent, Game>();
		TransformRotationComponent component8 = newRoleEntity.GetComponent<TransformRotationComponent, Game>();
		PlayerAimViewComponent component9 = newRoleEntity.GetComponent<PlayerAimViewComponent, Game>();
		SpecialMoveComponent component10 = newRoleEntity.GetComponent<SpecialMoveComponent, Game>();
		VelocityComponent component11 = newRoleEntity.GetComponent<VelocityComponent, Game>();
		MovementFSMComponent component12 = newRoleEntity.GetComponent<MovementFSMComponent, Game>();
		component12.CurrentState = component6.CurrentState;
		component12.SubMoveState = component6.SubMoveState;
		if (component6.AirState != EAirState.Suspend)
		{
			component12.AirState = component6.AirState;
			component12.LastAirState = component6.LastAirState;
		}
		else
		{
			EAirState lastAirState = (component12.AirState = ((!component5.IsGrounded) ? EAirState.Falling : EAirState.Grounded));
			component12.LastAirState = lastAirState;
		}
		CarriedByComponent component13 = oldRoleEntity.GetComponent<CarriedByComponent, Game>();
		if (component13 != null && component13.CarrierEntityID != 0)
		{
			Entity entity = AttachedWorld.GetEntity(component13.CarrierEntityID);
			if (entity != null)
			{
				DriftCarrierComponent component14 = entity.GetComponent<DriftCarrierComponent, Game>();
				if (component14 != null)
				{
					MoveUtil.RemoveCarryingEntity(AttachedWorld, entity.ID, component14, oldRoleEntity.ID);
				}
			}
		}
		IEntityActor entityActor = newRoleEntity.GetEntityActor<IEntityActor>();
		IEntityActor entityActor2 = oldRoleEntity.GetEntityActor<IEntityActor>();
		if (entityActor2 is ITransformView transformView)
		{
			transformView.SetVisual(value: false);
		}
		float3 logicPosition = component.LogicPosition;
		float3 logicPosition2 = component7.LogicPosition;
		if (isServer)
		{
			if (newRoleEntity.GetComponent<BaseCombatActorComponent, Game>().BaseCombatActor is CombatActorRole combatActorRole)
			{
				combatActorRole.ForceSetPositionAndRotation(logicPosition, component2.LogicRotation);
			}
			(oldRoleEntity.GetComponent<BaseCombatActorComponent, Game>().BaseCombatActor as CombatActorRole).ForceSetPositionAndRotation(hideRoleAtPos, component2.LogicRotation);
		}
		component9.LogicAimRotation = component3.LogicAimRotation;
		component9.RelativeCameraAimPoint = component3.RelativeCameraAimPoint;
		component9.KeepAimAt = component3.KeepAimAt;
		component9.KeepAimPoint = component3.KeepAimPoint;
		component9.CameraAimRotation = component3.CameraAimRotation;
		component9.RotationMode = component3.RotationMode;
		newRoleEntity.ModifyComponent<PlayerAimViewComponent, Game>(1);
		component10.IsGallop = component4.IsGallop;
		component10.IsLAutoDash = component4.IsLAutoDash;
		component10.IsRAutoDash = component4.IsRAutoDash;
		component10.IsAutoRunning = component4.IsAutoRunning;
		component10.IsAutoRun = component4.IsAutoRun;
		newRoleEntity.ModifyComponent<SpecialMoveComponent, Game>(1);
		component11.IsGrounded = component5.IsGrounded;
		newRoleEntity.ModifyComponent<VelocityComponent, Game>(1);
		if (entityActor is IKinematicCharacterControllerProxy kinematicCharacterControllerProxy && entityActor2 is IKinematicCharacterControllerProxy kinematicCharacterControllerProxy2)
		{
			object kinematicCharacterMotorState = kinematicCharacterControllerProxy2.GetKinematicCharacterMotorState();
			if (kinematicCharacterMotorState != null)
			{
				kinematicCharacterControllerProxy.ApplyState(kinematicCharacterMotorState);
			}
		}
		if (entityActor is ITransformView transformView2)
		{
			transformView2.SetAvatarPosition(component7.LogicPosition);
			transformView2.SetAvatarRotation(quaternion.Euler(math.radians(component8.LogicRotation)));
			transformView2.SetPosition(component7.LogicPosition);
		}
		Log.Publish($"[Role Entity][SpawnPos]:SwitchRolePawn CopyTransformData from {oldRoleEntity.ID} to {newRoleEntity.ID},switchRoleBeforeAtPos:{logicPosition2},switchRoleAfterAtPos:{logicPosition}");
	}

	private Entity GetAndUpdateEntity(uint entityID, bool isNewEntity)
	{
		if (entityID == 0)
		{
			return null;
		}
		Entity entity = AttachedWorld.GetEntity(entityID);
		if (entity != null)
		{
			if (isNewEntity)
			{
				entity.AddTag(46);
				entity.AddTag(36);
			}
			else
			{
				entity.RemoveTag(46);
				entity.RemoveTag(36);
			}
		}
		return entity;
	}

	private void GetAndUpdateEntity(Entity newRoleEntity, Entity oldRoleEntity)
	{
		if (newRoleEntity != null)
		{
			newRoleEntity.AddTag(46);
			newRoleEntity.AddTag(36);
		}
		if (oldRoleEntity != null)
		{
			oldRoleEntity.RemoveTag(46);
			oldRoleEntity.RemoveTag(36);
		}
	}

	private int FindRoleIndex(uint roleId, List<RoleInfo> roleDatas)
	{
		for (int i = 0; i < roleDatas.Count; i++)
		{
			if (roleDatas[i].RoleId == roleId)
			{
				return i;
			}
		}
		return -1;
	}

	public bool PrepareRoleInfo(uint roleId)
	{
		PlayerRoleConfigComponent component = AttachedEntity.GetComponent<PlayerRoleConfigComponent, Game>();
		VersionList<RoleInfo> roleDatas = component.RoleDatas;
		if (FindRoleIndex(roleId, roleDatas) < 0)
		{
			if (AttachedWorld.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbRoleBase.Get((int)roleId) == null)
			{
				Log.Error($"[SwitchRole]Can't find {roleId} on roleBaseTable");
				return false;
			}
			RoleInfo oneObject = CommonObjectPool.Instance().GetOneObject<RoleInfo>();
			oneObject.Level = 0;
			oneObject.RoleId = roleId;
			component.RoleDatas.Add(oneObject);
		}
		return true;
	}

	public CombatActorPlayer(World pWorld, Entity attachedEntity)
		: base(pWorld, attachedEntity)
	{
	}

	public override void OnInitialize(params object[] args)
	{
		base.OnInitialize(args);
		if (AttachedWorld.IsRunningClient())
		{
			AttachedEntity.GetComponent<PlayerCurrentRoleComponent, Game>().OnRep_CurrentRoleEntityId.AddOnRepListener(DoClientSwitchRolePawn);
		}
		if (!AttachedWorld.IsRunningDedicatedServer())
		{
			return;
		}
		UpdateTeamStatistics();
		RegisterBattleStateChangeEvent();
		uint num = AttachedEntity.GetComponent<PlayerPropertyAvartarComponent, Game>()?.GroupId ?? 0;
		uint battleId = AttachedWorld.GetSingletonComponent<NetworkBridge>().BattleId;
		List<TrackRoleBaseData> list = new List<TrackRoleBaseData>();
		foreach (RoleInfo roleData in AttachedEntity.GetComponent<PlayerRoleConfigComponent, Game>().RoleDatas)
		{
			TrackRoleBaseData item = new TrackRoleBaseData
			{
				RoleId = roleData.RoleId,
				Level = roleData.Level,
				RoleSkinID = roleData.RoleSkinID,
				WeaponSkin = ((roleData.WeaponSkin.Count > 0) ? roleData.WeaponSkin.get_Item(0).id : 0)
			};
			list.Add(item);
		}
		AttachedWorld.GetSingletonComponent<GameStaticsDetailComponent>().RegisterPlayerStatisDetail(AttachedEntity.ID, new PlayerStatisDetail());
		EGameMode gameMode = LevelUtils.GetGameMode(AttachedWorld);
		if ((uint)(gameMode - 5001) <= 1u)
		{
			AttachedWorld.GetSingletonComponent<GameStaticsDetailComponent>().RegisterOccupyPlayerStaticsDetail(AttachedEntity.ID, new OccupyPlayerPermanentStaticsDetail());
		}
		else if (gameMode == EGameMode.GM_Payload)
		{
			AttachedWorld.GetSingletonComponent<GameStaticsDetailComponent>().RegisterPayloadPlayerStaticsDetail(AttachedEntity.ID, new PayloadPlayerPermanentStaticsDetail(AttachedEntity.ID));
		}
		uint playerId = AttachedEntity.GetComponent<PlayerIdComponent, Game>().PlayerId;
		AttachedWorld.GetSingletonComponent<GameStaticsDetailComponent>().RegisterPlayerPermanentStaticsDetail(AttachedEntity.ID, new PlayerPermanentStaticsDetail
		{
			PlayerId = playerId,
			IsBot = BotUtility.GetIsAiPlayer(AttachedWorld, AttachedEntity.ID),
			PlayerEntityId = AttachedEntity.ID,
			GroupId = battleId * 10 + num,
			TeamId = num,
			TrackRoleBaseData = list
		});
	}

	public override void OnShutDown()
	{
		globleKillNum = 0u;
		if (AttachedWorld.IsRunningClient())
		{
			AttachedEntity.GetComponent<PlayerCurrentRoleComponent, Game>().OnRep_CurrentRoleEntityId.RemoveOnRepListener(DoClientSwitchRolePawn);
			FastToolComponent singletonComponent = AttachedWorld.GetSingletonComponent<FastToolComponent>();
			if (singletonComponent.LocalPlayerEntityId == AttachedEntity.ID)
			{
				singletonComponent.LocalPlayerEntityId = 0u;
				AttachedWorld.GetSingletonEntity().ModifyComponent<FastToolComponent>(1);
			}
		}
		else if (AttachedWorld.IsRunningDedicatedServer())
		{
			(AttachedWorld?.GetService<IMessageSystem>("MessageService"))?.RemoveListenerCB<FOnPlayerBattleStateChange>(9007u, OnBattleStateChange);
			PlayerPropertyAvartarComponent component = AttachedEntity.GetComponent<PlayerPropertyAvartarComponent, Game>();
			GameStateComponent singletonComponent2 = AttachedWorld.GetSingletonComponent<GameStateComponent>();
			if (singletonComponent2 != null && IsValidGameMode(singletonComponent2.GameMode))
			{
				int num = (int)(component.GroupId - 1);
				if (IsBot())
				{
					if (num >= 0 && num < singletonComponent2.TeamBotList.Count)
					{
						singletonComponent2.TeamBotList.get_Item(num)--;
					}
				}
				else if (num >= 0 && num < singletonComponent2.TeamHumanList.Count)
				{
					singletonComponent2.TeamHumanList.get_Item(num)--;
				}
				uint playerId = AttachedEntity.GetComponent<PlayerIdComponent, Game>().PlayerId;
				for (int num2 = singletonComponent2.PlayerInfos.Count - 1; num2 >= 0; num2--)
				{
					if (singletonComponent2.PlayerInfos.get_Item(num2).PlayerID == playerId)
					{
						singletonComponent2.PlayerInfos.RemoveAt(num2);
					}
				}
				AttachedWorld.GetSingletonEntity().ModifyComponent<GameStateComponent, Singleton>(1);
			}
			DespawnRole();
		}
		base.OnShutDown();
	}

	private void RegisterBattleStateChangeEvent()
	{
		(AttachedWorld?.GetService<IMessageSystem>("MessageService"))?.AddListenerCB<FOnPlayerBattleStateChange>(9007u, OnBattleStateChange);
	}

	private void OnBattleStateChange(FOnPlayerBattleStateChange changeInfo)
	{
		if (changeInfo.PlayerID != AttachedEntity.ID)
		{
			return;
		}
		VersionList<uint> roleEntityIds = AttachedEntity.GetComponent<PlayerRoleComponent, Game>().RoleEntityIds;
		if (changeInfo.newState == EPlayerCombatState.InCombat)
		{
			for (int i = 0; i < roleEntityIds.Count; i++)
			{
				PassiveSkillUtils.DoCommand(AttachedWorld, roleEntityIds.get_Item(i), roleEntityIds.get_Item(i), CommandID.EEnterBattleState);
			}
		}
		else if (changeInfo.newState == EPlayerCombatState.OutOfCombat)
		{
			for (int j = 0; j < roleEntityIds.Count; j++)
			{
				PassiveSkillUtils.DoCommand(AttachedWorld, roleEntityIds.get_Item(j), roleEntityIds.get_Item(j), CommandID.EOutBattleState);
			}
		}
	}

	public void ClearRevengeTargetTag(World world)
	{
		AttachedEntity.RemoveTag(51);
	}

	public void MarkRevengeTarget(World world)
	{
		if (!AttachedEntity.HasTag(51))
		{
			AttachedEntity.AddTag(51);
		}
	}

	public void AttachRevengeTagToTarget()
	{
		LocalPlayerRevengeTargetComponent component = AttachedEntity.GetComponent<LocalPlayerRevengeTargetComponent, Game>();
		if (component != null && component.RevengeTargetID != 0)
		{
			bool flag = false;
			Entity entity = AttachedWorld.GetEntity(component.RevengeTargetID);
			if (entity != null && entity.GetComponent<BaseCombatActorComponent, Game>().BaseCombatActor is CombatActorPlayer combatActorPlayer && combatActorPlayer.IsAlive())
			{
				flag = true;
				component.MarkFrame = AttachedWorld.CommandFrame;
				combatActorPlayer.MarkRevengeTarget(AttachedWorld);
			}
			if (!flag)
			{
				component.OnReset();
			}
		}
	}

	public void DetachRevengeTagFromTarget()
	{
		LocalPlayerRevengeTargetComponent component = AttachedEntity.GetComponent<LocalPlayerRevengeTargetComponent, Game>();
		if (component != null && component.RevengeTargetID != 0)
		{
			Entity entity = AttachedWorld.GetEntity(component.RevengeTargetID);
			if (entity != null && entity.GetComponent<BaseCombatActorComponent, Game>().BaseCombatActor is CombatActorPlayer combatActorPlayer)
			{
				combatActorPlayer.ClearRevengeTargetTag(AttachedWorld);
			}
			component.OnReset();
		}
	}

	protected void DespawnRole()
	{
		if (AttachedEntity == null)
		{
			return;
		}
		foreach (uint roleEntityId in AttachedEntity.GetComponent<PlayerRoleComponent, Game>().RoleEntityIds)
		{
			Entity entity = AttachedWorld.GetEntity(roleEntityId);
			if (entity != null)
			{
				AttachedWorld.DestroyEntity(entity);
				Log.Publish($"[Role][InitRoleReactiveSystem] DespawnRole  roleEntityId {roleEntityId} PlayerEntitId:{AttachedEntity.ID}");
			}
		}
	}

	public bool IsAlive()
	{
		if (AttachedEntity == null)
		{
			return false;
		}
		PlayerCurrentRoleComponent component = AttachedEntity.GetComponent<PlayerCurrentRoleComponent, Game>();
		if (component == null)
		{
			return false;
		}
		Entity entity = AttachedWorld.GetEntity(component.CurrentRoleEntityId);
		if (entity != null)
		{
			return PawnUtil.IsAlive(entity);
		}
		return false;
	}

	public int GetPlayerSpottedCampOnEnity()
	{
		if (AttachedEntity == null)
		{
			return 0;
		}
		PlayerCurrentRoleComponent component = AttachedEntity.GetComponent<PlayerCurrentRoleComponent, Game>();
		if (component == null)
		{
			return 0;
		}
		return AttachedWorld.GetEntity(component.CurrentRoleEntityId)?.GetComponent<BlipPropertScouterComponent, Game>().SpottedFlag ?? 0;
	}

	public float3 GetPlayerPosition()
	{
		if (AttachedEntity == null)
		{
			return float3.zero;
		}
		PlayerCurrentRoleComponent component = AttachedEntity.GetComponent<PlayerCurrentRoleComponent, Game>();
		if (component == null)
		{
			return float3.zero;
		}
		return AttachedWorld.GetEntity(component.CurrentRoleEntityId)?.GetComponent<TransformPositionComponent, Game>().LogicPosition ?? AttachedEntity.GetComponent<TransformPositionComponent, Game>().LogicPosition;
	}

	public float3 GetPlayerRotation()
	{
		if (AttachedEntity == null)
		{
			return float3.zero;
		}
		PlayerCurrentRoleComponent component = AttachedEntity.GetComponent<PlayerCurrentRoleComponent, Game>();
		if (component == null)
		{
			return float3.zero;
		}
		Entity entity = AttachedWorld.GetEntity(component.CurrentRoleEntityId);
		return ((entity == null) ? AttachedEntity.GetComponent<TransformRotationComponent, Game>() : entity.GetComponent<TransformRotationComponent, Game>())?.LogicRotation ?? default(float3);
	}

	public bool GetRoleRepPropertyInfo(uint roleId, out VersionList<FRepPropertyInfo> propertyInfos)
	{
		propertyInfos = new VersionList<FRepPropertyInfo>();
		if (AttachedEntity == null)
		{
			return false;
		}
		PlayerRoleConfigComponent component = AttachedEntity.GetComponent<PlayerRoleConfigComponent, Game>();
		if (component == null)
		{
			return false;
		}
		foreach (RoleInfo roleData in component.RoleDatas)
		{
			if (roleData.RoleId == roleId)
			{
				propertyInfos.AddRange(roleData.Attrs);
				return true;
			}
		}
		return false;
	}

	public quaternion GetPlayerAimRotationQua()
	{
		if (AttachedEntity == null)
		{
			return quaternion.identity;
		}
		PlayerCurrentRoleComponent component = AttachedEntity.GetComponent<PlayerCurrentRoleComponent, Game>();
		if (component == null)
		{
			return quaternion.identity;
		}
		Entity entity = AttachedWorld.GetEntity(component.CurrentRoleEntityId);
		if (entity != null)
		{
			PlayerAimViewComponent component2 = entity.GetComponent<PlayerAimViewComponent, Game>();
			if (component2 != null)
			{
				return quaternion.Euler(math.radians(component2.LogicAimRotation));
			}
		}
		return quaternion.identity;
	}

	public Entity GetBattleRoleEntity()
	{
		PlayerCurrentRoleComponent component = AttachedEntity.GetComponent<PlayerCurrentRoleComponent, Game>();
		return AttachedWorld.GetEntity(component.CurrentRoleEntityId);
	}

	public void UpdateTeamStatistics()
	{
		GameStateComponent singletonComponent = AttachedWorld.GetSingletonComponent<GameStateComponent>();
		if (IsValidGameMode(singletonComponent.GameMode))
		{
			UpdatePlayerCount();
		}
		else
		{
			Log.Warning($"[Camp]: Team statistics not initialized. GameMode: {singletonComponent.GameMode}");
		}
	}

	private bool IsValidGameMode(EGameMode gameMode)
	{
		if (gameMode != EGameMode.GM_None)
		{
			return gameMode != EGameMode.GM_Max;
		}
		return false;
	}

	private void UpdatePlayerCount()
	{
		PlayerPropertyAvartarComponent component = AttachedEntity.GetComponent<PlayerPropertyAvartarComponent, Game>();
		GameStateComponent singletonComponent = AttachedWorld.GetSingletonComponent<GameStateComponent>();
		int teamIndex = (int)(component.GroupId - 1);
		if (IsBot())
		{
			UpdateTeamCount(singletonComponent.TeamBotList, teamIndex, "Bot");
		}
		else
		{
			UpdateTeamCount(singletonComponent.TeamHumanList, teamIndex, "Human");
		}
		uint playerId = AttachedEntity.GetComponent<PlayerIdComponent, Game>().PlayerId;
		AttachedWorld.GetSingletonComponent<GameStateComponent>().PlayerInfos.Add(new PlayerInfo
		{
			PlayerID = playerId,
			GroupId = component.GroupId
		});
		AttachedWorld.GetSingletonEntity().ModifyComponent<GameStateComponent, Singleton>(1);
		AttachedWorld.GetSingletonComponent<GameStaticsDetailComponent>().TryGetTeamStatisDetail(component.GroupId);
	}

	private bool IsBot()
	{
		return AttachedEntity.HasTag(35);
	}

	private void UpdateTeamCount(List<int> teamList, int teamIndex, string playerType)
	{
		if (teamIndex < teamList.Count)
		{
			teamList[teamIndex]++;
		}
	}

	public uint GetTeamGroupID()
	{
		return AttachedEntity.GetComponent<PlayerPropertyAvartarComponent, Game>()?.GroupId ?? 0;
	}

	public ECamp GetCampEnum()
	{
		return ECamp.Player;
	}

	public void SetCampEnum(ECamp value)
	{
	}
}
