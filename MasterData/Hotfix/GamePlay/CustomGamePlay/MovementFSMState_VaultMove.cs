#define LOG_PUBLISH
using CSnap.Core;
using CSnap.HFSM;
using CSnap.Math;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

internal class MovementFSMState_VaultMove : MovementFSMState_Base
{
	private VaultMoveConfig _vaultMoveConfig;

	private VaultMoveStage currentMoveStage;

	private VaultMoveTarget _currentStageMoveTarget;

	private float _currentStagePassedTime;

	private float _currentStageMoveTime;

	private float3 _currentStageStartPoint;

	private quaternion _currentStageStartRotation;

	private VaultMove _currentVaultMoveVFXConfig;

	public MovementFSMState_VaultMove(Entity entity, World w, MovementConfigBase movementConfig, bool isAutonomous)
		: base(entity, w, movementConfig, isAutonomous)
	{
	}

	public override void AddTransition()
	{
		MovementFsmComponent.CustomFSM.AddTransition(new Transition<byte>(13, 0, (Transition<byte> t) => MoveIsEnd() && !HasMoveInput()));
		MovementFsmComponent.CustomFSM.AddTransition(new Transition<byte>(13, 1, (Transition<byte> t) => MoveIsEnd() && HasMoveInput()));
	}

	public override void SetMoveConfig(MovementConfigBase movementConfig)
	{
		base.SetMoveConfig(movementConfig);
		_vaultMoveConfig = MovementConfigBase as VaultMoveConfig;
	}

	protected override void CommonOnEnterState()
	{
		if (World.IsRunningClient())
		{
			GetCurrentVaultMoveConfig();
			if (_currentVaultMoveVFXConfig != null)
			{
				float3 logicPosition = GetPawnTransformPositionComponent().LogicPosition;
				PlayVaultAudio(logicPosition, isEnter: true);
				PlayVaultVFX(logicPosition);
			}
		}
	}

	protected override void CommonOnExitState()
	{
		if (World.IsRunningClient() && _currentVaultMoveVFXConfig != null)
		{
			float3 logicPosition = GetPawnTransformPositionComponent().LogicPosition;
			PlayVaultAudio(logicPosition, isEnter: false);
		}
	}

	private void GetCurrentVaultMoveConfig()
	{
		RoleAndWeaponSkinComponent component = entity.GetComponent<RoleAndWeaponSkinComponent, Game>();
		if (component != null && component.RoleSkin != null)
		{
			int roleId = component.RoleSkin.RoleId;
			IPbConfigService service = World.GetService<IPbConfigService>(EServiceType.PbConfig);
			TbRoleBase tbRoleBase = service.GetTables().TbRoleBase;
			TbVaultMove tbVaultMove = service.GetTables().TbVaultMove;
			RoleBaseConfig roleBaseConfig = tbRoleBase.Get(roleId);
			_currentVaultMoveVFXConfig = tbVaultMove.Get(roleBaseConfig.VaultMoveIndex);
		}
	}

	private void PlayVaultAudio(float3 position, bool isEnter)
	{
		string eventName = (isEnter ? _currentVaultMoveVFXConfig.CrossingOccursSoundEffects : _currentVaultMoveVFXConfig.CrossingEndSoundEffects);
		AudioUtil.GetAudioService(World).PostEvent(World, eventName, position);
	}

	private void PlayVaultVFX(float3 position)
	{
		int crossingEffectsIndex = _currentVaultMoveVFXConfig.CrossingEffectsIndex;
		string effectsHangingPoint = _currentVaultMoveVFXConfig.EffectsHangingPoint;
		VFXBaseSpawnParam oneObject = CommonObjectPool.Instance().GetOneObject<VFXBaseSpawnParam>();
		oneObject.Position = position;
		oneObject.Rotation = quaternion.identity;
		oneObject.ReceiverEntityId = (oneObject.SpawnerEntityId = PawnEntityID);
		oneObject.Scale = new float3(1f, 1f, 1f);
		oneObject.VFXTypeId = 0u;
		oneObject.VFXIndexId = crossingEffectsIndex;
		oneObject.SocketName = effectsHangingPoint;
		World.GetEntityActor<IBasePawnActor>(PawnEntity).AttachEffectTo(oneObject);
	}

	protected override void OnEnterState()
	{
		if (World.IsRunningClient() && entity.IsAutonomousEntity(World) && AbilityUtils.GetAbilitySlotAbility(World, entity.ID, EAbilitySlotType.VaultMove) is VirtualAbilityBase virtualAbilityBase)
		{
			virtualAbilityBase.RegisterOnVirtualAbilityInterrupt(OnVirtualAbilityInterruptAction);
		}
		TransformPositionComponent pawnTransformPositionComponent = GetPawnTransformPositionComponent();
		TransformRotationComponent pawnRotationComponent = GetPawnRotationComponent();
		currentMoveStage = VaultMoveStage.StartPositionAlignment;
		_currentStagePassedTime = 0f;
		GetCurrentMovePointInfo();
		_currentStageStartPoint = pawnTransformPositionComponent.LogicPosition;
		_currentStageStartRotation = quaternion.Euler(math.radians(pawnRotationComponent.LogicRotation));
		CharacterControllerProxy?.SetMovementSolveActive(enable: false);
		MovementFsmComponent.AirState = EAirState.Suspend;
		if (World.IsRunningClient())
		{
			PlayerAimViewComponent component = PawnEntity.GetComponent<PlayerAimViewComponent, Game>();
			if (component != null)
			{
				component.RotationMode = ERotationMode.NoRotation;
			}
		}
	}

	private void OnVirtualAbilityInterruptAction()
	{
		currentMoveStage = VaultMoveStage.End;
	}

	protected override void OnExecute(float dt)
	{
		if (MoveIsEnd())
		{
			return;
		}
		TransformPositionComponent pawnTransformPositionComponent = GetPawnTransformPositionComponent();
		TransformRotationComponent pawnRotationComponent = GetPawnRotationComponent();
		if (_currentStagePassedTime >= _currentStageMoveTime)
		{
			float currentStagePassedTime = _currentStageMoveTime - _currentStagePassedTime;
			_currentStagePassedTime = currentStagePassedTime;
			pawnTransformPositionComponent.LogicPosition = _currentStageMoveTarget.targetPoint;
			_currentStageStartPoint = _currentStageMoveTarget.targetPoint;
			_currentStageStartRotation = quaternion.Euler(math.radians(pawnRotationComponent.LogicRotation));
			PawnEntity.ModifyComponent<TransformPositionComponent, Game>(1);
			currentMoveStage++;
			if (MoveIsEnd())
			{
				return;
			}
			GetCurrentMovePointInfo();
		}
		_currentStagePassedTime += dt;
		float3 float5 = GetNextPoint(_currentStagePassedTime, _currentStageMoveTime, _currentStageStartPoint) - pawnTransformPositionComponent.LogicPosition;
		VelocityComponent pawnVelocityComponent = GetPawnVelocityComponent();
		ApplyVelocityToVelocityComponent(float5 / dt, pawnVelocityComponent);
		SetSubMoveState();
		SetPawnIk();
		quaternion nextRotation = GetNextRotation(_currentStagePassedTime, _currentStageMoveTime, _currentStageStartRotation);
		float3 y = nextRotation.ToEular();
		if (math.distance(pawnRotationComponent.LogicRotation, y) > 0.01f)
		{
			pawnRotationComponent.LogicRotation = nextRotation.ToEular();
			PawnEntity.ModifyComponent<TransformRotationComponent, Game>(1);
		}
	}

	protected override void OnExitState()
	{
		if (World.IsRunningClient() && entity.IsAutonomousEntity(World))
		{
			if (AbilityUtils.GetAbilitySlotAbility(World, entity.ID, EAbilitySlotType.VaultMove) is VirtualAbilityBase virtualAbilityBase)
			{
				virtualAbilityBase.UnregisterOnVirtualAbilityInterrupt(OnVirtualAbilityInterruptAction);
			}
			AbilityUtils.FinishVirtualAbilityBySlot_Client(World, entity.ID, EAbilitySlotType.VaultMove);
		}
		MovementFsmComponent.AirState = EAirState.Grounded;
		CharacterControllerProxy?.SetMovementSolveActive(enable: true);
		CharacterControllerProxy?.TryProbeGround();
	}

	private void GetCurrentMovePointInfo()
	{
		switch (currentMoveStage)
		{
		case VaultMoveStage.StartPositionAlignment:
			_currentStageMoveTarget = _vaultMoveConfig.GetCurrentMoveInfo().StartPositionAlignment;
			break;
		case VaultMoveStage.ObstacleEdgeAlignment:
			_currentStageMoveTarget = _vaultMoveConfig.GetCurrentMoveInfo().ObstacleEdgeAlignment;
			break;
		case VaultMoveStage.EndPositionAlignment:
		case VaultMoveStage.End:
			_currentStageMoveTarget = _vaultMoveConfig.GetCurrentMoveInfo().EndPositionAlignment;
			break;
		}
		_currentStageMoveTime = GetMoveTime();
	}

	private float GetMoveTime()
	{
		int num = _currentStageMoveTarget.obstacleType.IndexOf(_vaultMoveConfig.obstacleType);
		if (num != -1 && _currentStageMoveTarget.moveTime.Count > num)
		{
			return _currentStageMoveTarget.moveTime[num];
		}
		Log.Error($"[Movement]当前翻越运动没有给{_vaultMoveConfig.obstacleType}配置moveTime");
		return 0f;
	}

	private void SetPawnIk()
	{
	}

	private void SetSubMoveState()
	{
		switch (currentMoveStage)
		{
		case VaultMoveStage.StartPositionAlignment:
			switch (_vaultMoveConfig.moveType)
			{
			case VaultMoveType.VaultMove:
				MovementFsmComponent.subMoveState = 50;
				break;
			case VaultMoveType.ClimbMove:
				MovementFsmComponent.subMoveState = 53;
				break;
			}
			break;
		case VaultMoveStage.ObstacleEdgeAlignment:
			switch (_vaultMoveConfig.moveType)
			{
			case VaultMoveType.VaultMove:
				MovementFsmComponent.subMoveState = 51;
				break;
			case VaultMoveType.ClimbMove:
				MovementFsmComponent.subMoveState = 54;
				break;
			}
			break;
		case VaultMoveStage.EndPositionAlignment:
		case VaultMoveStage.End:
			switch (_vaultMoveConfig.moveType)
			{
			case VaultMoveType.VaultMove:
				MovementFsmComponent.subMoveState = 52;
				break;
			case VaultMoveType.ClimbMove:
				MovementFsmComponent.subMoveState = 55;
				break;
			}
			break;
		}
	}

	private float3 GetNextPoint(float currentTime, float stageMoveTime, float3 startPoint)
	{
		float num = stageMoveTime;
		if (num == 0f)
		{
			Log.Error("[Movement]翻越运动没有配置运动时间！");
			num = 1f;
		}
		float3 targetPoint = _currentStageMoveTarget.targetPoint;
		float s = _currentStageMoveTarget.speedCurveOnY.Evaluate(currentTime / num);
		float s2 = _currentStageMoveTarget.speedCurveOnXZ.Evaluate(currentTime / num);
		float3 float5 = math.lerp(startPoint, targetPoint, s2);
		float3 float6 = math.lerp(startPoint, targetPoint, s);
		return new float3(float5.x, float6.y, float5.z);
	}

	private quaternion GetNextRotation(float currentTime, float stageMoveTime, quaternion startRotation)
	{
		float num = stageMoveTime;
		if (num == 0f)
		{
			Log.Error("[Movement]翻越运动没有配置运动时间！");
			num = 1f;
		}
		quaternion targetRotation = _currentStageMoveTarget.targetRotation;
		float t = _currentStageMoveTarget.speedCurveOnRotation.Evaluate(currentTime / num);
		return math.slerp(startRotation, targetRotation, t);
	}

	private bool MoveIsEnd()
	{
		return currentMoveStage >= VaultMoveStage.End;
	}
}
