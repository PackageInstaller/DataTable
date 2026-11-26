using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.BigWorld.CharacterMovement;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Mount;

public class HookFlySprintState : BaseHookAirState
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
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (entity == null)
		{
			MJLog.LogError("entity is null", ELogModule.Entity);
			return;
		}
		blackBoard.limitInputPlanar = false;
		MountControlUtility.SetDodgeCoolDown(m_entity, EFsmStateType.HookFlySprint);
		entity.characterMovement.constrainToGround = false;
		entity.data.moveProperty.SetIgnoreSlide(_ignoreSlide: true);
		entity.data.controlProperty.SetCanSkill(canSkill: false);
		entity.data.controlProperty.SetCanAttack(canAttack: false);
		entity.data.controlProperty.SetFreezeSkillSlot(ESkillSlotType.AerialAttack, canUse: false);
		entity.CrossFade("Sprint_F_H", entity.data.characterControlProperty.mountSprintTransientTime);
		entity.SetAnimatorBool(AnimParamHash.Sprinting, value: true);
		m_sprintVelocityCurve = m_data.characterControlProperty.mountHookFlySprintVelocityCurve;
		duration = m_sprintVelocityCurve.keys[m_sprintVelocityCurve.length - 1].time;
		sprintTime = 0f;
		float speedReviseRatio = entity.data.aliveProperty.SpeedReviseRatio;
		float battlePropertyCurrentValue = entity.data.aliveProperty.GetBattlePropertyCurrentValue(47, isRatio: true);
		float num = speedReviseRatio * battlePropertyCurrentValue;
		_animationSpeed = ((num > 0f) ? num : 1f);
		entity.data.animator.SetFloat(AnimParamHash.RunSpeedRate, _animationSpeed);
		if (entity is MountEntity mountEntity)
		{
			(mountEntity.data.rider?.GetEntity<AliveEntity>())?.data.animator.SetFloat(AnimParamHash.RiderSpeedRate, _animationSpeed);
		}
		entity.state.SetBool(entity.state.globalData.HookFly, v: true);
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
		float battlePropertyCurrentValue = entity.data.aliveProperty.GetBattlePropertyCurrentValue(47, isRatio: true);
		float theoreticalSpeedNoScale = entity.GetTheoreticalSpeedNoScale(entity.data.aliveProperty.fastRunSpeedFactor, entity.data.aliveProperty.SpeedReviseRatio * battlePropertyCurrentValue);
		Vector3 vector = entity.data.characterControlProperty.GetMovementDirection().normalized;
		if (vector.magnitude < 0.1f)
		{
			vector = entity.transform.forward;
		}
		return vector * (num * theoreticalSpeedNoScale);
	}

	protected override void RotateWithCurve()
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (entity == null)
		{
			MJLog.LogError("entity is null", ELogModule.Entity);
			return;
		}
		Vector3 vector = new Vector3(entity.data.inputVector.x, 0f, entity.data.inputVector.y);
		if (vector != Vector3.zero)
		{
			blackBoard.targetRotationAngle = Vector3.SignedAngle(entity.transform.forward, vector, Vector3.up);
			float num = Mathf.Abs(blackBoard.targetRotationAngle);
			float num2 = entity.data.characterControlProperty.mountFlyRotateVelocityCurve.Evaluate(num);
			entity.characterMovement.RotateTowards((entity.data.characterControlProperty.flyRotationRate >= 0f) ? vector : (-vector), num2 * blackBoard.deltaTime);
		}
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
		if (stateType == EFsmStateType.LandOn || stateType == EFsmStateType.HookFlyDismount || stateType == EFsmStateType.LandOnW)
		{
			return true;
		}
		if (sprintTime >= duration)
		{
			return true;
		}
		if (entity.data.animator.GetCurrentStateName(0) != "Sprint_F_H" && entity.state.globalData.movementInput == Vector2.zero)
		{
			return true;
		}
		return false;
	}

	public override void Move(bool addVelocity = false)
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (entity == null)
		{
			MJLog.LogError("entity is null", ELogModule.Entity);
			return;
		}
		Vector3 submitVelocity = CalcDesiredVelocity();
		Vector3 velocity = entity.data.characterControlProperty.RideFlyVelocity(m_entity, submitVelocity, blackBoard.flyVerticalDir == -1);
		entity.characterMovement.velocity = velocity;
		entity.characterMovement.Move(blackBoard.deltaTime);
	}

	public override void Leave(long toStateId)
	{
		blackBoard.limitInputPlanar = true;
		_animationSpeed = MyFloat.Zero;
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (entity == null)
		{
			MJLog.LogError("entity is null", ELogModule.Entity);
			base.Leave(toStateId);
			return;
		}
		entity.characterMovement.constrainToGround = true;
		entity.SetAnimatorBool(AnimParamHash.Sprinting, value: false);
		entity.data.moveProperty.SetIgnoreSlide(_ignoreSlide: false);
		entity.data.controlProperty.SetCanSkill(canSkill: true);
		entity.data.controlProperty.SetCanAttack(canAttack: true);
		entity.data.controlProperty.SetFreezeSkillSlot(ESkillSlotType.AerialAttack, canUse: true);
		base.Leave(toStateId);
	}

	protected override void UpdateStateParameter_localControlled()
	{
		float magnitude = blackBoard.movementDirection.magnitude;
		int flyVerticalDir = blackBoard.flyVerticalDir;
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (entity == null)
		{
			MJLog.LogError("entity is null", ELogModule.Entity);
			return;
		}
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
			blackBoard.targetVerticalAxis = Mathf.Clamp((90f - Vector3.Angle(blackBoard.movementDirection, Vector3.up)) / 30f, blackBoard.flyVerticalMin, 1f);
		}
		if (flyVerticalDir != 0)
		{
			blackBoard.targetVerticalAxis = Mathf.Max(flyVerticalDir, blackBoard.flyVerticalMin);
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
		entity.state.SetInteger(entity.state.globalData.FlyVerticalDir, flyVerticalDir);
		entity.SetAnimatorFloat(AnimParamHash.InputDirectionMagnitude, magnitude);
		entity.SetAnimatorFloat(AnimParamHash.SpeedRate, Mathf.Abs(blackBoard.speedRate));
		entity.SetAnimatorFloat(AnimParamHash.HorizontalAxis, blackBoard.horizontalAxis);
		entity.SetAnimatorFloat(AnimParamHash.VerticalAxis, blackBoard.verticalAxis);
	}

	protected override void UpdateStateParameter_RemoteControlled()
	{
		UpdateStateParameter_localControlled();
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
		float battlePropertyCurrentValue = entity.data.aliveProperty.GetBattlePropertyCurrentValue(47, isRatio: true);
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
