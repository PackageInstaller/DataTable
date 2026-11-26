using Azur.Gameplay.Log;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld.CharacterMovement;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Mount;

public class MountSprintState : BaseGroundState
{
	private MyFloat _animationSpeed;

	private AnimationCurve m_sprintVelocityCurve;

	private float sprintTime;

	private float duration;

	public override void Initialize(EntityHandle entityHandle)
	{
		base.Initialize(entityHandle);
	}

	protected override void EnterDefaultPose()
	{
		sprintTime = 0f;
		MountControlUtility.SetDodgeCoolDown(m_entity, EFsmStateType.MountSprint);
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (entity == null)
		{
			MJLog.LogError("entity is null", ELogModule.Entity);
			return;
		}
		entity.CrossFade("Sprint", entity.data.characterControlProperty.mountSprintTransientTime);
		entity.SetAnimatorBool(AnimParamHash.Sprinting, value: true);
		if (entity.data.isMainControl)
		{
			entity.data.moveProperty.SetIgnoreSlide(_ignoreSlide: true);
			m_sprintVelocityCurve = m_data.characterControlProperty.mountSprintVelocityCurve;
			duration = m_sprintVelocityCurve.keys[m_sprintVelocityCurve.length - 1].time;
			entity.data.controlProperty.SetCanSkill(canSkill: false);
			entity.data.controlProperty.SetCanAttack(canAttack: false);
		}
		float speedReviseRatio = entity.data.aliveProperty.SpeedReviseRatio;
		float battlePropertyCurrentValue = entity.data.aliveProperty.GetBattlePropertyCurrentValue(46, isRatio: true);
		float num = speedReviseRatio * battlePropertyCurrentValue;
		_animationSpeed = ((num > 0f) ? num : 1f);
		entity.data.animator.SetFloat(AnimParamHash.RunSpeedRate, _animationSpeed);
		(p_MountEntity.GetEntity<MountEntity>()?.data.rider?.GetEntity<AliveEntity>())?.data.animator.SetFloat(AnimParamHash.RiderSpeedRate, _animationSpeed);
	}

	public override Vector3 CalcDesiredVelocity()
	{
		sprintTime += blackBoard.deltaTime;
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (entity == null || !entity.data.controlProperty.canMove)
		{
			return Vector3.zero;
		}
		float num = m_sprintVelocityCurve.Evaluate(sprintTime);
		float battlePropertyCurrentValue = entity.data.aliveProperty.GetBattlePropertyCurrentValue(46, isRatio: true);
		float theoreticalSpeedNoScale = entity.GetTheoreticalSpeedNoScale(entity.data.aliveProperty.fastRunSpeedFactor, entity.data.aliveProperty.SpeedReviseRatio * battlePropertyCurrentValue);
		return entity.transform.forward * (num * theoreticalSpeedNoScale);
	}

	public override bool CanLeave(long toStateId)
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (entity == null)
		{
			MJLog.LogError("entity is null", ELogModule.Entity);
			return false;
		}
		EFsmStateType stateType = entity.state.fsmConfig.GetFsmStateData(toStateId).stateType;
		if (stateType == EFsmStateType.GroundDismount)
		{
			return true;
		}
		if (sprintTime >= duration)
		{
			return true;
		}
		if ((entity.data.animator.GetCurrentStateName(0) != "Sprint" && entity.state.globalData.movementInput == Vector2.zero) || stateType == EFsmStateType.CurveJump)
		{
			return true;
		}
		return false;
	}

	public override void Move(bool addVelocity = false)
	{
		Vector3 vector = CalcDesiredVelocity();
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (entity == null)
		{
			MJLog.LogError("entity is null", ELogModule.Entity);
			return;
		}
		if (entity.data.controlProperty.useGravity && !entity.data.characterControlProperty.IsGrounded())
		{
			Falling(vector);
		}
		else
		{
			entity.characterMovement.velocity = vector;
		}
		entity.characterMovement.Move(blackBoard.deltaTime);
	}

	public override void Leave(long toStateId)
	{
		_animationSpeed = MyFloat.Zero;
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (entity == null)
		{
			MJLog.LogError("entity is null", ELogModule.Entity);
			base.Leave(toStateId);
			return;
		}
		entity.SetAnimatorBool(AnimParamHash.Sprinting, value: false);
		entity.data.moveProperty.SetIgnoreSlide(_ignoreSlide: false);
		entity.data.controlProperty.SetCanSkill(canSkill: true);
		entity.data.controlProperty.SetCanAttack(canAttack: true);
		base.Leave(toStateId);
	}

	protected override void HandlePlayerInput_RemoteControlled()
	{
		float magnitude = blackBoard.movementDirection.magnitude;
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (entity == null)
		{
			MJLog.LogError("entity is null", ELogModule.Entity);
			return;
		}
		entity.data.inputVector = blackBoard.movementDirection.ToVector2XZ();
		if (entity.state.globalData.movementInput != Vector2.zero)
		{
			entity.state.SetBool(entity.state.globalData.Run, v: true);
			entity.SetAnimatorBool(AnimParamHash.Running, value: true);
		}
		blackBoard.targetHorizontalAxis = 0f;
		blackBoard.targetVerticalAxis = 0f;
		blackBoard.straightAngle = 0f;
		float num = entity.data.characterControlProperty.rotationRate;
		float num2 = entity.data.characterControlProperty.rotationRate;
		Vector3 vector = blackBoard.movementDirection.projectedOnPlane(Vector3.up);
		if (vector != Vector3.zero)
		{
			blackBoard.targetHorizontalAxis = Mathf.Clamp(Vector3.SignedAngle(entity.transform.forward, vector, Vector3.up) / 30f, -1f, 1f);
			blackBoard.straightAngle = Vector3.Angle(entity.transform.forward, vector);
		}
		if (blackBoard.movementDirection != Vector3.zero)
		{
			blackBoard.targetVerticalAxis = Mathf.Clamp((90f - Vector3.Angle(blackBoard.movementDirection, Vector3.up)) / 30f, -1f, 1f);
		}
		if (Mathf.Abs(blackBoard.targetHorizontalAxis) < 0.16f)
		{
			blackBoard.targetHorizontalAxis = 0f;
		}
		if (Mathf.Abs(blackBoard.targetHorizontalAxis) < Mathf.Abs(blackBoard.horizontalAxis))
		{
			num = entity.data.characterControlProperty.rotationResetRate;
		}
		if (Mathf.Abs(blackBoard.targetVerticalAxis) < 0.16f)
		{
			blackBoard.targetVerticalAxis = 0f;
		}
		if (Mathf.Abs(blackBoard.targetVerticalAxis) < Mathf.Abs(blackBoard.verticalAxis))
		{
			num2 = entity.data.characterControlProperty.rotationResetRate;
		}
		if (entity.state.globalData.movementInput == Vector2.zero)
		{
			entity.state.SetBool(entity.state.globalData.Run, v: false);
			entity.SetAnimatorBool(AnimParamHash.Running, value: false);
		}
		blackBoard.horizontalAxis = Mathf.Lerp(blackBoard.horizontalAxis, blackBoard.targetHorizontalAxis, num * Time.deltaTime);
		blackBoard.verticalAxis = Mathf.Lerp(blackBoard.verticalAxis, blackBoard.targetVerticalAxis, num2 * Time.deltaTime);
		blackBoard.speedRate = Mathf.Lerp(blackBoard.speedRate, magnitude, 1f - Mathf.Exp((0f - blackBoard.forwardAxisSharpness) * Time.deltaTime));
		entity.SetAnimatorFloat(AnimParamHash.InputDirectionMagnitude, magnitude);
		entity.SetAnimatorFloat(AnimParamHash.SpeedRate, Mathf.Abs(blackBoard.speedRate));
		entity.SetAnimatorFloat(AnimParamHash.HorizontalAxis, blackBoard.horizontalAxis);
		entity.SetAnimatorFloat(AnimParamHash.VerticalAxis, blackBoard.verticalAxis);
		entity.data.characterControlProperty.SetMovementDirection(blackBoard.movementDirection);
		entity.data.moveProperty.SetMoveDirection(blackBoard.movementDirection);
	}

	protected override void HandlePlayerInput_localControlled()
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (entity == null)
		{
			MJLog.LogError("entity is null", ELogModule.Entity);
			return;
		}
		EntityHandle player = entity.GetPlayer();
		if (EntityManager.ControllingEntity == null || EntityManager.ControllingEntity.entity.data.entityId != entity.data.entityId)
		{
			entity.state.globalData.movementInput = Vector2.zero;
		}
		else
		{
			entity.state.globalData.movementInput = player.GetEntity<PlayerEntity>().data.playerMoveAxis;
		}
		blackBoard.movementDirection = Vector3.zero;
		blackBoard.movementDirection += Vector3.right * entity.state.globalData.movementInput.x;
		blackBoard.movementDirection += Vector3.forward * entity.state.globalData.movementInput.y;
		blackBoard.movementDirection = blackBoard.movementDirection.relativeTo(CameraManager.mainCamera.transform, isPlanar: false);
		float magnitude = blackBoard.movementDirection.magnitude;
		entity.data.inputVector = blackBoard.movementDirection.ToVector2XZ();
		if (entity.state.globalData.movementInput != Vector2.zero)
		{
			entity.state.SetBool(entity.state.globalData.Run, v: true);
			entity.SetAnimatorBool(AnimParamHash.Running, value: true);
		}
		blackBoard.targetHorizontalAxis = 0f;
		blackBoard.targetVerticalAxis = 0f;
		blackBoard.straightAngle = 0f;
		float num = entity.data.characterControlProperty.rotationRate;
		float num2 = entity.data.characterControlProperty.rotationRate;
		Vector3 vector = blackBoard.movementDirection.projectedOnPlane(Vector3.up);
		if (vector != Vector3.zero)
		{
			blackBoard.targetHorizontalAxis = Mathf.Clamp(Vector3.SignedAngle(entity.transform.forward, vector, Vector3.up) / 30f, -1f, 1f);
			blackBoard.straightAngle = Vector3.Angle(entity.transform.forward, vector);
		}
		if (blackBoard.movementDirection != Vector3.zero)
		{
			blackBoard.targetVerticalAxis = Mathf.Clamp((90f - Vector3.Angle(blackBoard.movementDirection, Vector3.up)) / 30f, -1f, 1f);
		}
		if (Mathf.Abs(blackBoard.targetHorizontalAxis) < 0.16f)
		{
			blackBoard.targetHorizontalAxis = 0f;
		}
		if (Mathf.Abs(blackBoard.targetHorizontalAxis) < Mathf.Abs(blackBoard.horizontalAxis))
		{
			num = entity.data.characterControlProperty.rotationResetRate;
		}
		if (Mathf.Abs(blackBoard.targetVerticalAxis) < 0.16f)
		{
			blackBoard.targetVerticalAxis = 0f;
		}
		if (Mathf.Abs(blackBoard.targetVerticalAxis) < Mathf.Abs(blackBoard.verticalAxis))
		{
			num2 = entity.data.characterControlProperty.rotationResetRate;
		}
		if (entity.state.globalData.movementInput == Vector2.zero)
		{
			entity.state.SetBool(entity.state.globalData.Run, v: false);
			entity.SetAnimatorBool(AnimParamHash.Running, value: false);
		}
		blackBoard.horizontalAxis = Mathf.Lerp(blackBoard.horizontalAxis, blackBoard.targetHorizontalAxis, num * Time.deltaTime);
		blackBoard.verticalAxis = Mathf.Lerp(blackBoard.verticalAxis, blackBoard.targetVerticalAxis, num2 * Time.deltaTime);
		blackBoard.speedRate = Mathf.Lerp(blackBoard.speedRate, magnitude, 1f - Mathf.Exp((0f - blackBoard.forwardAxisSharpness) * Time.deltaTime));
		entity.SetAnimatorFloat(AnimParamHash.InputDirectionMagnitude, magnitude);
		entity.SetAnimatorFloat(AnimParamHash.SpeedRate, Mathf.Abs(blackBoard.speedRate));
		entity.SetAnimatorFloat(AnimParamHash.HorizontalAxis, blackBoard.horizontalAxis);
		entity.SetAnimatorFloat(AnimParamHash.VerticalAxis, blackBoard.verticalAxis);
		entity.data.characterControlProperty.SetMovementDirection(blackBoard.movementDirection);
		entity.data.moveProperty.SetMoveDirection(blackBoard.movementDirection);
	}

	public override void OnReset()
	{
		base.OnReset();
		m_sprintVelocityCurve = null;
		_animationSpeed = MyFloat.Zero;
	}

	public override void LateFixedUpdate()
	{
		UpdateAnimatorParam();
		base.LateFixedUpdate();
	}

	private void UpdateAnimatorParam()
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		Lens.Gameplay.Modules.BigWorld.PlayableAnimator.PlayableAnimator playableAnimator = entity?.data.animator;
		if (playableAnimator == null)
		{
			return;
		}
		float speedReviseRatio = entity.data.aliveProperty.SpeedReviseRatio;
		float battlePropertyCurrentValue = entity.data.aliveProperty.GetBattlePropertyCurrentValue(46, isRatio: true);
		float num = speedReviseRatio * battlePropertyCurrentValue;
		if (!(_animationSpeed == num))
		{
			_animationSpeed = ((num > 0f) ? num : 1f);
			playableAnimator.SetFloat(AnimParamHash.RunSpeedRate, _animationSpeed);
			if (entity is MountEntity mountEntity)
			{
				(mountEntity.data.rider?.GetEntity<AliveEntity>())?.data.animator.SetFloat(AnimParamHash.RiderSpeedRate, _animationSpeed);
			}
		}
	}
}
