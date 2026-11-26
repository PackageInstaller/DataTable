using Azur.Gameplay.Log;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Mount;

public class RunState : BaseGroundState
{
	private const string RunSpeedRate = "RunSpeedRate";

	private const string RiderSpeedRate = "RiderSpeedRate";

	private int _runSpeedRateHash;

	private int _riderSpeedRateHash;

	private bool activeIK;

	private MyFloat _animationSpeed;

	protected override AnimationCurve RotateVelocityCurve => m_entity.GetEntity<AliveEntity>().data.characterControlProperty.mountRotateVelocityCurve;

	public override void Initialize(EntityHandle entityHandle)
	{
		_runSpeedRateHash = "RunSpeedRate".GetHashCode();
		_riderSpeedRateHash = "RiderSpeedRate".GetHashCode();
		base.Initialize(entityHandle);
	}

	public override bool CanEnter(long stateId)
	{
		return true;
	}

	public override void OnUpdate()
	{
		if ((time > 0.5f) & !activeIK)
		{
			using (HeroSetIKWeightTransmitArgs heroSetIKWeightTransmitArgs = ClassManager.Get<HeroSetIKWeightTransmitArgs>())
			{
				heroSetIKWeightTransmitArgs.weight = 1f;
				m_entity.entity?.Transmit(ETransmitType.SetIKWeight, heroSetIKWeightTransmitArgs);
				activeIK = true;
			}
		}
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
			playableAnimator.SetFloat(_runSpeedRateHash, _animationSpeed);
			if (entity is MountEntity mountEntity)
			{
				(mountEntity.data.rider?.GetEntity<AliveEntity>())?.data.animator.SetFloat(_riderSpeedRateHash, _animationSpeed);
			}
		}
	}

	public override bool CanLeave(long toStateId)
	{
		return true;
	}

	public override void Leave(long toStateId)
	{
		blackBoard.slopAngle = 0f;
		_animationSpeed = MyFloat.Zero;
		m_entity.entity.data.animator.SetBool(AnimParamHash.Running, value: false);
		base.Leave(toStateId);
	}

	protected override void EnterDefaultPose()
	{
		activeIK = false;
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (entity == null)
		{
			MJLog.LogError("entity is null", ELogModule.Entity);
			return;
		}
		entity.data.animator.SetInteger(AnimParamHash.MoveStateEnum, 2);
		entity.data.animator.SetBool(AnimParamHash.Running, value: true);
		float speedReviseRatio = entity.data.aliveProperty.SpeedReviseRatio;
		float battlePropertyCurrentValue = entity.data.aliveProperty.GetBattlePropertyCurrentValue(46, isRatio: true);
		float num = speedReviseRatio * battlePropertyCurrentValue;
		_animationSpeed = ((num > 0f) ? num : 1f);
		entity.data.animator.SetFloat(_runSpeedRateHash, _animationSpeed);
		if (entity is MountEntity mountEntity)
		{
			(mountEntity.data.rider?.GetEntity<AliveEntity>())?.data.animator.SetFloat(_riderSpeedRateHash, _animationSpeed);
		}
		SetOffsetTime(ControlProperty.EMoveType.Ground);
	}

	public override Vector3 CalcDesiredVelocity()
	{
		MountEntity entity = m_entity.GetEntity<MountEntity>();
		if (entity == null || !entity.data.controlProperty.canMove)
		{
			return Vector3.zero;
		}
		float num = entity.data.mountControlConfig.groundMoveParam.runVelocityCurve.Evaluate(time + p_offsetTime);
		float battlePropertyCurrentValue = entity.data.aliveProperty.GetBattlePropertyCurrentValue(46, isRatio: true);
		float theoreticalSpeedNoScale = entity.GetTheoreticalSpeedNoScale(entity.data.aliveProperty.moveSpeed, entity.data.aliveProperty.SpeedReviseRatio * battlePropertyCurrentValue);
		return entity.transform.forward * (num * theoreticalSpeedNoScale);
	}
}
