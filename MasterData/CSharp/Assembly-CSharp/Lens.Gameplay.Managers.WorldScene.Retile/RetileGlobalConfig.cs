namespace Lens.Gameplay.Managers.WorldScene.Retile;

public static class RetileGlobalConfig
{
	private static RetileConfigs _current;

	private static RetileConfigs _standalone;

	private static RetileConfigs _mobile;

	public static RetileConfigs Config
	{
		get
		{
			return _current;
		}
		set
		{
			_current = value;
		}
	}

	public static void SyncDefaultConfig(RetileConfigs config, bool isMobile)
	{
		if (isMobile)
		{
			config.Light.TileSize = LightCoordinateSystem.sceneBlockSize.x;
			config.Light.LoadRange = 0;
		}
		else
		{
			config.Light.TileSize = LightCoordinateSystem.sceneBlockSize.x;
			config.Light.LoadRange = 1;
		}
	}

	private static RetileConfigs DefaultStandalone()
	{
		if (_standalone == null)
		{
			_standalone = new RetileConfigs();
		}
		return _standalone;
	}

	private static RetileConfigs DefaultMobile()
	{
		return _mobile;
	}
}
