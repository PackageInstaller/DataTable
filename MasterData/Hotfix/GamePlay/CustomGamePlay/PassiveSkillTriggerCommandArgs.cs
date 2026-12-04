namespace CustomGamePlay;

public class PassiveSkillTriggerCommandArgs : PassiveCommandArgs
{
	public PassiveSkillBase? PassiveSkill;

	public PassiveSkillTriggerCommandArgs()
	{
		OwnerCommandID = CommandID.EOnPassiveSkillTrigger;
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
