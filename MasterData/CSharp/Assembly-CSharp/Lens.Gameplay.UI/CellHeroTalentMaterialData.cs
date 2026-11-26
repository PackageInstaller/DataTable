using System;
using System.Collections.Generic;
using Azur.Gameplay.Table;
using Lens.Gameplay.UI.Util;

namespace Lens.Gameplay.UI;

public class CellHeroTalentMaterialData : IComparable<CellHeroTalentMaterialData>
{
	public enum EMaterialType
	{
		None,
		Enough,
		CanCompound,
		FindJump
	}

	public int SortIndex;

	public EMaterialType MaterialType;

	public RewardData TargetCost;

	public List<RewardData> CompoundMaterial;

	public int CompareTo(CellHeroTalentMaterialData other)
	{
		int num = SortIndex.CompareTo(other.SortIndex);
		if (num != 0)
		{
			return num;
		}
		num = GetQuality(other.TargetCost).CompareTo(GetQuality(TargetCost));
		if (num != 0)
		{
			return num;
		}
		return TargetCost.itemId.CompareTo(other.TargetCost.itemId);
	}

	private static int GetQuality(RewardData cost)
	{
		return ((DataConst.ResType)cost.itemType) switch
		{
			DataConst.ResType.commonItem => TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(cost.itemId).rarity, 
			DataConst.ResType.currency => TDBaseTable<TDCurrencyTable, TDCurrency, int>.GetData(cost.itemId).quality, 
			_ => 0, 
		};
	}
}
