using System.Collections.Generic;

public class Skill15100Condition : SkillUseCondition
{
	private List<int> _sisterIdList = new List<int> { 60032, 60034, 60039, 60041 };

	public override SkillUseData CheckUse(BaseUnitCtrl unit, SkillInfo skill, GridVector usePos, bool canMove = false)
	{
		SkillUseData battleData = BattleDataPool.Inst.GetBattleData<SkillUseData>();
		unit.view.SetDefaultIndicatorDir();
		List<BaseUnitCtrl> skillTargetsForEnemy = SkillTargetsHelper.GetSkillTargetsForEnemy(unit.model, skill.skBase, usePos, skill.skBase.IsNeedTarget);
		BaseUnitCtrl item = null;
		bool flag = false;
		for (int i = 0; i < skillTargetsForEnemy.Count; i++)
		{
			BaseUnitCtrl baseUnitCtrl = skillTargetsForEnemy.get_Item(i);
			if (_sisterIdList.Contains(baseUnitCtrl.model.cardId))
			{
				item = baseUnitCtrl;
				flag = true;
				break;
			}
		}
		if (flag)
		{
			battleData.CanUse = true;
			battleData.Targets.Add(item);
		}
		return battleData;
	}
}
