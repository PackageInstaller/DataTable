using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public static class TianLuNaCaiConfigDataLoaderAdapter
{
	private static IConfigDataLoader m_dataLoader = ConfigDataLoader.Instance;

	public static ConfigDataTianLuNaCaiDropInfo GetDropInfoDataById(int _1)
	{
		return m_dataLoader.GetConfigDataTianLuNaCaiDropInfo(_1);
	}

	public static ConfigDataTianLuNaCaiGenerateEnemyRule GetGenerateEnemyRuleByPlayerLevel(int _1)
	{
		List<KeyValuePair<int, ConfigDataTianLuNaCaiGenerateEnemyRule>> list = m_dataLoader.GetAllConfigDataTianLuNaCaiGenerateEnemyRule().ToList();
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i).Key == _1)
			{
				return list.get_Item(i).Value;
			}
			if (list.get_Item(i).Key < _1 && list.get_Item(i + 1).Key > _1)
			{
				return list.get_Item(i).Value;
			}
			if (list.get_Item(i).Key > _1)
			{
				return list.get_Item(i).Value;
			}
		}
		return list.get_Item(list.Count - 1).Value;
	}

	public static ConfigDataTianLuNaCaiLevelInfo GetLevelInfoById(int _1)
	{
		return m_dataLoader.GetConfigDataTianLuNaCaiLevelInfo(_1);
	}
}
