using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.BigWorld.CharacterMovement;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using Unity.Mathematics;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Mount;

public class HookFlyState : BaseHookAirState
{
	private enum EDiveType
	{
		Invalid = 0,
		Left = 2,
		Middle = 4,
		Right = 8
	}

	private const string RunSpeedRate = "RunSpeedRate";

	private const string RiderSpeedRate = "RiderSpeedRate";

	private int _runSpeedRateHash;

	private int _riderSpeedRateHash;

	private MyFloat _animationSpeed;

	private EDiveType m_diveType;

	private float m_runTime;

	private float m_maxHorizontalAxis = 45f;

	private float m_maxVerticalAxis = 45f;

	public override void Initialize(EntityHandle entityHandle)
	{
		_runSpeedRateHash = "RunSpeedRate".GetHashCode();
		_riderSpeedRateHash = "RiderSpeedRate".GetHashCode();
		base.Initialize(entityHandle);
	}

	public override void OnUpdate()
	{
	}

	public override void OnFixedUpdate()
	{
	}

	public override void LateFixedUpdate()
	{
		UpdateAnimatorParam();
		base.LateFixedUpdate();
	}

	public override bool CanLeave(long toStateId)
	{
		return true;
	}

	public override bool CanEnter(long stateId)
	{
		return true;
	}

	public override void Leave(long toStateId)
	{
		_animationSpeed = MyFloat.Zero;
		blackBoard.limitInputPlanar = true;
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (entity == null)
		{
			MJLog.LogError("entity is null", ELogModule.Entity);
			base.Leave(toStateId);
		}
		else
		{
			entity.characterMovement.constrainToGround = true;
			base.Leave(toStateId);
		}
	}

	protected override void EnterDefaultPose()
	{
		blackBoard.limitInputPlanar = false;
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (entity == null)
		{
			MJLog.LogError("entity is null", ELogModule.Entity);
			return;
		}
		if (entity.state.GetPreviousState() != EFsmStateType.HookFlySprint)
		{
			blackBoard.horizontalAxis = 0f;
			blackBoard.verticalAxis = 0f;
		}
		entity.characterMovement.constrainToGround = false;
		m_diveType = EDiveType.Invalid;
		float speedReviseRatio = entity.data.aliveProperty.SpeedReviseRatio;
		float battlePropertyCurrentValue = entity.data.aliveProperty.GetBattlePropertyCurrentValue(47, isRatio: true);
		float num = speedReviseRatio * battlePropertyCurrentValue;
		_animationSpeed = ((num > 0f) ? num : 1f);
		entity.data.animator.SetFloat(_runSpeedRateHash, _animationSpeed);
		if (entity is MountEntity mountEntity)
		{
			(mountEntity.data.rider?.GetEntity<AliveEntity>())?.data.animator.SetFloat(_riderSpeedRateHash, _animationSpeed);
		}
		SetOffsetTime(ControlProperty.EMoveType.HookAir);
		entity.state.SetBool(entity.state.globalData.HookFly, v: true);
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
		Flying(entity.data.characterControlProperty.RideFlyVelocity(m_entity, submitVelocity, blackBoard.flyVerticalDir == -1));
		entity.characterMovement.Move(blackBoard.deltaTime);
	}

	protected override Vector3 CalcDesiredCurveVelocity()
	{
		m_runTime += blackBoard.deltaTime;
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (entity == null)
		{
			MJLog.LogError("entity is null", ELogModule.Entity);
			return Vector3.zero;
		}
		MountEntity entity2 = p_MountEntity.GetEntity<MountEntity>();
		float num = entity2.data.mountControlConfig.hookAirMoveParam.runVelocityCurve.Evaluate(m_runTime + p_offsetTime);
		float battlePropertyCurrentValue = entity.data.aliveProperty.GetBattlePropertyCurrentValue(47, isRatio: true);
		float theoreticalSpeedNoScale = entity2.GetTheoreticalSpeedNoScale(entity2.data.aliveProperty.moveSpeed, entity2.data.aliveProperty.SpeedReviseRatio * battlePropertyCurrentValue);
		return entity.data.characterControlProperty.GetMovementDirection().normalized * (num * theoreticalSpeedNoScale);
	}

	protected override float GetMaxSpeed()
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (entity == null)
		{
			MJLog.LogError("entity is null", ELogModule.Entity);
			return 0f;
		}
		float battlePropertyCurrentValue = entity.data.aliveProperty.GetBattlePropertyCurrentValue(47, isRatio: true);
		return entity.GetTheoreticalSpeedNoScale(m_data.aliveProperty.moveSpeed, m_data.aliveProperty.SpeedReviseRatio * battlePropertyCurrentValue);
	}

	protected void Flying(Vector3 desiredVelocity)
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (entity == null)
		{
			MJLog.LogError("entity is null", ELogModule.Entity);
			return;
		}
		float friction = 0.5f * entity.data.characterControlProperty.flyingFriction;
		Vector3 vector = CalcVelocity(entity.characterMovement.velocity, desiredVelocity, friction, isFluid: true);
		Vector3 velocity = entity.transform.forward * Vector3.ProjectOnPlane(vector, Vector3.up).magnitude;
		velocity.y = vector.y;
		entity.characterMovement.velocity = velocity;
	}

	protected override void UpdateStateParameter_localControlled()
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (entity == null)
		{
			MJLog.LogError("entity is null", ELogModule.Entity);
			return;
		}
		float magnitude = blackBoard.movementDirection.magnitude;
		Vector3 vector = blackBoard.movementDirection.projectedOnPlane(Vector3.up);
		if (entity.state.globalData.movementDirection != Vector3.zero)
		{
			entity.state.SetBool(entity.state.globalData.Run, v: true);
			entity.SetAnimatorBool(AnimParamHash.Running, value: true);
		}
		else
		{
			entity.state.SetBool(entity.state.globalData.Run, v: false);
			entity.SetAnimatorBool(AnimParamHash.Running, value: false);
		}
		float flyRotationRate = entity.data.characterControlProperty.flyRotationRate;
		float flyRotationRate2 = entity.data.characterControlProperty.flyRotationRate;
		if (vector != Vector3.zero)
		{
			float num = Vector3.SignedAngle(entity.transform.forward, vector, Vector3.up);
			blackBoard.targetHorizontalAxis = num / m_maxHorizontalAxis;
			blackBoard.targetHorizontalAxis = Mathf.Clamp(blackBoard.targetHorizontalAxis, -1f, 1f);
		}
		Vector3 normalized = blackBoard.movementDirection.projectedOnPlane(entity.transform.right).normalized;
		if (math.dot(normalized, entity.transform.forward) < 0f)
		{
			normalized *= -1f;
		}
		if (normalized != Vector3.zero)
		{
			float num2 = -1f * Vector3.SignedAngle(entity.transform.forward, normalized, entity.transform.right);
			blackBoard.targetVerticalAxis = num2 / m_maxVerticalAxis;
			blackBoard.targetVerticalAxis = Mathf.Clamp(blackBoard.targetVerticalAxis, blackBoard.flyVerticalMin, 1f);
		}
		blackBoard.horizontalAxis = Mathf.Lerp(blackBoard.horizontalAxis, blackBoard.targetHorizontalAxis, flyRotationRate * Time.deltaTime);
		blackBoard.verticalAxis = Mathf.Lerp(blackBoard.verticalAxis, blackBoard.targetVerticalAxis, flyRotationRate2 * Time.deltaTime);
		entity.state.SetInteger(entity.state.globalData.FlyVerticalDir, blackBoard.flyVerticalDir);
		entity.SetAnimatorFloat(AnimParamHash.InputDirectionMagnitude, magnitude);
		entity.SetAnimatorFloat(AnimParamHash.StraightAngle, blackBoard.straightAngle);
		entity.SetAnimatorFloat(AnimParamHash.SpeedRate, Mathf.Abs(blackBoard.speedRate));
		entity.SetAnimatorFloat(AnimParamHash.HorizontalAxis, blackBoard.horizontalAxis);
		entity.SetAnimatorFloat(AnimParamHash.VerticalAxis, blackBoard.verticalAxis);
		entity.SetAnimatorInteger(AnimParamHash.FlyVerticalDir, Mathf.Max(blackBoard.flyVerticalDir, blackBoard.flyVerticalMin));
		AliveEntity aliveEntity = p_MountEntity.GetEntity<MountEntity>()?.data.rider?.GetEntity<AliveEntity>();
		aliveEntity?.SetAnimatorFloat(AnimParamHash.HorizontalAxis, blackBoard.horizontalAxis);
		aliveEntity?.SetAnimatorFloat(AnimParamHash.VerticalAxis, blackBoard.verticalAxis);
	}

	protected override void UpdateStateParameter_RemoteControlled()
	{
		UpdateStateParameter_localControlled();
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

	public override Vector3 CalcDesiredVelocity()
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (entity == null || !entity.data.controlProperty.canMove)
		{
			return Vector3.zero;
		}
		return base.CalcDesiredVelocity();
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
			playableAnimator.SetFloat(_runSpeedRateHash, _animationSpeed);
			if (entity is MountEntity mountEntity)
			{
				(mountEntity.data.rider?.GetEntity<AliveEntity>())?.data.animator.SetFloat(_riderSpeedRateHash, _animationSpeed);
			}
		}
	}
}
