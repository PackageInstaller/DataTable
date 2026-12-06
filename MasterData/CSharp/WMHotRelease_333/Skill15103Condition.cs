using System.Collections.Generic;

public class Skill15103Condition : SkillUseCondition
{
	private int _statusId = 503;

	public override SkillUseData CheckUse(BaseUnitCtrl unit, SkillInfo skill, GridVector usePos, bool canMove = false)
	{
		List<BaseUnitCtrl> skillTargets = SkillTargetsHelper.GetSkillTargets(unit.model, skill.skBase, unit.model.pos);
		SkillUseData battleData = BattleDataPool.Inst.GetBattleData<SkillUseData>();
		battleData.Targets.AddRange(skillTargets);
		battleData.CanUse = unit.BuffContainer.CheckHadBuff(_statusId);
		battleData.SkillDir = IndicatorDir.Left;
		return battleData;
	}
}
