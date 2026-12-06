public class SkillDX80 : GridBaseSkillCtrl
{
	public override void Start(PerformData performData, GridVector pos, string effectId)
	{
		base.Start(performData, pos, effectId);
		SkillDX80_BornPointBuff skillDX80_BornPointBuff = new SkillDX80_BornPointBuff(_effectParam, _gridCtrl);
		_gridCtrl.BuffContainer.OnlyAddBuff(skillDX80_BornPointBuff);
		skillDX80_BornPointBuff.Execute(performData);
		SkillDX80Trigger.inst.AddDX80Grid(skillDX80_BornPointBuff);
	}
}
