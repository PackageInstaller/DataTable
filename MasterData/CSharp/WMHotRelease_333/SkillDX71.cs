public class SkillDX71 : GridBaseSkillCtrl
{
	public override void Start(PerformData performData, GridVector pos, string effectId)
	{
		base.Start(performData, pos, effectId);
		SkillDX71_TrapBuff skillDX71_TrapBuff = new SkillDX71_TrapBuff(_effectParam, _gridCtrl);
		_gridCtrl.BuffContainer.OnlyAddBuff(skillDX71_TrapBuff);
		skillDX71_TrapBuff.Execute(performData);
	}
}
