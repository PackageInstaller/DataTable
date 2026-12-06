using System.Collections.Generic;

public class Skill15042Condition : SkillUseCondition
{
	public override SkillUseData CheckUse(BaseUnitCtrl unit, SkillInfo skill, GridVector usePos, bool canMove = false)
	{
		SkillUseData battleData = BattleDataPool.Inst.GetBattleData<SkillUseData>();
		List<BaseUnitCtrl> skillTargets = SkillTargetsHelper.GetSkillTargets(unit.model, skill.skBase, unit.model.pos);
		if (skillTargets.Count == 0)
		{
			return battleData;
		}
		BaseUnitCtrl baseUnitCtrl = null;
		BaseUnitCtrl baseUnitCtrl2 = null;
		GridVector moveToPos = null;
		for (int i = 0; i < skillTargets.Count; i++)
		{
			BaseUnitCtrl baseUnitCtrl3 = skillTargets.get_Item(i);
			GridVector gridVector;
			if (unit.model.pos.x == baseUnitCtrl3.model.pos.x)
			{
				bool flag = unit.model.pos.y < baseUnitCtrl3.model.pos.y;
				gridVector = new GridVector(unit.model.pos.x, baseUnitCtrl3.model.pos.y + ((!flag) ? 1 : (-1)));
				if (!unit.model.curWalkablePos.ContainsGridVector(gridVector))
				{
					continue;
				}
				GridVector pos = new GridVector(unit.model.pos.x, baseUnitCtrl3.model.pos.y + (flag ? 1 : (-1)));
				MapGridItemCtrl byPos = MapGridLayout.inst.GetByPos(pos);
				if (byPos == null || !byPos.hasUnit)
				{
					if (baseUnitCtrl == null)
					{
						baseUnitCtrl = baseUnitCtrl3;
						moveToPos = gridVector;
					}
					continue;
				}
				BaseUnitModel curUnit = byPos.curUnit;
				if (!curUnit.IsEnemyForce(unit.model) || !curUnit.ArmyTypes.Contains(ArmyType.Land))
				{
					if (baseUnitCtrl == null)
					{
						baseUnitCtrl = baseUnitCtrl3;
						moveToPos = gridVector;
					}
					continue;
				}
				baseUnitCtrl = baseUnitCtrl3;
				moveToPos = gridVector;
				baseUnitCtrl2 = UnitManager.Inst.GetUnitCtrl(curUnit.dynamicId);
				break;
			}
			bool flag2 = unit.model.pos.x < baseUnitCtrl3.model.pos.x;
			gridVector = new GridVector(baseUnitCtrl3.model.pos.x + ((!flag2) ? 1 : (-1)), unit.model.pos.y);
			if (!unit.model.curWalkablePos.ContainsGridVector(gridVector))
			{
				continue;
			}
			GridVector pos2 = new GridVector(baseUnitCtrl3.model.pos.x + (flag2 ? 1 : (-1)), unit.model.pos.y);
			MapGridItemCtrl byPos2 = MapGridLayout.inst.GetByPos(pos2);
			if (byPos2 == null || !byPos2.hasUnit)
			{
				if (baseUnitCtrl == null)
				{
					baseUnitCtrl = baseUnitCtrl3;
					moveToPos = gridVector;
				}
				continue;
			}
			BaseUnitModel curUnit2 = byPos2.curUnit;
			if (!curUnit2.IsEnemyForce(unit.model) || !curUnit2.ArmyTypes.Contains(ArmyType.Land))
			{
				if (baseUnitCtrl == null)
				{
					baseUnitCtrl = baseUnitCtrl3;
					moveToPos = gridVector;
				}
				continue;
			}
			baseUnitCtrl = baseUnitCtrl3;
			moveToPos = gridVector;
			baseUnitCtrl2 = UnitManager.Inst.GetUnitCtrl(curUnit2.dynamicId);
			break;
		}
		if (baseUnitCtrl != null)
		{
			battleData.Targets.Add(baseUnitCtrl);
			if (baseUnitCtrl2 != null)
			{
				battleData.Targets.Add(baseUnitCtrl2);
			}
			(unit.skillCtrl.GetActiveSkill(skill.ID) as AssaultSkillCtrl).SetMoveToPos(moveToPos);
			battleData.CanUse = true;
		}
		return battleData;
	}
}
