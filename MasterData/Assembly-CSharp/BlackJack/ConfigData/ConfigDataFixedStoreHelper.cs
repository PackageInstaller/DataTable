using System.Collections.Generic;
using System.Linq;

namespace BlackJack.ConfigData;

public static class ConfigDataFixedStoreHelper
{
	private static readonly List<int> m_allFixedStoreIds = new List<int>();

	private static readonly IDictionary<int, List<ConfigDataFixedStoreItemInfo>> m_storeId2ItemConfs = new Dictionary<int, List<ConfigDataFixedStoreItemInfo>>();

	public static void InitFixedStoreIds(IEnumerable<int> _1)
	{
		m_allFixedStoreIds.AddRange(_1);
	}

	public static IEnumerable<int> GetAllFixedStoreIds()
	{
		return m_allFixedStoreIds;
	}

	public static IEnumerable<ConfigDataFixedStoreItemInfo> GetConfigDataFixedStoreItemInfos(int _1)
	{
		if (m_storeId2ItemConfs.ContainsKey(_1))
		{
			return m_storeId2ItemConfs.get_Item(_1);
		}
		return Enumerable.Empty<ConfigDataFixedStoreItemInfo>();
	}

	public static void AddItem2Store(int _1, ConfigDataFixedStoreItemInfo _1)
	{
		if (!m_storeId2ItemConfs.ContainsKey(_1))
		{
			m_storeId2ItemConfs.Add(_1, new List<ConfigDataFixedStoreItemInfo>());
		}
		m_storeId2ItemConfs.get_Item(_1).Add(_1);
	}

	public static void ClearConfigDataCacheForGM()
	{
		m_allFixedStoreIds.Clear();
		m_storeId2ItemConfs.Clear();
	}
}
