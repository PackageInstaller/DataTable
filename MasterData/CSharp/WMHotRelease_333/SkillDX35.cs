public class SkillDX35 : GridBaseSkillCtrl
{
	public override void Start(PerformData performData, GridVector pos, string effectId)
	{
		base.Start(performData, pos, effectId);
		SkillDX35_OnBuildDestroyBuff skillDX35_OnBuildDestroyBuff = new SkillDX35_OnBuildDestroyBuff(_effectParam, _gridCtrl);
		if (!skillDX35_OnBuildDestroyBuff.InitFailed())
		{
			_gridCtrl.BuffContainer.OnlyAddBuff(skillDX35_OnBuildDestroyBuff);
			skillDX35_OnBuildDestroyBuff.Execute(performData);
		}
	}
}
