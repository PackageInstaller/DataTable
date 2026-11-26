using System.Collections.Generic;
using Gameplay.Modules.BigWorld.Core.Enum;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld.CharacterMovement;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using Lens.Gameplay.Modules.BigWorld.Runtime;
using RVOFix;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Common;

public abstract class BaseState : IFsmState, IClass
{
	protected EntityHandle m_entity;

	private EFsmCharacterVelocityType m_oldCalculationVelocityType;

	private ObstacleCrossingDetector m_obstacleCrossingDetector;

	public virtual StateDataType stateDataType => StateDataType.State;

	public float time { get; set; }

	public float lastTime { get; set; }

	public FsmBaseStateData config
	{
		get
		{
			return stateData;
		}
		set
		{
			stateData = value as FsmStateData;
		}
	}

	public FsmStateData stateData { get; set; }

	public FsmGlobalData blackBoard { get; set; }

	public FsmStateRuntimeData runtimeData { get; set; }

	public EFsmCharacterVelocityType calculationVelocityType { get; set; }

	public EFsmRotationModeType rotationModeType { get; set; }

	public EFsmStateTagType fsmStateTag { get; set; }

	public EPoseLogicType poseLogicType { get; set; }

	public float transitionDuration { get; set; }

	public bool enableTransition { get; set; }

	public AnimationCurve velocityWeightCurve { get; set; }

	protected AliveData m_data => m_entity?.GetEntity<AliveEntity>()?.data;

	public List<long> forceStates { get; set; }

	public uint objIndex { get; set; }

	public int version { get; set; }

	protected virtual AnimationCurve RotateVelocityCurve => m_entity.GetEntity<AliveEntity>().data.characterControlProperty.rotateVelocityCurve;

	public virtual void Initialize(EntityHandle entity)
	{
		m_entity = entity;
		if (runtimeData == null)
		{
			runtimeData = ClassManager.Get<FsmStateRuntimeData>();
			runtimeData.Initialize(this, m_entity.entity.state);
		}
	}

	public virtual bool CanEnter(long stateId)
	{
		return true;
	}

	public virtual void Enter(IFsmArgs args)
	{
		time = 0f;
		lastTime = 0f;
		ChangePose();
		UpdateMovementDirectionType();
		ResetCameraOffset();
	}

	protected virtual void ResetCameraOffset()
	{
		if (m_entity.GetEntity<AliveEntity>().data.entityId == EntityManager.ControllingEntity?.GetEntity<AliveEntity>().data?.entityId)
		{
			StateBakeAnimationConfig bakeAnimationConfig = m_entity.GetEntity<AliveEntity>().data.characterControlProperty.bakeAnimationConfig;
			if (bakeAnimationConfig != null && bakeAnimationConfig.GetStateBakeAnimationInfo(m_entity.GetEntity<AliveEntity>().state.currentFsmStateType) != null)
			{
				CameraManager.GetTactics()?.OnSetFixFollowCameraOffset(m_entity);
			}
		}
	}

	public virtual void OnUpdate()
	{
	}

	public void OnUpdateStateTime()
	{
		lastTime = time;
		time += blackBoard.deltaTime;
		UpdateLagTimeParameter();
		UpdateSwimParameter();
	}

	private void UpdateLagTimeParameter()
	{
		int num = (int)(time * 1000f);
		Fsm state = m_entity.GetEntity<AliveEntity>().state;
		state.SetInteger(state.globalData.LagTime, num, isSyncService: false);
		state.SetInteger(state.globalData.SkillLagTime, num, isSyncService: false);
		m_entity.GetEntity<AliveEntity>().data.animator.SetInteger(AnimParamHash.LagTime, num);
		m_entity.GetEntity<AliveEntity>().data.animator.SetInteger(AnimParamHash.SkillLagTime, num);
	}

	protected virtual void UpdateSwimParameter()
	{
	}

	public virtual void OnLateUpdate()
	{
		if (!blackBoard.accumulatedVelocity && blackBoard.customVelocity != Vector3.zero)
		{
			SetVelocity(Vector3.zero);
		}
		blackBoard.accumulatedVelocity = true;
	}

	private void RefreshTranslateParameters()
	{
		if (!blackBoard.accumulatedVelocity && m_entity.GetEntity<AliveEntity>().data.characterControlProperty.translateVelocity != Vector3.zero)
		{
			SetVelocity(Vector3.zero);
		}
		m_entity.GetEntity<AliveEntity>().data.characterControlProperty.translateVelocity = Vector3.zero;
		blackBoard.accumulatedVelocity = true;
	}

	public virtual void OnFixedUpdate()
	{
	}

	public virtual void LateFixedUpdate()
	{
		if (m_entity.GetEntity<AliveEntity>().data.isMainControl)
		{
			if (!m_entity.GetEntity<AliveEntity>().data.characterControlProperty.enableMovement)
			{
				RefreshTranslateParameters();
			}
			else
			{
				OnLateFixedUpdate();
			}
		}
	}

	protected void OnLateFixedUpdate()
	{
		if (m_entity.entity.data.entityType == EEntityType.BaseTower || m_entity.entity.data.entityType == EEntityType.DefenseTower)
		{
			return;
		}
		Lens.Gameplay.Modules.BigWorld.CharacterMovement.CharacterMovement characterMovement = m_entity.GetEntity<AliveEntity>().characterMovement;
		if ((object)characterMovement != null && characterMovement.cMovementLod == EcMovementLod.CloseAll)
		{
			RefreshTranslateParameters();
			return;
		}
		if (blackBoard.accumulatedVelocity)
		{
			UpdateRotation();
			ConsumeRotationInput();
			Move();
		}
		RefreshTranslateParameters();
		GravityVelocityUpdate();
	}

	public virtual bool ForceLeave(long toStateId)
	{
		for (int i = 0; i < forceStates.Count; i++)
		{
			if (forceStates.get_Item(i) == toStateId)
			{
				return true;
			}
		}
		return false;
	}

	public bool InternalCanLeave(long toStateId)
	{
		if (ForceLeave(toStateId))
		{
			return true;
		}
		return CanLeave(toStateId);
	}

	public virtual bool CanLeave(long toStateId)
	{
		return true;
	}

	public virtual void Leave(long toStateId)
	{
		m_entity.GetEntity<AliveEntity>().rootMotionController.FlushAccumulatedDeltas();
	}

	public virtual void OnReset()
	{
		if (blackBoard != null)
		{
			blackBoard.gravityvelocity = Vector3.zero;
		}
		if (runtimeData != null)
		{
			ClassManager.Free(runtimeData);
			runtimeData = null;
		}
		AliveEntity aliveEntity = m_entity?.GetEntity<AliveEntity>();
		if (aliveEntity?.asyncPhysicsQueryAbility != null)
		{
			aliveEntity.asyncPhysicsQueryAbility.Dispose();
		}
		if (m_obstacleCrossingDetector != null)
		{
			m_obstacleCrossingDetector.OnReset();
			m_obstacleCrossingDetector = null;
		}
		forceStates = null;
		stateData = null;
		velocityWeightCurve = null;
		enableTransition = false;
	}

	public virtual void ChangePose()
	{
		if (poseLogicType == EPoseLogicType.Default)
		{
			EnterDefaultPose();
			return;
		}
		switch (blackBoard.pose)
		{
		case EFsmPoseType.Default:
			EnterDefaultPose();
			break;
		case EFsmPoseType.Break:
			EnterBreakPose();
			break;
		case EFsmPoseType.AIControlMove:
			EnterAIControlMovePose();
			break;
		case EFsmPoseType.MoveBack:
			break;
		}
	}

	public virtual void UpdateMovementDirectionType()
	{
		if (stateDataType == StateDataType.State && config is FsmStateData)
		{
			if (m_entity.GetEntity<AliveEntity>().data.controlProperty.movementDirectionType == EMovementDirectionType.RemoteControlled)
			{
				calculationVelocityType = EFsmCharacterVelocityType.None;
				rotationModeType = EFsmRotationModeType.None;
			}
			else
			{
				UpdateCalculationVelocityType();
				UpdateRotationModeType();
			}
		}
	}

	public virtual void UpdateCalculationVelocityType()
	{
		if (stateDataType != StateDataType.State || !(config is FsmStateData fsmStateData))
		{
			return;
		}
		EFsmCharacterVelocityType eFsmCharacterVelocityType = EFsmCharacterVelocityType.None;
		EFsmCharacterVelocityType eFsmCharacterVelocityType2 = EFsmCharacterVelocityType.All;
		List<int> stateMoveRotateModeIds = blackBoard.GetStateMoveRotateModeIds(stateData.id);
		if (stateMoveRotateModeIds != null)
		{
			for (int num = stateMoveRotateModeIds.Count - 1; num >= 0; num--)
			{
				int modeId = stateMoveRotateModeIds.get_Item(num);
				StateMoveRotateMode stateMoveRotateMode = blackBoard.GetStateMoveRotateMode(modeId);
				if (stateMoveRotateMode.velocityType != EFsmCharacterVelocityType.None)
				{
					if (stateMoveRotateMode.combineType == MoveRotateModeBehaviorData.ECombineType.Cover)
					{
						calculationVelocityType = stateMoveRotateMode.velocityType | (eFsmCharacterVelocityType & eFsmCharacterVelocityType2);
						return;
					}
					if (stateMoveRotateMode.combineType == MoveRotateModeBehaviorData.ECombineType.Inverse)
					{
						eFsmCharacterVelocityType2 &= ~stateMoveRotateMode.velocityType;
					}
					if (stateMoveRotateMode.combineType == MoveRotateModeBehaviorData.ECombineType.Overlying)
					{
						eFsmCharacterVelocityType |= stateMoveRotateMode.velocityType;
					}
				}
			}
		}
		foreach (MovementControlData movementDirectionDatum in fsmStateData.movementDirectionData)
		{
			if (movementDirectionDatum.movementDirectionTypeFlags.HasFlag((EMovementDirectionTypeFlags)(1 << (int)m_entity.GetEntity<AliveEntity>().data.controlProperty.movementDirectionType)))
			{
				calculationVelocityType = eFsmCharacterVelocityType | (movementDirectionDatum.calculationVelocityType & eFsmCharacterVelocityType2);
			}
		}
	}

	public virtual void UpdateRotationModeType()
	{
		if (stateDataType != StateDataType.State || !(config is FsmStateData fsmStateData))
		{
			return;
		}
		EFsmRotationModeType eFsmRotationModeType = EFsmRotationModeType.None;
		EFsmRotationModeType eFsmRotationModeType2 = EFsmRotationModeType.All;
		List<int> stateMoveRotateModeIds = blackBoard.GetStateMoveRotateModeIds(stateData.id);
		if (stateMoveRotateModeIds != null)
		{
			for (int num = stateMoveRotateModeIds.Count - 1; num >= 0; num--)
			{
				int modeId = stateMoveRotateModeIds.get_Item(num);
				StateMoveRotateMode stateMoveRotateMode = blackBoard.GetStateMoveRotateMode(modeId);
				if (stateMoveRotateMode.rotationType != EFsmRotationModeType.None)
				{
					if (stateMoveRotateMode.combineType == MoveRotateModeBehaviorData.ECombineType.Cover)
					{
						rotationModeType = stateMoveRotateMode.rotationType | (eFsmRotationModeType & eFsmRotationModeType2);
						return;
					}
					if (stateMoveRotateMode.combineType == MoveRotateModeBehaviorData.ECombineType.Overlying)
					{
						eFsmRotationModeType |= stateMoveRotateMode.rotationType;
					}
				}
			}
		}
		foreach (MovementControlData movementDirectionDatum in fsmStateData.movementDirectionData)
		{
			if (movementDirectionDatum.movementDirectionTypeFlags.HasFlag((EMovementDirectionTypeFlags)(1 << (int)m_entity.GetEntity<AliveEntity>().data.controlProperty.movementDirectionType)))
			{
				rotationModeType = eFsmRotationModeType | (movementDirectionDatum.rotationModeType & eFsmRotationModeType2);
			}
		}
	}

	protected abstract void EnterDefaultPose();

	protected virtual void EnterBreakPose()
	{
	}

	protected virtual void EnterAIControlMovePose()
	{
	}

	public virtual Vector3 CalcDesiredVelocity()
	{
		Vector3 vector = Vector3.zero;
		_ = calculationVelocityType & EFsmCharacterVelocityType.Translate;
		_ = 8;
		if ((calculationVelocityType & EFsmCharacterVelocityType.RootMotion) == EFsmCharacterVelocityType.RootMotion)
		{
			vector += m_entity.GetEntity<AliveEntity>().LogicRotation * m_entity.GetEntity<AliveEntity>().GetRootMotionVelocity(blackBoard.deltaTime);
		}
		if ((calculationVelocityType & EFsmCharacterVelocityType.Logic) == EFsmCharacterVelocityType.Logic)
		{
			vector += m_entity.GetEntity<AliveEntity>().data.characterControlProperty.GetMovementDirection() * GetMaxSpeed();
		}
		if ((calculationVelocityType & EFsmCharacterVelocityType.Forward) == EFsmCharacterVelocityType.Forward)
		{
			vector += m_entity.GetEntity<AliveEntity>().LogicForward * GetMaxSpeed();
		}
		if ((calculationVelocityType & EFsmCharacterVelocityType.Curve) == EFsmCharacterVelocityType.Curve)
		{
			vector += CalcDesiredCurveVelocity();
		}
		if ((calculationVelocityType & EFsmCharacterVelocityType.RailMove) == EFsmCharacterVelocityType.RailMove && blackBoard.deltaTime > 0f)
		{
			AliveEntity entity = m_entity.GetEntity<AliveEntity>();
			Vector3 vector2 = vector;
			vector2.z = 0f;
			Vector3 vector3 = entity.data.moveProperty.railOffset + vector2 * blackBoard.deltaTime;
			float currentRadius = entity.data.moveProperty.railControl.GetCurrentRadius();
			entity.data.moveProperty.railOffset = Vector3.ClampMagnitude(vector3, currentRadius);
			vector = entity.data.moveProperty.railControl.GetRailVelocity(blackBoard.deltaTime, entity.data.aliveProperty.SpeedReviseRatio, entity.data.moveProperty.railOffset);
		}
		vector += blackBoard.skillVelocity;
		return m_entity.GetEntity<AliveEntity>().characterMovement.ConstrainVectorToPlane(vector);
	}

	protected virtual Vector3 CalcDesiredCurveVelocity()
	{
		return Vector3.zero;
	}

	protected virtual void UpdateRotation()
	{
		if (m_entity.GetEntity<AliveEntity>() != null)
		{
			_ = m_entity.GetEntity<AliveEntity>().data;
		}
		blackBoard.targetRotationAngle = 0f;
		if (!m_entity.GetEntity<AliveEntity>().data.controlProperty.canRotate)
		{
			return;
		}
		if ((rotationModeType & EFsmRotationModeType.OrientToMovement) == EFsmRotationModeType.OrientToMovement)
		{
			Vector3 vector = new Vector3(m_entity.GetEntity<AliveEntity>().data.inputVector.x, 0f, m_entity.GetEntity<AliveEntity>().data.inputVector.y);
			if (vector != Vector3.zero)
			{
				float num = Mathf.Abs(m_entity.GetEntity<AliveEntity>().data.characterControlProperty.lowSpeedRotationRate + (m_entity.GetEntity<AliveEntity>().data.characterControlProperty.rotationRate - m_entity.GetEntity<AliveEntity>().data.characterControlProperty.lowSpeedRotationRate) * blackBoard.fastRunSpeedRate);
				m_entity.GetEntity<AliveEntity>().characterMovement.RotateTowardsOrientToMovement((m_entity.GetEntity<AliveEntity>().data.characterControlProperty.rotationRate >= 0f) ? vector : (-vector), num * blackBoard.deltaTime);
				blackBoard.targetRotationAngle = Vector3.SignedAngle(m_entity.GetEntity<AliveEntity>().LogicForward, vector, Vector3.up);
			}
		}
		if ((rotationModeType & EFsmRotationModeType.OrientWithRootMotion) == EFsmRotationModeType.OrientWithRootMotion)
		{
			Quaternion rootMotionDeltaRotation = m_entity.GetEntity<AliveEntity>().GetRootMotionDeltaRotation(blackBoard.deltaTime);
			if (rootMotionDeltaRotation != Quaternion.identity)
			{
				blackBoard.rootRot *= rootMotionDeltaRotation;
				m_entity.GetEntity<AliveEntity>().characterMovement.rotation *= rootMotionDeltaRotation;
			}
		}
		if ((rotationModeType & EFsmRotationModeType.OrientWithCurve) == EFsmRotationModeType.OrientWithCurve)
		{
			RotateWithCurve();
		}
		if ((rotationModeType & EFsmRotationModeType.RailDirection) == EFsmRotationModeType.RailDirection)
		{
			RotateWithRail();
		}
	}

	public virtual void Move(bool addVelocity = false)
	{
		if (m_entity.entity.data.entityType == EEntityType.BaseTower || m_entity.entity.data.entityType == EEntityType.DefenseTower)
		{
			return;
		}
		Vector3 vector = CalcDesiredVelocity();
		if (addVelocity)
		{
			vector += m_entity.GetEntity<AliveEntity>().characterMovement.velocity;
		}
		if (enableTransition)
		{
			float value = velocityWeightCurve.Evaluate(Mathf.Clamp01(time / transitionDuration));
			value = Mathf.Clamp01(value);
			vector = Vector3.Lerp(blackBoard.lastStateVelocity, vector, value);
		}
		FallingControl(vector);
		if (m_entity.GetEntity<AliveEntity>() is MonsterEntity monsterEntity)
		{
			if (monsterEntity.GetMonsterScene() == EEntityScene.Battle || monsterEntity.GetMonsterScene() == EEntityScene.BattlePerform || monsterEntity.GetMonsterScene() == EEntityScene.FlightGameplay || (monsterEntity.GetMonsterScene() == EEntityScene.World && monsterEntity.data.aliveState == EEntityAliveState.Dying))
			{
				m_entity.GetEntity<AliveEntity>().characterMovement.Move(blackBoard.deltaTime);
			}
		}
		else
		{
			m_entity.GetEntity<AliveEntity>().characterMovement.Move(blackBoard.deltaTime);
		}
	}

	private Vector3 FallingControl(Vector3 desiredVelocity, bool isApplyVelocity = true)
	{
		if (m_entity.GetEntity<AliveEntity>().data.controlProperty.useGravity && !m_entity.GetEntity<AliveEntity>().data.characterControlProperty.IsGrounded())
		{
			return Falling(desiredVelocity, useCalcVelocity: false, isApplyVelocity);
		}
		SetVelocity(desiredVelocity);
		return desiredVelocity;
	}

	protected virtual void RotateWithRootMotion()
	{
		m_entity.GetEntity<AliveEntity>().characterMovement.rotation = m_entity.GetEntity<AliveEntity>().rootMotionController.ConsumeRootMotionRotation() * m_entity.GetEntity<AliveEntity>().characterMovement.rotation;
	}

	protected virtual void RotateWithRail()
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		Quaternion currentRotation = entity.data.moveProperty.railControl.GetCurrentRotation();
		currentRotation = Quaternion.LookRotation((currentRotation * Vector3.forward).toXZ());
		entity.transform.rotation = Quaternion.Slerp(entity.transform.rotation, currentRotation, blackBoard.deltaTime * entity.data.characterControlProperty.flyRotationRate * 2f);
	}

	protected virtual void RotateWithCurve()
	{
		Vector3 vector = new Vector3(m_entity.GetEntity<AliveEntity>().data.inputVector.x, 0f, m_entity.GetEntity<AliveEntity>().data.inputVector.y);
		if (vector != Vector3.zero)
		{
			blackBoard.targetRotationAngle = Vector3.SignedAngle(m_entity.GetEntity<AliveEntity>().LogicForward, vector, Vector3.up);
			float num = Mathf.Abs(blackBoard.targetRotationAngle);
			float num2 = RotateVelocityCurve.Evaluate(num);
			m_entity.GetEntity<AliveEntity>().characterMovement.RotateTowards((m_entity.GetEntity<AliveEntity>().data.characterControlProperty.rotationRate >= 0f) ? vector : (-vector), num2 * blackBoard.deltaTime);
		}
	}

	protected virtual void ConsumeRotationInput()
	{
		if (m_entity.GetEntity<AliveEntity>().data.characterControlProperty.rotationInput != Vector3.zero)
		{
			m_entity.GetEntity<AliveEntity>().characterMovement.rotation *= Quaternion.Euler(m_entity.GetEntity<AliveEntity>().data.characterControlProperty.rotationInput);
			m_entity.GetEntity<AliveEntity>().data.characterControlProperty.rotationInput = Vector3.zero;
		}
	}

	protected virtual Vector3 CalcVelocity(Vector3 velocity, Vector3 desiredVelocity, float friction, bool isFluid = false)
	{
		float magnitude = desiredVelocity.magnitude;
		Vector3 vector = ((magnitude > 0f) ? (desiredVelocity / magnitude) : Vector3.zero);
		float num = ComputeAnalogInputModifier(desiredVelocity);
		Vector3 vector2 = GetMaxAcceleration() * num * vector;
		float num2 = Mathf.Max(GetMinAnalogSpeed(), GetMaxSpeed() * num);
		bool flag = vector2.isZero();
		bool flag2 = velocity.isExceeding(num2);
		if (flag | flag2)
		{
			Vector3 rhs = velocity;
			velocity = ApplyVelocityBraking(velocity, friction, GetMaxBrakingDeceleration());
			if (flag2 && velocity.sqrMagnitude < num2.square() && Vector3.Dot(vector2, rhs) > 0f)
			{
				velocity = rhs.normalized * num2;
			}
		}
		else
		{
			velocity -= (velocity - vector * velocity.magnitude) * Mathf.Min(friction * blackBoard.deltaTime, 1f);
		}
		if (isFluid)
		{
			velocity *= 1f - Mathf.Min(friction * blackBoard.deltaTime, 1f);
		}
		if (!flag)
		{
			float maxLength = (velocity.isExceeding(num2) ? velocity.magnitude : num2);
			velocity += vector2 * blackBoard.deltaTime;
			velocity = velocity.clampedTo(maxLength);
		}
		return velocity;
	}

	protected virtual float ComputeAnalogInputModifier(Vector3 desiredVelocity)
	{
		float maxSpeed = GetMaxSpeed();
		if (maxSpeed > 0f && desiredVelocity.sqrMagnitude > 0f)
		{
			return Mathf.Clamp01(desiredVelocity.magnitude / maxSpeed);
		}
		return 0f;
	}

	protected virtual float GetMaxSpeed()
	{
		return m_entity.GetEntity<AliveEntity>().data.characterControlProperty.maxWalkSpeed;
	}

	protected virtual float GetMaxAcceleration()
	{
		return m_entity.GetEntity<AliveEntity>().data.characterControlProperty.maxAcceleration;
	}

	protected virtual float GetMinAnalogSpeed()
	{
		return m_entity.GetEntity<AliveEntity>().data.characterControlProperty.minAnalogWalkSpeed;
	}

	protected virtual float GetMaxBrakingDeceleration()
	{
		return m_entity.GetEntity<AliveEntity>().data.characterControlProperty.brakingDecelerationWalking;
	}

	protected virtual float GetSwimmingFriction()
	{
		return m_entity.GetEntity<AliveEntity>().data.characterControlProperty.swimmingFriction;
	}

	protected virtual Vector3 ApplyVelocityBraking(Vector3 velocity, float friction, float deceleration)
	{
		bool flag = friction == 0f;
		bool flag2 = deceleration == 0f;
		if (flag & flag2)
		{
			return velocity;
		}
		Vector3 rhs = velocity;
		Vector3 vector = (flag2 ? Vector3.zero : ((0f - deceleration) * velocity.normalized));
		velocity += ((0f - friction) * velocity + vector) * blackBoard.deltaTime;
		if (Vector3.Dot(velocity, rhs) <= 0f)
		{
			return Vector3.zero;
		}
		float sqrMagnitude = velocity.sqrMagnitude;
		if (sqrMagnitude <= 1E-05f || (!flag2 && sqrMagnitude <= 0.01f))
		{
			return Vector3.zero;
		}
		return velocity;
	}

	protected virtual Vector3 LimitFallingVelocity(Vector3 currentVelocity)
	{
		Vector3 vector = currentVelocity;
		float maxFallSpeed = m_entity.GetEntity<AliveEntity>().data.characterControlProperty.maxFallSpeed;
		if (vector.sqrMagnitude > maxFallSpeed.square())
		{
			Vector3 normalized = m_entity.GetEntity<AliveEntity>().data.characterControlProperty.GetGravityVector().normalized;
			if (Vector3.Dot(vector, normalized) > maxFallSpeed)
			{
				vector = vector.projectedOnPlane(normalized) + normalized * maxFallSpeed;
			}
		}
		return vector;
	}

	public Vector3 Swimming(Vector3 desiredVelocity)
	{
		float num = m_entity.GetEntity<AliveEntity>().data.characterControlProperty.ImmersionDepth(m_entity.GetEntity<AliveEntity>().LogicPosition);
		float num2 = m_entity.GetEntity<AliveEntity>().data.characterControlProperty.buoyancy * num;
		Vector3 velocity = m_entity.GetEntity<AliveEntity>().characterMovement.velocity;
		velocity.y = 0f;
		Vector3 vector = m_entity.GetEntity<AliveEntity>().data.characterControlProperty.GetGravityVector() * (m_entity.GetEntity<AliveEntity>().data.characterControlProperty.buoyancy * m_entity.GetEntity<AliveEntity>().data.characterControlProperty.underWaterRatio - num2);
		float num3 = Mathf.Abs(m_entity.GetEntity<AliveEntity>().data.characterControlProperty.underWaterRatio - num2);
		Vector3 planeNormal = -1f * m_entity.GetEntity<AliveEntity>().data.characterControlProperty.GetGravityDirection();
		desiredVelocity = desiredVelocity.projectedOnPlane(planeNormal);
		velocity = CalcVelocity(friction: GetSwimmingFriction(), velocity: velocity, desiredVelocity: desiredVelocity, isFluid: true);
		velocity += vector;
		if (num3 <= 0.01f)
		{
			velocity = velocity.projectedOnPlane(planeNormal);
		}
		Vector3 result = m_entity.GetEntity<AliveEntity>().LogicForward * Vector3.ProjectOnPlane(desiredVelocity, Vector3.up).magnitude;
		result.y = velocity.y;
		return result;
	}

	protected virtual Vector3 Falling(Vector3 desiredVelocity, bool useCalcVelocity = false, bool isApplyVelocity = true)
	{
		Vector3 vector = -1f * m_entity.GetEntity<AliveEntity>().data.characterControlProperty.GetGravityDirection();
		if (m_entity.GetEntity<AliveEntity>().data.characterControlProperty.IsOnGround())
		{
			Vector3 groundNormal = m_entity.GetEntity<AliveEntity>().characterMovement.groundNormal;
			if (desiredVelocity.dot(groundNormal) < 0f)
			{
				groundNormal = groundNormal.projectedOnPlane(vector).normalized;
				desiredVelocity = desiredVelocity.projectedOnPlane(groundNormal);
			}
		}
		Vector3 zero = Vector3.zero;
		if (useCalcVelocity)
		{
			Vector3 vector2 = Vector3.Project(m_entity.GetEntity<AliveEntity>().characterMovement.velocity, vector);
			Vector3 velocity = m_entity.GetEntity<AliveEntity>().characterMovement.velocity - vector2;
			float fallingLateralFriction = m_entity.GetEntity<AliveEntity>().data.characterControlProperty.fallingLateralFriction;
			velocity = CalcVelocity(velocity, desiredVelocity, fallingLateralFriction);
			zero = velocity + vector2;
			if (m_entity.GetEntity<AliveEntity>().data.characterControlProperty.applyGravity)
			{
				zero += m_entity.GetEntity<AliveEntity>().data.characterControlProperty.GetGravityVector() * blackBoard.deltaTime;
			}
		}
		else if (m_entity.GetEntity<AliveEntity>().data.characterControlProperty.applyGravity)
		{
			blackBoard.gravityvelocity += m_entity.GetEntity<AliveEntity>().data.characterControlProperty.GetGravityVector() * blackBoard.deltaTime;
			zero = desiredVelocity + blackBoard.gravityvelocity;
		}
		else
		{
			zero = desiredVelocity;
		}
		zero = LimitFallingVelocity(zero);
		if (isApplyVelocity)
		{
			SetVelocity(zero);
		}
		return zero;
	}

	protected virtual void GravityVelocityUpdate()
	{
		if (m_entity.GetEntity<AliveEntity>().data.characterControlProperty.IsGrounded() || IsSwimming())
		{
			blackBoard.gravityvelocity = Vector3.zero;
		}
	}

	private bool IsSwimming()
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (entity.data.entityType == EEntityType.Hero)
		{
			return entity.state.IsSwimming();
		}
		return entity.data.characterControlProperty.swim;
	}

	public virtual Vector3 GetVelocity()
	{
		return m_entity.GetEntity<AliveEntity>().characterMovement.velocity;
	}

	public virtual void Translate(Vector3 velocity, bool accumulatedVelocity, float deltaTime = 0f)
	{
		if (m_entity.GetEntity<AliveEntity>().data.controlProperty.canMove)
		{
			BaseTranslate(velocity, accumulatedVelocity, deltaTime);
		}
	}

	public virtual Vector3 TranslateTransform(Vector3 velocity, bool accumulatedVelocity, float deltaTime, bool applyToTransform = true)
	{
		if (!m_entity.GetEntity<AliveEntity>().data.controlProperty.canMove)
		{
			return m_entity.GetEntity<AliveEntity>().LogicPosition;
		}
		return BaseTranslateTransform(velocity, accumulatedVelocity, deltaTime, applyToTransform);
	}

	protected Vector3 BaseTranslateTransform(Vector3 velocity, bool accumulatedVelocity, float deltaTime, bool applyToTransform = true)
	{
		if (applyToTransform)
		{
			UpdateRotation();
		}
		Vector3 desiredVelocity = velocity;
		if (!accumulatedVelocity)
		{
			m_entity.GetEntity<AliveEntity>().rootMotionController.FlushAccumulatedDeltas();
		}
		else
		{
			desiredVelocity += CalcDesiredVelocity() * blackBoard.deltaTime / deltaTime;
			m_entity.GetEntity<AliveEntity>().rootMotionController.FlushAccumulatedDeltas();
		}
		blackBoard.skillDeltaTime += deltaTime;
		desiredVelocity = FallingControl(desiredVelocity, isApplyVelocity: false);
		Vector3 vector = m_entity.GetEntity<AliveEntity>().LogicPosition + desiredVelocity * deltaTime;
		if (applyToTransform)
		{
			m_entity.GetEntity<AliveEntity>().transform.position = vector;
		}
		return vector;
	}

	protected void SkillTranslate(Vector3 velocity, bool accumulatedVelocity, float deltaTime = 0f)
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		blackBoard.customVelocity = velocity;
		blackBoard.accumulatedVelocity = false;
		if (!accumulatedVelocity)
		{
			FallingControl(blackBoard.customVelocity);
			entity.characterMovement.Move(deltaTime);
		}
		else
		{
			entity.characterMovement.velocity = blackBoard.customVelocity;
			ConsumeRotationInput();
			Move(addVelocity: true);
		}
		if (!m_entity.GetEntity<AliveEntity>().data.isLocalLogic && (m_entity.GetEntity<AliveEntity>().data.entityType == EEntityType.KiBo || m_entity.GetEntity<AliveEntity>().data.entityType == EEntityType.KiBoMonster))
		{
			Simulator.Instance.setAgentPosition(entity.data.rvoId, new RVOFix.Vector2(entity.LogicPosition.x, entity.LogicPosition.z));
		}
	}

	protected void BaseTranslate(Vector3 velocity, bool accumulatedVelocity, float deltaTime = 0f)
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		blackBoard.customVelocity = velocity;
		blackBoard.accumulatedVelocity = false;
		if (!accumulatedVelocity)
		{
			UpdateRotation();
			entity.rootMotionController.FlushAccumulatedDeltas();
			FallingControl(blackBoard.customVelocity);
			entity.characterMovement.Move(deltaTime);
		}
		else
		{
			entity.characterMovement.velocity = blackBoard.customVelocity;
			UpdateRotation();
			ConsumeRotationInput();
			Move(addVelocity: true);
		}
	}

	public void Rotation()
	{
		UpdateRotation();
	}

	protected virtual void SetVelocity(Vector3 velocity, bool immediatelyMove = false, float deltaTime = 0f)
	{
		Vector3 vector = -m_entity.GetEntity<AliveEntity>().data.characterControlProperty.GetGravityVector();
		blackBoard.lastVelocitySpeed = Vector3.Dot(m_entity.GetEntity<AliveEntity>().characterMovement.velocity, vector.normalized);
		m_entity.GetEntity<AliveEntity>().characterMovement.velocity = velocity;
		if (immediatelyMove)
		{
			m_entity.GetEntity<AliveEntity>().characterMovement.Move(deltaTime);
		}
	}

	public void HandlePlayerInput()
	{
		if (m_entity.GetEntity<AliveEntity>().data.playerNetworkState == EPlayerNetworkState.LocalControlled)
		{
			HandlePlayerInput_localControlled();
		}
		else
		{
			HandlePlayerInput_RemoteControlled();
		}
	}

	protected virtual void HandlePlayerInput_localControlled()
	{
		m_entity.GetEntity<AliveEntity>().HandlePlayerInput();
	}

	protected virtual void HandlePlayerInput_RemoteControlled()
	{
		m_entity.GetEntity<AliveEntity>().HandlePlayerInput_RemoteControlled();
	}

	public void UpdateStateParameter()
	{
		if (m_entity.GetEntity<AliveEntity>().data.playerNetworkState == EPlayerNetworkState.LocalControlled)
		{
			UpdateStateParameter_localControlled();
		}
		else
		{
			UpdateStateParameter_RemoteControlled();
		}
	}

	protected virtual void UpdateStateParameter_localControlled()
	{
		m_entity.GetEntity<AliveEntity>().UpdateStateParameter_localControlled();
	}

	protected virtual void UpdateStateParameter_RemoteControlled()
	{
		m_entity.GetEntity<AliveEntity>().UpdateStateParameter_RemoteControlled();
	}

	public void TryObstacleCrossing()
	{
		if (m_obstacleCrossingDetector == null)
		{
			m_obstacleCrossingDetector = new ObstacleCrossingDetector();
			m_obstacleCrossingDetector.Initialize(m_entity, blackBoard);
		}
		m_obstacleCrossingDetector.TryObstacleCrossing();
	}
}
