using System.Collections.Generic;
using UnityEngine;

public class Skill15033Condition : SkillUseCondition
{
	private GridVector _moveTarget;

	private List<GridVector> _disList = new List<GridVector>();

	public override SkillUseData CheckUse(BaseUnitCtrl unit, SkillInfo skill, GridVector usePos, bool canMove = false)
	{
		_moveTarget = usePos;
		SkillUseData battleData = BattleDataPool.Inst.GetBattleData<SkillUseData>();
		unit.view.SetDefaultIndicatorDir();
		List<GridVector> redPos = SkillIndicator.GetSkillRange(unit.model, skill.skBase, usePos).GetRedPos(usePos);
		List<BaseUnitCtrl> skillTargets = SkillTargetsHelper.GetSkillTargets(unit.model, skill.skBase, usePos);
		if (skillTargets.Count == 0)
		{
			return battleData;
		}
		for (int i = 0; i < skillTargets.Count; i++)
		{
			GetMoveGridList(unit, skillTargets.get_Item(i), redPos);
			GridVector gridVector = CheckTargetValid(unit, skillTargets.get_Item(i));
			if (!gridVector.IsInvalid)
			{
				battleData.Targets.Add(skillTargets.get_Item(i));
				(unit.skillCtrl.GetActiveSkill(skill.ID) as AssaultSkillCtrl).SetMoveToPos(gridVector);
				battleData.CanUse = true;
				break;
			}
		}
		return battleData;
	}

	private void GetMoveGridList(BaseUnitCtrl unit, BaseUnitCtrl target, List<GridVector> skillRange)
	{
		List<GridVector> curOccupyGrids = target.model.curOccupyGrids;
		GridVector gridVector = GridVector.INVALID;
		for (int i = 0; i < curOccupyGrids.Count; i++)
		{
			for (int j = 0; j < skillRange.Count; j++)
			{
				if (skillRange.get_Item(j) == curOccupyGrids.get_Item(i))
				{
					gridVector = curOccupyGrids.get_Item(i);
					break;
				}
			}
		}
		_disList.Clear();
		GridVector gridVector2 = gridVector - _moveTarget;
		int num = gridVector.ManhattanDistanceTo(_moveTarget);
		if (gridVector2.x != 0)
		{
			gridVector2.x /= Mathf.Abs(gridVector2.x);
		}
		if (gridVector2.y != 0)
		{
			gridVector2.y /= Mathf.Abs(gridVector2.y);
		}
		for (int k = 1; k < num; k++)
		{
			GridVector item = _moveTarget + gridVector2 * k;
			_disList.Add(item);
		}
	}

	private GridVector CheckTargetValid(BaseUnitCtrl unit, BaseUnitCtrl target)
	{
		GridVector result = _moveTarget;
		bool flag = false;
		for (int i = 0; i < _disList.Count; i++)
		{
			MapGridItemCtrl byPos = MapCtrl.inst.gridCtrl.GetByPos(_disList.get_Item(i));
			if (byPos == null || !byPos.data.isAttackRange)
			{
				continue;
			}
			if (!byPos.hasUnit)
			{
				result = byPos.gridPos;
				flag = false;
				continue;
			}
			if (target.model.dynamicId == byPos.curUnit.dynamicId)
			{
				break;
			}
			flag = true;
		}
		if (flag)
		{
			return GridVector.INVALID;
		}
		return result;
	}
}
