using System.Collections.Generic;

public class SkillIndicator
{
	public static List<GridVector> ShowSkillRange(BaseUnitCtrl unit, SkillInfo skillInfo, IndicatorDir dir = IndicatorDir.Right)
	{
		WeaponShootWay skillWeaponShootWay = skillInfo.skBase.GetSkillWeaponShootWay(unit.model);
		return ShowSkillRange(unit, skillInfo, dir, skillWeaponShootWay);
	}

	public static List<GridVector> ShowSkillRange(BaseUnitCtrl unit, SkillInfo skillInfo, IndicatorDir dir, WeaponShootWay shootway)
	{
		UnitSignCtrl.inst.ResetCanBeSkillSelectedUnitCopy();
		BaseUnitModel model = unit.model;
		model.ChangeIndicatorDir(dir);
		SelectGridManager.inst.RecycleAll();
		BattleMask.inst.PrepareDark(MapCtrl.inst);
		SkillIndicatorData skillRange = GetSkillRange(model, skillInfo.skBase, model.pos);
		List<GridVector> redPos = skillRange.GetRedPos(model.pos);
		GridVector pos = model.pos;
		for (int num = redPos.Count - 1; num >= 0; num--)
		{
			if (FindTargetHelper.IsAttackBlock(pos, redPos.get_Item(num), shootway, model))
			{
				redPos.RemoveAt(num);
			}
		}
		ShowIndicator(model, skillRange.indicatorType, redPos, skillInfo.skBase.SkillType);
		if (skillInfo.skBase.IsGrids)
		{
			List<GridVector> list = redPos;
			List<MapGridItemCtrl> gridsByAreaId = MapGridLayout.inst.GetGridsByAreaId(0);
			for (int i = 0; i < gridsByAreaId.Count; i++)
			{
				MapGridItemCtrl mapGridItemCtrl = gridsByAreaId.get_Item(i);
				BattleMask.inst.PrepareDark(mapGridItemCtrl);
				if (mapGridItemCtrl.block != null)
				{
					BattleMask.inst.PrepareDark(mapGridItemCtrl.block.view);
				}
				if (mapGridItemCtrl.hasUnit && !mapGridItemCtrl.curUnit.isBlock)
				{
					BattleMask.inst.PrepareDark(UnitManager.Inst.GetUnitCtrl(mapGridItemCtrl.curUnit.dynamicId).view);
				}
			}
			for (int j = 0; j < list.Count; j++)
			{
				BattleMask.inst.PrepareLit(MapGridLayout.inst.GetByPos(list.get_Item(j)));
			}
			BattleMask.inst.BakeWithActor(unit.view);
		}
		else
		{
			List<GridVector> list2 = redPos;
			List<MapGridItemCtrl> gridsByAreaId2 = MapGridLayout.inst.GetGridsByAreaId(0);
			for (int k = 0; k < gridsByAreaId2.Count; k++)
			{
				MapGridItemCtrl mapGridItemCtrl2 = gridsByAreaId2.get_Item(k);
				BattleMask.inst.PrepareDark(mapGridItemCtrl2);
				if (!list2.ContainsGridVector(mapGridItemCtrl2.gridPos))
				{
					if (mapGridItemCtrl2.block != null)
					{
						BattleMask.inst.PrepareDark(mapGridItemCtrl2.block.view);
					}
					if (mapGridItemCtrl2.hasUnit && !mapGridItemCtrl2.curUnit.isBlock)
					{
						BattleMask.inst.PrepareDark(UnitManager.Inst.GetUnitCtrl(mapGridItemCtrl2.curUnit.dynamicId).view);
					}
				}
				else if (mapGridItemCtrl2.hasUnit && mapGridItemCtrl2.curUnit != model)
				{
					BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(mapGridItemCtrl2.curUnit.dynamicId);
					BattleMask.inst.PrepareLit(unitCtrl.view);
				}
			}
			for (int l = 0; l < list2.Count; l++)
			{
				BattleMask.inst.PrepareLit(MapGridLayout.inst.GetByPos(list2.get_Item(l)));
			}
			BattleMask.inst.BakeWithActor(unit.view);
			List<BaseUnitCtrl> skillTargets = SkillTargetsHelper.GetSkillTargets(model, skillInfo.skBase, model.pos);
			UnitManager.Inst.SetAllUnitsHpBarState(show: false, model.dynamicId);
			for (int m = 0; m < list2.Count; m++)
			{
				for (int n = 0; n < skillTargets.Count; n++)
				{
					if (skillTargets.get_Item(n).model.curOccupyGrids.ContainsGridVector(list2.get_Item(m)))
					{
						skillTargets.get_Item(n).MarkCanBeSkillSelected(list2.get_Item(m), skillInfo.skBase.SkillType);
					}
				}
			}
			UnitSignCtrl.inst.SetCanBeSkillSelectedUnitsHPBarState(show: true);
		}
		return redPos;
	}

	public static List<GridVector> ShowSecondSkillRange(BaseUnitCtrl unit, SkillBase skillBase, List<BaseUnitCtrl> skillTargets, IndicatorDir dir, GridVector centerPos, List<GridVector> ranges)
	{
		BaseUnitModel model = unit.model;
		model.ChangeIndicatorDir(dir);
		SelectGridManager.inst.RecycleAll();
		BattleMask.inst.PrepareDark(MapCtrl.inst);
		SkillIndicatorData skillRange = GetSkillRange(model, centerPos, skillBase.SkillType, skillBase.indicatorType, skillBase.gridRangeType, skillBase.rangeGridsFilter, ranges);
		List<GridVector> redPos = skillRange.GetRedPos(centerPos);
		WeaponShootWay skillWeaponShootWay = skillBase.GetSkillWeaponShootWay(unit.model);
		ShowGrid(unit, redPos, skillTargets, isGrids: false, skillWeaponShootWay, skillRange.indicatorType, skillBase.SkillType);
		return redPos;
	}

	private static void ShowGrid(BaseUnitCtrl unit, List<GridVector> pos, List<BaseUnitCtrl> skillTargets, bool isGrids, WeaponShootWay shootway, MapGridType indicatorType, SkillType skillType)
	{
		BaseUnitModel model = unit.model;
		GridVector pos2 = model.pos;
		for (int num = pos.Count - 1; num >= 0; num--)
		{
			if (FindTargetHelper.IsAttackBlock(pos2, pos.get_Item(num), shootway, model))
			{
				pos.RemoveAt(num);
			}
		}
		ShowIndicator(model, indicatorType, pos, skillType);
		if (isGrids)
		{
			List<MapGridItemCtrl> gridsByAreaId = MapGridLayout.inst.GetGridsByAreaId(0);
			for (int i = 0; i < gridsByAreaId.Count; i++)
			{
				MapGridItemCtrl mapGridItemCtrl = gridsByAreaId.get_Item(i);
				BattleMask.inst.PrepareDark(mapGridItemCtrl);
				if (mapGridItemCtrl.block != null)
				{
					BattleMask.inst.PrepareDark(mapGridItemCtrl.block.view);
				}
				if (mapGridItemCtrl.hasUnit && !mapGridItemCtrl.curUnit.isBlock)
				{
					BattleMask.inst.PrepareDark(UnitManager.Inst.GetUnitCtrl(mapGridItemCtrl.curUnit.dynamicId).view);
				}
			}
			for (int j = 0; j < pos.Count; j++)
			{
				BattleMask.inst.PrepareLit(MapGridLayout.inst.GetByPos(pos.get_Item(j)));
			}
			BattleMask.inst.BakeWithActor(unit.view);
			return;
		}
		List<MapGridItemCtrl> gridsByAreaId2 = MapGridLayout.inst.GetGridsByAreaId(0);
		for (int k = 0; k < gridsByAreaId2.Count; k++)
		{
			MapGridItemCtrl mapGridItemCtrl2 = gridsByAreaId2.get_Item(k);
			BattleMask.inst.PrepareDark(mapGridItemCtrl2);
			if (!pos.ContainsGridVector(mapGridItemCtrl2.gridPos))
			{
				if (mapGridItemCtrl2.block != null)
				{
					BattleMask.inst.PrepareDark(mapGridItemCtrl2.block.view);
				}
				if (mapGridItemCtrl2.hasUnit && !mapGridItemCtrl2.curUnit.isBlock)
				{
					BattleMask.inst.PrepareDark(UnitManager.Inst.GetUnitCtrl(mapGridItemCtrl2.curUnit.dynamicId).view);
				}
			}
			else if (mapGridItemCtrl2.hasUnit && mapGridItemCtrl2.curUnit != model)
			{
				BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(mapGridItemCtrl2.curUnit.dynamicId);
				BattleMask.inst.PrepareLit(unitCtrl.view);
			}
		}
		for (int l = 0; l < pos.Count; l++)
		{
			BattleMask.inst.PrepareLit(MapGridLayout.inst.GetByPos(pos.get_Item(l)));
		}
		BattleMask.inst.BakeWithActor(unit.view);
		UnitManager.Inst.SetAllUnitsHpBarState(show: false, model.dynamicId);
		for (int m = 0; m < skillTargets.Count; m++)
		{
			skillTargets.get_Item(m).RevertLastCanBeSkillSelected(skillType);
		}
		UnitSignCtrl.inst.SetCanBeSkillSelectedUnitsHPBarState(show: true);
	}

	private static void ShowIndicator(BaseUnitModel model, MapGridType indicatorType, List<GridVector> pos, SkillType skillType)
	{
		if (skillType == SkillType.Recover)
		{
			indicatorType = MapGridType.SkillGreen;
		}
		SelectGridManager.inst.ShowGrids(pos, model.pos, indicatorType);
		SelectGridManager.inst.ShowBoundary(indicatorType);
	}

	public static SkillIndicatorData GetSkillRange(BaseUnitModel model, SkillBase skBase, GridVector centerPos, bool withMove = false)
	{
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(model.dynamicId);
		ActiveSkillCtrl activeSkill = unitCtrl.skillCtrl.GetActiveSkill(skBase.ID);
		List<GridVector> list = ((activeSkill != null) ? activeSkill.RangeGrids : skBase.rangeGrids);
		if (withMove && !skBase.gridRangeIs99 && skBase.gridRangeType != GridRangeType.All)
		{
			list = GridVectorHelper.GetRangeAddByMoveRange(model.curWalkablePos, list, centerPos);
		}
		return GetSkillRange(model, centerPos, skBase.SkillType, skBase.indicatorType, skBase.gridRangeType, skBase.rangeGridsFilter, list);
	}

	public static SkillIndicatorData GetSkillRange(BaseUnitModel model, GridVector centerPos, SkillType skillType, MapGridType indicatorType, GridRangeType gridRangeType, Dictionary<GridFilterType, List<string>> rangeGridsFilter, List<GridVector> ranges)
	{
		List<GridVector> list = new List<GridVector>();
		switch (gridRangeType)
		{
		case GridRangeType.AttackRange:
			list = GetCurAttackRange(model, centerPos);
			break;
		case GridRangeType.WalkRange:
			list = GridVectorHelper.GetRangeGrids(model.MoveValue, centerPos);
			break;
		case GridRangeType.All:
			list.AddRange(MapGridLayout.inst.AllGrids);
			break;
		default:
			if (model.isBigUnit)
			{
				if (gridRangeType != GridRangeType.Front_XxY)
				{
					list.AddRange(model.GetCurrentRangeOffset(ranges));
					list.OffsetPositive(centerPos);
				}
				else
				{
					list.AddRange(ranges);
					list.OffsetPositive(new GridVector(1, 0));
					list.OffsetPositive(centerPos);
				}
			}
			else
			{
				list.AddRange(ranges);
				list.OffsetPositive(centerPos);
			}
			break;
		}
		if (skillType == SkillType.Attack && gridRangeType != GridRangeType.Front_XxY)
		{
			List<GridVector> curViewOccupyGrids = model.GetCurViewOccupyGrids(centerPos);
			list.Except(curViewOccupyGrids);
		}
		return new SkillIndicatorData(list, centerPos, UnitManager.Inst.GetUnitCtrl(model.dynamicId), indicatorType, rangeGridsFilter);
	}

	private static List<GridVector> GetCurAttackRange(BaseUnitModel model, GridVector centerPos)
	{
		List<GridVector> list = new List<GridVector>();
		list.AddRange(model.mainWeaponAttackPosOffset);
		list.OffsetPositive(centerPos);
		return list;
	}

	private static List<GridVector> GetCurMoveRange(BaseUnitModel model)
	{
		List<GridVector> list = new List<GridVector>();
		list.AddRange(model.curWalkablePos);
		return list;
	}
}
