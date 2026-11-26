namespace Lens.Gameplay.UI;

public readonly struct MapExplorationSectionBodyDefinition(MapExplorationSectionBodyKind kind, string key, string prefabPath)
{
	public MapExplorationSectionBodyKind Kind { get; } = kind;

	public string Key { get; } = key;

	public string PrefabPath { get; } = prefabPath;
}
