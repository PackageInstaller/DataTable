using System.Collections.Generic;

public class SkillAssaultGridReadyState_Auto : SkillUseCondition
{
	public override SkillUseData CheckUse(BaseUnitCtrl unit, SkillInfo skill, GridVector usePos, bool canMove = false)
	{
		SkillUseData battleData = BattleDataPool.Inst.GetBattleData<SkillUseData>();
		List<IndicatorDir> dirs = GetDirs(unit);
		for (int i = 0; i < dirs.Count; i++)
		{
			unit.model.ChangeIndicatorDir(dirs.get_Item(i));
			List<GridVector> redPos = SkillIndicator.GetSkillRange(unit.model, skill.skBase, usePos).GetRedPos(usePos);
			GridVector gridVector = null;
			bool flag = false;
			for (int j = 0; j < redPos.Count; j++)
			{
				MapGridItemCtrl byPos = MapCtrl.inst.gridCtrl.GetByPos(redPos.get_Item(j));
				if (!byPos.data.isAttackRange)
				{
					continue;
				}
				if (!byPos.hasUnit)
				{
					if (flag)
					{
						gridVector = redPos.get_Item(j);
					}
					continue;
				}
				BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(byPos.curUnit.dynamicId);
				List<BaseUnitCtrl> list = new List<BaseUnitCtrl>();
				list.Add(unitCtrl);
				List<BaseUnitCtrl> targets = list;
				targets = SkillTargetsHelper.FilterOutArmiesInConfig(unit.model, targets, skill.skBase.SkillTargets);
				if (targets.Count > 0)
				{
					flag = true;
				}
			}
			if (!(gridVector != null))
			{
				continue;
			}
			List<BaseUnitCtrl> list2 = new List<BaseUnitCtrl>();
			for (int k = 0; k < redPos.Count && !(redPos.get_Item(k) == gridVector); k++)
			{
				MapGridItemCtrl byPos2 = MapCtrl.inst.gridCtrl.GetByPos(redPos.get_Item(k));
				if (byPos2.hasUnit)
				{
					BaseUnitCtrl unitCtrl2 = UnitManager.Inst.GetUnitCtrl(byPos2.curUnit.dynamicId);
					list2.Add(unitCtrl2);
				}
			}
			(unit.skillCtrl.GetActiveSkill(skill.ID) as AssaultSkillCtrl).SetMoveToPos(gridVector);
			battleData.CanUse = true;
			battleData.Targets.AddRange(SkillTargetsHelper.FilterOutArmiesInConfig(unit.model, list2, skill.skBase.SkillTargets));
			break;
		}
		return battleData;
	}
}
