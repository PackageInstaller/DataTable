public class SkillDX70 : GridBaseSkillCtrl
{
	public override void Start(PerformData performData, GridVector pos, string effectId)
	{
		base.Start(performData, pos, effectId);
		SkillDX70_RoundTriggerAndAddBuff skillDX70_RoundTriggerAndAddBuff = new SkillDX70_RoundTriggerAndAddBuff(_effectParam, _gridCtrl);
		_gridCtrl.BuffContainer.OnlyAddBuff(skillDX70_RoundTriggerAndAddBuff);
		skillDX70_RoundTriggerAndAddBuff.Execute(performData);
	}
}
