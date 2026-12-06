using System.Collections.Generic;

public class Skill15048Condition : SkillUseCondition
{
	private const int _maxSplashCount = 2;

	public override SkillUseData CheckUse(BaseUnitCtrl unit, SkillInfo skill, GridVector usePos, bool canMove = false)
	{
		SkillUseData battleData = BattleDataPool.Inst.GetBattleData<SkillUseData>();
		unit.view.SetDefaultIndicatorDir();
		List<BaseUnitCtrl> skillTargets = SkillTargetsHelper.GetSkillTargets(unit.model, skill.skBase, unit.model.pos);
		if (skillTargets.Count == 0)
		{
			return battleData;
		}
		BaseUnitCtrl baseUnitCtrl = null;
		List<BaseUnitCtrl> list = new List<BaseUnitCtrl>();
		GridVector moveToPos = null;
		for (int i = 0; i < skillTargets.Count; i++)
		{
			BaseUnitCtrl baseUnitCtrl2 = skillTargets.get_Item(i);
			List<BaseUnitCtrl> list2 = new List<BaseUnitCtrl>();
			GridVector gridVector;
			if (unit.model.pos.x == baseUnitCtrl2.model.pos.x)
			{
				bool flag = unit.model.pos.y < baseUnitCtrl2.model.pos.y;
				gridVector = new GridVector(unit.model.pos.x, baseUnitCtrl2.model.pos.y + ((!flag) ? 1 : (-1)));
				if (unit.model.curWalkablePos.ContainsGridVector(gridVector))
				{
					GridVector pos = new GridVector(unit.model.pos.x, baseUnitCtrl2.model.pos.y + (flag ? 1 : (-1)));
					CheckAndAddTarget(list2, unit.model, pos);
					pos = new GridVector(unit.model.pos.x, baseUnitCtrl2.model.pos.y + ((!flag) ? (-2) : 2));
					CheckAndAddTarget(list2, unit.model, pos);
					if (baseUnitCtrl == null || list2.Count > list.Count)
					{
						baseUnitCtrl = baseUnitCtrl2;
						list = list2;
						moveToPos = gridVector;
					}
					if (list2.Count == 2)
					{
						break;
					}
				}
				continue;
			}
			bool flag2 = unit.model.pos.x < baseUnitCtrl2.model.pos.x;
			gridVector = new GridVector(baseUnitCtrl2.model.pos.x + ((!flag2) ? 1 : (-1)), unit.model.pos.y);
			if (unit.model.curWalkablePos.ContainsGridVector(gridVector))
			{
				GridVector pos = new GridVector(baseUnitCtrl2.model.pos.x + (flag2 ? 1 : (-1)), unit.model.pos.y);
				CheckAndAddTarget(list2, unit.model, pos);
				pos = new GridVector(baseUnitCtrl2.model.pos.x + ((!flag2) ? (-2) : 2), unit.model.pos.y);
				CheckAndAddTarget(list2, unit.model, pos);
				if (baseUnitCtrl == null || list2.Count > list.Count)
				{
					baseUnitCtrl = baseUnitCtrl2;
					list = list2;
					moveToPos = gridVector;
				}
				if (list2.Count == 2)
				{
					break;
				}
			}
		}
		if (baseUnitCtrl != null)
		{
			battleData.Targets.Add(baseUnitCtrl);
			battleData.Targets.AddRange(list);
			(unit.skillCtrl.GetActiveSkill(skill.ID) as AssaultSkillCtrl).SetMoveToPos(moveToPos);
			battleData.CanUse = true;
		}
		return battleData;
	}

	private void CheckAndAddTarget(List<BaseUnitCtrl> tempSplashTargets, BaseUnitModel selfModel, GridVector pos)
	{
		MapGridItemCtrl byPos = MapGridLayout.inst.GetByPos(pos);
		if (byPos != null && byPos.hasUnit)
		{
			BaseUnitModel curUnit = byPos.curUnit;
			if (curUnit.IsEnemyForce(selfModel) && curUnit.ArmyTypes.Contains(ArmyType.Land))
			{
				tempSplashTargets.Add(UnitManager.Inst.GetUnitCtrl(curUnit.dynamicId));
			}
		}
	}
}
