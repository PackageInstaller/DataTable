public class SkillDX75 : GridBaseSkillCtrl
{
	public override void Start(PerformData performData, GridVector pos, string effectId)
	{
		base.Start(performData, pos, effectId);
		SkillDX75_IgnoreDamageBuff skillDX75_IgnoreDamageBuff = new SkillDX75_IgnoreDamageBuff(_effectParam, _gridCtrl);
		_gridCtrl.BuffContainer.OnlyAddBuff(skillDX75_IgnoreDamageBuff);
		skillDX75_IgnoreDamageBuff.Execute(performData);
	}
}
