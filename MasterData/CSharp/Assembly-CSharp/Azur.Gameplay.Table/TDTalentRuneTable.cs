using System.Collections.Generic;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Util;

namespace Azur.Gameplay.Table;

public class TDTalentRuneTable : TDBaseTable<TDTalentRuneTable, TDTalentRune, int>
{
	private static Dictionary<int, List<CommonItem>> equipRuneCoinCostMap;

	private static Dictionary<int, List<RewardData>> equipRuneItemCostMap;

	public static Dictionary<int, List<CommonItem>> EquipRuneCoinCostMap
	{
		get
		{
			if (equipRuneCoinCostMap == null || equipRuneCoinCostMap.Count == 0)
			{
				Init();
			}
			return equipRuneCoinCostMap;
		}
	}

	public static Dictionary<int, List<RewardData>> EquipRuneItemCostMap
	{
		get
		{
			if (equipRuneCoinCostMap == null || equipRuneItemCostMap.Count == 0)
			{
				Init();
			}
			return equipRuneItemCostMap;
		}
	}

	protected override string tableName => "talent_rune";

	protected override string fingerprint => "f25c37c888bed90a368f2c65b138a3bd";

	private static void Init()
	{
		equipRuneCoinCostMap = new Dictionary<int, List<CommonItem>>();
		equipRuneItemCostMap = new Dictionary<int, List<RewardData>>();
		TDBaseTable<TDTalentRuneTable, TDTalentRune, int>.GetInstance().EnsureDataParsed();
		foreach (var (key, tDTalentRune2) in TDBaseTable<TDTalentRuneTable, TDTalentRune, int>.GetInstance())
		{
			equipRuneCoinCostMap.set_Item(key, new List<CommonItem>());
			foreach (List<int> item2 in tDTalentRune2.equipRuneCoin)
			{
				CommonItem item = new CommonItem
				{
					itemType = 10u,
					itemId = (uint)item2.get_Item(0),
					itemNum = (uint)item2.get_Item(1)
				};
				equipRuneCoinCostMap.get_Item(key).Add(item);
			}
			equipRuneItemCostMap.set_Item(key, DataUtil.ParseRewardConfig(tDTalentRune2.equipRuneCost));
		}
	}

	protected override TDTalentRune OnGenData(TDTalentRune data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(10)
		{
			{ "id", 0 },
			{ "runeItem", 1 },
			{ "equipRuneThroughCoin", 2 },
			{ "equipRuneCoin", 3 },
			{ "equipRuneCost", 4 },
			{ "runeAttribute", 5 },
			{ "runeSkill", 6 },
			{ "runeTypeName", 7 },
			{ "runeTypeEngName", 8 },
			{ "isDrop", 9 }
		};
	}
}
