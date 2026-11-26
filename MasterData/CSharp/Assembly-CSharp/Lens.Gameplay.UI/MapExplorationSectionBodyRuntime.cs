using Lens.Framework.UI;

namespace Lens.Gameplay.UI;

internal static class MapExplorationSectionBodyRuntime
{
	public static void Register(LDynamicModule bodyDynamic)
	{
		if (!(bodyDynamic == null))
		{
			MapExplorationSectionBodyDefinition[] all = MapExplorationSectionBodyDefinitions.All;
			for (int i = 0; i < all.Length; i++)
			{
				MapExplorationSectionBodyDefinition mapExplorationSectionBodyDefinition = all[i];
				TryAdd(bodyDynamic, mapExplorationSectionBodyDefinition.Key, mapExplorationSectionBodyDefinition.PrefabPath);
			}
		}
	}

	public static bool HasPrefab(MapExplorationSectionBodyKind kind)
	{
		if (MapExplorationSectionBodyDefinitions.TryGet(kind, out var definition))
		{
			return !string.IsNullOrEmpty(definition.PrefabPath);
		}
		return false;
	}

	private static void TryAdd(LDynamicModule dm, string key, string assetPath)
	{
		if (!string.IsNullOrEmpty(assetPath))
		{
			dm.AddToggleModuleDef(key, assetPath);
		}
	}
}
