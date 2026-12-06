public class SkillDX63 : GridBaseSkillCtrl
{
	public override void Start(PerformData performData, GridVector pos, string effectId)
	{
		base.Start(performData, pos, effectId);
		SkillDX63_IceBreakBuff skillDX63_IceBreakBuff = new SkillDX63_IceBreakBuff(_gridCtrl);
		_gridCtrl.BuffContainer.OnlyAddBuff(skillDX63_IceBreakBuff);
		skillDX63_IceBreakBuff.Execute(performData);
	}
}
