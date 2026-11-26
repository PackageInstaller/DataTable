using Lens.Gameplay.Modules.BigWorld.Common;

namespace Lens.Gameplay.Modules.BigWorld.Mount;

public class LeaveState : BaseState
{
	public override void OnUpdate()
	{
	}

	public override void OnFixedUpdate()
	{
	}

	public override void LateFixedUpdate()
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

	public override void Leave(long toStateId)
	{
		base.Leave(toStateId);
		m_entity.GetEntity<AliveEntity>().data.animator.lockState = false;
	}

	protected override void EnterDefaultPose()
	{
		switch (m_entity.GetEntity<AliveEntity>().data.controlProperty.currentMoveType)
		{
		case ControlProperty.EMoveType.Ground:
			m_entity.GetEntity<AliveEntity>().data.animator.Play("Idle_Mount");
			break;
		case ControlProperty.EMoveType.Air:
			m_entity.GetEntity<AliveEntity>().data.animator.Play("FlyIdle");
			break;
		case ControlProperty.EMoveType.WaterSurface:
		case ControlProperty.EMoveType.WaterUnder:
			m_entity.GetEntity<AliveEntity>().data.animator.Play("Idle_Mount_W");
			break;
		case ControlProperty.EMoveType.Glide:
			m_entity.GetEntity<AliveEntity>().data.animator.Play("FlyIdle_P");
			break;
		case ControlProperty.EMoveType.HookAir:
			m_entity.GetEntity<AliveEntity>().data.animator.Play("FlyIdle_H");
			break;
		}
		m_entity.GetEntity<AliveEntity>().data.animator.lockState = true;
		m_entity.GetEntity<AliveEntity>().state.ResetDefaultParameter();
	}

	public override void Move(bool addVelocity = false)
	{
	}
}
