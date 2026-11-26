namespace Lens.Gameplay.Modules.BigWorld.Common;

public class StandState : BaseState
{
	private bool hasLeave;

	private float standTime;

	private bool m_dodgeForceReceive;

	public override void OnUpdate()
	{
		if (m_entity.GetEntity<AliveEntity>().data.entityType == EEntityType.Hero)
		{
			if (time >= BattleConfigManager.Data.standUpControlTime)
			{
				OnLeave();
			}
			if (time >= BattleConfigManager.Data.standUpDisableDodgeTime)
			{
				SetReceiveDodge();
			}
		}
		if (m_entity.GetEntity<AliveEntity>().data.animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 0.8999999761581421)
		{
			m_entity.GetEntity<AliveEntity>().state.SetTrigger(m_entity.GetEntity<AliveEntity>().state.globalData.Idle);
		}
	}

	public override void OnFixedUpdate()
	{
	}

	public override bool CanLeave(long toStateId)
	{
		return true;
	}

	public override bool CanEnter(long stateId)
	{
		return true;
	}

	private void SetReceiveDodge()
	{
		if (!m_dodgeForceReceive)
		{
			m_entity.GetEntity<AliveEntity>().data.controlProperty.SetForceReceiveInput(EInputEventType.Dodge, b: true);
			m_dodgeForceReceive = true;
		}
	}

	public override void Leave(long toStateId)
	{
		OnLeave();
		if (m_dodgeForceReceive)
		{
			m_entity.GetEntity<AliveEntity>().data.controlProperty.SetForceReceiveInput(EInputEventType.Dodge, b: false);
		}
		m_dodgeForceReceive = false;
		base.Leave(toStateId);
	}

	private void OnLeave()
	{
		if (!hasLeave)
		{
			ControlPropertyUtility.RemoveControlProperty(m_entity.GetEntity<AliveEntity>().data, EControlElementType.StandUp);
			hasLeave = true;
		}
	}

	public override void OnReset()
	{
		base.OnReset();
		hasLeave = false;
		standTime = 0f;
		m_dodgeForceReceive = false;
	}

	protected override void EnterDefaultPose()
	{
		m_dodgeForceReceive = false;
		hasLeave = false;
		ControlPropertyUtility.AddControlProperty(m_entity.GetEntity<AliveEntity>().data, EControlElementType.StandUp);
	}
}
