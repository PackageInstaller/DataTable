public class SkillDX26 : GridBaseSkillCtrl
{
	public override void Start(PerformData performData, GridVector pos, string effectId)
	{
		base.Start(performData, pos, effectId);
		SkillDX26_ForbidMoveBuff skillDX26_ForbidMoveBuff = new SkillDX26_ForbidMoveBuff(_effectParam, _gridCtrl);
		_gridCtrl.BuffContainer.OnlyAddBuff(skillDX26_ForbidMoveBuff);
		skillDX26_ForbidMoveBuff.Execute(performData);
	}
}
