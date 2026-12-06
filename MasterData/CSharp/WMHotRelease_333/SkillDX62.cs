public class SkillDX62 : GridBaseSkillCtrl
{
	public override void Start(PerformData performData, GridVector pos, string effectId)
	{
		base.Start(performData, pos, effectId);
		SkillDX62_IceMoveBuff skillDX62_IceMoveBuff = new SkillDX62_IceMoveBuff(_gridCtrl);
		_gridCtrl.BuffContainer.OnlyAddBuff(skillDX62_IceMoveBuff);
		skillDX62_IceMoveBuff.Execute(performData);
	}
}
