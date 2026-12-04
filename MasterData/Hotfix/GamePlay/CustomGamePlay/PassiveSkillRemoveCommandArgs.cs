namespace CustomGamePlay;

public class PassiveSkillRemoveCommandArgs : PassiveCommandArgs
{
	public PassiveSkillBase? PassiveSkill;

	public PassiveSkillRemoveCommandArgs()
	{
		OwnerCommandID = CommandID.EOnPassiveSkillRemove;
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
