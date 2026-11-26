using System;

namespace Lens.Gameplay.Managers.WorldScene.Retile;

[Serializable]
public class RetileConfigs
{
	public MultiRetileConfig Prefab = new MultiRetileConfig
	{
		Name = "Prefab"
	};

	public CommonRetileConfig Light = new CommonRetileConfig
	{
		Name = "Light"
	};

	public CommonRetileConfig Footstep = new CommonRetileConfig
	{
		Name = "Footstep"
	};

	public CommonRetileConfig Nav = new CommonRetileConfig
	{
		Name = "Nav"
	};

	public CommonRetileConfig Plant = new CommonRetileConfig
	{
		Name = "Plant"
	};
}
