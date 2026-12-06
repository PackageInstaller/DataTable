public class SkillDX59 : GridBaseSkillCtrl
{
	public override void Start(PerformData performData, GridVector pos, string effectId)
	{
		base.Start(performData, pos, effectId);
		SkillDX59_OnBuildDestroyBuff skillDX59_OnBuildDestroyBuff = new SkillDX59_OnBuildDestroyBuff(_effectParam, _gridCtrl);
		_gridCtrl.BuffContainer.OnlyAddBuff(skillDX59_OnBuildDestroyBuff);
		skillDX59_OnBuildDestroyBuff.Execute(performData);
	}
}
