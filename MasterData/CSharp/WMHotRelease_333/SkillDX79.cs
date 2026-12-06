public class SkillDX79 : GridBaseSkillCtrl
{
	public override void Start(PerformData performData, GridVector pos, string effectId)
	{
		base.Start(performData, pos, effectId);
		SkillDX79_WinPointChangeBuff skillDX79_WinPointChangeBuff = new SkillDX79_WinPointChangeBuff(_effectParam, _gridCtrl);
		_gridCtrl.BuffContainer.OnlyAddBuff(skillDX79_WinPointChangeBuff);
		skillDX79_WinPointChangeBuff.Execute(performData);
		SkillDX79EnableCtrl.inst.RecordDXBuff(pos, skillDX79_WinPointChangeBuff);
	}
}
