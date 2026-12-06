public class SkillDX69 : GridBaseSkillCtrl
{
	public override void Start(PerformData performData, GridVector pos, string effectId)
	{
		base.Start(performData, pos, effectId);
		SkillDX69_ModifyAttributeTempBuff skillDX69_ModifyAttributeTempBuff = new SkillDX69_ModifyAttributeTempBuff(_effectParam, _gridCtrl);
		_gridCtrl.BuffContainer.OnlyAddBuff(skillDX69_ModifyAttributeTempBuff);
		skillDX69_ModifyAttributeTempBuff.Execute(performData);
	}
}
