using System.Collections.Generic;

public class Skill15096Condition : SkillUseCondition
{
	private int _statusId = 479;

	public override SkillUseData CheckUse(BaseUnitCtrl unit, SkillInfo skill, GridVector usePos, bool canMove = false)
	{
		SkillUseData battleData = BattleDataPool.Inst.GetBattleData<SkillUseData>();
		unit.view.SetDefaultIndicatorDir();
		List<BaseUnitCtrl> skillTargetsForEnemy = SkillTargetsHelper.GetSkillTargetsForEnemy(unit.model, skill.skBase, usePos, skill.skBase.IsNeedTarget);
		BaseUnitCtrl baseUnitCtrl = null;
		bool flag = false;
		for (int i = 0; i < skillTargetsForEnemy.Count; i++)
		{
			BaseUnitCtrl baseUnitCtrl2 = skillTargetsForEnemy.get_Item(i);
			if (!baseUnitCtrl2.BuffContainer.CheckHadBuff(_statusId))
			{
				continue;
			}
			if (baseUnitCtrl == null)
			{
				baseUnitCtrl = baseUnitCtrl2;
			}
			else
			{
				int num = unit.model.pos.ManhattanDistanceTo(baseUnitCtrl.model.pos);
				int num2 = unit.model.pos.ManhattanDistanceTo(baseUnitCtrl2.model.pos);
				if (num2 < num)
				{
					baseUnitCtrl = baseUnitCtrl2;
				}
			}
			if (!flag)
			{
				flag = true;
			}
		}
		if (flag)
		{
			battleData.CanUse = true;
			battleData.Targets.Add(baseUnitCtrl);
		}
		return battleData;
	}
}
