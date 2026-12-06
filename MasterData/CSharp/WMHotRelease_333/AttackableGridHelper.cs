using System.Collections.Generic;

public class AttackableGridHelper
{
	private static GridVector tempGrid = GridVector.zero;

	public static bool IsAttackBlocked(GridVector selfPos, GridVector targetPos, WeaponShootWay shootWay, BaseUnitModel attackerModel, BaseUnitModel targetModel = null)
	{
		if (IsBlockByRound(selfPos, targetPos) && (shootWay == WeaponShootWay.Line || (targetModel != null && !targetModel.ArmyTypes.Contains(ArmyType.Air) && shootWay == WeaponShootWay.LandLineAndAirCurve)))
		{
			return true;
		}
		tempGrid.Copy(targetPos);
		tempGrid.Minus(selfPos);
		MapGridItemCtrl byPos = MapGridLayout.inst.GetByPos(selfPos);
		int groupId = byPos.data.groupId;
		ArmyType armyType = ArmyType.Undefined;
		Dictionary<int, GridVector> touchedGrids = AttackableGridHelperNoHotV2.GetTouchedGrids(tempGrid);
		bool flag = false;
		foreach (KeyValuePair<int, GridVector> item in touchedGrids)
		{
			MapGridItemCtrl byPos2 = MapGridLayout.inst.GetByPos(GridVector.ToIntForAdd(item.Value, selfPos));
			MapGridItemData data = byPos2.data;
			if (byPos2 == null)
			{
				continue;
			}
			if (data.isSpecialBlockShot)
			{
				if (armyType == ArmyType.Undefined)
				{
					armyType = attackerModel.ArmyTypes.get_Item(0);
				}
				if (data.IsBlockBySpecialDX81(armyType, shootWay, groupId))
				{
					return true;
				}
			}
			if (data.isBlockDirectShot && data.pos != targetPos)
			{
				flag = true;
				break;
			}
		}
		switch (shootWay)
		{
		case WeaponShootWay.Curve:
			return false;
		case WeaponShootWay.LandLineAndAirCurve:
			if (targetModel != null && targetModel.ArmyTypes.Contains(ArmyType.Air))
			{
				return false;
			}
			break;
		}
		if (flag)
		{
			return true;
		}
		return false;
	}

	private static bool IsBlockByRound(GridVector selfPos, GridVector targetPos)
	{
		tempGrid.Copy(targetPos);
		tempGrid.Minus(selfPos);
		List<GridVector> pairTouchedGrids = AttackableGridHelperNoHotV2.GetPairTouchedGrids(tempGrid);
		for (int i = 0; i < pairTouchedGrids.Count - 1; i += 2)
		{
			MapGridItemCtrl byPos = MapGridLayout.inst.GetByPos(GridVector.ToIntForAdd(selfPos, pairTouchedGrids.get_Item(i)));
			MapGridItemCtrl byPos2 = MapGridLayout.inst.GetByPos(GridVector.ToIntForAdd(selfPos, pairTouchedGrids.get_Item(i + 1)));
			if (byPos != null && byPos.data.isBlockDirectShot && byPos2 != null && byPos2.data.isBlockDirectShot)
			{
				return true;
			}
		}
		return false;
	}
}
