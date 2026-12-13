using System.Collections.Generic;

namespace BlackJack.ConfigData;

public static class ConfigDataOldRegionHelper
{
	private static readonly IDictionary<int, int> m_levelId2CopyId = new Dictionary<int, int>();

	private static readonly List<int> m_teamLevelIds = new List<int>();

	public static void AddLevelId2CopyId(int _1, int _1)
	{
		m_levelId2CopyId.set_Item(_1, _1);
	}

	public static int? GetCopyId(int _1)
	{
		if (m_levelId2CopyId.TryGetValue(_1, out var value))
		{
			return value;
		}
		return null;
	}

	public static void AddTeamLevelId(int _1)
	{
		if (!m_teamLevelIds.Contains(_1))
		{
			m_teamLevelIds.Add(_1);
		}
	}

	public static IEnumerable<int> GetAllTeamLevelIds()
	{
		return m_teamLevelIds;
	}

	public static void ClearConfigDataCacheForGM()
	{
		m_levelId2CopyId.Clear();
		m_teamLevelIds.Clear();
	}
}
