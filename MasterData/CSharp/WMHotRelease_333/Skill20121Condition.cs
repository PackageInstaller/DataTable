using System.Collections.Generic;

public class Skill20121Condition : SkillUseCondition
{
	public override SkillUseData CheckUse(BaseUnitCtrl unit, SkillInfo skill, GridVector usePos, bool canMove = false)
	{
		SkillUseData battleData = BattleDataPool.Inst.GetBattleData<SkillUseData>();
		List<BaseUnitCtrl> list = null;
		IndicatorDir indicatorDir = IndicatorDir.None;
		for (IndicatorDir indicatorDir2 = IndicatorDir.Top; indicatorDir2 <= IndicatorDir.Right; indicatorDir2++)
		{
			unit.model.ChangeIndicatorDir(indicatorDir2);
			List<BaseUnitCtrl> skillTargetsForEnemy = SkillTargetsHelper.GetSkillTargetsForEnemy(unit.model, skill.skBase, usePos, skill.skBase.IsNeedTarget);
			if (indicatorDir == IndicatorDir.None)
			{
				list = skillTargetsForEnemy;
				indicatorDir = indicatorDir2;
			}
			else if (skillTargetsForEnemy.Count > list.Count)
			{
				list = skillTargetsForEnemy;
				indicatorDir = indicatorDir2;
			}
		}
		unit.model.ChangeIndicatorDir(indicatorDir);
		if (list != null && list.Count > 0)
		{
			battleData.Targets.AddRange(list);
		}
		battleData.CanUse = true;
		battleData.SkillDir = unit.model.curIndicatorDir;
		return battleData;
	}
}
