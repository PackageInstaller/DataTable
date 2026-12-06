using System.Collections.Generic;

public static class SkillTargetsHelper
{
	private static List<BaseUnitCtrl> _checkResult = new List<BaseUnitCtrl>();

	public static List<BaseUnitCtrl> GetPreSkillTargets(BaseUnitModel casterModel, SkillBase skBase, GridVector centerPos)
	{
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(casterModel.dynamicId);
		ActiveSkillCtrl activeSkill = unitCtrl.skillCtrl.GetActiveSkill(skBase.ID);
		if (activeSkill != null)
		{
			return GetSkillTargets(casterModel, skBase, activeSkill.RangeGrids, centerPos, isNeedTarget: true);
		}
		return GetSkillTargets(casterModel, skBase, skBase.rangeGrids, centerPos, isNeedTarget: true);
	}

	public static List<BaseUnitCtrl> GetSkillTargets(BaseUnitModel casterModel, SkillBase skBase, GridVector centerPos)
	{
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(casterModel.dynamicId);
		ActiveSkillCtrl activeSkill = unitCtrl.skillCtrl.GetActiveSkill(skBase.ID);
		if (activeSkill != null)
		{
			return GetSkillTargets(casterModel, skBase, activeSkill.RangeGrids, centerPos, skBase.IsNeedTarget);
		}
		return GetSkillTargets(casterModel, skBase, skBase.rangeGrids, centerPos, skBase.IsNeedTarget);
	}

	public static List<BaseUnitCtrl> GetSkillTargets(BaseUnitModel casterModel, SkillBase skBase, List<GridVector> ranges, GridVector centerPos, bool isNeedTarget)
	{
		List<BaseUnitCtrl> list = new List<BaseUnitCtrl>();
		List<GridVector> list2 = null;
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(casterModel.dynamicId);
		if (skBase.SkillTargets.ContainsKey(SkillTargets.None))
		{
			return list;
		}
		if (skBase.SkillTargets.ContainsKey(SkillTargets.Self) && skBase.SkillTargets.Count == 1)
		{
			if (unitCtrl == null)
			{
				return list;
			}
			list.Add(unitCtrl);
			return list;
		}
		if (skBase.gridRangeType == GridRangeType.All)
		{
			list.AddRange(UnitManager.Inst.GetAllAliveUnitCtrls());
		}
		else
		{
			SkillIndicatorData skillRange = SkillIndicator.GetSkillRange(casterModel, centerPos, skBase.SkillType, skBase.indicatorType, skBase.gridRangeType, skBase.rangeGridsFilter, ranges);
			list2 = skillRange.GetRedPos(centerPos);
			List<int> list3 = new List<int>();
			for (int i = 0; i < list2.Count; i++)
			{
				MapGridItemCtrl byPos = MapGridLayout.inst.GetByPos(list2.get_Item(i));
				if (byPos != null && byPos.hasUnit && !list3.Contains(byPos.curUnit.dynamicId))
				{
					BaseUnitCtrl unitCtrl2 = UnitManager.Inst.GetUnitCtrl(byPos.curUnit.dynamicId, onlyAlive: true);
					if (unitCtrl2 != null && MapCtrl.inst.IsGridVisible(unitCtrl2.model))
					{
						list.Add(unitCtrl2);
						list3.Add(byPos.curUnit.dynamicId);
					}
				}
			}
		}
		list = FilterOutArmiesInConfig(casterModel, list, skBase.SkillTargets);
		CheckAttackParam(casterModel, list, list2, canMove: false, skBase, ranges, centerPos, isNeedTarget);
		return list;
	}

	public static List<BaseUnitCtrl> PassiveGetSkillTargets(BaseUnitModel casterModel, GridVector centerPos, List<GridVector> ranges, Dictionary<SkillTargets, string> skillTargets, SkillType skillType, MapGridType indicatorType, GridRangeType gridRangeType, Dictionary<GridFilterType, List<string>> rangeGridsFilter)
	{
		List<BaseUnitCtrl> list = new List<BaseUnitCtrl>();
		List<GridVector> list2 = null;
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(casterModel.dynamicId);
		if (skillTargets.ContainsKey(SkillTargets.None))
		{
			return list;
		}
		if (skillTargets.ContainsKey(SkillTargets.Self) && skillTargets.Count == 1)
		{
			if (unitCtrl == null)
			{
				return list;
			}
			list.Add(unitCtrl);
			return list;
		}
		if (gridRangeType == GridRangeType.All)
		{
			list.AddRange(UnitManager.Inst.GetAllAliveUnitCtrls());
		}
		else
		{
			SkillIndicatorData skillRange = SkillIndicator.GetSkillRange(casterModel, centerPos, skillType, indicatorType, gridRangeType, rangeGridsFilter, ranges);
			list2 = skillRange.GetRedPos(centerPos);
			List<int> list3 = new List<int>();
			for (int i = 0; i < list2.Count; i++)
			{
				MapGridItemCtrl byPos = MapGridLayout.inst.GetByPos(list2.get_Item(i));
				if (byPos != null && byPos.hasUnit && !list3.Contains(byPos.curUnit.dynamicId))
				{
					BaseUnitCtrl unitCtrl2 = UnitManager.Inst.GetUnitCtrl(byPos.curUnit.dynamicId, onlyAlive: true);
					if (unitCtrl2 != null)
					{
						list.Add(UnitManager.Inst.GetUnitCtrl(byPos.curUnit.dynamicId, onlyAlive: true));
						list3.Add(byPos.curUnit.dynamicId);
					}
				}
			}
		}
		return FilterOutArmiesInConfig(casterModel, list, skillTargets);
	}

	private static void CheckAttackParam(BaseUnitModel attacker, List<BaseUnitCtrl> targets, List<GridVector> skillPos, bool canMove, SkillBase skBase, List<GridVector> rangeGrids, GridVector centerPos, bool isNeedTarget)
	{
		if (targets.Count == 0)
		{
			return;
		}
		BeforeSearchPararm beforeSearchPararm = new BeforeSearchPararm();
		beforeSearchPararm.Attacker = attacker;
		beforeSearchPararm.SkillId = skBase.ID;
		BattleEventSystem.Inst.DispatchEvent(57, beforeSearchPararm);
		bool flag = !isNeedTarget;
		for (int i = 0; i < targets.Count; i++)
		{
			BaseUnitCtrl baseUnitCtrl = targets.get_Item(i);
			int dynamicId = baseUnitCtrl.model.dynamicId;
			if ((isNeedTarget && beforeSearchPararm.IgnoreTarget.ContainsKey(dynamicId)) || (!beforeSearchPararm.IgnoreHide && !flag && baseUnitCtrl.model.InHide && UnitForcesManager.Inst.IsEnemy(attacker.unitForce, baseUnitCtrl.model.unitForce)))
			{
				continue;
			}
			WeaponShootWay skillWeaponShootWay = skBase.GetSkillWeaponShootWay(attacker);
			if (beforeSearchPararm.IgnoreBlock || !FindTargetHelper.NeedCheckBlock(baseUnitCtrl.model, skillWeaponShootWay))
			{
				_checkResult.Add(baseUnitCtrl);
				continue;
			}
			if (canMove)
			{
				BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(attacker.dynamicId);
				GridVector walkablePosBySkill = unitCtrl.GetWalkablePosBySkill(baseUnitCtrl.model, skillWeaponShootWay, skBase, rangeGrids);
				if (!walkablePosBySkill.IsInvalid)
				{
					_checkResult.Add(baseUnitCtrl);
				}
				continue;
			}
			List<GridVector> curOccupyGrids = baseUnitCtrl.model.curOccupyGrids;
			for (int j = 0; j < curOccupyGrids.Count; j++)
			{
				if ((skillPos == null || (skillPos != null && skillPos.ContainsGridVector(curOccupyGrids.get_Item(j)))) && !FindTargetHelper.IsAttackBlock(centerPos, curOccupyGrids.get_Item(j), skillWeaponShootWay, attacker))
				{
					_checkResult.Add(baseUnitCtrl);
					break;
				}
			}
		}
		targets.Clear();
		if (!isNeedTarget)
		{
			targets.AddRange(_checkResult);
			_checkResult.Clear();
		}
		else
		{
			if (_checkResult.Count <= 0 || !isNeedTarget)
			{
				return;
			}
			if (beforeSearchPararm.PriorityUnit.Count > 0 && skBase.IsNeedTarget)
			{
				for (int k = 0; k < _checkResult.Count; k++)
				{
					if (beforeSearchPararm.PriorityUnit.ContainsKey(_checkResult.get_Item(k).model.dynamicId))
					{
						targets.Add(_checkResult.get_Item(k));
					}
				}
				if (targets.Count == 0)
				{
					targets.AddRange(_checkResult);
				}
			}
			else
			{
				targets.AddRange(_checkResult);
			}
			if (targets.Count > 1)
			{
				for (int num = targets.Count - 1; num >= 0; num--)
				{
					BaseUnitCtrl baseUnitCtrl2 = targets.get_Item(num);
					if (beforeSearchPararm.LaterUnit.ContainsKey(baseUnitCtrl2.model.dynamicId))
					{
						targets.Remove(baseUnitCtrl2);
					}
				}
			}
			_checkResult.Clear();
		}
	}

	public static List<BaseUnitCtrl> GetWillSkillTargets(BaseUnitModel casterModel, SkillBase skBase, GridVector centerPos)
	{
		List<BaseUnitCtrl> list = new List<BaseUnitCtrl>();
		List<GridVector> list2 = null;
		List<GridVector> list3 = null;
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(casterModel.dynamicId);
		if (skBase.SkillTargets.ContainsKey(SkillTargets.None))
		{
			return list;
		}
		if (skBase.SkillTargets.ContainsKey(SkillTargets.Self) && skBase.SkillTargets.Count == 1)
		{
			if (unitCtrl == null)
			{
				return list;
			}
			list.Add(unitCtrl);
			return list;
		}
		if (skBase.gridRangeType == GridRangeType.All)
		{
			list.AddRange(UnitManager.Inst.GetAllAliveUnitCtrls());
		}
		else
		{
			list2 = SkillIndicator.GetSkillRange(casterModel, skBase, centerPos).GetRedPos(centerPos);
			List<GridVector> curWalkablePos = casterModel.curWalkablePos;
			List<GridVector> curOccupyGrids = casterModel.curOccupyGrids;
			for (int i = 0; i < curOccupyGrids.Count; i++)
			{
				if (curOccupyGrids.get_Item(i).ManhattanDistanceTo(casterModel.pos) > (int)casterModel.MoveValue)
				{
					curWalkablePos.TryRemove(curOccupyGrids.get_Item(i));
				}
			}
			if (skBase.gridRangeIs99)
			{
				list3 = new List<GridVector>();
				list3.AddRange(list2);
			}
			else
			{
				list3 = GridVectorHelper.GetRangeAddByMoveRange(curWalkablePos, list2, centerPos);
			}
			List<int> list4 = new List<int>();
			for (int j = 0; j < list3.Count; j++)
			{
				MapGridItemCtrl byPos = MapGridLayout.inst.GetByPos(list3.get_Item(j));
				if (byPos != null && byPos.hasUnit && !list4.Contains(byPos.curUnit.dynamicId))
				{
					list.Add(UnitManager.Inst.GetUnitCtrl(byPos.curUnit.dynamicId));
					list4.Add(byPos.curUnit.dynamicId);
				}
			}
		}
		list = FilterOutArmiesInConfig(casterModel, list, skBase.SkillTargets);
		ActiveSkillCtrl activeSkill = unitCtrl.skillCtrl.GetActiveSkill(skBase.ID);
		if (activeSkill != null)
		{
			CheckAttackParam(casterModel, list, list2, canMove: true, skBase, activeSkill.RangeGrids, centerPos, isNeedTarget: true);
		}
		else
		{
			CheckAttackParam(casterModel, list, list2, canMove: true, skBase, skBase.rangeGrids, centerPos, isNeedTarget: true);
		}
		return list;
	}

	public static List<GridVector> GetSkillRange(BaseUnitModel casterModel, SkillBase skBase, GridVector centerPos, List<GridVector> rangeGrids)
	{
		List<GridVector> list = new List<GridVector>();
		if (skBase.SkillTargets.ContainsKey(SkillTargets.None))
		{
			list.Add(centerPos);
			return list;
		}
		if (skBase.SkillTargets.ContainsKey(SkillTargets.Self) && skBase.SkillTargets.Count == 1)
		{
			list.Add(centerPos);
			return list;
		}
		if (skBase.gridRangeType == GridRangeType.All)
		{
			return rangeGrids;
		}
		SkillIndicatorData skillRange = SkillIndicator.GetSkillRange(casterModel, centerPos, skBase.SkillType, skBase.indicatorType, skBase.gridRangeType, skBase.rangeGridsFilter, rangeGrids);
		return skillRange.GetRedPos(centerPos);
	}

	public static bool IsSkillTarget(BaseUnitModel casterModel, SkillBase skBase, GridVector centerPos, BaseUnitCtrl target)
	{
		List<BaseUnitCtrl> skillTargets = GetSkillTargets(casterModel, skBase, centerPos);
		return skillTargets.Contains(target);
	}

	public static List<BaseUnitCtrl> GetSkillTargetsForEnemy(BaseUnitModel casterModel, SkillBase skBase, GridVector centerPos, bool isNeedTarget)
	{
		List<BaseUnitCtrl> list = new List<BaseUnitCtrl>();
		List<BaseUnitCtrl> skillTargets = GetSkillTargets(casterModel, skBase, centerPos);
		if (skillTargets.Count > 0)
		{
			if (isNeedTarget)
			{
				if (skillTargets.Count > 1)
				{
					if (skBase.SkillType == SkillType.Recover)
					{
						list.Add(FindTargetHelper.GetMinArmorAndMinHPAndMinDisTarget(casterModel, skillTargets));
					}
					else if (skillTargets.get_Item(0).model.dynamicId != casterModel.dynamicId)
					{
						list.Add(skillTargets.get_Item(0));
					}
					else
					{
						list.Add(skillTargets.get_Item(1));
					}
				}
				else
				{
					list.Add(skillTargets.get_Item(0));
				}
			}
			else
			{
				list.AddRange(skillTargets);
			}
		}
		return list;
	}

	public static List<MapGridItemCtrl> GetSkillGridTargets(BaseUnitModel casterModel, GridVector selfPosition, SkillBase skBase)
	{
		List<MapGridItemCtrl> list = new List<MapGridItemCtrl>();
		if (skBase.SkillTargets.ContainsKey(SkillTargets.Self) && skBase.SkillTargets.Count == 1)
		{
			list.Add(MapGridLayout.inst.GetByPos(selfPosition));
		}
		else
		{
			List<GridVector> redPos = SkillIndicator.GetSkillRange(casterModel, skBase, casterModel.pos).GetRedPos(casterModel.pos);
			for (int i = 0; i < redPos.Count; i++)
			{
				MapGridItemCtrl byPos = MapGridLayout.inst.GetByPos(redPos.get_Item(i));
				if (byPos != null)
				{
					list.Add(byPos);
				}
			}
		}
		return list;
	}

	public static List<MapGridItemCtrl> GetSkillGridTargets(BaseUnitModel casterModel, GridVector selfPosition, List<GridVector> ranges, Dictionary<SkillTargets, string> skillTargets, SkillType skillType, MapGridType indicatorType, GridRangeType gridRangeType, Dictionary<GridFilterType, List<string>> rangeGridsFilter)
	{
		List<MapGridItemCtrl> list = new List<MapGridItemCtrl>();
		if (skillTargets.ContainsKey(SkillTargets.Self) && skillTargets.Count == 1)
		{
			list.Add(MapGridLayout.inst.GetByPos(selfPosition));
		}
		else
		{
			SkillIndicatorData skillRange = SkillIndicator.GetSkillRange(casterModel, selfPosition, skillType, indicatorType, gridRangeType, rangeGridsFilter, ranges);
			List<GridVector> redPos = skillRange.GetRedPos(casterModel.pos);
			for (int i = 0; i < redPos.Count; i++)
			{
				MapGridItemCtrl byPos = MapGridLayout.inst.GetByPos(redPos.get_Item(i));
				if (byPos != null)
				{
					list.Add(byPos);
				}
			}
		}
		return list;
	}

	public static List<BaseUnitCtrl> FilterOutHideEnemy(BaseUnitCtrl self, List<BaseUnitCtrl> targets)
	{
		List<BaseUnitCtrl> list = new List<BaseUnitCtrl>();
		for (int i = 0; i < targets.Count; i++)
		{
			BaseUnitCtrl baseUnitCtrl = targets.get_Item(i);
			BaseUnitModel model = baseUnitCtrl.model;
			if (!self.model.IsEnemyForce(model) || !model.InHide)
			{
				list.Add(baseUnitCtrl);
			}
		}
		return list;
	}

	public static List<BaseUnitCtrl> FilterOutArmiesInConfig(BaseUnitModel casterModel, List<BaseUnitCtrl> targets, Dictionary<SkillTargets, string> skillTargets)
	{
		List<UnitSelectorDelegate> selectors = new List<UnitSelectorDelegate>();
		AddFactionFilter(selectors, skillTargets, casterModel);
		AddArmyTypeFilter(selectors, skillTargets);
		AddBlockFilter(selectors, skillTargets);
		AddSoldierTypeFilter(selectors, skillTargets);
		AddSpecifyTypeFilter(selectors, skillTargets);
		AddBuffFilter(selectors, skillTargets);
		AddSummoned(selectors, skillTargets);
		AddAlreadyActedFilter(selectors, skillTargets);
		AddDefenceAreaFilter(selectors, skillTargets);
		targets = UnitSelector.Select(targets, selectors);
		if (skillTargets.ContainsKey(SkillTargets.Self))
		{
			bool flag = false;
			for (int i = 0; i < targets.Count; i++)
			{
				if (targets.get_Item(i).model.dynamicId == casterModel.dynamicId)
				{
					flag = true;
				}
			}
			if (flag)
			{
				BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(casterModel.dynamicId);
				targets.Add(unitCtrl);
			}
		}
		return targets;
	}

	public static List<BaseUnitCtrl> FilterOutArmiesInConfigWithOutUnit(List<BaseUnitCtrl> targets, Dictionary<SkillTargets, string> skillTargets)
	{
		List<UnitSelectorDelegate> selectors = new List<UnitSelectorDelegate>();
		AddArmyTypeFilter(selectors, skillTargets);
		AddBlockFilter(selectors, skillTargets);
		AddSoldierTypeFilter(selectors, skillTargets);
		AddSpecifyTypeFilter(selectors, skillTargets);
		AddBuffFilter(selectors, skillTargets);
		AddSummoned(selectors, skillTargets);
		AddAlreadyActedFilter(selectors, skillTargets);
		AddDefenceAreaFilter(selectors, skillTargets);
		targets = UnitSelector.Select(targets, selectors);
		return targets;
	}

	private static void AddArmyTypeFilter(List<UnitSelectorDelegate> selectors, Dictionary<SkillTargets, string> skillTargets)
	{
		if (skillTargets.ContainsKey(SkillTargets.TargetArmyType))
		{
			switch (skillTargets.get_Item(SkillTargets.TargetArmyType))
			{
			case "0":
				selectors.Add(UnitSelector.SelectArmyType(new ArmyType[1]));
				break;
			case "1":
				selectors.Add(UnitSelector.SelectArmyType(ArmyType.Land));
				break;
			case "2":
				selectors.Add(UnitSelector.SelectArmyType(ArmyType.Air));
				break;
			case "3":
				selectors.Add(UnitSelector.SelectArmyType(ArmyType.Sea, ArmyType.Land));
				break;
			case "4":
				selectors.Add(UnitSelector.SelectArmyType(ArmyType.Land, ArmyType.Air));
				break;
			case "5":
				selectors.Add(UnitSelector.SelectArmyType(ArmyType.Sea, ArmyType.Air));
				break;
			}
		}
	}

	private static void AddFactionFilter(List<UnitSelectorDelegate> selectors, Dictionary<SkillTargets, string> skillTargets, BaseUnitModel casterModel)
	{
		if (skillTargets.ContainsKey(SkillTargets.FriendsOrEnmies))
		{
			switch (skillTargets.get_Item(SkillTargets.FriendsOrEnmies))
			{
			case "0":
				selectors.Add(UnitSelector.SelectFriends(casterModel, includeSelf: true));
				break;
			case "1":
				selectors.Add(UnitSelector.SelectEnemies(casterModel));
				break;
			case "2":
				selectors.Add(UnitSelector.SelectFriends(casterModel, includeSelf: false));
				break;
			case "3":
				selectors.Add(UnitSelector.SelectExceptSelf(casterModel));
				break;
			}
		}
	}

	private static void AddBlockFilter(List<UnitSelectorDelegate> selectors, Dictionary<SkillTargets, string> skillTargets)
	{
		if (!skillTargets.ContainsKey(SkillTargets.IncludeDecoration) || skillTargets.get_Item(SkillTargets.IncludeDecoration) == "0")
		{
			selectors.Add(UnitSelector.SelectBlock(includeBlock: false));
		}
		else
		{
			selectors.Add(UnitSelector.SelectBlock(includeBlock: true));
		}
	}

	private static void AddSoldierTypeFilter(List<UnitSelectorDelegate> selectors, Dictionary<SkillTargets, string> skillTargets)
	{
		if (skillTargets.ContainsKey(SkillTargets.TargetSoldierType))
		{
			int armySoldier = int.Parse(skillTargets.get_Item(SkillTargets.TargetSoldierType));
			selectors.Add(UnitSelector.SelectSoldierType((ArmySoldier)armySoldier));
		}
	}

	private static void AddSpecifyTypeFilter(List<UnitSelectorDelegate> selectors, Dictionary<SkillTargets, string> skillTargets)
	{
		if (skillTargets.ContainsKey(SkillTargets.TargetSpecifyType))
		{
			int armySpecify = int.Parse(skillTargets.get_Item(SkillTargets.TargetSpecifyType));
			selectors.Add(UnitSelector.SelectSpecifyType((ArmySpecify)armySpecify));
		}
	}

	private static void AddBuffFilter(List<UnitSelectorDelegate> selectors, Dictionary<SkillTargets, string> skillTargets)
	{
		if (skillTargets.ContainsKey(SkillTargets.HadBuff))
		{
			int buffTag = int.Parse(skillTargets.get_Item(SkillTargets.HadBuff));
			selectors.Add(UnitSelector.SelectHadBuff((BuffTag)buffTag));
		}
	}

	private static void AddSummoned(List<UnitSelectorDelegate> selectors, Dictionary<SkillTargets, string> skillTargets)
	{
		if (skillTargets.ContainsKey(SkillTargets.IsSummoned))
		{
			int param = int.Parse(skillTargets.get_Item(SkillTargets.IsSummoned));
			selectors.Add(UnitSelector.SelectSummoned(param));
		}
	}

	private static void AddAlreadyActedFilter(List<UnitSelectorDelegate> selectors, Dictionary<SkillTargets, string> skillTargets)
	{
		if (skillTargets.ContainsKey(SkillTargets.AlreadyActed))
		{
			bool needAlreadyActed = skillTargets.get_Item(SkillTargets.AlreadyActed) == "1";
			selectors.Add(UnitSelector.SelectAlreadyActed(needAlreadyActed));
		}
	}

	private static void AddDefenceAreaFilter(List<UnitSelectorDelegate> selectors, Dictionary<SkillTargets, string> skillTargets)
	{
		if (skillTargets.ContainsKey(SkillTargets.TargetDefenceArea))
		{
			int defenceArea = int.Parse(skillTargets.get_Item(SkillTargets.TargetDefenceArea));
			selectors.Add(UnitSelector.SelectDefenceArea((DefenceArea)defenceArea));
		}
	}
}
