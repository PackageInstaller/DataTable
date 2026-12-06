using System.Collections.Generic;

public class Skill15078Condition : SkillUseCondition
{
	public override SkillUseData CheckUse(BaseUnitCtrl unit, SkillInfo skill, GridVector usePos, bool canMove = false)
	{
		SkillUseData battleData = BattleDataPool.Inst.GetBattleData<SkillUseData>();
		if (RoundManager.inst.CurRound <= 3)
		{
			return battleData;
		}
		unit.view.SetDefaultIndicatorDir();
		Dictionary<int, BaseUnitCtrl> dictionary = FindTargetHelper.SearchAttackTargets(unit.model);
		if (dictionary.Count != 0)
		{
			return battleData;
		}
		List<BaseUnitCtrl> skillTargets = SkillTargetsHelper.GetSkillTargets(unit.model, skill.skBase, unit.model.pos);
		battleData.Targets.AddRange(skillTargets);
		battleData.CanUse = true;
		return battleData;
	}
}
