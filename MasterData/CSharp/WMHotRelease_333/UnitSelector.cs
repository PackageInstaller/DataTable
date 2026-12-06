using System;
using System.Collections.Generic;
using UnityEngine;

public static class UnitSelector
{
	public static bool IsSelected(BaseUnitModel model, UnitSelectorDelegate selector)
	{
		return selector?.Invoke(model) ?? true;
	}

	public static bool IsSelected(BaseUnitModel model, List<UnitSelectorDelegate> selectors)
	{
		if (selectors == null || selectors.Count == 0)
		{
			return true;
		}
		for (int i = 0; i < selectors.Count; i++)
		{
			UnitSelectorDelegate unitSelectorDelegate = selectors.get_Item(i);
			if (unitSelectorDelegate != null && !unitSelectorDelegate(model))
			{
				return false;
			}
		}
		return true;
	}

	public static List<BaseUnitCtrl> Select(List<BaseUnitCtrl> units, List<UnitSelectorDelegate> selectors)
	{
		List<BaseUnitCtrl> list = new List<BaseUnitCtrl>();
		for (int i = 0; i < units.Count; i++)
		{
			try
			{
				if (IsSelected(units.get_Item(i).model, selectors))
				{
					list.Add(units.get_Item(i));
				}
			}
			catch (Exception ex)
			{
				Debug.LogError("目标筛选出错：" + ex.Message);
			}
		}
		return list;
	}

	public static UnitSelectorDelegate SelectExceptSelf(BaseUnitModel target)
	{
		return (BaseUnitModel model) => UnitHelper.IsNotSelf(target, model);
	}

	public static UnitSelectorDelegate SelectFriends(BaseUnitModel target, bool includeSelf)
	{
		return (BaseUnitModel model) => UnitHelper.IsFriend(target, model, includeSelf);
	}

	public static UnitSelectorDelegate SelectSoldierType(ArmySoldier armySoldier)
	{
		return (BaseUnitModel model) => model.ArmySoldier == armySoldier;
	}

	public static UnitSelectorDelegate SelectSpecifyType(ArmySpecify armySpecify)
	{
		return (BaseUnitModel model) => model.ArmySpecify == armySpecify;
	}

	public static UnitSelectorDelegate SelectHadBuff(BuffTag buffTag)
	{
		return (BaseUnitModel model) =>
		{
			BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(model.dynamicId, onlyAlive: true);
			return unitCtrl == null || unitCtrl.BuffContainer.CheckHadBuffTag(buffTag);
		};
	}

	public static UnitSelectorDelegate SelectBlock(bool includeBlock)
	{
		return (BaseUnitModel model) => (includeBlock || !model.isBlock) ? true : false;
	}

	public static UnitSelectorDelegate SelectEnemies(BaseUnitModel target)
	{
		return (BaseUnitModel model) => UnitHelper.IsEnemy(target, model);
	}

	public static UnitSelectorDelegate SelectArmyType(params ArmyType[] types)
	{
		return (BaseUnitModel model) =>
		{
			bool flag = false;
			for (int i = 0; i < types.Length; i++)
			{
				flag |= model.ArmyTypes.Contains(types[i]);
			}
			return flag;
		};
	}

	public static UnitSelectorDelegate SelectSummoned(int param)
	{
		return (BaseUnitModel model) => !model.IsSummoned || param == 0;
	}

	public static UnitSelectorDelegate SelectAlreadyActed(bool needAlreadyActed)
	{
		return (BaseUnitModel model) => UnitManager.Inst.GetUnitCtrl(model.dynamicId).UnitAI.AlreadyActed == needAlreadyActed;
	}

	public static UnitSelectorDelegate SelectDefenceArea(DefenceArea defenceArea)
	{
		return (BaseUnitModel model) => model.DefenceArea == defenceArea;
	}
}
