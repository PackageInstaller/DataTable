using System.Collections.Generic;
using System.Linq;

namespace BlackJack.ConfigData;

public static class ConfigDataExchangeStoreHelper
{
	private static readonly List<int> m_allStoreInstanceIds = new List<int>();

	private static readonly IDictionary<int, List<ConfigDataExchangeStoreItemInfo>> m_storeInstanceId2ItemConfs = new Dictionary<int, List<ConfigDataExchangeStoreItemInfo>>();

	private static readonly IDictionary<int, int> m_activityId2RecycleStoreInstanceId = new Dictionary<int, int>();

	public static void InitStoreInstanceIds(IEnumerable<int> _1)
	{
		m_allStoreInstanceIds.AddRange(_1);
	}

	public static IEnumerable<int> GetAllStoreInstanceIds()
	{
		return m_allStoreInstanceIds;
	}

	public static IEnumerable<ConfigDataExchangeStoreItemInfo> GetConfigDataStoreItemInfos(int _1)
	{
		if (m_storeInstanceId2ItemConfs.ContainsKey(_1))
		{
			return m_storeInstanceId2ItemConfs.get_Item(_1);
		}
		return Enumerable.Empty<ConfigDataExchangeStoreItemInfo>();
	}

	public static void AddItem2Store(int _1, ConfigDataExchangeStoreItemInfo _1)
	{
		if (!m_storeInstanceId2ItemConfs.ContainsKey(_1))
		{
			m_storeInstanceId2ItemConfs.Add(_1, new List<ConfigDataExchangeStoreItemInfo>());
		}
		m_storeInstanceId2ItemConfs.get_Item(_1).Add(_1);
	}

	public static int? GetRecycleStoreInstanceId(int _1)
	{
		int? result = null;
		if (m_activityId2RecycleStoreInstanceId.ContainsKey(_1))
		{
			result = m_activityId2RecycleStoreInstanceId.get_Item(_1);
		}
		return result;
	}

	public static void AddActivityId2RecycleStore(int _1, int _1)
	{
		m_activityId2RecycleStoreInstanceId.set_Item(_1, _1);
	}

	public static void ClearConfigDataCacheForGM()
	{
		m_allStoreInstanceIds.Clear();
		m_storeInstanceId2ItemConfs.Clear();
		m_activityId2RecycleStoreInstanceId.Clear();
	}

	public static IEnumerable<int> GetAllRecycleStoreActivityIds()
	{
		return m_activityId2RecycleStoreInstanceId.Keys;
	}
}
