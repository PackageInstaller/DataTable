public class SkillDX73 : GridBaseSkillCtrl
{
	public override void Start(PerformData performData, GridVector pos, string effectId)
	{
		base.Start(performData, pos, effectId);
		SkillDX73_AddBuffToUnits skillDX73_AddBuffToUnits = new SkillDX73_AddBuffToUnits(_effectParam, _gridCtrl);
		_gridCtrl.BuffContainer.OnlyAddBuff(skillDX73_AddBuffToUnits);
		skillDX73_AddBuffToUnits.Execute(performData);
	}
}
