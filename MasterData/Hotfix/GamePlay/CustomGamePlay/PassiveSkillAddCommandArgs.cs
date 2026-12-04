namespace CustomGamePlay;

public class PassiveSkillAddCommandArgs : PassiveCommandArgs
{
	public PassiveSkillBase? PassiveSkill;

	public PassiveSkillAddCommandArgs()
	{
		OwnerCommandID = CommandID.EOnPassiveSkillAdd;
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
