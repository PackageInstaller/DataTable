using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene;

public abstract class ITileModuleDebugInterface
{
	public abstract string Name { get; }

	public abstract bool Enabled { get; }

	public abstract int LoadMode { get; set; }

	public virtual bool HasTileGrid()
	{
		return true;
	}

	public abstract Transform GetTraceTransform();

	public abstract List<(string name, bool visible)> GetLevels();

	public abstract void SetLevelVisible(int idx, bool visible);

	public abstract List<string> GetLoadModeOptions();

	public virtual void RetileByRatio(float tileSizeRatio, int rangeBias)
	{
	}

	public virtual void DrawModuleStats(Vector3 cameraPos)
	{
	}

	public virtual void DrawLevelStats(Vector3 cameraPos, int levelIdx)
	{
	}

	public virtual int GetRuntimeTileSize(int levelIdx)
	{
		return 0;
	}

	public virtual int GetRuntimeLoadingRange(int levelIdx)
	{
		return 0;
	}

	public virtual List<TileDebugItem> GetDebugItemsPerTile(int levelIdx, Vector2Int tileCoord)
	{
		return null;
	}

	public virtual List<TileDebugItem> GetDebugItemsInRange(int levelIdx, float range)
	{
		return null;
	}

	public virtual void DrawHoveredItem(TileDebugItem item, Func<Vector3, Vector2> worldPos2PixelFunc)
	{
	}

	public virtual string Dump()
	{
		return "";
	}
}
