using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Managers.WorldScene.Retile;

[Serializable]
public class MultiRetileConfig
{
	public string Name;

	public CommonRetileConfig Default = new CommonRetileConfig
	{
		Name = "Default"
	};

	public List<uint> Layers = new List<uint>();

	public List<CommonRetileConfig> Overrides = new List<CommonRetileConfig>();

	public bool IsValid
	{
		get
		{
			if (!Default.IsValid)
			{
				return Layers.Count > 0;
			}
			return true;
		}
	}

	public CommonRetileConfig GetConfig(uint layer)
	{
		int num = Layers.IndexOf(layer);
		if (num < 0 || num >= Overrides.Count)
		{
			return Default;
		}
		return Overrides.get_Item(num);
	}

	public void SetLimit(int size, int range)
	{
		Default.SetLimit(size, range);
		foreach (CommonRetileConfig @override in Overrides)
		{
			@override.SetLimit(size, range);
		}
	}
}
