using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDNestcoopSiteTable : TDBaseTable<TDNestcoopSiteTable, TDNestcoopSite, int>
{
	private Dictionary<int, TDNestcoopSite> m_DataDic = new Dictionary<int, TDNestcoopSite>();

	private List<TDNestcoopSite> m_AllDataList = new List<TDNestcoopSite>();

	protected override string tableName => "nestcoop_site";

	protected override string fingerprint => "080991168fff44791be8394c2956d63a";

	protected override void ClearExtend()
	{
	}

	protected override void CompleteRowAdd(TDNestcoopSite tdData)
	{
		m_DataDic.set_Item(tdData.worldmapId, tdData);
	}

	public static bool TryGetDataByMapAreaID(int worldmapId, out TDNestcoopSite cfgData)
	{
		TDBaseTable<TDNestcoopSiteTable, TDNestcoopSite, int>.GetInstance().EnsureDataParsed();
		Dictionary<int, TDNestcoopSite> dataDic = TDBaseTable<TDNestcoopSiteTable, TDNestcoopSite, int>.GetInstance().m_DataDic;
		cfgData = default;
		if (dataDic == null)
		{
			return false;
		}
		if (dataDic.TryGetValue(worldmapId, out var value))
		{
			cfgData = value;
			return true;
		}
		return false;
	}

	public static List<TDNestcoopSite> GetAllData()
	{
		TDBaseTable<TDNestcoopSiteTable, TDNestcoopSite, int>.GetInstance().TryInit();
		return TDBaseTable<TDNestcoopSiteTable, TDNestcoopSite, int>.GetInstance().m_AllDataList;
	}

	private void TryInit()
	{
		if (count == m_AllDataList.Count)
		{
			return;
		}
		using TableEnumerator tableEnumerator = GetEnumerator();
		while (tableEnumerator.MoveNext())
		{
			KeyValuePair<int, TDNestcoopSite> current = tableEnumerator.Current;
			if (!m_AllDataList.Contains(current.Value))
			{
				m_AllDataList.Add(current.Value);
			}
		}
	}

	protected override TDNestcoopSite OnGenData(TDNestcoopSite data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(10)
		{
			{ "id", 0 },
			{ "area_id", 1 },
			{ "worldmapScene", 2 },
			{ "worldmapId", 3 },
			{ "refreshWeight", 4 },
			{ "poolID", 5 },
			{ "isVisible", 6 },
			{ "defaultTime", 7 },
			{ "timePassAvailable", 8 },
			{ "mapId", 9 }
		};
	}
}
