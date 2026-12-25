using System.Collections.Generic;
using System.Linq;

namespace BlackJack.ConfigData;

public static class ConfigDataFixedStoreHelper
{
	private static readonly List<int> m_allFixedStoreIds = new List<int>();

	private static readonly IDictionary<int, List<ConfigDataFixedStoreItemInfo>> m_storeId2ItemConfs = new Dictionary<int, List<ConfigDataFixedStoreItemInfo>>();

	public static void InitFixedStoreIds(IEnumerable<int> p1)
	{
		m_allFixedStoreIds.AddRange(p1);
	}

	public static IEnumerable<int> GetAllFixedStoreIds()
	{
		return m_allFixedStoreIds;
	}

	public static IEnumerable<ConfigDataFixedStoreItemInfo> GetConfigDataFixedStoreItemInfos(int p1)
	{
		if (m_storeId2ItemConfs.ContainsKey(p1))
		{
			return m_storeId2ItemConfs.get_Item(p1);
		}
		return Enumerable.Empty<ConfigDataFixedStoreItemInfo>();
	}

	public static void AddItem2Store(int p1, ConfigDataFixedStoreItemInfo p2)
	{
		if (!m_storeId2ItemConfs.ContainsKey(p1))
		{
			m_storeId2ItemConfs.Add(p1, new List<ConfigDataFixedStoreItemInfo>());
		}
		m_storeId2ItemConfs.get_Item(p1).Add(p2);
	}

	public static void ClearConfigDataCacheForGM()
	{
		m_allFixedStoreIds.Clear();
		m_storeId2ItemConfs.Clear();
	}
}
