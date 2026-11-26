namespace Lens.Gameplay.UI;

public static class MapExplorationInfoDataFactory
{
	public static MapExplorationInfoPageData CreateEmpty(int contextSceneId = 0)
	{
		return new MapExplorationInfoPageData
		{
			ContextSceneId = contextSceneId
		};
	}
}
