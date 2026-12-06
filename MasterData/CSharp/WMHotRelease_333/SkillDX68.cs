public class SkillDX68 : GridBaseSkillCtrl
{
	public override void Start(PerformData performData, GridVector pos, string effectId)
	{
		base.Start(performData, pos, effectId);
		SkillDX68_SnowGridBuff skillDX68_SnowGridBuff = new SkillDX68_SnowGridBuff(_effectParam, _gridCtrl);
		_gridCtrl.BuffContainer.OnlyAddBuff(skillDX68_SnowGridBuff);
		skillDX68_SnowGridBuff.Execute(performData);
	}
}
