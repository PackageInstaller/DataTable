using System.Collections.Generic;
using Azur.Gameplay.Log;

namespace Azur.Gameplay.Table;

public class TDExploreOculusTable : TDBaseTable<TDExploreOculusTable, TDExploreOculus, int>
{
	private Dictionary<int, List<TDExploreOculus>> m_exploreOculusDic;

	protected override string tableName => "explore_oculus";

	protected override string fingerprint => "f224a681df25c601d2931d199fe8c3cf";

	private void OnSaveExploreOculusData()
	{
		if (m_exploreOculusDic != null)
		{
			return;
		}
		m_exploreOculusDic = new Dictionary<int, List<TDExploreOculus>>();
		foreach (KeyValuePair<int, TDExploreOculus> item in TDBaseTable<TDExploreOculusTable, TDExploreOculus, int>.GetInstance())
		{
			int regionid = item.Value.regionid;
			if (!m_exploreOculusDic.ContainsKey(regionid))
			{
				m_exploreOculusDic.Add(regionid, new List<TDExploreOculus>());
			}
			m_exploreOculusDic.get_Item(regionid).Add(item.Value);
		}
	}

	public static List<TDExploreOculus> GetExploreOculusData(int regionid)
	{
		TDBaseTable<TDExploreOculusTable, TDExploreOculus, int>.GetInstance().OnSaveExploreOculusData();
		if (!TDBaseTable<TDExploreOculusTable, TDExploreOculus, int>.GetInstance().m_exploreOculusDic.ContainsKey(regionid))
		{
			MJLog.LogError("explore_oculus.xlsx 不存在regionid：{0}", regionid);
			return null;
		}
		return TDBaseTable<TDExploreOculusTable, TDExploreOculus, int>.GetInstance().m_exploreOculusDic.get_Item(regionid);
	}

	public static Dictionary<int, List<TDExploreOculus>> GetAllData()
	{
		TDBaseTable<TDExploreOculusTable, TDExploreOculus, int>.GetInstance().OnSaveExploreOculusData();
		return TDBaseTable<TDExploreOculusTable, TDExploreOculus, int>.GetInstance().m_exploreOculusDic;
	}

	protected override TDExploreOculus OnGenData(TDExploreOculus data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(5)
		{
			{ "id", 0 },
			{ "regionid", 1 },
			{ "lv", 2 },
			{ "oculusnum", 3 },
			{ "reward", 4 }
		};
	}
}
