using System.Collections.Generic;

namespace BlackJack.ConfigData;

public sealed class PropertiesHelper
{
	public static readonly PropertiesHelper Instance = new PropertiesHelper();

	public int PropertiesCount { get; private set; }

	public int GroupCount { get; private set; }

	public ConfigDataPropertiesInfo[] PropertiesInfos { get; private set; }

	public ConfigDataPropertiesInfo[][] PropertiesListForGroups { get; private set; }

	private PropertiesHelper()
	{
	}

	public void Init(List<ConfigDataPropertiesInfo> _1)
	{
		if (PropertiesInfos != null)
		{
			return;
		}
		PropertiesCount = 0;
		GroupCount = 0;
		Dictionary<int, List<ConfigDataPropertiesInfo>> dictionary = new Dictionary<int, List<ConfigDataPropertiesInfo>>();
		foreach (ConfigDataPropertiesInfo item in _1)
		{
			item.PropertiesId = (PropertiesId)item.ID;
			if (PropertiesCount <= item.ID)
			{
				PropertiesCount = item.ID + 1;
			}
			if (GroupCount <= item.Group)
			{
				GroupCount = item.Group + 1;
			}
			if (dictionary.TryGetValue(item.Group, out var value))
			{
				value.Add(item);
				continue;
			}
			dictionary.Add(item.Group, new List<ConfigDataPropertiesInfo> { item });
		}
		PropertiesInfos = new ConfigDataPropertiesInfo[PropertiesCount];
		PropertiesListForGroups = new ConfigDataPropertiesInfo[GroupCount][];
		foreach (ConfigDataPropertiesInfo item2 in _1)
		{
			PropertiesInfos[item2.ID] = item2;
		}
		foreach (KeyValuePair<int, List<ConfigDataPropertiesInfo>> item3 in dictionary)
		{
			int key = item3.Key;
			PropertiesListForGroups[key] = new ConfigDataPropertiesInfo[item3.Value.Count];
			int num = 0;
			foreach (ConfigDataPropertiesInfo item4 in item3.Value)
			{
				PropertiesListForGroups[key][num++] = item4;
			}
		}
	}

	public void ClearConfigDataCacheForGM()
	{
		PropertiesCount = 0;
		GroupCount = 0;
		PropertiesInfos = null;
		PropertiesListForGroups = null;
	}

	public ConfigDataPropertiesInfo GetPropertiesInfoById(PropertiesId _1)
	{
		if ((int)_1 < PropertiesInfos.Length)
		{
			return PropertiesInfos[(int)_1];
		}
		return null;
	}

	public int GetPropertiesGroupMaskById(PropertiesId _1)
	{
		return 1 << PropertiesInfos[(int)_1].Group;
	}

	public int GetPropertiesGroupIdById(PropertiesId _1)
	{
		return PropertiesInfos[(int)_1].Group;
	}
}
