using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public static class TianLuNaCaiConfigDataLoaderAdapter
{
	private static IConfigDataLoader m_dataLoader = ConfigDataLoader.Instance;

	public static ConfigDataTianLuNaCaiDropInfo GetDropInfoDataById(int p1)
	{
		return m_dataLoader.GetConfigDataTianLuNaCaiDropInfo(p1);
	}

	public static ConfigDataTianLuNaCaiGenerateEnemyRule GetGenerateEnemyRuleByPlayerLevel(int p1)
	{
		List<KeyValuePair<int, ConfigDataTianLuNaCaiGenerateEnemyRule>> list = m_dataLoader.GetAllConfigDataTianLuNaCaiGenerateEnemyRule().ToList();
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i).Key == p1)
			{
				return list.get_Item(i).Value;
			}
			if (list.get_Item(i).Key < p1 && list.get_Item(i + 1).Key > p1)
			{
				return list.get_Item(i).Value;
			}
			if (list.get_Item(i).Key > p1)
			{
				return list.get_Item(i).Value;
			}
		}
		return list.get_Item(list.Count - 1).Value;
	}

	public static ConfigDataTianLuNaCaiLevelInfo GetLevelInfoById(int p1)
	{
		return m_dataLoader.GetConfigDataTianLuNaCaiLevelInfo(p1);
	}
}
