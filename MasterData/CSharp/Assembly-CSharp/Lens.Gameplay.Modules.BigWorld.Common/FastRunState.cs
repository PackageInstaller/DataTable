using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Common;

public class FastRunState : BaseState
{
	protected override void EnterDefaultPose()
	{
		m_entity.GetEntity<AliveEntity>().state.SetBool(m_entity.GetEntity<AliveEntity>().state.globalData.FastRun, v: true);
		m_entity.GetEntity<AliveEntity>().data.animator.SetBool(AnimParamHash.FastRunning, value: true);
		m_entity.GetEntity<AliveEntity>().data.characterControlProperty.remoteEvadeFastRun = true;
	}

	public override bool CanEnter(long stateId)
	{
		return true;
	}

	public override void OnUpdate()
	{
		if (lastTime >= m_entity.GetEntity<AliveEntity>().data.characterControlProperty.fastRunSwitchTime && !m_entity.GetEntity<AliveEntity>().data.controlProperty.isEvadeKeyPressOverTime)
		{
			m_entity.GetEntity<AliveEntity>().data.characterControlProperty.remoteEvadeFastRun = false;
			m_entity.GetEntity<AliveEntity>().state.SetBool(m_entity.GetEntity<AliveEntity>().state.globalData.FastRun, v: false);
			m_entity.GetEntity<AliveEntity>().data.animator.SetBool(AnimParamHash.FastRunning, value: false);
		}
		else if (Vector3.Angle(m_entity.GetEntity<AliveEntity>().data.moveProperty.moveDirection, m_entity.GetEntity<AliveEntity>().data.transform.forward) > m_entity.GetEntity<AliveEntity>().data.characterControlProperty.turnAngle)
		{
			m_entity.GetEntity<AliveEntity>().state.SetTrigger(m_entity.GetEntity<AliveEntity>().state.globalData.Turn);
		}
	}

	public override void OnFixedUpdate()
	{
	}

	public override bool CanLeave(long toStateId)
	{
		return true;
	}

	public override Vector3 CalcDesiredVelocity()
	{
		if (!m_entity.GetEntity<AliveEntity>().data.controlProperty.canMove)
		{
			return Vector3.zero;
		}
		return base.CalcDesiredVelocity();
	}

	public override void Leave(long toStateId)
	{
		m_entity.GetEntity<AliveEntity>().data.characterControlProperty.remoteEvadeFastRun = false;
		base.Leave(toStateId);
	}
}
