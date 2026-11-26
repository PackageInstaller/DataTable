using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Common;

public class RunState : BaseState
{
	private bool activeIK;

	protected override AnimationCurve RotateVelocityCurve
	{
		get
		{
			MyCurve myCurve = BattleConfigManager.Data?.runRotateVelocityCurve;
			if (myCurve == null)
			{
				return base.RotateVelocityCurve;
			}
			return myCurve.ChangeToAnimationCurve();
		}
	}

	public override void Initialize(EntityHandle entity)
	{
		base.Initialize(entity);
	}

	public override bool CanEnter(long stateId)
	{
		return true;
	}

	public override void OnUpdate()
	{
		SlopeCheck();
		if (((time > 0.5f) & !activeIK) && EntityManager.MainPlayer.GetEntity<PlayerEntity>().data.onWalk)
		{
			HeroSetIKWeightTransmitArgs heroSetIKWeightTransmitArgs = ClassManager.Get<HeroSetIKWeightTransmitArgs>();
			heroSetIKWeightTransmitArgs.weight = 1f;
			m_entity.GetEntity<AliveEntity>().Transmit(ETransmitType.SetIKWeight, heroSetIKWeightTransmitArgs);
			heroSetIKWeightTransmitArgs.Free();
			activeIK = true;
		}
	}

	private void SlopeCheck()
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (!entity.data.isMainControl)
		{
			return;
		}
		if (entity.characterMovement.CheckSlopeLimit(30f))
		{
			if (Vector3.Dot(entity.transform.forward, entity.characterMovement.groundNormal) > 0f)
			{
				blackBoard.slopAngle = -1f;
			}
			else
			{
				blackBoard.slopAngle = 1f;
			}
		}
		else
		{
			blackBoard.slopAngle = 0f;
		}
	}

	public override bool CanLeave(long toStateId)
	{
		return true;
	}

	public override void Leave(long toStateId)
	{
		blackBoard.slopAngle = 0f;
		m_entity.GetEntity<AliveEntity>().data.animator.SetBool(AnimParamHash.Running, value: false);
		base.Leave(toStateId);
		FsmStateData fsmStateData = m_entity.entity.state.fsmConfig.GetFsmStateData(toStateId);
		if (fsmStateData == null || fsmStateData.stateType != EFsmStateType.Idle)
		{
			HeroSetIKWeightTransmitArgs heroSetIKWeightTransmitArgs = ClassManager.Get<HeroSetIKWeightTransmitArgs>();
			heroSetIKWeightTransmitArgs.weight = 0f;
			m_entity.GetEntity<AliveEntity>().Transmit(ETransmitType.SetIKWeight, heroSetIKWeightTransmitArgs);
			heroSetIKWeightTransmitArgs.Free();
		}
	}

	public override void OnReset()
	{
		base.OnReset();
		activeIK = false;
	}

	protected override void EnterDefaultPose()
	{
		m_entity.GetEntity<AliveEntity>().data.animator.SetInteger(AnimParamHash.MoveStateEnum, 2);
		m_entity.GetEntity<AliveEntity>().data.animator.SetBool(AnimParamHash.Running, value: true);
		activeIK = false;
	}

	public override Vector3 CalcDesiredVelocity()
	{
		if (!m_entity.GetEntity<AliveEntity>().data.controlProperty.canMove)
		{
			return Vector3.zero;
		}
		return base.CalcDesiredVelocity();
	}
}
