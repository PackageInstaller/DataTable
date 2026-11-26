namespace Lens.Gameplay.UI;

public static class MapExplorationSectionBodyDefinitions
{
	public static readonly MapExplorationSectionBodyDefinition[] All = new MapExplorationSectionBodyDefinition[5]
	{
		new MapExplorationSectionBodyDefinition(MapExplorationSectionBodyKind.Pet, "section_pet", "UI/Pages/ExploreNew/section_pet"),
		new MapExplorationSectionBodyDefinition(MapExplorationSectionBodyKind.StarTrans, "section_starTrans", "UI/Pages/ExploreNew/section_starTrans"),
		new MapExplorationSectionBodyDefinition(MapExplorationSectionBodyKind.Build, "section_build", "UI/Pages/ExploreNew/section_build"),
		new MapExplorationSectionBodyDefinition(MapExplorationSectionBodyKind.Boss, "section_boss", "UI/Pages/ExploreNew/section_boss"),
		new MapExplorationSectionBodyDefinition(MapExplorationSectionBodyKind.Photo, "section_photo", "UI/Pages/ExploreNew/section_photo")
	};

	public static bool TryGet(MapExplorationSectionBodyKind kind, out MapExplorationSectionBodyDefinition definition)
	{
		MapExplorationSectionBodyDefinition[] all = All;
		for (int i = 0; i < all.Length; i++)
		{
			MapExplorationSectionBodyDefinition mapExplorationSectionBodyDefinition = all[i];
			if (mapExplorationSectionBodyDefinition.Kind == kind)
			{
				definition = mapExplorationSectionBodyDefinition;
				return true;
			}
		}
		definition = default;
		return false;
	}
}
