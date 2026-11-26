using System.Collections.Generic;
using Protocal.Cs;

namespace Lens.Gameplay.Home;

public static class HomeBuildingCustomInteractRegistry
{
	private static readonly Dictionary<WorldMapBuildType, HomeBuildingCustomInteractGroup> s_groups = new Dictionary<WorldMapBuildType, HomeBuildingCustomInteractGroup>();

	public static void Register(WorldMapBuildType buildType, bool replaceOpenMainWindow, params HomeBuildingCustomInteractDef[] defs)
	{
		if (defs == null || defs.Length == 0)
		{
			return;
		}
		if (!s_groups.TryGetValue(buildType, out var value))
		{
			value = new HomeBuildingCustomInteractGroup();
			s_groups.set_Item(buildType, value);
		}
		value.replaceOpenMainWindow = replaceOpenMainWindow;
		foreach (HomeBuildingCustomInteractDef def in defs)
		{
			if (def != null && !string.IsNullOrEmpty(def.key))
			{
				int num = value.defs.FindIndex((HomeBuildingCustomInteractDef item) => item.key == def.key);
				if (num >= 0)
				{
					value.defs.set_Item(num, def);
				}
				else
				{
					value.defs.Add(def);
				}
			}
		}
	}

	public static bool ReplaceOpenMainWindow(WorldMapBuildType buildType)
	{
		if (s_groups.TryGetValue(buildType, out var value))
		{
			return value.replaceOpenMainWindow;
		}
		return false;
	}

	public static bool TryGetGroup(WorldMapBuildType buildType, out HomeBuildingCustomInteractGroup group)
	{
		return s_groups.TryGetValue(buildType, out group);
	}

	public static bool TryGetDef(WorldMapBuildType buildType, string key, out HomeBuildingCustomInteractDef def)
	{
		def = null;
		if (string.IsNullOrEmpty(key) || !s_groups.TryGetValue(buildType, out var value))
		{
			return false;
		}
		for (int i = 0; i < value.defs.Count; i++)
		{
			if (value.defs.get_Item(i).key == key)
			{
				def = value.defs.get_Item(i);
				return true;
			}
		}
		return false;
	}
}
