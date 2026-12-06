public class SkillDX82 : GridBaseSkillCtrl
{
	public override void Start(PerformData performData, GridVector pos, string effectId)
	{
		base.Start(performData, pos, effectId);
		SkillDX82_BlockChangeBuff skillDX82_BlockChangeBuff = new SkillDX82_BlockChangeBuff(_effectParam, _gridCtrl);
		_gridCtrl.BuffContainer.OnlyAddBuff(skillDX82_BlockChangeBuff);
		skillDX82_BlockChangeBuff.Execute(performData);
	}
}
