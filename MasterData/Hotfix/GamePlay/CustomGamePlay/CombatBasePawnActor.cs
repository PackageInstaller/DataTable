#define LOG_WARNING
#define LOG_PUBLISH
using System;
using CSnap.Core;
using CSnap.HFSM;
using CSnap.Math;
using CustomGamePlay.MessageService;
using Entitas;
using UnityEngine;
using cfg.common;

namespace CustomGamePlay;

public abstract class CombatBasePawnActor : CombatActor, ICombatMovable
{
	private MovementConfigBase[] _moveConfigArray = new MovementConfigBase[15];

	private MovementConfigBase[] _additiveMoveConfigArray = new MovementConfigBase[4];

	public PawnMoveConfigs PawnMoveConfigs;

	private MovementFSMComponent _movementFsmComponent;

	private AdditiveMovementFSMComponent _additiveMovementFsmComponent;

	public CombatBasePawnActor(World world, Entity attachEntity)
		: base(world, attachEntity)
	{
	}

	public override void OnInitialize(params object[] args)
	{
		OnBeforeInitialize(args);
		base.OnInitialize(args);
		if (PawnUtil.IsRolePawn(AttachedEntity))
		{
			InitRoleMoveConfigs();
		}
		if (PawnMoveConfigs != null)
		{
			InitMovementConfig(PawnMoveConfigs);
			InitAdditiveMovement(PawnMoveConfigs);
		}
		if (AttachedWorld.IsRunningDedicatedServer() || AttachedWorld.IsStandalone)
		{
			AttachedWorld.GetService<IMessageSystem>("MessageService").AddListenerCB<PassiveSkillRemoveMsgArgs>(9008u, OnEntityPassiveRemove);
			AttachedWorld.GetService<IMessageSystem>("MessageService").AddListenerCB<PassiveSkillAddMsgArgs>(9013u, OnEntityPassiveAdd);
			AttachedWorld.GetService<IMessageSystem>("MessageService").AddListenerCB<PassiveSkillTriggerMsgArgs>(9012u, OnEntityPassiveTrigger);
		}
	}

	public virtual void OnBeforeInitialize(params object[] args)
	{
	}

	public override void OnShutDown()
	{
		AttachedWorld.IsRunningClient();
		base.OnShutDown();
		if (_movementFsmComponent != null)
		{
			_movementFsmComponent.OnRep_CurrentState.RemoveOnRepListener(OnRepMovementFsmStateChanged);
		}
		_movementFsmComponent = null;
		Array.Clear(_moveConfigArray, 0, _moveConfigArray.Length);
		if (_additiveMovementFsmComponent != null)
		{
			_additiveMovementFsmComponent.OnRep_CurrentState.RemoveOnRepListener(OnRepAdditiveMovementFsmStateChanged);
			_additiveMovementFsmComponent.configInit = false;
			_additiveMovementFsmComponent.isInit = false;
		}
		Array.Clear(_additiveMoveConfigArray, 0, _additiveMoveConfigArray.Length);
		_additiveMovementFsmComponent = null;
		AttachedEntity = null;
		if (AttachedWorld.IsRunningDedicatedServer() || AttachedWorld.IsStandalone)
		{
			AttachedWorld.GetService<IMessageSystem>("MessageService").RemoveListenerCB<PassiveSkillRemoveMsgArgs>(9008u, OnEntityPassiveRemove);
			AttachedWorld.GetService<IMessageSystem>("MessageService").RemoveListenerCB<PassiveSkillAddMsgArgs>(9013u, OnEntityPassiveAdd);
			AttachedWorld.GetService<IMessageSystem>("MessageService").RemoveListenerCB<PassiveSkillTriggerMsgArgs>(9012u, OnEntityPassiveTrigger);
		}
	}

	public override float3 GetLogicPos()
	{
		return (AttachedEntity?.GetComponent<TransformPositionComponent, Game>())?.LogicPosition ?? float3.zero;
	}

	public override quaternion GetLogicRotation()
	{
		TransformRotationComponent transformRotationComponent = AttachedEntity?.GetComponent<TransformRotationComponent, Game>();
		if (transformRotationComponent == null)
		{
			return quaternion.identity;
		}
		return quaternion.Euler(math.radians(transformRotationComponent.LogicRotation));
	}

	public override float3 GetLogicForwardVector()
	{
		TransformRotationComponent transformRotationComponent = AttachedEntity?.GetComponent<TransformRotationComponent, Game>();
		if (transformRotationComponent == null)
		{
			return float3.forward;
		}
		return math.mul(quaternion.Euler(math.radians(transformRotationComponent.LogicRotation)), float3.forward);
	}

	public override float3 GetLogicUpVector()
	{
		TransformRotationComponent transformRotationComponent = AttachedEntity?.GetComponent<TransformRotationComponent, Game>();
		if (transformRotationComponent == null)
		{
			return float3.up;
		}
		return math.mul(quaternion.Euler(math.radians(transformRotationComponent.LogicRotation)), float3.up);
	}

	public virtual bool CanBeForceMoved()
	{
		return !GamePlayStaticUtils.IsInStatusEffect(AttachedWorld, AttachedEntity.ID, EStatusEffectType.ImmuneMove);
	}

	public virtual bool ChangeMoveState(EMoveState newMoveState)
	{
		if (GetMoveConfigByState(newMoveState) != null)
		{
			_movementFsmComponent.CustomFSM.RequestStateChange((byte)newMoveState, forceInstantly: true);
			return true;
		}
		Log.Warning($"[ICombatMovable] entity:{AttachedEntity.ID} not found moveState:{newMoveState}");
		return false;
	}

	public virtual bool ChangeMoveState(EAdditiveMoveState newMoveState)
	{
		if (GetMoveConfigByState(newMoveState) != null)
		{
			_additiveMovementFsmComponent.CustomFSM.RequestStateChange((byte)newMoveState, forceInstantly: true);
			return true;
		}
		Log.Warning($"[ICombatMovable] entity:{AttachedEntity.ID} not found AdditiveMoveState:{newMoveState}");
		return false;
	}

	public void ChangeMoveState(MovementConfigBase movementConfigBase)
	{
		if (movementConfigBase.isAdditiveMove)
		{
			SetAdditiveMoveStateMovementConfig(movementConfigBase);
			ChangeMoveState((EAdditiveMoveState)movementConfigBase.eMoveState);
		}
		else
		{
			SetMoveStateMovementConfig(movementConfigBase);
			ChangeMoveState((EMoveState)movementConfigBase.eMoveState);
		}
	}

	public void AddMoveState(MovementConfigBase movementConfigBase, bool IsAutonomous)
	{
		if (!movementConfigBase.isAdditiveMove)
		{
			AddNormalMoveState(_movementFsmComponent, movementConfigBase, IsAutonomous, _moveConfigArray);
		}
		else
		{
			AddAdditiveMoveState(_additiveMovementFsmComponent, movementConfigBase, IsAutonomous, _additiveMoveConfigArray);
		}
	}

	public MovementConfigBase GetMoveConfigByState(EAdditiveMoveState targetState)
	{
		return _additiveMoveConfigArray[(uint)targetState];
	}

	public MovementConfigBase GetMoveConfigByState(EMoveState targetState)
	{
		return _moveConfigArray[(uint)targetState];
	}

	public void InitRoleMoveConfigs()
	{
		if (AttachedEntity == null || AttachedWorld == null)
		{
			Log.Error($"world is null || entity is null {this} ");
			return;
		}
		RoleAvatarInfoComponent component = AttachedEntity.GetComponent<RoleAvatarInfoComponent, Game>();
		if (component == null)
		{
			Log.Error($"entity {AttachedEntity.ID} 没有roleAvatarInfoComp");
			return;
		}
		int playerRoleId = (int)component.m_PlayerRoleId;
		IPbConfigService service = AttachedWorld.GetService<IPbConfigService>(EServiceType.PbConfig);
		if (service == null)
		{
			Log.Error($"CombatActor {playerRoleId} Try Get pbConfigService failed");
			return;
		}
		RoleBaseConfig roleBaseConfig = service.GetTables().TbRoleBase.Get(playerRoleId);
		if (roleBaseConfig == null)
		{
			Log.Error($"CombatActor {playerRoleId} roleBaseConfig is null");
			return;
		}
		int roleMoveConfigID = roleBaseConfig.RoleMoveConfigID;
		PawnMoveConfig pawnMoveConfig = service.GetTables().TbPawnMoveConfig.Get(roleMoveConfigID);
		if (pawnMoveConfig == null)
		{
			Log.Error($"CombatActor {playerRoleId} 没有移动配置");
			return;
		}
		string path = "";
		if (AttachedWorld.IsRunningClient())
		{
			path = pawnMoveConfig.ClientConfigName;
		}
		else if (AttachedWorld.IsRunningDedicatedServer())
		{
			path = pawnMoveConfig.ServerConfigPath;
		}
		PawnMoveConfigs moveConfigs = AttachedWorld.GetService<IUnityAsioService>(EServiceType.AsioService).LoadScriptObjectAsset<PawnMoveConfigs>(path);
		SetMoveConfigs(moveConfigs);
	}

	public void SetMoveConfigs(PawnMoveConfigs configs)
	{
		if (configs == null)
		{
			Log.Error("移动配置为null");
			return;
		}
		configs.Configs.Sort();
		PawnMoveConfigs = configs;
		_movementFsmComponent = AttachedEntity.GetComponent<MovementFSMComponent, Game>();
		_additiveMovementFsmComponent = AttachedEntity.GetComponent<AdditiveMovementFSMComponent, Game>();
		if (AttachedWorld.IsRunningClient() && AttachedEntity.IsAutonomousEntity(AttachedWorld) && _movementFsmComponent != null)
		{
			_movementFsmComponent.openIdleCasual = GameConfigManager.GetCurModeConfigData(AttachedWorld).OpenIdleCasualCamera;
		}
	}

	private void SetAdditiveMoveStateMovementConfig(MovementConfigBase movementConfig)
	{
		StateBase<byte> stateBase = _additiveMovementFsmComponent.CustomFSM.TryGetState(movementConfig.eMoveState);
		if (stateBase == null)
		{
			Log.Error($"[HFSM]:SetAdditiveMoveStateMovementConfig 目标State不存在 {movementConfig.eMoveState} 或未初始化");
		}
		else if (!(stateBase is MoveFSMState_Base moveFSMState_Base))
		{
			Log.Error($"[HFSM]:SetAdditiveMoveStateMovementConfig  {movementConfig.eMoveState} Not MoveFSMState_Base");
		}
		else
		{
			moveFSMState_Base.SetMoveConfig(movementConfig);
		}
	}

	private void SetMoveStateMovementConfig(MovementConfigBase movementConfig)
	{
		StateBase<byte> stateBase = _movementFsmComponent.CustomFSM.TryGetState(movementConfig.eMoveState);
		if (stateBase == null)
		{
			Log.Error($"[HFSM]:SetMoveStateMovementConfig 目标State不存在 {movementConfig.eMoveState} 或未初始化");
		}
		else if (!(stateBase is MoveFSMState_Base moveFSMState_Base))
		{
			Log.Error($"[HFSM]:SetMoveStateMovementConfig  {movementConfig.eMoveState} Not MoveFSMState_Base");
		}
		else
		{
			moveFSMState_Base.SetMoveConfig(movementConfig);
		}
	}

	public override void OnKilled_Server(EntityDeathBroadData _broadData, BattleKillNotifyKeyMsg msg)
	{
		((IBeAttackAble)AttachedWorld.GetEntityActor<IEntityActor>(AttachedEntity)).OnKilled(msg);
		NotifyPassiveSkillOwnerDead();
	}

	public override void OnKilled_Client(BattleKillNotifyKeyMsg msg)
	{
		((IBeAttackAble)AttachedWorld.GetEntityActor<IEntityActor>(AttachedEntity)).OnKilled(msg);
		NotifyPassiveSkillOwnerDead();
	}

	protected override void OnPawnRespawn()
	{
		if (AttachedWorld.IsRunningDedicatedServer())
		{
			ActorRemoteEvent_RespawnNotify oneObject = CommonObjectPool.Instance().GetOneObject<ActorRemoteEvent_RespawnNotify>();
			AttachedEntity.GetComponent<ActorEventComponent>()?.AddActorRemoteEvent(AttachedWorld, AttachedEntity, oneObject);
		}
		AttachedEntity.RemoveTag(17);
		((IBeAttackAble)AttachedWorld.GetEntityActor<IEntityActor>(AttachedEntity)).OnRespawn();
	}

	protected override void OnPawnRespawn(PendingRespawnComponent pendingRespawnComp)
	{
		NotifyPassiveSkillOwnerRespawn();
	}

	private void InitMovementConfig(PawnMoveConfigs pawnMoveConfigs)
	{
		if (pawnMoveConfigs.Configs == null || pawnMoveConfigs.Configs.Count == 0)
		{
			return;
		}
		_movementFsmComponent.CustomFSM = new AdditiveMoveFSM();
		_movementFsmComponent.CustomFSM.EnableLog(CustomFSMCfg.EnableFSMLOG, AttachedEntity.ID);
		bool isAutonomous = IsAutonomousEntity();
		Array.Clear(_moveConfigArray, 0, _moveConfigArray.Length);
		foreach (MovementConfigBase config in pawnMoveConfigs.Configs)
		{
			if (!(config == null))
			{
				config.movementSourceEntityId = AttachedEntity.ID;
				AddMoveState(config, isAutonomous);
			}
		}
		if (IsAutonomousEntity())
		{
			_movementFsmComponent.MoveState = EMoveState.Idle;
			_movementFsmComponent.AirState = EAirState.Grounded;
		}
		_movementFsmComponent.CustomFSM.SetStartState(_movementFsmComponent.CurrentState);
		_movementFsmComponent.CustomFSM.Init();
		_movementFsmComponent.OnRep_CurrentState.AddOnRepListener(OnRepMovementFsmStateChanged);
	}

	private void InitAdditiveMovement(PawnMoveConfigs pawnMoveConfigs)
	{
		if (pawnMoveConfigs.AdditiveConfigs == null || pawnMoveConfigs.AdditiveConfigs.Count == 0)
		{
			return;
		}
		_additiveMovementFsmComponent.CustomFSM = new AdditiveMoveFSM();
		_additiveMovementFsmComponent.CustomFSM.EnableLog(CustomFSMCfg.EnableFSMLOG, AttachedEntity.ID);
		bool isAutonomous = IsAutonomousEntity();
		Array.Clear(_additiveMoveConfigArray, 0, _additiveMoveConfigArray.Length);
		foreach (MovementConfigBase additiveConfig in pawnMoveConfigs.AdditiveConfigs)
		{
			if (!(additiveConfig == null))
			{
				AddMoveState(additiveConfig, isAutonomous);
			}
		}
		if (IsAutonomousEntity())
		{
			_additiveMovementFsmComponent.MoveState = EAdditiveMoveState.Idle;
		}
		_additiveMovementFsmComponent.CustomFSM.SetStartState(_additiveMovementFsmComponent.CurrentState);
		_additiveMovementFsmComponent.CustomFSM.Init();
		_additiveMovementFsmComponent.isInit = true;
		_additiveMovementFsmComponent.OnRep_CurrentState.AddOnRepListener(OnRepAdditiveMovementFsmStateChanged);
		_additiveMovementFsmComponent.configInit = true;
	}

	public virtual void OnRepMovementFsmStateChanged(byte oldstate, byte newstate)
	{
		_movementFsmComponent.CustomFSM.RequestStateChange(newstate);
		if (newstate != oldstate)
		{
			AttachedWorld.GetService<IMessageSystem>("MessageService").DoBroadCast(8000u, AttachedEntity.ID, oldstate, newstate);
		}
	}

	public virtual void OnRepAdditiveMovementFsmStateChanged(byte oldstate, byte newstate)
	{
		_additiveMovementFsmComponent.CustomFSM.RequestStateChange(newstate);
	}

	private void AddNormalMoveState(FSMComponent fsmComponent, MovementConfigBase movementConfigBase, bool IsAutonomous, MovementConfigBase[] configArray)
	{
		switch ((EMoveState)movementConfigBase.eMoveState)
		{
		case EMoveState.Idle:
			fsmComponent.CustomFSM.AddState(movementConfigBase.eMoveState, new MovementFSMState_Idle(AttachedEntity, AttachedWorld, movementConfigBase, IsAutonomous), "MovementFSMState_Idle");
			break;
		case EMoveState.Jump:
			fsmComponent.CustomFSM.AddState(movementConfigBase.eMoveState, new MovementFSMState_Jump(AttachedEntity, AttachedWorld, movementConfigBase, IsAutonomous), "MovementFSMState_Jump");
			break;
		case EMoveState.AbilityJump:
			fsmComponent.CustomFSM.AddState(movementConfigBase.eMoveState, new MovementFSMState_AbilityJump(AttachedEntity, AttachedWorld, movementConfigBase, IsAutonomous), "MovementFSMState_AbilityJump");
			break;
		case EMoveState.Walk:
			if (PawnUtil.IsRolePawn(AttachedEntity))
			{
				fsmComponent.CustomFSM.AddState(movementConfigBase.eMoveState, new PlayerMovementFSMState_Walk(AttachedEntity, AttachedWorld, movementConfigBase, IsAutonomous), "PlayerMovementFSMState_Walk");
			}
			else
			{
				fsmComponent.CustomFSM.AddState(movementConfigBase.eMoveState, new MonsterMovementFSMState_Walk(AttachedEntity, AttachedWorld, movementConfigBase, IsAutonomous), "MonsterMovementFSMState_Walk");
			}
			break;
		case EMoveState.Falling:
			if (PawnUtil.IsRolePawn(AttachedEntity))
			{
				fsmComponent.CustomFSM.AddState(movementConfigBase.eMoveState, new PlayerMovementFSMState_Falling(AttachedEntity, AttachedWorld, movementConfigBase, IsAutonomous), "PlayerMovementFSMState_Falling");
			}
			else
			{
				fsmComponent.CustomFSM.AddState(movementConfigBase.eMoveState, new MonsterMovementFSMState_Falling(AttachedEntity, AttachedWorld, movementConfigBase, IsAutonomous), "MonsterMovementFSMState_Falling");
			}
			break;
		case EMoveState.DashMove:
			fsmComponent.CustomFSM.AddState(movementConfigBase.eMoveState, new MovementFSMState_DashMove(AttachedEntity, AttachedWorld, movementConfigBase, IsAutonomous), "MovementFSMState_DashMove");
			break;
		case EMoveState.CommonProceduralMove:
			fsmComponent.CustomFSM.AddState(movementConfigBase.eMoveState, new MovementFSMState_CommonProceduralMove(AttachedEntity, AttachedWorld, movementConfigBase, IsAutonomous), "CommonProceduralMove");
			break;
		case EMoveState.MonsterProceduralMove:
			fsmComponent.CustomFSM.AddState(movementConfigBase.eMoveState, new MovementFSMState_MonsterProceduralMove(AttachedEntity, AttachedWorld, movementConfigBase, IsAutonomous), "MovementFSMState_MonsterProceduralMove");
			break;
		case EMoveState.DropMove:
			fsmComponent.CustomFSM.AddState(movementConfigBase.eMoveState, new MovementFSMState_DropMove(AttachedEntity, AttachedWorld, movementConfigBase, IsAutonomous), "MovementFSMState_DropMove");
			break;
		case EMoveState.Fly:
			if (!PawnUtil.IsRolePawn(AttachedEntity))
			{
				fsmComponent.CustomFSM.AddState(movementConfigBase.eMoveState, new MonsterMovementFSMState_Fly(AttachedEntity, AttachedWorld, movementConfigBase, IsAutonomous), "MonsterMovementFSMState_Fly");
			}
			break;
		case EMoveState.CustomVelocity:
			fsmComponent.CustomFSM.AddState(movementConfigBase.eMoveState, new MovementFSMState_CustomVelocityMove(AttachedEntity, AttachedWorld, movementConfigBase, IsAutonomous), "MovementFSMState_CustomVelocityMove");
			break;
		case EMoveState.VaultMove:
			fsmComponent.CustomFSM.AddState(movementConfigBase.eMoveState, new MovementFSMState_VaultMove(AttachedEntity, AttachedWorld, movementConfigBase, IsAutonomous), "MovementFSMState_VaultMove");
			break;
		case EMoveState.OffMeshLink:
			if (PawnUtil.IsMonster(AttachedEntity))
			{
				fsmComponent.CustomFSM.AddState(movementConfigBase.eMoveState, new MonsterMovementFSMState_OffMeshLink(AttachedEntity, AttachedWorld, movementConfigBase, IsAutonomous), "MonsterMovementFSMState_OffMeshLink");
			}
			break;
		}
		configArray[movementConfigBase.eMoveState] = movementConfigBase;
	}

	private void AddAdditiveMoveState(FSMComponent fsmComponent, MovementConfigBase additiveMovementConfigBase, bool IsAutonomous, MovementConfigBase[] configArray)
	{
		switch ((EAdditiveMoveState)additiveMovementConfigBase.eMoveState)
		{
		case EAdditiveMoveState.Idle:
			fsmComponent.CustomFSM.AddState(additiveMovementConfigBase.eMoveState, new AdditiveMoveState_Idle(AttachedEntity, AttachedWorld, additiveMovementConfigBase, IsAutonomous), "AdditiveMoveState_Idle");
			break;
		case EAdditiveMoveState.CustomVelocity:
			fsmComponent.CustomFSM.AddState(additiveMovementConfigBase.eMoveState, new AdditiveMoveState_CustomVelocityMove(AttachedEntity, AttachedWorld, additiveMovementConfigBase, IsAutonomous), "AdditiveMoveState_CustomVelocityMove");
			break;
		case EAdditiveMoveState.ProceduralMove:
			fsmComponent.CustomFSM.AddState(additiveMovementConfigBase.eMoveState, new AdditiveMoveState_ProceduralMove(AttachedEntity, AttachedWorld, additiveMovementConfigBase, IsAutonomous), "AdditiveMoveState_ProceduralMove");
			break;
		case EAdditiveMoveState.PullMove:
			fsmComponent.CustomFSM.AddState(additiveMovementConfigBase.eMoveState, new AdditiveMoveState_PullMove(AttachedEntity, AttachedWorld, additiveMovementConfigBase, IsAutonomous), "AdditiveMoveState_PullMove");
			break;
		}
		configArray[additiveMovementConfigBase.eMoveState] = additiveMovementConfigBase;
	}

	private bool IsComponentValid()
	{
		if (_movementFsmComponent == null || _movementFsmComponent.CustomFSM == null)
		{
			return false;
		}
		if (_additiveMovementFsmComponent == null || _additiveMovementFsmComponent.CustomFSM == null)
		{
			return false;
		}
		return true;
	}

	public void OnGroundHit(Collider hitCollider, Vector3 hitNormal, Vector3 hitPoint, ref HitStabilityReport hitStabilityReport)
	{
		if (IsComponentValid())
		{
			if (_movementFsmComponent.TryGetActiveMoveFsmState(out IMoveFsmState activeMoveFsmState))
			{
				activeMoveFsmState.OnGroundHit(hitCollider, hitNormal, hitPoint, ref hitStabilityReport);
			}
			if (_additiveMovementFsmComponent.TryGetActiveMoveFsmState(out IMoveFsmState activeMoveFsmState2))
			{
				activeMoveFsmState2.OnGroundHit(hitCollider, hitNormal, hitPoint, ref hitStabilityReport);
			}
		}
	}

	public void OnMovementHit(Collider hitCollider, Vector3 hitNormal, Vector3 hitPoint, ref HitStabilityReport hitStabilityReport)
	{
		if (IsComponentValid())
		{
			if (_movementFsmComponent.TryGetActiveMoveFsmState(out IMoveFsmState activeMoveFsmState))
			{
				activeMoveFsmState.OnMovementHit(hitCollider, hitNormal, hitPoint, ref hitStabilityReport);
			}
			if (_additiveMovementFsmComponent.TryGetActiveMoveFsmState(out IMoveFsmState activeMoveFsmState2))
			{
				activeMoveFsmState2.OnMovementHit(hitCollider, hitNormal, hitPoint, ref hitStabilityReport);
			}
		}
	}

	public void ProcessHitStabilityReport(Collider hitCollider, Vector3 hitNormal, Vector3 hitPoint, Vector3 atCharacterPosition, Quaternion atCharacterRotation, ref HitStabilityReport hitStabilityReport)
	{
		if (IsComponentValid())
		{
			if (_movementFsmComponent.TryGetActiveMoveFsmState(out IMoveFsmState activeMoveFsmState))
			{
				activeMoveFsmState.ProcessHitStabilityReport(hitCollider, hitNormal, hitPoint, atCharacterPosition, atCharacterRotation, ref hitStabilityReport);
			}
			if (_additiveMovementFsmComponent.TryGetActiveMoveFsmState(out IMoveFsmState activeMoveFsmState2))
			{
				activeMoveFsmState2.ProcessHitStabilityReport(hitCollider, hitNormal, hitPoint, atCharacterPosition, atCharacterRotation, ref hitStabilityReport);
			}
		}
	}

	public void OnDiscreteCollisionDetected(Collider hitCollider)
	{
		if (IsComponentValid())
		{
			if (_movementFsmComponent.TryGetActiveMoveFsmState(out IMoveFsmState activeMoveFsmState))
			{
				activeMoveFsmState.OnDiscreteCollisionDetected(hitCollider);
			}
			if (_additiveMovementFsmComponent.TryGetActiveMoveFsmState(out IMoveFsmState activeMoveFsmState2))
			{
				activeMoveFsmState2.OnDiscreteCollisionDetected(hitCollider);
			}
		}
	}

	private void OnEntityPassiveRemove(PassiveSkillRemoveMsgArgs msgArgs)
	{
		PassiveSkillBase passiveSkillBase = msgArgs.PassiveSkillBase;
		PassiveSkillRemoveCommandArgs oneObject = CommonObjectPool.Instance().GetOneObject<PassiveSkillRemoveCommandArgs>();
		oneObject.Init(passiveSkillBase);
		PassiveSkillUtils.DoCommand(AttachedWorld, passiveSkillBase.GetCarrierId(), AttachedEntity.ID, CommandID.EOnPassiveSkillRemove, oneObject);
	}

	private void OnEntityPassiveAdd(PassiveSkillAddMsgArgs msgArgs)
	{
		PassiveSkillBase passiveSkillBase = msgArgs.PassiveSkillBase;
		if (passiveSkillBase.GetCarrierId() == AttachedEntity.ID)
		{
			PassiveSkillAddCommandArgs oneObject = CommonObjectPool.Instance().GetOneObject<PassiveSkillAddCommandArgs>();
			oneObject.Init(passiveSkillBase);
			PassiveSkillUtils.DoCommand(AttachedWorld, passiveSkillBase.GetCarrierId(), AttachedEntity.ID, CommandID.EOnPassiveSkillAdd, oneObject);
			PassiveSkillApplyCommandArgs oneObject2 = CommonObjectPool.Instance().GetOneObject<PassiveSkillApplyCommandArgs>();
			oneObject2.Init(passiveSkillBase);
			PassiveSkillUtils.DoCommand(AttachedWorld, passiveSkillBase.GetCarrierId(), passiveSkillBase.GetCasterId(), CommandID.EOnPassiveSkillApply, oneObject2);
		}
	}

	private void OnEntityPassiveTrigger(PassiveSkillTriggerMsgArgs msgArgs)
	{
		PassiveSkillBase passiveSkillBase = msgArgs.PassiveSkillBase;
		if (passiveSkillBase.GetCarrierId() == AttachedEntity.ID)
		{
			PassiveSkillTriggerCommandArgs oneObject = CommonObjectPool.Instance().GetOneObject<PassiveSkillTriggerCommandArgs>();
			oneObject.Init(passiveSkillBase);
			PassiveSkillUtils.DoCommand(AttachedWorld, passiveSkillBase.GetCarrierId(), AttachedEntity.ID, CommandID.EOnPassiveSkillTrigger, oneObject);
		}
	}

	public void NotifyPassiveSkillOwnerDead()
	{
		PassiveSkillComponent component = AttachedEntity.GetComponent<PassiveSkillComponent, Game>();
		if (component != null)
		{
			for (int i = 0; i < component.PassiveSkillComp.AllSkillList.Count; i++)
			{
				component.PassiveSkillComp.AllSkillList[i].OnOwnerDead();
			}
		}
		if (PawnUtil.IsRole(AttachedEntity))
		{
			LockOnUtils.OnOwnerDead(AttachedWorld, AttachedEntity);
		}
	}

	public void NotifyPassiveSkillOwnerRespawn()
	{
		PassiveSkillComponent component = AttachedEntity.GetComponent<PassiveSkillComponent, Game>();
		if (component != null)
		{
			for (int i = 0; i < component.PassiveSkillComp.AllSkillList.Count; i++)
			{
				component.PassiveSkillComp.AllSkillList[i].OnOwnerRespawn();
			}
		}
		if (PawnUtil.IsRole(AttachedEntity))
		{
			LockOnUtils.OnOwnerRespawn(AttachedWorld, AttachedEntity);
		}
	}
}
