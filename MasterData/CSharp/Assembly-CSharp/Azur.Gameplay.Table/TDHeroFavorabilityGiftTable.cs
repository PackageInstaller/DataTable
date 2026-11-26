using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDHeroFavorabilityGiftTable : TDBaseTable<TDHeroFavorabilityGiftTable, TDHeroFavorabilityGift, int>
{
	protected override string tableName => "hero_favorability_gift";

	protected override string fingerprint => "4ebd598a49df9e096d6b644aa933cf69";

	public static TDHeroFavorabilityGiftTable getAllData()
	{
		return TDBaseTable<TDHeroFavorabilityGiftTable, TDHeroFavorabilityGift, int>.GetInstance();
	}

	public static List<int> getAllDataKeys()
	{
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, TDHeroFavorabilityGift> item in TDBaseTable<TDHeroFavorabilityGiftTable, TDHeroFavorabilityGift, int>.GetInstance())
		{
			list.Add(item.Key);
		}
		return list;
	}

	public static bool isFavor(int itemId, int heroId)
	{
		if (itemId <= 0 || heroId <= 0)
		{
			return false;
		}
		TDHeroFavorabilityGift data = TDBaseTable<TDHeroFavorabilityGiftTable, TDHeroFavorabilityGift, int>.GetData(itemId);
		if (data.id == 0)
		{
			return false;
		}
		List<int> favourHero = data.favourHero;
		if (favourHero == null || favourHero.Count == 0)
		{
			return true;
		}
		for (int i = 0; i < favourHero.Count; i++)
		{
			if (favourHero.get_Item(i) == heroId)
			{
				return true;
			}
		}
		return false;
	}

	protected override void ClearExtend()
	{
	}

	protected override TDHeroFavorabilityGift OnGenData(TDHeroFavorabilityGift data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(5)
		{
			{ "id", 0 },
			{ "name", 1 },
			{ "normalValue", 2 },
			{ "favourValue", 3 },
			{ "favourHero", 4 }
		};
	}
}
