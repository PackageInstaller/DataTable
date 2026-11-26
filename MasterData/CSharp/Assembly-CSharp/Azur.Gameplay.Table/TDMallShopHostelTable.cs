using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDMallShopHostelTable : TDBaseTable<TDMallShopHostelTable, TDMallShopHostel, int>
{
	private Dictionary<int, List<int>> m_heroShopHostelDict = new Dictionary<int, List<int>>();

	private Dictionary<string, string[]> m_goodsBgPicDict = new Dictionary<string, string[]>();

	private Dictionary<int, string[]> m_goodsEnterbgPicDict = new Dictionary<int, string[]>();

	protected override string tableName => "mall_shop_hostel";

	protected override string fingerprint => "fb3c6f43f231b987229ce266f74c352a";

	protected override void ClearExtend()
	{
		m_heroShopHostelDict.Clear();
		m_goodsBgPicDict.Clear();
		m_goodsEnterbgPicDict.Clear();
	}

	private static void TryInit()
	{
		if (TDBaseTable<TDMallShopHostelTable, TDMallShopHostel, int>.GetInstance() == null || TDBaseTable<TDMallShopHostelTable, TDMallShopHostel, int>.GetInstance().m_heroShopHostelDict.Count > 0)
		{
			return;
		}
		TDBaseTable<TDMallShopHostelTable, TDMallShopHostel, int>.GetInstance().EnsureDataParsed();
		foreach (KeyValuePair<int, TDMallShopHostel> item in TDBaseTable<TDMallShopHostelTable, TDMallShopHostel, int>.GetInstance())
		{
			TDMallShopHostel value = item.Value;
			if (!TDBaseTable<TDMallShopHostelTable, TDMallShopHostel, int>.GetInstance().m_heroShopHostelDict.ContainsKey(value.heroId))
			{
				TDBaseTable<TDMallShopHostelTable, TDMallShopHostel, int>.GetInstance().m_heroShopHostelDict.Add(value.heroId, new List<int>());
			}
			TDBaseTable<TDMallShopHostelTable, TDMallShopHostel, int>.GetInstance().m_heroShopHostelDict.get_Item(value.heroId).Add(value.id);
		}
	}

	public static List<int> GetShopHostelIdsByHeroId(int heroId)
	{
		TryInit();
		if (TDBaseTable<TDMallShopHostelTable, TDMallShopHostel, int>.GetInstance().m_heroShopHostelDict.TryGetValue(heroId, out var value))
		{
			value.Sort((int a, int b) =>
			{
				int order = TDBaseTable<TDMallShopHostelTable, TDMallShopHostel, int>.GetData(a, showErrorTips: false).order;
				int order2 = TDBaseTable<TDMallShopHostelTable, TDMallShopHostel, int>.GetData(b, showErrorTips: false).order;
				return order.CompareTo(order2);
			});
			return value;
		}
		return null;
	}

	public static List<int> GetShopHostelHeroIds()
	{
		TryInit();
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, List<int>> item in TDBaseTable<TDMallShopHostelTable, TDMallShopHostel, int>.GetInstance().m_heroShopHostelDict)
		{
			list.Add(item.Key);
		}
		return list;
	}

	public static string[] GetBgPic(int goodsId, int type)
	{
		string key = $"{goodsId}_{type}";
		if (TDBaseTable<TDMallShopHostelTable, TDMallShopHostel, int>.GetInstance().m_goodsBgPicDict.TryGetValue(key, out var value))
		{
			return value;
		}
		TDBaseTable<TDMallShopHostelTable, TDMallShopHostel, int>.GetInstance().EnsureDataParsed();
		foreach (KeyValuePair<int, TDMallShopHostel> item in TDBaseTable<TDMallShopHostelTable, TDMallShopHostel, int>.GetInstance())
		{
			TDMallShopHostel value2 = item.Value;
			if (value2.type == type && value2.goodsId == goodsId)
			{
				TDBaseTable<TDMallShopHostelTable, TDMallShopHostel, int>.GetInstance().m_goodsBgPicDict.Add(key, value2.bgpic);
				return value2.bgpic;
			}
		}
		return null;
	}

	public static string[] GetEnterbgpic(int goodsId)
	{
		if (TDBaseTable<TDMallShopHostelTable, TDMallShopHostel, int>.GetInstance().m_goodsEnterbgPicDict.TryGetValue(goodsId, out var value))
		{
			return value;
		}
		TDBaseTable<TDMallShopHostelTable, TDMallShopHostel, int>.GetInstance().EnsureDataParsed();
		foreach (KeyValuePair<int, TDMallShopHostel> item in TDBaseTable<TDMallShopHostelTable, TDMallShopHostel, int>.GetInstance())
		{
			TDMallShopHostel value2 = item.Value;
			if (value2.type == 3 && value2.goodsId == goodsId)
			{
				TDBaseTable<TDMallShopHostelTable, TDMallShopHostel, int>.GetInstance().m_goodsEnterbgPicDict.Add(goodsId, value2.enterbgpic);
				return value2.enterbgpic;
			}
		}
		return null;
	}

	protected override TDMallShopHostel OnGenData(TDMallShopHostel data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(10)
		{
			{ "id", 0 },
			{ "type", 1 },
			{ "name", 2 },
			{ "tag", 3 },
			{ "desc", 4 },
			{ "bgpic", 5 },
			{ "enterbgpic", 6 },
			{ "goodsId", 7 },
			{ "order", 8 },
			{ "heroId", 9 }
		};
	}
}
