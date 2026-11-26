using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Mount;

public class RunWState : MountWaterSurfaceState
{
	private const string RunSpeedRate = "RunSpeedRate";

	private const string RiderSpeedRate = "RiderSpeedRate";

	private int _runSpeedRateHash;

	private int _riderSpeedRateHash;

	private MyFloat _animationSpeed;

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
	}

	public override bool CanLeave(long toStateId)
	{
		return true;
	}

	public override void Leave(long toStateId)
	{
		_animationSpeed = MyFloat.Zero;
		blackBoard.slopAngle = 0f;
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (entity == null)
		{
			MJLog.LogError("entity is null", ELogModule.Entity);
			return;
		}
		entity.characterMovement.constrainToGround = true;
		entity.data.controlProperty.SetForceReceiveInput(EInputEventType.Jump, b: false);
		entity.data.animator.SetBool(AnimParamHash.Running, value: false);
		entity.data.controlProperty.SetCanUseGravity(canUseGravity: true);
		base.Leave(toStateId);
	}

	protected override void EnterDefaultPose()
	{
		base.EnterDefaultPose();
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (entity == null)
		{
			MJLog.LogError("entity is null", ELogModule.Entity);
			return;
		}
		entity.characterMovement.constrainToGround = true;
		entity.data.controlProperty.SetCanUseGravity(canUseGravity: false);
		entity.data.controlProperty.SetForceReceiveInput(EInputEventType.Jump, b: true);
		entity.data.animator.SetInteger(AnimParamHash.MoveStateEnum, 2);
		entity.data.animator.SetBool(AnimParamHash.Running, value: true);
		float speedReviseRatio = entity.data.aliveProperty.SpeedReviseRatio;
		float battlePropertyCurrentValue = entity.data.aliveProperty.GetBattlePropertyCurrentValue(48, isRatio: true);
		float num = speedReviseRatio * battlePropertyCurrentValue;
		_animationSpeed = ((num > 0f) ? num : 1f);
		entity.data.animator.SetFloat(_runSpeedRateHash, _animationSpeed);
		if (entity is MountEntity mountEntity)
		{
			(mountEntity.data.rider?.GetEntity<AliveEntity>())?.data.animator.SetFloat(_riderSpeedRateHash, _animationSpeed);
		}
		SetOffsetTime(ControlProperty.EMoveType.WaterSurface);
	}

	public override Vector3 CalcDesiredVelocity()
	{
		if (!m_data.controlProperty.canMove)
		{
			return Vector3.zero;
		}
		MountEntity entity = p_MountEntity.GetEntity<MountEntity>();
		float num = entity.data.mountControlConfig.waterSurfaceMoveParam.runVelocityCurve.Evaluate(time + p_offsetTime);
		float battlePropertyCurrentValue = entity.data.aliveProperty.GetBattlePropertyCurrentValue(48, isRatio: true);
		float theoreticalSpeedNoScale = entity.GetTheoreticalSpeedNoScale(entity.data.aliveProperty.moveSpeed, entity.data.aliveProperty.SpeedReviseRatio * battlePropertyCurrentValue);
		Vector3 desiredVelocity = m_entity.entity.transform.forward * (num * theoreticalSpeedNoScale);
		return Swimming(desiredVelocity);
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
		float battlePropertyCurrentValue = entity.data.aliveProperty.GetBattlePropertyCurrentValue(48, isRatio: true);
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
