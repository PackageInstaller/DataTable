namespace Lens.Gameplay.Managers;

internal static class AceProjectEntry
{
	private static readonly IAceProjectProvider s_provider = AceRegionFactoryProvider.CreateRegionFactory().CreateProjectProvider();

	public static IAceProjectProvider Provider => s_provider;
}
