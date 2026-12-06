public class SkillDX45 : GridBaseSkillCtrl
{
	public override void Start(PerformData performData, GridVector pos, string effectId)
	{
		base.Start(performData, pos, effectId);
		if (_gridCtrl.hasUnit)
		{
			SkillDX45_OnBuildDestroyBuff skillDX45_OnBuildDestroyBuff = new SkillDX45_OnBuildDestroyBuff(_gridCtrl);
			_gridCtrl.BuffContainer.OnlyAddBuff(skillDX45_OnBuildDestroyBuff);
			skillDX45_OnBuildDestroyBuff.Execute(performData);
		}
	}
}
