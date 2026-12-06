using System;
using System.Collections.Generic;
using UnityEngine;

public class FindTargetHelper
{
	private static List<BaseUnitCtrl> _tempInMapSearchResult = new List<BaseUnitCtrl>();

	private static GridVector _tempGrid = GridVector.zero;

	public static BaseUnitCtrl FindNearstTarget(BaseUnitCtrl attacker, List<BaseUnitCtrl> targets)
	{
		return FindNearstTarget(attacker.model.pos, targets);
	}

	public static BaseUnitCtrl FindNearstTarget(GridVector center, List<BaseUnitCtrl> targets)
	{
		if (targets.Count == 0)
		{
			return null;
		}
		int num = int.MaxValue;
		int index = 0;
		for (int i = 0; i < targets.Count; i++)
		{
			int num2 = targets.get_Item(i).model.pos.ManhattanDistanceTo(center);
			if (num > num2)
			{
				num = num2;
				index = i;
			}
		}
		return targets.get_Item(index);
	}

	public static Dictionary<int, BaseUnitCtrl> SearchWillAttackTargets(BaseUnitModel attacker)
	{
		return SearchUnits(attacker, attacker.curAllAttackablePosOffset, useMainWeapon: true, isOnlyEnemy: true, attacker.OriginPos);
	}

	public static Dictionary<int, BaseUnitCtrl> SearchWillAttackTargetsByCorps(BaseUnitModel attacker, UnitForcesData unitForcesData)
	{
		return SearchTargesByCorps(attacker, attacker.curAllAttackablePosOffset, unitForcesData, attacker.OriginPos, canMove: true);
	}

	public static List<BaseUnitCtrl> SearchCanAttackTargetsInMap(BaseUnitModel attacker)
	{
		List<BaseUnitCtrl> allAliveEnemy = UnitManager.Inst.GetAllAliveEnemy(attacker.unitForce);
		if (allAliveEnemy.Count > 0)
		{
			BeforeSearchPararm beforeSearchPararm = new BeforeSearchPararm();
			beforeSearchPararm.Attacker = attacker;
			BattleEventSystem.Inst.DispatchEvent(57, beforeSearchPararm);
			for (int i = 0; i < allAliveEnemy.Count; i++)
			{
				BaseUnitCtrl baseUnitCtrl = allAliveEnemy.get_Item(i);
				if (!beforeSearchPararm.IgnoreTarget.ContainsKey(baseUnitCtrl.model.dynamicId) && (beforeSearchPararm.IgnoreHide || !baseUnitCtrl.model.InHide || attacker.unitForce == baseUnitCtrl.model.unitForce))
				{
					_tempInMapSearchResult.Add(baseUnitCtrl);
				}
			}
			if (_tempInMapSearchResult.Count > 1)
			{
				for (int num = _tempInMapSearchResult.Count - 1; num >= 0; num--)
				{
					BaseUnitCtrl baseUnitCtrl2 = _tempInMapSearchResult.get_Item(num);
					if (beforeSearchPararm.LaterUnit.ContainsKey(baseUnitCtrl2.model.dynamicId))
					{
						_tempInMapSearchResult.Remove(baseUnitCtrl2);
					}
				}
			}
			allAliveEnemy.Clear();
			if (_tempInMapSearchResult.Count > 0)
			{
				allAliveEnemy.AddRange(_tempInMapSearchResult);
				_tempInMapSearchResult.Clear();
			}
		}
		return allAliveEnemy;
	}

	public static Dictionary<int, BaseUnitCtrl> SearchWillRepairTargets(BaseUnitModel attacker)
	{
		return SearchFriendsWithoutBlock(attacker, attacker.curAllAttackablePosOffset);
	}

	public static Dictionary<int, BaseUnitCtrl> SearchAttackTargets(BaseUnitModel attacker, bool main = true, GridVector center = null)
	{
		if (center == null)
		{
			center = attacker.pos;
		}
		if (main)
		{
			return SearchUnits(attacker, attacker.mainWeaponAttackPosOffset, useMainWeapon: true, isOnlyEnemy: true, center, UnitForces.None, canMove: false);
		}
		return SearchUnits(attacker, attacker.secondWeaponAttackPosOffset, useMainWeapon: false, isOnlyEnemy: true, center, UnitForces.None, canMove: false);
	}

	public static Dictionary<int, BaseUnitCtrl> SearchAttackTargetsByCorps(BaseUnitModel attacker, UnitForcesData unitForcesData)
	{
		return SearchTargesByCorps(attacker, attacker.mainWeaponAttackPosOffset, unitForcesData, attacker.pos, canMove: false);
	}

	public static Dictionary<int, BaseUnitCtrl> SearchRepairTargets(BaseUnitModel attacker)
	{
		return SearchFriendsWithBlock(attacker, attacker.mainWeaponAttackPosOffset);
	}

	public static Dictionary<int, BaseUnitCtrl> SearchVirtualAttackTargets(BaseUnitModel attacker)
	{
		return SearchUnits(attacker, attacker.mainWeaponAttackPosOffset, useMainWeapon: true, isOnlyEnemy: true, attacker.pos, UnitForces.None, canMove: false);
	}

	public static Dictionary<int, BaseUnitCtrl> SearchVirtualRepairTargets(BaseUnitModel attacker)
	{
		return SearchFriendsWithBlock(attacker, attacker.mainWeaponAttackPosOffset);
	}

	public static Dictionary<int, BaseUnitCtrl> SearchAttackTargets(BaseUnitModel attacker, GridVector center)
	{
		return SearchUnits(attacker, attacker.mainWeaponAttackPosOffset, useMainWeapon: true, isOnlyEnemy: true, center, UnitForces.None, canMove: false);
	}

	private static Dictionary<int, BaseUnitCtrl> SearchTargesByCorps(BaseUnitModel attacker, List<GridVector> attackPos, UnitForcesData unitForcesData, GridVector attackerPos, bool canMove)
	{
		Dictionary<int, BaseUnitCtrl> dictionary = SearchUnits(attacker, attackPos, useMainWeapon: true, isOnlyEnemy: true, attacker.pos, UnitForces.None, canMove);
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, BaseUnitCtrl> item in dictionary)
		{
			if (item.Value.model.unitForcesData != unitForcesData)
			{
				list.Add(item.Key);
			}
		}
		for (int i = 0; i < list.Count; i++)
		{
			dictionary.Remove(list.get_Item(i));
		}
		return dictionary;
	}

	public static bool NeedCheckBlock(BaseUnitModel attacker, BaseUnitModel target, bool useMainWeapon)
	{
		WeaponShootWay attackerShootWay = ((!useMainWeapon) ? attacker.SecondWeaponShootWay : attacker.MainWeaponShootWay);
		return NeedCheckBlock(target, attackerShootWay);
	}

	public static bool NeedCheckBlock(BaseUnitModel target, WeaponShootWay attackerShootWay)
	{
		return true;
	}

	public static bool IsAttackBlock(BaseUnitModel attacker, GridVector attackViewPos, GridVector targetViewPos, bool useMainWeapon)
	{
		WeaponShootWay curShootWay = ((!useMainWeapon) ? attacker.SecondWeaponShootWay : attacker.MainWeaponShootWay);
		return IsAttackBlock(attackViewPos, targetViewPos, curShootWay, attacker);
	}

	public static bool IsAttackBlock(GridVector attackViewPos, GridVector targetViewPos, WeaponShootWay curShootWay, BaseUnitModel attacker)
	{
		switch (curShootWay)
		{
		case WeaponShootWay.Curve:
			return AttackableGridHelper.IsAttackBlocked(attackViewPos, targetViewPos, curShootWay, attacker);
		case WeaponShootWay.LandLineAndAirCurve:
		{
			MapGridItemCtrl byPos = MapCtrl.inst.gridCtrl.GetByPos(targetViewPos);
			if (byPos != null && byPos.hasUnit && byPos.curUnit.ArmyTypes.Contains(ArmyType.Air))
			{
				return AttackableGridHelper.IsAttackBlocked(attackViewPos, targetViewPos, curShootWay, attacker, byPos.curUnit);
			}
			return AttackableGridHelper.IsAttackBlocked(attackViewPos, targetViewPos, curShootWay, attacker);
		}
		default:
			return AttackableGridHelper.IsAttackBlocked(attackViewPos, targetViewPos, curShootWay, attacker);
		}
	}

	public static BaseUnitCtrl GetMinDisTarget(BaseUnitModel attacker, List<BaseUnitCtrl> targets)
	{
		if (targets == null || targets.Count == 0)
		{
			return null;
		}
		BaseUnitCtrl baseUnitCtrl = targets.get_Item(0);
		for (int i = 1; i < targets.Count; i++)
		{
			BaseUnitCtrl baseUnitCtrl2 = targets.get_Item(i);
			if (attacker.pos.ManhattanDistanceTo(baseUnitCtrl.model.pos) > attacker.pos.ManhattanDistanceTo(baseUnitCtrl2.model.pos))
			{
				baseUnitCtrl = baseUnitCtrl2;
			}
		}
		return baseUnitCtrl;
	}

	public static BaseUnitCtrl GetMinArmorAndMinHPAndMinDisTarget(BaseUnitModel attacker, Dictionary<int, BaseUnitCtrl> targetsDic)
	{
		BaseUnitCtrl baseUnitCtrl = null;
		if (targetsDic == null || targetsDic.Count == 0)
		{
			return baseUnitCtrl;
		}
		foreach (KeyValuePair<int, BaseUnitCtrl> item in targetsDic)
		{
			if (baseUnitCtrl == null)
			{
				baseUnitCtrl = item.Value;
			}
			else if (CheckMinArmorAndMinHP(attacker, baseUnitCtrl.model, item.Value.model))
			{
				baseUnitCtrl = item.Value;
			}
		}
		return baseUnitCtrl;
	}

	public static BaseUnitCtrl GetMinArmorAndMinHPAndMinDisTarget(BaseUnitModel attacker, List<BaseUnitCtrl> targets)
	{
		if (targets == null || targets.Count == 0)
		{
			return null;
		}
		BaseUnitCtrl baseUnitCtrl = targets.get_Item(0);
		for (int i = 1; i < targets.Count; i++)
		{
			BaseUnitCtrl baseUnitCtrl2 = targets.get_Item(i);
			if (CheckMinArmorAndMinHP(attacker, baseUnitCtrl.model, baseUnitCtrl2.model))
			{
				baseUnitCtrl = baseUnitCtrl2;
			}
		}
		return baseUnitCtrl;
	}

	public static BaseUnitCtrl GetMinHPAndMinDisTarget(BaseUnitModel attacker, Dictionary<int, BaseUnitCtrl> targetsDic)
	{
		BaseUnitCtrl baseUnitCtrl = null;
		if (targetsDic == null || targetsDic.Count == 0)
		{
			return baseUnitCtrl;
		}
		foreach (KeyValuePair<int, BaseUnitCtrl> item in targetsDic)
		{
			if (baseUnitCtrl == null)
			{
				baseUnitCtrl = item.Value;
			}
			else if (CheckMinHP(attacker, baseUnitCtrl.model, item.Value.model))
			{
				baseUnitCtrl = item.Value;
			}
		}
		return baseUnitCtrl;
	}

	public static BaseUnitCtrl GetMinHPAndMinDisTarget(BaseUnitModel attacker, List<BaseUnitCtrl> ctrlList)
	{
		BaseUnitCtrl baseUnitCtrl = ctrlList.get_Item(0);
		for (int i = 1; i < ctrlList.Count; i++)
		{
			BaseUnitCtrl baseUnitCtrl2 = ctrlList.get_Item(i);
			if (CheckMinHP(attacker, baseUnitCtrl.model, baseUnitCtrl2.model))
			{
				baseUnitCtrl = baseUnitCtrl2;
			}
		}
		return baseUnitCtrl;
	}

	public static BaseUnitCtrl GetMinArmorAndMinDisTarget(BaseUnitModel attacker, List<BaseUnitCtrl> ctrlList)
	{
		BaseUnitCtrl baseUnitCtrl = ctrlList.get_Item(0);
		for (int i = 1; i < ctrlList.Count; i++)
		{
			BaseUnitCtrl baseUnitCtrl2 = ctrlList.get_Item(i);
			if (CheckMinArmor(attacker, baseUnitCtrl.model, baseUnitCtrl2.model))
			{
				baseUnitCtrl = baseUnitCtrl2;
			}
		}
		return baseUnitCtrl;
	}

	private static Dictionary<int, BaseUnitCtrl> SearchUnits(BaseUnitModel attacker, List<GridVector> offsetRanges, bool useMainWeapon, bool isOnlyEnemy, GridVector centerPos, UnitForces targetForces = UnitForces.None, bool canMove = true, bool attackback = false)
	{
		Dictionary<int, BaseUnitCtrl> dictionary = new Dictionary<int, BaseUnitCtrl>();
		try
		{
			BeforeSearchPararm eventParamData = BattleDataPool.Inst.GetEventParamData<BeforeSearchPararm>();
			eventParamData.Attacker = attacker;
			BattleEventSystem.Inst.DispatchEvent(57, eventParamData);
			for (int i = 0; i < offsetRanges.Count; i++)
			{
				_tempGrid.Copy(offsetRanges.get_Item(i));
				_tempGrid.Addition(centerPos);
				GridVector tempGrid = _tempGrid;
				MapGridItemCtrl byPos = MapGridLayout.inst.GetByPos(tempGrid);
				if (byPos == null || !byPos.hasUnit)
				{
					continue;
				}
				int dynamicId = byPos.curUnit.dynamicId;
				BaseUnitCtrl baseUnitCtrl = UnitManager.Inst.DicUnits.get_Item(dynamicId);
				if (!MapCtrl.inst.IsGridVisible(baseUnitCtrl.model) || (MapCtrl.inst.hasFOW && !BattleFogOfWarLogic.inst.IsUnitCanBeAttacked(baseUnitCtrl.model)) || (targetForces != UnitForces.None && baseUnitCtrl.model.unitForce != targetForces) || eventParamData.IgnoreTarget.ContainsKey(dynamicId))
				{
					continue;
				}
				if (isOnlyEnemy)
				{
					if (WeaponSelectAndAttackHelper.IsCanAttackEnemy(attacker, byPos.curUnit, attackback) && UnitManager.Inst.DicUnits.ContainsKey(dynamicId) && UnitManager.Inst.DicUnitModels.ContainsKey(dynamicId) && !UnitManager.Inst.DicUnitModels.get_Item(dynamicId).IsDead && (eventParamData.IgnoreHide || !baseUnitCtrl.model.InHide))
					{
						dictionary.Add(tempGrid.ToInt(), baseUnitCtrl);
					}
				}
				else if (UnitManager.Inst.DicUnits.ContainsKey(dynamicId) && UnitManager.Inst.DicUnitModels.ContainsKey(dynamicId) && !UnitManager.Inst.DicUnitModels.get_Item(dynamicId).IsDead)
				{
					dictionary.Add(tempGrid.ToInt(), baseUnitCtrl);
				}
			}
			Dictionary<int, BaseUnitCtrl> dictionary2 = new Dictionary<int, BaseUnitCtrl>();
			if (!eventParamData.IgnoreBlock)
			{
				BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(attacker.dynamicId);
				foreach (KeyValuePair<int, BaseUnitCtrl> item in dictionary)
				{
					BaseUnitCtrl value = item.Value;
					int key = item.Key;
					if (!NeedCheckBlock(attacker, value.model, useMainWeapon))
					{
						dictionary2.Add(key, value);
						continue;
					}
					GridVector gridVector = GridVector.FromInt(key);
					if (canMove)
					{
						if ((!useMainWeapon || !unitCtrl.GetWalkablePosByMainWeapon(gridVector).IsInvalid) && (useMainWeapon || !(unitCtrl.GetWalkablePosBySecondWeapon(gridVector) == GridVector.INVALID)))
						{
							dictionary2.Add(key, value);
						}
						continue;
					}
					bool flag = true;
					if (attacker.isBigUnit)
					{
						List<GridVector> occupyGrids = attacker.GetOccupyGrids();
						for (int j = 0; j < occupyGrids.Count; j++)
						{
							if (!IsAttackBlock(attacker, occupyGrids.get_Item(j), gridVector, useMainWeapon))
							{
								flag = false;
								break;
							}
						}
					}
					else
					{
						flag = IsAttackBlock(attacker, centerPos, gridVector, useMainWeapon);
					}
					if (!flag)
					{
						dictionary2.Add(key, value);
					}
				}
			}
			dictionary.Clear();
			if (eventParamData.PriorityUnit.Count > 0)
			{
				foreach (KeyValuePair<int, BaseUnitCtrl> item2 in dictionary2)
				{
					if (eventParamData.PriorityUnit.ContainsKey(item2.Value.model.dynamicId))
					{
						dictionary.Add(item2.Key, item2.Value);
					}
				}
			}
			if (dictionary.Count > 1)
			{
				List<int> list = new List<int>();
				foreach (KeyValuePair<int, BaseUnitCtrl> item3 in dictionary)
				{
					if (eventParamData.LaterUnit.ContainsKey(item3.Value.model.dynamicId))
					{
						list.Add(item3.Key);
					}
				}
				for (int k = 0; k < list.Count; k++)
				{
					dictionary.Remove(list.get_Item(k));
				}
			}
			else if (dictionary.Count == 0 && dictionary2.Count > 1)
			{
				foreach (KeyValuePair<int, BaseUnitCtrl> item4 in dictionary2)
				{
					if (!eventParamData.LaterUnit.ContainsKey(item4.Value.model.dynamicId))
					{
						dictionary.Add(item4.Key, item4.Value);
					}
				}
			}
			if (dictionary.Count == 0)
			{
				dictionary = dictionary2;
			}
			BattleDataPool.Inst.ClearEventParamData(eventParamData);
		}
		catch (Exception ex)
		{
			Debug.LogError("搜索目标出错,错误信息:" + ex.ToString());
		}
		return dictionary;
	}

	private static Dictionary<int, BaseUnitCtrl> SearchFriendsWithBlock(BaseUnitModel attacker, List<GridVector> offsetRange)
	{
		Dictionary<int, BaseUnitCtrl> dictionary = new Dictionary<int, BaseUnitCtrl>();
		try
		{
			GridVector pos = attacker.pos;
			for (int i = 0; i < offsetRange.Count; i++)
			{
				GridVector gridVector = offsetRange.get_Item(i) + pos;
				MapGridItemCtrl byPos = MapGridLayout.inst.GetByPos(gridVector);
				if (byPos == null || !byPos.hasUnit)
				{
					continue;
				}
				int dynamicId = byPos.curUnit.dynamicId;
				if (dynamicId != attacker.dynamicId)
				{
					bool flag = NeedCheckBlock(attacker, byPos.curUnit, useMainWeapon: true);
					if (RepairCheck.CanRepairByAttack(attacker, byPos.curUnit) && (!flag || (flag && !IsAttackBlock(attacker, pos, byPos.gridPos, useMainWeapon: true))))
					{
						dictionary.Add(gridVector.ToInt(), UnitManager.Inst.DicUnits.get_Item(dynamicId));
					}
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("搜索目标出错,错误信息:" + ex.ToString());
		}
		return dictionary;
	}

	private static Dictionary<int, BaseUnitCtrl> SearchFriendsWithoutBlock(BaseUnitModel attacker, List<GridVector> offsetRange)
	{
		Dictionary<int, BaseUnitCtrl> dictionary = new Dictionary<int, BaseUnitCtrl>();
		try
		{
			GridVector originPos = attacker.OriginPos;
			for (int i = 0; i < offsetRange.Count; i++)
			{
				GridVector gridVector = offsetRange.get_Item(i) + originPos;
				MapGridItemCtrl byPos = MapGridLayout.inst.GetByPos(gridVector);
				if (byPos != null && byPos.hasUnit)
				{
					int dynamicId = byPos.curUnit.dynamicId;
					if (dynamicId != attacker.dynamicId && UnitForcesManager.Inst.IsFriend(attacker.unitForce, byPos.curUnit.unitForce) && UnitManager.Inst.DicUnits.ContainsKey(dynamicId) && UnitManager.Inst.DicUnitModels.ContainsKey(dynamicId) && !UnitManager.Inst.DicUnitModels.get_Item(dynamicId).IsDead && WeaponSelectAndAttackHelper.IsWeaponTarget(attacker, byPos.curUnit, attackBack: false))
					{
						dictionary.Add(gridVector.ToInt(), UnitManager.Inst.DicUnits.get_Item(dynamicId));
					}
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("搜索目标出错,错误信息:" + ex.ToString());
		}
		return dictionary;
	}

	private static bool CheckMinArmorAndMinHP(BaseUnitModel attacker, BaseUnitModel a, BaseUnitModel b)
	{
		if ((int)a.Armor > (int)b.Armor)
		{
			return true;
		}
		if ((int)a.Armor == (int)b.Armor)
		{
			if ((int)a.Hp > (int)b.Hp)
			{
				return true;
			}
			if ((int)a.Hp == (int)b.Hp && attacker.pos.ManhattanDistanceTo(a.pos) > attacker.pos.ManhattanDistanceTo(b.pos))
			{
				return true;
			}
		}
		return false;
	}

	private static bool CheckMinHP(BaseUnitModel attacker, BaseUnitModel a, BaseUnitModel b)
	{
		if ((int)a.Hp > (int)b.Hp)
		{
			return true;
		}
		if ((int)a.Hp == (int)b.Hp && attacker.pos.ManhattanDistanceTo(a.pos) > attacker.pos.ManhattanDistanceTo(b.pos))
		{
			return true;
		}
		return false;
	}

	private static bool CheckMinArmor(BaseUnitModel attacker, BaseUnitModel a, BaseUnitModel b)
	{
		if ((int)a.Armor > (int)b.Armor)
		{
			return true;
		}
		if ((int)a.Armor == (int)b.Armor && attacker.pos.ManhattanDistanceTo(a.pos) > attacker.pos.ManhattanDistanceTo(b.pos))
		{
			return true;
		}
		return false;
	}

	public static List<BaseUnitCtrl> GetTargetsInGrids(List<MapGridItemCtrl> grids)
	{
		List<BaseUnitCtrl> list = new List<BaseUnitCtrl>();
		for (int i = 0; i < grids.Count; i++)
		{
			if (grids.get_Item(i).hasUnit)
			{
				BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(grids.get_Item(i).curUnit.dynamicId);
				if (!list.Contains(unitCtrl))
				{
					list.Add(unitCtrl);
				}
			}
		}
		return list;
	}

	public static List<BaseUnitCtrl> GetSurroundingUnits(BaseUnitCtrl self, int range, GridRangeType gridRangeType = GridRangeType.Manhattan)
	{
		return GetSurroundingUnits(self.model, range, gridRangeType);
	}

	public static List<BaseUnitCtrl> GetSurroundingUnits(BaseUnitModel self, int range, GridRangeType gridRangeType = GridRangeType.Manhattan)
	{
		GridVector pos = self.pos;
		List<GridVector> list = ((gridRangeType != GridRangeType.Manhattan) ? GridVectorHelper.GetSudokuGrids(range, pos) : GridVectorHelper.GetRangeGrids(range, pos));
		List<BaseUnitCtrl> list2 = new List<BaseUnitCtrl>();
		for (int i = 0; i < list.Count; i++)
		{
			MapGridItemCtrl byPos = MapGridLayout.inst.GetByPos(list.get_Item(i));
			if (byPos != null && byPos.hasUnit && byPos.curUnit != self && (!byPos.curUnit.IsDead || (int)byPos.curUnit.Hp > 0))
			{
				BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(byPos.curUnit.dynamicId);
				if (!list2.Contains(unitCtrl))
				{
					list2.Add(unitCtrl);
				}
			}
		}
		return list2;
	}

	public static List<BaseUnitCtrl> GetSplashTargets(BaseUnitCtrl attacker, BaseUnitCtrl target, GridVector hitPos, int range, ArmyType armyType = ArmyType.Undefined, GridRangeType gridRangeType = GridRangeType.Manhattan)
	{
		List<GridVector> list;
		switch (gridRangeType)
		{
		case GridRangeType.Manhattan:
			list = GridVectorHelper.GetRangeGrids(range, hitPos);
			break;
		case GridRangeType.Sudoku:
			list = GridVectorHelper.GetSudokuGrids(range, hitPos);
			break;
		default:
			Debug.LogError("此类型的溅射目标获取接口未完善。 格子类型：" + gridRangeType);
			list = new List<GridVector>();
			break;
		}
		BaseUnitModel model = target.model;
		List<BaseUnitCtrl> list2 = new List<BaseUnitCtrl>();
		for (int i = 0; i < list.Count; i++)
		{
			MapGridItemCtrl byPos = MapGridLayout.inst.GetByPos(list.get_Item(i));
			if (byPos != null && byPos.hasUnit && byPos.curUnit != model && attacker.model.IsEnemyForce(byPos.curUnit) && (!byPos.curUnit.IsDead || (int)byPos.curUnit.Hp > 0) && (armyType == ArmyType.Undefined || byPos.curUnit.ArmyTypes.Contains(armyType)))
			{
				BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(byPos.curUnit.dynamicId);
				if (!list2.Contains(unitCtrl))
				{
					list2.Add(unitCtrl);
				}
			}
		}
		return list2;
	}

	public static List<BaseUnitCtrl> GetAttackBackTargets(BaseUnitModel attackerModel, int targetCountLimit)
	{
		Dictionary<int, BaseUnitCtrl> dictionary = SearchUnits(attackerModel, attackerModel.secondWeaponAttackPosOffset, useMainWeapon: false, isOnlyEnemy: true, attackerModel.pos, UnitForces.None, canMove: false, attackback: true);
		List<BaseUnitCtrl> list = new List<BaseUnitCtrl>();
		foreach (KeyValuePair<int, BaseUnitCtrl> item in dictionary)
		{
			if (targetCountLimit-- >= 1)
			{
				list.Add(item.Value);
			}
		}
		return list;
	}

	public static List<BaseUnitCtrl> TargetsDic2List(Dictionary<int, BaseUnitCtrl> targetsDic)
	{
		List<BaseUnitCtrl> list = new List<BaseUnitCtrl>();
		foreach (KeyValuePair<int, BaseUnitCtrl> item in targetsDic)
		{
			list.Add(item.Value);
		}
		return list;
	}

	public static BaseUnitCtrl GetOne(Dictionary<int, BaseUnitCtrl> targetsDic)
	{
		using (Dictionary<int, BaseUnitCtrl>.Enumerator enumerator = targetsDic.GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				return enumerator.Current.Value;
			}
		}
		return null;
	}

	public static bool ContainsInDic(Dictionary<int, BaseUnitCtrl> targetsDic, BaseUnitCtrl target)
	{
		foreach (KeyValuePair<int, BaseUnitCtrl> item in targetsDic)
		{
			if (item.Value == target)
			{
				return true;
			}
		}
		return false;
	}

	public static GridVector FindNearestHitPos(BaseUnitModel target, GridVector attackerPos)
	{
		if (!target.isBigUnit)
		{
			return target.pos;
		}
		List<GridVector> occupyGrids = target.GetOccupyGrids();
		GridVector result = target.pos;
		int num = int.MaxValue;
		for (int i = 0; i < occupyGrids.Count; i++)
		{
			int num2 = occupyGrids.get_Item(i).ManhattanDistanceTo(attackerPos);
			if (num2 < num)
			{
				num = num2;
				result = occupyGrids.get_Item(i);
			}
			if (num2 == 1)
			{
				break;
			}
		}
		return result;
	}
}
