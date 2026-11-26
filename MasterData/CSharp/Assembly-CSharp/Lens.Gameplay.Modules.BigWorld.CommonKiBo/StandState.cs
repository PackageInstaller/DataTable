using Lens.Gameplay.Modules.BigWorld.Common;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;

namespace Lens.Gameplay.Modules.BigWorld.CommonKiBo;

public class StandState : BaseState
{
	private bool hasLeave;

	private float standTime;

	public override void OnUpdate()
	{
		if (time > standTime)
		{
			OnLeave();
		}
	}

	public override void OnFixedUpdate()
	{
	}

	public override bool CanLeave(long toStateId)
	{
		if (time > standTime)
		{
			return true;
		}
		return false;
	}

	public override bool CanEnter(long stateId)
	{
		return true;
	}

	public override void Leave(long toStateId)
	{
		OnLeave();
		base.Leave(toStateId);
	}

	private void OnLeave()
	{
		if (!hasLeave)
		{
			ControlPropertyUtility.RemoveControlProperty(m_data, EControlElementType.StandUp);
			hasLeave = true;
		}
	}

	protected override void EnterDefaultPose()
	{
		if (m_entity.GetEntity<AliveEntity>().data.entityType != EEntityType.Hero)
		{
			m_entity.GetEntity<AliveEntity>().data.animator.SetBool(AnimParamHash.Downing, value: false);
		}
		switch (m_data.controlProperty.currentMoveType)
		{
		case ControlProperty.EMoveType.Ground:
			standTime = m_entity.GetEntity<AliveEntity>().data.animator.GetAnimatorStateLength("Stand", 0).Value * 0.9f;
			break;
		case ControlProperty.EMoveType.Air:
			standTime = m_entity.GetEntity<AliveEntity>().data.animator.GetAnimatorStateLength("Stand_Air", 0).Value * 0.9f;
			break;
		case ControlProperty.EMoveType.WaterSurface:
			standTime = m_entity.GetEntity<AliveEntity>().data.animator.GetAnimatorStateLength("Stand_Water", 0).Value * 0.9f;
			break;
		}
		hasLeave = false;
		ControlPropertyUtility.AddControlProperty(m_data, EControlElementType.StandUp);
	}
}
