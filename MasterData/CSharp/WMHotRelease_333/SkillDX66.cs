public class SkillDX66 : GridBaseSkillCtrl
{
	public override void Start(PerformData performData, GridVector pos, string effectId)
	{
		base.Start(performData, pos, effectId);
		SkillDX66_ImmnueSnowstormBuff skillDX66_ImmnueSnowstormBuff = new SkillDX66_ImmnueSnowstormBuff(_gridCtrl);
		_gridCtrl.BuffContainer.OnlyAddBuff(skillDX66_ImmnueSnowstormBuff);
		skillDX66_ImmnueSnowstormBuff.Execute(performData);
	}
}
