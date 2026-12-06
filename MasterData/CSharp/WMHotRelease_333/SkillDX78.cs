public class SkillDX78 : GridBaseSkillCtrl
{
	public override void Start(PerformData performData, GridVector pos, string effectId)
	{
		base.Start(performData, pos, effectId);
		SkillDX78_PreviewGridRangeBuff skillDX78_PreviewGridRangeBuff = new SkillDX78_PreviewGridRangeBuff(_effectParam, _gridCtrl);
		_gridCtrl.BuffContainer.OnlyAddBuff(skillDX78_PreviewGridRangeBuff);
		skillDX78_PreviewGridRangeBuff.Execute(performData);
	}
}
