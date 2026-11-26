using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene.Test.ResDebug;

public class DRSLevel : DRSResCacheBase
{
	public int LevelId;

	public int TileSize;

	public int LoadRange = 1;

	public int UnloadRange = 1;

	public DRSTree TreeRoot;

	public List<DRSTile> Tiles = new List<DRSTile>();

	public Dictionary<int2, DRSTile> TileMap = new Dictionary<int2, DRSTile>();

	public List<DRSTile> ValidTiles = new List<DRSTile>();

	public DRSResCacheBase ValidResCache;

	public override bool Equals(object obj)
	{
		if (obj is DRSLevel other)
		{
			return Equals(other);
		}
		return false;
	}

	public bool Equals(DRSLevel other)
	{
		if (other != null && TileSize == other.TileSize && LoadRange == other.LoadRange)
		{
			return Name == other.Name;
		}
		return false;
	}

	public static bool operator ==(DRSLevel left, DRSLevel right)
	{
		return object.Equals(left, right);
	}

	public static bool operator !=(DRSLevel left, DRSLevel right)
	{
		return !(left == right);
	}

	public int2 CalculateTileIndex(Vector3 pos)
	{
		int x = Mathf.FloorToInt(pos.x / (float)TileSize);
		int y = Mathf.FloorToInt(pos.z / (float)TileSize);
		return new int2(x, y);
	}

	public void AddGameObject(GameObject gobj, Bounds worldBounds, ModuleFlag flag)
	{
		Vector3 position = gobj.transform.position;
		int2 int5 = CalculateTileIndex(position);
		if (!TileMap.TryGetValue(int5, out var value))
		{
			value = new DRSTile();
			value.SelfIndex = int5;
			value.Level = this;
			value.Parent = this;
			value.Name = int5.ToString();
			TileMap.Add(int5, value);
			Children.Add(value);
			Tiles.Add(value);
			value.WorldBounds = worldBounds;
		}
		DRSObject dRSObject = DRSObject.FromGameObject(gobj, worldBounds, flag);
		dRSObject.Parent = value;
		value.AddObject(dRSObject);
	}

	public void FilterTileByPos(Vector3 pos, bool useLoadRange = false)
	{
		ValidTiles.Clear();
		ValidResCache = new DRSResCacheBase();
		int2 key = CalculateTileIndex(pos);
		foreach (DRSTile tile in Tiles)
		{
			tile.TreeId = -1;
		}
		DRSTile value2;
		if (useLoadRange)
		{
			for (int i = key.x - LoadRange; i <= key.x + LoadRange; i++)
			{
				for (int j = key.y - LoadRange; j <= key.y + LoadRange; j++)
				{
					int2 key2 = new int2(i, j);
					if (TileMap.TryGetValue(key2, out var value))
					{
						ValidTiles.Add(value);
						ValidResCache.AppendCache(value);
					}
				}
			}
		}
		else if (TileMap.TryGetValue(key, out value2))
		{
			ValidTiles.Add(value2);
			ValidResCache.AppendCache(value2);
		}
	}
}
