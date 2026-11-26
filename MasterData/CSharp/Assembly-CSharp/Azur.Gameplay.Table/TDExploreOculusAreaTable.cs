using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDExploreOculusAreaTable : TDBaseTable<TDExploreOculusAreaTable, TDExploreOculusArea, int>
{
	private Dictionary<int, TDExploreOculusArea> m_exploreOculusAreaDic;

	protected override string tableName => "explore_oculus_area";

	protected override string fingerprint => "eb9ff271fe08201c4d587b9028631dcd";

	private void OnSaveExploreOculusAreaData()
	{
		if (m_exploreOculusAreaDic != null)
		{
			return;
		}
		m_exploreOculusAreaDic = new Dictionary<int, TDExploreOculusArea>();
		foreach (KeyValuePair<int, TDExploreOculusArea> item in TDBaseTable<TDExploreOculusAreaTable, TDExploreOculusArea, int>.GetInstance())
		{
			int regionid = item.Value.regionid;
			if (!m_exploreOculusAreaDic.ContainsKey(regionid))
			{
				m_exploreOculusAreaDic.Add(regionid, item.Value);
			}
		}
	}

	public static TDExploreOculusArea GetDataByRegionId(int regionid)
	{
		TDBaseTable<TDExploreOculusAreaTable, TDExploreOculusArea, int>.GetInstance().OnSaveExploreOculusAreaData();
		TDBaseTable<TDExploreOculusAreaTable, TDExploreOculusArea, int>.GetInstance().m_exploreOculusAreaDic.TryGetValue(regionid, out var value);
		return value;
	}

	public static Dictionary<int, TDExploreOculusArea> GetExploreOculusAreaAllData()
	{
		TDBaseTable<TDExploreOculusAreaTable, TDExploreOculusArea, int>.GetInstance().OnSaveExploreOculusAreaData();
		return TDBaseTable<TDExploreOculusAreaTable, TDExploreOculusArea, int>.GetInstance().m_exploreOculusAreaDic;
	}

	protected override TDExploreOculusArea OnGenData(TDExploreOculusArea data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(4)
		{
			{ "id", 0 },
			{ "instructions", 1 },
			{ "regionid", 2 },
			{ "reward", 3 }
		};
	}
}
