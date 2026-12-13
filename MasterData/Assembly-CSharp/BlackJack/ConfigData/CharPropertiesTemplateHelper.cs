using System.Collections.Generic;
using System.Linq;
using FixMath.NET;

namespace BlackJack.ConfigData;

public class CharPropertiesTemplateHelper
{
	public static bool AllHasInit = false;

	private static Dictionary<int, CharPropertiesTemplateGroup> groupId2PropertiesTemplateGroups = new Dictionary<int, CharPropertiesTemplateGroup>();

	public static CharPropertiesTemplateGroup GetPropertiesTemplateGroup(int _1)
	{
		if (!groupId2PropertiesTemplateGroups.TryGetValue(_1, out var value))
		{
			value = new CharPropertiesTemplateGroup();
			groupId2PropertiesTemplateGroups.Add(_1, value);
		}
		return value;
	}

	public static void ClearConfigDataCacheForGM()
	{
		AllHasInit = false;
		groupId2PropertiesTemplateGroups.Clear();
	}

	public static int GetPropertiesTemplateGroupId(List<int> _1, int _1)
	{
		if (_1.Count == 0)
		{
			return -1;
		}
		int num = 0;
		if (_1.Count >= _1)
		{
			return _1.get_Item(_1 - 1);
		}
		return _1.Last();
	}

	public static ConfigDataCharPropertiesTemplate GetPropertiesTemplate(int _1, int _1)
	{
		if (!AllHasInit)
		{
			ConfigDataLoader.Instance.GetAllConfigDataCharPropertiesTemplate();
		}
		return GetPropertiesTemplateGroup(_1).GetTemplateByLevel(_1);
	}

	public static Dictionary<PropertiesId, Fix64> GetOverridePropertiesPreset(List<int> _1, int _1, int _1)
	{
		Dictionary<PropertiesId, Fix64> dictionary = null;
		if (_1 != null && _1.Count > 0)
		{
			ConfigDataCharPropertiesTemplate propertiesTemplate = GetPropertiesTemplate(GetPropertiesTemplateGroupId(_1, _1), _1);
			dictionary = new Dictionary<PropertiesId, Fix64>();
			foreach (CommonPropertyInfo properties in propertiesTemplate.PropertiesList)
			{
				dictionary.Add(properties.Id, new Fix64(properties.Value));
			}
			dictionary.set_Item(PropertiesId.PropertiesId_Level, new Fix64(_1));
		}
		return dictionary;
	}
}
