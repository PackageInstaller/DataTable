using System.Collections.Generic;
using System.Linq;
using FixMath.NET;

namespace BlackJack.ConfigData;

public class CharPropertiesTemplateHelper
{
	public static bool AllHasInit = false;

	private static Dictionary<int, CharPropertiesTemplateGroup> groupId2PropertiesTemplateGroups = new Dictionary<int, CharPropertiesTemplateGroup>();

	public static CharPropertiesTemplateGroup GetPropertiesTemplateGroup(int p1)
	{
		if (!groupId2PropertiesTemplateGroups.TryGetValue(p1, out var value))
		{
			value = new CharPropertiesTemplateGroup();
			groupId2PropertiesTemplateGroups.Add(p1, value);
		}
		return value;
	}

	public static void ClearConfigDataCacheForGM()
	{
		AllHasInit = false;
		groupId2PropertiesTemplateGroups.Clear();
	}

	public static int GetPropertiesTemplateGroupId(List<int> p1, int p2)
	{
		if (p1.Count == 0)
		{
			return -1;
		}
		int num = 0;
		if (p1.Count >= p2)
		{
			return p1.get_Item(p2 - 1);
		}
		return p1.Last();
	}

	public static ConfigDataCharPropertiesTemplate GetPropertiesTemplate(int p1, int p2)
	{
		if (!AllHasInit)
		{
			ConfigDataLoader.Instance.GetAllConfigDataCharPropertiesTemplate();
		}
		return GetPropertiesTemplateGroup(p1).GetTemplateByLevel(p2);
	}

	public static Dictionary<PropertiesId, Fix64> GetOverridePropertiesPreset(List<int> p1, int p2, int p3)
	{
		Dictionary<PropertiesId, Fix64> dictionary = null;
		if (p1 != null && p1.Count > 0)
		{
			ConfigDataCharPropertiesTemplate propertiesTemplate = GetPropertiesTemplate(GetPropertiesTemplateGroupId(p1, p3), p2);
			dictionary = new Dictionary<PropertiesId, Fix64>();
			foreach (CommonPropertyInfo properties in propertiesTemplate.PropertiesList)
			{
				dictionary.Add(properties.Id, new Fix64(properties.Value));
			}
			dictionary.set_Item(PropertiesId.PropertiesId_Level, new Fix64(p2));
		}
		return dictionary;
	}
}
