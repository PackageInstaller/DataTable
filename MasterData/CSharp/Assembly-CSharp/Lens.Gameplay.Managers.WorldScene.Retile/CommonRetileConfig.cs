using System;

namespace Lens.Gameplay.Managers.WorldScene.Retile;

[Serializable]
public class CommonRetileConfig
{
	public string Name;

	public int LoadRange;

	public int TileSize;

	public bool IsValid => TileSize > 0;

	public void SetLimit(int size, int range)
	{
		if (size <= 0 && range < 0)
		{
			LoadRange = -1;
			TileSize = -1;
			return;
		}
		if (size > 0 && TileSize > size)
		{
			TileSize = size;
		}
		if (range >= 0 && LoadRange > range)
		{
			LoadRange = range;
		}
	}
}
