using System.Collections.Generic;

public class Skill15106Condition : SkillUseCondition
{
	public override SkillUseData CheckUse(BaseUnitCtrl unit, SkillInfo skill, GridVector usePos, bool canMove = false)
	{
		SkillUseData battleData = BattleDataPool.Inst.GetBattleData<SkillUseData>();
		List<BaseUnitCtrl> skillTargets = SkillTargetsHelper.GetSkillTargets(unit.model, skill.skBase, usePos);
		if (skillTargets.Count == 0)
		{
			return battleData;
		}
		if (skillTargets.Count == 1)
		{
			IndicatorDir skillDir = ((unit.model.pos.x <= skillTargets.get_Item(0).model.pos.x) ? IndicatorDir.Right : IndicatorDir.Left);
			battleData.CanUse = true;
			battleData.Targets.AddRange(skillTargets);
			battleData.SkillDir = skillDir;
			return battleData;
		}
		battleData.CanUse = true;
		foreach (BaseUnitCtrl item in skillTargets)
		{
			if (unit.model.pos.ManhattanDistanceTo(item.model.pos) == 3)
			{
				IndicatorDir skillDir = ((unit.model.pos.x <= item.model.pos.x) ? IndicatorDir.Right : IndicatorDir.Left);
				battleData.Targets.Add(item);
				battleData.SkillDir = skillDir;
				return battleData;
			}
		}
		battleData.Targets.AddRange(skillTargets);
		return battleData;
	}
}
