public class Skill20102Condition : SkillUseCondition
{
	public override SkillUseData CheckUse(BaseUnitCtrl unit, SkillInfo skill, GridVector usePos, bool canMove = false)
	{
		SkillUseData battleData = BattleDataPool.Inst.GetBattleData<SkillUseData>();
		battleData.Targets.Add(unit);
		IndicatorDir indicatorDir = ((unit.model.faceTo != FaceTo.Right) ? IndicatorDir.Left : IndicatorDir.Right);
		unit.model.ChangeIndicatorDir(indicatorDir);
		battleData.CanUse = true;
		battleData.SkillDir = indicatorDir;
		return battleData;
	}
}
