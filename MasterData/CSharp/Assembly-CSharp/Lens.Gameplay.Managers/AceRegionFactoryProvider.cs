namespace Lens.Gameplay.Managers;

internal static class AceRegionFactoryProvider
{
	public static IAceRegionFactory CreateRegionFactory()
	{
		return ChinaAceRegionFactory.Instance;
	}
}
