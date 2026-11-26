using Lens.Gameplay.Modules.BigWorld.Common;

namespace Lens.Gameplay.Modules.BigWorld.PlayerState;

public class JointStrikeSkillState : BaseState
{
	protected override void EnterDefaultPose()
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		entity.state.SetBool(entity.state.globalData.OnJointStrikeSkill, v: true);
	}

	public override bool CanLeave(long toStateId)
	{
		return true;
	}

	public override void Leave(long toStateId)
	{
		base.Leave(toStateId);
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		entity.state.SetBool(entity.state.globalData.OnJointStrikeSkill, v: false);
	}
}
