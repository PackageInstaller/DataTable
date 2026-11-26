namespace Lens.Gameplay.UI;

public static class MapExplorationSectionBodyKeys
{
	public const string Boss = "section_boss";

	public const string Build = "section_build";

	public const string Pet = "section_pet";

	public const string Photo = "section_photo";

	public const string StarTrans = "section_starTrans";

	public static string FromKind(MapExplorationSectionBodyKind kind)
	{
		if (!MapExplorationSectionBodyDefinitions.TryGet(kind, out var definition))
		{
			return string.Empty;
		}
		return definition.Key;
	}
}
