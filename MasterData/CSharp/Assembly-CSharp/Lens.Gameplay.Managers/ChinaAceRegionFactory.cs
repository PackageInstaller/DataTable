namespace Lens.Gameplay.Managers;

internal sealed class ChinaAceRegionFactory : IAceRegionFactory
{
	public static readonly ChinaAceRegionFactory Instance = new ChinaAceRegionFactory();

	private ChinaAceRegionFactory()
	{
	}

	public IAceProjectProvider CreateProjectProvider()
	{
		return new ChinaAceProjectProvider();
	}
}
