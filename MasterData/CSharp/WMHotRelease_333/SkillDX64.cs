public class SkillDX64 : GridBaseSkillCtrl
{
	public override void Start(PerformData performData, GridVector pos, string effectId)
	{
		base.Start(performData, pos, effectId);
		SkillDX64_IceCaveBuff skillDX64_IceCaveBuff = new SkillDX64_IceCaveBuff(_gridCtrl);
		_gridCtrl.BuffContainer.OnlyAddBuff(skillDX64_IceCaveBuff);
		skillDX64_IceCaveBuff.Execute(performData);
	}
}
