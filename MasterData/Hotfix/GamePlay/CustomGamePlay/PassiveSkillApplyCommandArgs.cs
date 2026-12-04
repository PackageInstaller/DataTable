namespace CustomGamePlay;

public class PassiveSkillApplyCommandArgs : PassiveCommandArgs
{
	public PassiveSkillBase? PassiveSkill;

	public PassiveSkillApplyCommandArgs()
	{
		OwnerCommandID = CommandID.EOnPassiveSkillApply;
	}

	public void Init(PassiveSkillBase skill)
	{
		PassiveSkill = skill;
	}

	public override void OnReset()
	{
		base.OnReset();
		PassiveSkill = null;
	}
}
