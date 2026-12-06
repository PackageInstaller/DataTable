public class SkillDX39 : GridBaseSkillCtrl
{
	public override void Start(PerformData performData, GridVector pos, string effectId)
	{
		base.Start(performData, pos, effectId);
		if (_gridCtrl.hasUnit)
		{
			SkillDX39_OnBuildDestroyBuff skillDX39_OnBuildDestroyBuff = new SkillDX39_OnBuildDestroyBuff(_effectParam, _gridCtrl);
			_gridCtrl.BuffContainer.OnlyAddBuff(skillDX39_OnBuildDestroyBuff);
			skillDX39_OnBuildDestroyBuff.Execute(performData);
		}
	}
}
