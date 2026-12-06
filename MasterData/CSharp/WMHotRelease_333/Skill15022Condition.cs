using System.Collections.Generic;

public class Skill15022Condition : SkillUseCondition
{
	public override SkillUseData CheckUse(BaseUnitCtrl unit, SkillInfo skill, GridVector usePos, bool canMove = false)
	{
		SkillUseData battleData = BattleDataPool.Inst.GetBattleData<SkillUseData>();
		unit.view.SetDefaultIndicatorDir();
		List<BaseUnitCtrl> skillTargetsForEnemy = SkillTargetsHelper.GetSkillTargetsForEnemy(unit.model, skill.skBase, usePos, skill.skBase.IsNeedTarget);
		bool flag = false;
		for (int i = 0; i < skillTargetsForEnemy.Count; i++)
		{
			BaseUnitCtrl baseUnitCtrl = skillTargetsForEnemy.get_Item(i);
			if (unit.model.IsEnemyForce(baseUnitCtrl.model))
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			battleData.CanUse = true;
			battleData.Targets.AddRange(skillTargetsForEnemy);
		}
		return battleData;
	}
}
