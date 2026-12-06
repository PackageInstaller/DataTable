using System.Collections.Generic;

public class SkillNeedGridReadyState_Auto : SkillUseCondition
{
	public override SkillUseData CheckUse(BaseUnitCtrl unit, SkillInfo skill, GridVector usePos, bool canMove = false)
	{
		SkillUseData battleData = BattleDataPool.Inst.GetBattleData<SkillUseData>();
		List<GridVector> redPos = SkillIndicator.GetSkillRange(unit.model, skill.skBase, usePos, canMove).GetRedPos(usePos);
		battleData.CanMove = canMove;
		List<MapGridItemCtrl> list = new List<MapGridItemCtrl>();
		for (int i = 0; i < redPos.Count; i++)
		{
			MapGridItemCtrl byPos = MapGridLayout.inst.GetByPos(redPos.get_Item(i));
			list.Add(byPos);
		}
		if (list.Count > 0)
		{
			if (skill.skBase.SkillTagList.Contains(SkillTag.SummonSkill))
			{
				return CkeckUseSummonSkill(battleData, unit, redPos, skill);
			}
			if (skill.skBase.SkillType == SkillType.Defense || skill.skBase.SkillType == SkillType.Recover)
			{
				return CkeckUseDefenceSkill(battleData, unit, redPos, skill);
			}
			return CkeckUseAttackSkill(battleData, unit, redPos, skill);
		}
		battleData.CanUse = false;
		return battleData;
	}

	private SkillUseData CkeckUseSummonSkill(SkillUseData data, BaseUnitCtrl unit, List<GridVector> skillRange, SkillInfo skill)
	{
		List<BaseUnitCtrl> allAliveEnemy = UnitManager.Inst.GetAllAliveEnemy(unit.model.unitForce);
		return GetCanUseGrid(data, unit, skillRange, allAliveEnemy, skill);
	}

	private SkillUseData CkeckUseDefenceSkill(SkillUseData data, BaseUnitCtrl unit, List<GridVector> skillRange, SkillInfo skill)
	{
		List<BaseUnitCtrl> allAliveUnitByType = UnitManager.Inst.GetAllAliveUnitByType(unit.model.unitForce, exceptBlock: true, expectSummoned: true);
		allAliveUnitByType.Remove(unit);
		return GetCanUseGrid(data, unit, skillRange, allAliveUnitByType, skill);
	}

	private SkillUseData CkeckUseAttackSkill(SkillUseData data, BaseUnitCtrl unit, List<GridVector> skillRange, SkillInfo skill)
	{
		List<BaseUnitCtrl> allAliveEnemy = UnitManager.Inst.GetAllAliveEnemy(unit.model.unitForce);
		return GetCanUseGrid(data, unit, skillRange, allAliveEnemy, skill);
	}

	private SkillUseData GetCanUseGrid(SkillUseData data, BaseUnitCtrl unit, List<GridVector> skillRange, List<BaseUnitCtrl> targets, SkillInfo skill)
	{
		BaseUnitCtrl baseUnitCtrl = FindTargetHelper.FindNearstTarget(unit, targets);
		if (baseUnitCtrl == null)
		{
			data.CanUse = false;
			return data;
		}
		GridVector pos = baseUnitCtrl.model.pos;
		if (skillRange.ContainsGridVector(pos))
		{
			data.CanUse = true;
			data.GridTargets.Add(MapGridLayout.inst.GetByPos(pos));
			if (data.CanMove)
			{
				data.MovePos = unit.GetWalkablePosBySkill(pos, WeaponShootWay.Curve, skill.skBase, skill.skBase.rangeGrids);
			}
			return data;
		}
		GridVector gridVector = pos + GridVector.RIGHT;
		if (skillRange.ContainsGridVector(gridVector))
		{
			data.CanUse = true;
			data.GridTargets.Add(MapGridLayout.inst.GetByPos(gridVector));
			if (data.CanMove)
			{
				data.MovePos = unit.GetWalkablePosBySkill(gridVector, WeaponShootWay.Curve, skill.skBase, skill.skBase.rangeGrids);
			}
			return data;
		}
		GridVector gridVector2 = pos + GridVector.LEFT;
		if (skillRange.ContainsGridVector(gridVector2))
		{
			data.CanUse = true;
			data.GridTargets.Add(MapGridLayout.inst.GetByPos(gridVector2));
			if (data.CanMove)
			{
				data.MovePos = unit.GetWalkablePosBySkill(gridVector2, WeaponShootWay.Curve, skill.skBase, skill.skBase.rangeGrids);
			}
			return data;
		}
		GridVector gridVector3 = pos + GridVector.TOP;
		if (skillRange.ContainsGridVector(gridVector3))
		{
			data.CanUse = true;
			data.GridTargets.Add(MapGridLayout.inst.GetByPos(gridVector3));
			if (data.CanMove)
			{
				data.MovePos = unit.GetWalkablePosBySkill(gridVector3, WeaponShootWay.Curve, skill.skBase, skill.skBase.rangeGrids);
			}
			return data;
		}
		GridVector gridVector4 = pos + GridVector.BOTTOM;
		if (skillRange.ContainsGridVector(gridVector4))
		{
			data.CanUse = true;
			data.GridTargets.Add(MapGridLayout.inst.GetByPos(gridVector4));
			if (data.CanMove)
			{
				data.MovePos = unit.GetWalkablePosBySkill(gridVector4, WeaponShootWay.Curve, skill.skBase, skill.skBase.rangeGrids);
			}
			return data;
		}
		return data;
	}
}
