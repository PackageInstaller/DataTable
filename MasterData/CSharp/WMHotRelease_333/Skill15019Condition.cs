using System.Collections.Generic;

public class Skill15019Condition : SkillUseCondition
{
	public override SkillUseData CheckUse(BaseUnitCtrl unit, SkillInfo skill, GridVector usePos, bool canMove = false)
	{
		IndicatorDir curIndicatorDir = unit.model.curIndicatorDir;
		SkillUseData skillUseData = GetSkillUseData(unit, skill, usePos, IndicatorDir.Left);
		SkillUseData skillUseData2 = GetSkillUseData(unit, skill, usePos, IndicatorDir.Right);
		SkillUseData skillUseData3 = skillUseData;
		IndicatorDir dir = IndicatorDir.Left;
		if (!skillUseData.CanUse && skillUseData2.CanUse)
		{
			skillUseData3 = skillUseData2;
			dir = IndicatorDir.Right;
		}
		else if (!skillUseData.CanUse && !skillUseData2.CanUse)
		{
			skillUseData3 = ((curIndicatorDir != IndicatorDir.Right) ? skillUseData : skillUseData2);
			dir = curIndicatorDir;
		}
		else if (skillUseData.CanUse && skillUseData2.CanUse)
		{
			if (skillUseData.Targets.Count < skillUseData2.Targets.Count)
			{
				skillUseData3 = skillUseData2;
				dir = IndicatorDir.Right;
			}
			else if (skillUseData.Targets.Count == skillUseData2.Targets.Count)
			{
				skillUseData3 = ((curIndicatorDir != IndicatorDir.Right) ? skillUseData : skillUseData2);
				dir = curIndicatorDir;
			}
		}
		if (!skillUseData3.MovePos.IsInvalid)
		{
			(unit.skillCtrl.GetActiveSkill(skill.ID) as AssaultSkillCtrl).SetMoveToPos(skillUseData3.MovePos);
		}
		unit.model.ChangeIndicatorDir(dir);
		return skillUseData3;
	}

	private SkillUseData GetSkillUseData(BaseUnitCtrl unit, SkillInfo skill, GridVector usePos, IndicatorDir dir)
	{
		SkillUseData battleData = BattleDataPool.Inst.GetBattleData<SkillUseData>();
		unit.model.ChangeIndicatorDir(dir);
		List<GridVector> redPos = SkillIndicator.GetSkillRange(unit.model, skill.skBase, usePos).GetRedPos(usePos);
		GridVector gridVector = null;
		bool flag = false;
		for (int i = 0; i < redPos.Count; i++)
		{
			MapGridItemCtrl byPos = MapCtrl.inst.gridCtrl.GetByPos(redPos.get_Item(i));
			if (!byPos.data.isAttackRange)
			{
				continue;
			}
			if (!byPos.hasUnit)
			{
				if (flag)
				{
					gridVector = redPos.get_Item(i);
				}
				continue;
			}
			BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(byPos.curUnit.dynamicId);
			if (unitCtrl.model.IsEnemyForce(unit.model) && unitCtrl.model.ArmyTypes.Contains(ArmyType.Air))
			{
				flag = true;
			}
		}
		if (gridVector != null)
		{
			for (int j = 0; j < redPos.Count && !(redPos.get_Item(j) == gridVector); j++)
			{
				MapGridItemCtrl byPos2 = MapCtrl.inst.gridCtrl.GetByPos(redPos.get_Item(j));
				if (byPos2.hasUnit)
				{
					BaseUnitCtrl unitCtrl2 = UnitManager.Inst.GetUnitCtrl(byPos2.curUnit.dynamicId);
					if (unitCtrl2.model.IsEnemyForce(unit.model) && unitCtrl2.model.ArmyTypes.Contains(ArmyType.Air))
					{
						battleData.Targets.Add(unitCtrl2);
					}
				}
			}
			battleData.MovePos = gridVector;
			battleData.CanUse = true;
		}
		return battleData;
	}
}
