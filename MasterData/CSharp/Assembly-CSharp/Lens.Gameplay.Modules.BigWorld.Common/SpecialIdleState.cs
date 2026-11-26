namespace Lens.Gameplay.Modules.BigWorld.Common;

public class SpecialIdleState : BaseState
{
	protected override void EnterDefaultPose()
	{
		string text = (m_entity.GetEntity<AliveEntity>().data as NpcData)?.specialIdleAnim;
		if (!string.IsNullOrEmpty(text))
		{
			m_entity.GetEntity<AliveEntity>().data.animator.Play(text);
		}
	}

	public override bool CanLeave(long toStateId)
	{
		return true;
	}
}
