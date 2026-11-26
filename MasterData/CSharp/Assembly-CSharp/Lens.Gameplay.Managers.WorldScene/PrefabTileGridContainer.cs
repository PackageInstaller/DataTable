using System;
using System.Collections.Generic;
using System.IO;
using AzurEngine.Streaming.Utils;
using Unity.Mathematics;
using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene;

[Serializable]
public class PrefabTileGridContainer
{
	[Serializable]
	public class Tile
	{
		public CoordRange coordRange;

		public List<int> prefabIndices = new List<int>();

		public int levelIndex;

		public void Serailize(BinaryWriter writer)
		{
			writer.Write(coordRange.coord.x);
			writer.Write(coordRange.coord.y);
			writer.Write(coordRange.extent.x);
			writer.Write(coordRange.extent.y);
			writer.Write(levelIndex);
			writer.Write(prefabIndices.Count);
			foreach (int prefabIndex in prefabIndices)
			{
				writer.Write(prefabIndex);
			}
		}

		public static Tile Deserialize(BinaryReader reader, int version)
		{
			if (version < 2)
			{
				Tile tile = new Tile
				{
					coordRange = new CoordRange
					{
						coord = new Vector2Int(reader.ReadInt32(), reader.ReadInt32())
					}
				};
				reader.ReadSingle();
				reader.ReadSingle();
				reader.ReadSingle();
				reader.ReadSingle();
				reader.ReadSingle();
				reader.ReadSingle();
				tile.levelIndex = reader.ReadInt32();
				int num = reader.ReadInt32();
				for (int i = 0; i < num; i++)
				{
					tile.prefabIndices.Add(reader.ReadInt32());
				}
				return tile;
			}
			Tile tile2 = new Tile
			{
				coordRange = new CoordRange
				{
					coord = new Vector2Int(reader.ReadInt32(), reader.ReadInt32()),
					extent = new Vector2Int(reader.ReadInt32(), reader.ReadInt32())
				},
				levelIndex = reader.ReadInt32()
			};
			int num2 = reader.ReadInt32();
			for (int j = 0; j < num2; j++)
			{
				tile2.prefabIndices.Add(reader.ReadInt32());
			}
			return tile2;
		}
	}

	public struct CoordRange : IEquatable<CoordRange>
	{
		public Vector2Int coord;

		public Vector2Int extent;

		public bool Intersects(CoordRange other)
		{
			bool num = coord.x <= other.coord.x + other.extent.x && coord.x + extent.x >= other.coord.x;
			bool flag = coord.y <= other.coord.y + other.extent.y && coord.y + extent.y >= other.coord.y;
			return num & flag;
		}

		public bool Contains(CoordRange other)
		{
			if (coord.x <= other.coord.x && coord.y <= other.coord.y && coord.x + extent.x >= other.coord.x + other.extent.x)
			{
				return coord.y + extent.y >= other.coord.y + other.extent.y;
			}
			return false;
		}

		public CoordRange Extend(ref CoordRange other)
		{
			int num = Mathf.Min(coord.x, other.coord.x);
			int num2 = Mathf.Min(coord.y, other.coord.y);
			int num3 = Mathf.Max(coord.x + extent.x, other.coord.x + other.extent.x);
			int num4 = Mathf.Max(coord.y + extent.y, other.coord.y + other.extent.y);
			return new CoordRange
			{
				coord = new Vector2Int(num, num2),
				extent = new Vector2Int(num3 - num, num4 - num2)
			};
		}

		public bool Equals(CoordRange other)
		{
			if (coord.Equals(other.coord))
			{
				return extent.Equals(other.extent);
			}
			return false;
		}

		public override int GetHashCode()
		{
			return (coord.GetHashCode() * -1521134295) ^ extent.GetHashCode();
		}
	}

	public class RangeTileQuadNode
	{
		public CoordRange coordRange;

		public List<int> tileIndices;

		public int[] children;

		public bool IsLeaf
		{
			get
			{
				if (children != null)
				{
					return children.Length == 0;
				}
				return true;
			}
		}

		public RangeTileQuadNode(ref CoordRange coordRange)
		{
			this.coordRange = coordRange;
			tileIndices = new List<int>();
			children = Array.Empty<int>();
		}
	}

	public class RangeTileQuadtree
	{
		public List<RangeTileQuadNode> nodes;

		public int rootNodeIndex;

		public void QueryIntersectingPrefab(ref CoordRange queryRange, List<Tile> rangeTiles, HashSet<int> results, Func<int, bool> visibilityFilter = null)
		{
			QueryNode(rootNodeIndex, ref queryRange, rangeTiles, results, visibilityFilter);
		}

		private void QueryNode(int nodeIndex, ref CoordRange queryRange, List<Tile> rangeTiles, HashSet<int> results, Func<int, bool> visibilityFilter)
		{
			RangeTileQuadNode rangeTileQuadNode = nodes.get_Item(nodeIndex);
			if (!rangeTileQuadNode.coordRange.Intersects(queryRange))
			{
				return;
			}
			foreach (int tileIndex in rangeTileQuadNode.tileIndices)
			{
				if (!rangeTiles.get_Item(tileIndex).coordRange.Intersects(queryRange))
				{
					continue;
				}
				foreach (int prefabIndex in rangeTiles.get_Item(tileIndex).prefabIndices)
				{
					if (visibilityFilter == null || visibilityFilter(prefabIndex))
					{
						results.Add(prefabIndex);
					}
				}
			}
			if (rangeTileQuadNode.IsLeaf)
			{
				return;
			}
			for (int i = 0; i < rangeTileQuadNode.children.Length; i++)
			{
				int num = rangeTileQuadNode.children[i];
				if (num >= 0)
				{
					QueryNode(num, ref queryRange, rangeTiles, results, visibilityFilter);
				}
			}
		}

		public void Serialize(BinaryWriter writer)
		{
			writer.Write(rootNodeIndex);
			writer.Write(nodes.Count);
			foreach (RangeTileQuadNode node in nodes)
			{
				writer.Write(node.coordRange.coord.x);
				writer.Write(node.coordRange.coord.y);
				writer.Write(node.coordRange.extent.x);
				writer.Write(node.coordRange.extent.y);
				writer.Write(node.tileIndices.Count);
				for (int i = 0; i < node.tileIndices.Count; i++)
				{
					writer.Write(node.tileIndices.get_Item(i));
				}
				if (node.children == null)
				{
					writer.Write(0);
					continue;
				}
				writer.Write(node.children.Length);
				for (int j = 0; j < node.children.Length; j++)
				{
					writer.Write(node.children[j]);
				}
			}
		}

		public void Deserialize(BinaryReader reader)
		{
			if (nodes == null)
			{
				nodes = new List<RangeTileQuadNode>();
			}
			else
			{
				nodes.Clear();
			}
			rootNodeIndex = reader.ReadInt32();
			int num = reader.ReadInt32();
			for (int i = 0; i < num; i++)
			{
				CoordRange coordRange = new CoordRange
				{
					coord = new Vector2Int(reader.ReadInt32(), reader.ReadInt32()),
					extent = new Vector2Int(reader.ReadInt32(), reader.ReadInt32())
				};
				RangeTileQuadNode rangeTileQuadNode = new RangeTileQuadNode(ref coordRange);
				int num2 = reader.ReadInt32();
				for (int j = 0; j < num2; j++)
				{
					rangeTileQuadNode.tileIndices.Add(reader.ReadInt32());
				}
				int num3 = reader.ReadInt32();
				if (num3 > 0)
				{
					rangeTileQuadNode.children = new int[num3];
					for (int k = 0; k < num3; k++)
					{
						rangeTileQuadNode.children[k] = reader.ReadInt32();
					}
				}
				else
				{
					rangeTileQuadNode.children = Array.Empty<int>();
				}
				nodes.Add(rangeTileQuadNode);
			}
		}
	}

	public static class RangeTileQuadtreeBuilder
	{
		public static RangeTileQuadtree Build(Dictionary<CoordRange, int> tilesIndexes, List<Tile> rangeTiles, ref CoordRange worldCoordRange, int maxDepth = 6)
		{
			RangeTileQuadtree rangeTileQuadtree = new RangeTileQuadtree
			{
				nodes = new List<RangeTileQuadNode>()
			};
			rangeTileQuadtree.rootNodeIndex = BuildNode(rangeTileQuadtree, ref worldCoordRange, tilesIndexes, rangeTiles, 0, maxDepth);
			return rangeTileQuadtree;
		}

		private static int BuildNode(RangeTileQuadtree asset, ref CoordRange nodeCoordRange, Dictionary<CoordRange, int> candidateTileIndexes, List<Tile> rangeTiles, int depth, int maxDepth)
		{
			int count = asset.nodes.Count;
			RangeTileQuadNode rangeTileQuadNode = new RangeTileQuadNode(ref nodeCoordRange);
			asset.nodes.Add(rangeTileQuadNode);
			if (depth >= maxDepth || candidateTileIndexes.Count == 0 || nodeCoordRange.extent.x < 2 || nodeCoordRange.extent.y < 2)
			{
				AddAll(rangeTileQuadNode, candidateTileIndexes);
				return count;
			}
			Span<CoordRange> span = stackalloc CoordRange[4];
			SplitCoordRange(nodeCoordRange, span);
			Dictionary<CoordRange, int>[] array = new Dictionary<CoordRange, int>[4];
			for (int i = 0; i < 4; i++)
			{
				array[i] = new Dictionary<CoordRange, int>();
			}
			foreach (KeyValuePair<CoordRange, int> candidateTileIndex in candidateTileIndexes)
			{
				int containingChild = GetContainingChild(span, candidateTileIndex.Key);
				if (containingChild >= 0)
				{
					array[containingChild].Add(candidateTileIndex.Key, candidateTileIndex.Value);
				}
				else
				{
					rangeTileQuadNode.tileIndices.Add(candidateTileIndex.Value);
				}
			}
			rangeTileQuadNode.children = new int[4];
			for (int j = 0; j < 4; j++)
			{
				if (array[j].Count > 0)
				{
					rangeTileQuadNode.children[j] = BuildNode(asset, ref span.get_Item(j), array[j], rangeTiles, depth + 1, maxDepth);
				}
				else
				{
					rangeTileQuadNode.children[j] = -1;
				}
			}
			return count;
		}

		public static void SplitCoordRange(CoordRange parent, Span<CoordRange> children)
		{
			int x = parent.coord.x;
			int y = parent.coord.y;
			int num = parent.coord.x + parent.extent.x;
			int num2 = parent.coord.y + parent.extent.y;
			int num3 = parent.extent.x + 1;
			int num4 = parent.extent.y + 1;
			int num5 = num3 >> 1;
			int num6 = num4 >> 1;
			if (num5 == 0 || num6 == 0)
			{
				throw new InvalidOperationException("CoordRange too small to split");
			}
			int num7 = x + num5 - 1;
			int num8 = y + num6 - 1;
			children.get_Item(0) = new CoordRange
			{
				coord = new Vector2Int(x, y),
				extent = new Vector2Int(num7 - x, num8 - y)
			};
			children.get_Item(1) = new CoordRange
			{
				coord = new Vector2Int(num7 + 1, y),
				extent = new Vector2Int(num - (num7 + 1), num8 - y)
			};
			children.get_Item(2) = new CoordRange
			{
				coord = new Vector2Int(x, num8 + 1),
				extent = new Vector2Int(num7 - x, num2 - (num8 + 1))
			};
			children.get_Item(3) = new CoordRange
			{
				coord = new Vector2Int(num7 + 1, num8 + 1),
				extent = new Vector2Int(num - (num7 + 1), num2 - (num8 + 1))
			};
		}

		private static int GetContainingChild(ReadOnlySpan<CoordRange> children, CoordRange tileRange)
		{
			for (int i = 0; i < 4; i++)
			{
				if (children.get_Item(i).Contains(tileRange))
				{
					return i;
				}
			}
			return -1;
		}

		private static void AddAll(RangeTileQuadNode node, Dictionary<CoordRange, int> candidateTileIndexes)
		{
			node.tileIndices.AddRange(candidateTileIndexes.Values);
		}
	}

	public class TileMap
	{
		public Dictionary<Vector2Int, int> smallTiles = new Dictionary<Vector2Int, int>();

		public Dictionary<CoordRange, int> largeTiles;

		public RangeTileQuadtree largeTileQuadtree;

		public CoordRange largeTileRange;

		public void Clear()
		{
			smallTiles.Clear();
			largeTiles = null;
			largeTileQuadtree = null;
			largeTileRange = default;
		}
	}

	[Serializable]
	public class PrefabLevelInfo
	{
		public string levelName;

		public float levelObjectSizeLimit;

		public SceneBakingFlag.BakingFlag flag;

		public int levelTileSize;

		public int loadingRange;

		public bool defaultEnable = true;

		public int retiledTileSize = -1;

		public int retiledLoadingRange = -1;

		public int GetRuntimeTileSize()
		{
			if (retiledTileSize >= 0)
			{
				return retiledTileSize;
			}
			return levelTileSize;
		}

		public int GetRuntimeLoadingRange()
		{
			if (retiledLoadingRange >= 0)
			{
				return retiledLoadingRange;
			}
			return loadingRange;
		}
	}

	private const int CurrentVersion = 3;

	private const int DefaultEnableVersion = 3;

	public List<Tile> tiles = new List<Tile>();

	public List<Tile> rangeTiles = new List<Tile>();

	[NonSerialized]
	private Stack<Tile> tileCache;

	public List<PrefabLevelInfo> prefabLevelInfos = new List<PrefabLevelInfo>();

	[NonSerialized]
	private List<PrefabInfo> prefabInfos;

	[NonSerialized]
	public Dictionary<int, TileMap> tileMapByLevel = new Dictionary<int, TileMap>();

	[NonSerialized]
	private List<int> stablePrefabIdList;

	private HomeVisibilityCondition homeVisibleCondition = new HomeVisibilityCondition(PrefabControlBitOffset.Home);

	private HomeVisibilityCondition homeTreeVisibleCondition = new HomeVisibilityCondition(PrefabControlBitOffset.HomeTree);

	private Func<int, bool> _checkVisibilityConditionFunc;

	[NonSerialized]
	private int levelVisibleMask = -1;

	[NonSerialized]
	private bool retileDirty;

	[NonSerialized]
	private bool enableBias = true;

	[NonSerialized]
	private HashSet<int> cachedDynamicVisiblePrefabs = new HashSet<int>();

	[NonSerialized]
	public bool dynamicVisibleDirty = true;

	private Vector3 m_lastCameraPos = Vector3.negativeInfinity;

	private Func<int, bool> checkVisibilityConditionFunc => _checkVisibilityConditionFunc ?? (_checkVisibilityConditionFunc = CheckVisibilityCondition);

	public bool EnableBias => enableBias;

	public void Clear()
	{
		tiles.Clear();
		rangeTiles.Clear();
		prefabLevelInfos.Clear();
		tileMapByLevel.Clear();
		levelVisibleMask = -1;
		prefabInfos = null;
		cachedDynamicVisiblePrefabs.Clear();
		dynamicVisibleDirty = true;
	}

	public void RegisterPrefabInfos(List<PrefabInfo> prefabInfos_)
	{
		prefabInfos = prefabInfos_;
	}

	public void ScheduleLevelRetile(int levelIndex, int tileSize, int loadRange)
	{
		if (levelIndex < 0 || levelIndex >= prefabLevelInfos.Count)
		{
			return;
		}
		PrefabLevelInfo prefabLevelInfo = prefabLevelInfos.get_Item(levelIndex);
		if (prefabLevelInfo.flag != SceneBakingFlag.BakingFlag.Stable)
		{
			tileSize = math.max(tileSize, prefabLevelInfo.levelTileSize / 4);
			if (prefabLevelInfo.GetRuntimeTileSize() != tileSize)
			{
				prefabLevelInfo.retiledTileSize = tileSize;
				retileDirty = true;
			}
			prefabLevelInfo.retiledLoadingRange = loadRange;
		}
	}

	public void ExecutePendingRetiles(List<PrefabInfo> prefabInfos)
	{
		if (!retileDirty)
		{
			return;
		}
		retileDirty = false;
		foreach (KeyValuePair<int, TileMap> item in tileMapByLevel)
		{
			item.Value.Clear();
		}
		List<Tile> list = tiles;
		tiles = new List<Tile>(list.Count);
		List<Tile> list2 = rangeTiles;
		rangeTiles = new List<Tile>(list2.Count);
		HashSet<int> hashSet = new HashSet<int>(prefabInfos.Count);
		for (int i = 0; i < list.Count; i++)
		{
			Tile tile = list.get_Item(i);
			foreach (int prefabIndex in tile.prefabIndices)
			{
				if (hashSet.Add(prefabIndex))
				{
					PrefabInfo prefab = prefabInfos.get_Item(prefabIndex);
					AddPrefab(prefabIndex, prefab, tile.levelIndex);
				}
			}
			RecycleTile(tile);
		}
		for (int j = 0; j < list2.Count; j++)
		{
			Tile tile2 = list2.get_Item(j);
			foreach (int prefabIndex2 in tile2.prefabIndices)
			{
				if (hashSet.Add(prefabIndex2))
				{
					PrefabInfo prefab2 = prefabInfos.get_Item(prefabIndex2);
					AddPrefab(prefabIndex2, prefab2, tile2.levelIndex);
				}
			}
			RecycleTile(tile2);
		}
		list.Clear();
		list2.Clear();
		tileCache.Clear();
		BuildRangeTileQuadTree();
		dynamicVisibleDirty = true;
	}

	public void AddPrefab(int prefabIndex, PrefabInfo prefab, int levelIndex)
	{
		if (levelIndex >= 0 && levelIndex < prefabLevelInfos.Count)
		{
			PrefabLevelInfo levelInfo = prefabLevelInfos.get_Item(levelIndex);
			AddPrefab(levelIndex, levelInfo, prefabIndex, prefab);
		}
	}

	private void AddPrefab(int levelIndex, PrefabLevelInfo levelInfo, int prefabIndex, PrefabInfo prefab)
	{
		Vector3 vector = (EnableBias ? (prefab.position + prefab.centerBias) : prefab.position);
		float num = 1f / (float)levelInfo.GetRuntimeTileSize();
		Vector3 size = prefab.size;
		size.x = math.max(0f, size.x);
		size.z = math.max(0f, size.z);
		int num2 = Mathf.FloorToInt((vector.x - size.x * 0.5f) * num);
		int num3 = Mathf.FloorToInt((vector.x + size.x * 0.5f) * num);
		int num4 = Mathf.FloorToInt((vector.z - size.z * 0.5f) * num);
		int num5 = Mathf.FloorToInt((vector.z + size.z * 0.5f) * num);
		int num6 = num3 - num2;
		int y = num5 - num4;
		if (!tileMapByLevel.TryGetValue(levelIndex, out var value))
		{
			value = new TileMap();
			tileMapByLevel.set_Item(levelIndex, value);
		}
		if ((num6 + 1) * (num6 + 1) <= 4)
		{
			for (int i = num2; i <= num3; i++)
			{
				for (int j = num4; j <= num5; j++)
				{
					Vector2Int vector2Int = new Vector2Int(i, j);
					if (!value.smallTiles.TryGetValue(vector2Int, out var value2))
					{
						Tile tile = GetTile();
						tile.coordRange = new CoordRange
						{
							coord = vector2Int
						};
						tile.levelIndex = levelIndex;
						tile.prefabIndices.Clear();
						tile.prefabIndices.Add(prefabIndex);
						value.smallTiles.set_Item(vector2Int, tiles.Count);
						tiles.Add(tile);
					}
					else
					{
						tiles.get_Item(value2).prefabIndices.Add(prefabIndex);
					}
				}
			}
			return;
		}
		CoordRange other = new CoordRange
		{
			coord = new Vector2Int(num2, num4),
			extent = new Vector2Int(num6, y)
		};
		if (value.largeTiles == null)
		{
			value.largeTiles = new Dictionary<CoordRange, int>();
		}
		if (!value.largeTiles.TryGetValue(other, out var value3))
		{
			Tile tile2 = new Tile
			{
				coordRange = other
			};
			tile2.levelIndex = levelIndex;
			value3 = rangeTiles.Count;
			value.largeTiles.set_Item(other, value3);
			rangeTiles.Add(tile2);
			if (value.largeTiles.Count == 1)
			{
				value.largeTileRange = other;
			}
			else
			{
				value.largeTileRange = value.largeTileRange.Extend(ref other);
			}
		}
		rangeTiles.get_Item(value3).prefabIndices.Add(prefabIndex);
	}

	public void BuildRangeTileQuadTree()
	{
		foreach (KeyValuePair<int, TileMap> item in tileMapByLevel)
		{
			if (item.Value.largeTiles != null)
			{
				item.Value.largeTileQuadtree = RangeTileQuadtreeBuilder.Build(item.Value.largeTiles, rangeTiles, ref item.Value.largeTileRange, 5);
			}
		}
	}

	private Tile GetTile()
	{
		if (tileCache == null)
		{
			tileCache = new Stack<Tile>();
		}
		if (tileCache.Count > 0)
		{
			return tileCache.Pop();
		}
		return new Tile();
	}

	private void RecycleTile(Tile tile)
	{
		tile.prefabIndices.Clear();
		if (tileCache == null)
		{
			tileCache = new Stack<Tile>();
		}
		tileCache.Push(tile);
	}

	public void Serialize(string path)
	{
		using BinaryWriter binaryWriter = new BinaryWriter(File.Open(path, FileMode.Create));
		binaryWriter.Write(3);
		binaryWriter.Write(0);
		binaryWriter.Write(tiles.Count);
		foreach (Tile tile in tiles)
		{
			tile.Serailize(binaryWriter);
		}
		binaryWriter.Write(prefabLevelInfos.Count);
		foreach (PrefabLevelInfo prefabLevelInfo in prefabLevelInfos)
		{
			binaryWriter.Write(prefabLevelInfo.levelName);
			binaryWriter.Write(prefabLevelInfo.levelTileSize);
			binaryWriter.Write(prefabLevelInfo.levelObjectSizeLimit);
			binaryWriter.Write(prefabLevelInfo.loadingRange);
			binaryWriter.Write((int)prefabLevelInfo.flag);
			binaryWriter.Write(prefabLevelInfo.defaultEnable);
		}
		binaryWriter.Write(rangeTiles.Count);
		foreach (Tile rangeTile in rangeTiles)
		{
			rangeTile.Serailize(binaryWriter);
		}
		int num = 0;
		foreach (KeyValuePair<int, TileMap> item in tileMapByLevel)
		{
			if (item.Value.largeTileQuadtree != null)
			{
				num++;
			}
		}
		binaryWriter.Write(num);
		foreach (KeyValuePair<int, TileMap> item2 in tileMapByLevel)
		{
			if (item2.Value.largeTileQuadtree != null)
			{
				binaryWriter.Write(item2.Key);
				item2.Value.largeTileQuadtree.Serialize(binaryWriter);
			}
		}
	}

	public void Deserialize(byte[] data)
	{
		using (MemoryStream input = new MemoryStream(data))
		{
			using BinaryReader binaryReader = new BinaryReader(input);
			int num = binaryReader.ReadInt32();
			enableBias = num > 0;
			binaryReader.ReadInt32();
			int num2 = binaryReader.ReadInt32();
			for (int i = 0; i < num2; i++)
			{
				tiles.Add(Tile.Deserialize(binaryReader, num));
			}
			int num3 = binaryReader.ReadInt32();
			for (int j = 0; j < num3; j++)
			{
				PrefabLevelInfo item = new PrefabLevelInfo
				{
					levelName = binaryReader.ReadString(),
					levelTileSize = binaryReader.ReadInt32(),
					levelObjectSizeLimit = binaryReader.ReadSingle(),
					loadingRange = binaryReader.ReadInt32(),
					flag = (SceneBakingFlag.BakingFlag)binaryReader.ReadInt32(),
					defaultEnable = (num < 3 || binaryReader.ReadBoolean())
				};
				prefabLevelInfos.Add(item);
			}
			if (num > 1)
			{
				int num4 = binaryReader.ReadInt32();
				for (int k = 0; k < num4; k++)
				{
					rangeTiles.Add(Tile.Deserialize(binaryReader, num));
				}
				int num5 = binaryReader.ReadInt32();
				for (int l = 0; l < num5; l++)
				{
					int key = binaryReader.ReadInt32();
					RangeTileQuadtree rangeTileQuadtree = new RangeTileQuadtree();
					rangeTileQuadtree.Deserialize(binaryReader);
					if (!tileMapByLevel.TryGetValue(key, out var value))
					{
						value = new TileMap();
						tileMapByLevel.set_Item(key, value);
					}
					value.largeTileQuadtree = rangeTileQuadtree;
				}
			}
		}
		RebuildDeserializedData();
	}

	private void RebuildDeserializedData()
	{
		levelVisibleMask = 0;
		for (int i = 0; i < prefabLevelInfos.Count && i < 32; i++)
		{
			if (prefabLevelInfos.get_Item(i).defaultEnable)
			{
				levelVisibleMask |= 1 << i;
			}
		}
		stablePrefabIdList = new List<int>();
		int num = prefabLevelInfos.FindIndex((PrefabLevelInfo info) => info.flag == SceneBakingFlag.BakingFlag.Stable);
		for (int num2 = 0; num2 < tiles.Count; num2++)
		{
			Tile tile = tiles.get_Item(num2);
			int levelIndex = tile.levelIndex;
			if (!tileMapByLevel.TryGetValue(levelIndex, out var value))
			{
				value = new TileMap();
				tileMapByLevel.set_Item(levelIndex, value);
			}
			value.smallTiles.set_Item(tile.coordRange.coord, num2);
			if (levelIndex == num)
			{
				stablePrefabIdList.AddRange(tile.prefabIndices);
			}
		}
		for (int num3 = 0; num3 < rangeTiles.Count; num3++)
		{
			Tile tile2 = rangeTiles.get_Item(num3);
			if (tile2.levelIndex == num)
			{
				stablePrefabIdList.AddRange(tile2.prefabIndices);
			}
		}
	}

	public void QueryAllVisiblePrefabs(Vector3 cameraPos, HashSet<int> outVisiblePrefabs)
	{
		CollectVisiblePrefabsCore(cameraPos, outVisiblePrefabs, includeStable: true);
	}

	public void QueryDynamicVisiblePrefabs(Vector3 cameraPos, HashSet<int> outVisiblePrefabs)
	{
		CollectVisiblePrefabsCore(cameraPos, outVisiblePrefabs, includeStable: false);
	}

	public void UpdateDynamicVisibleDirty(Vector3 cameraPos)
	{
		if (!dynamicVisibleDirty)
		{
			if (m_lastCameraPos.Equals(cameraPos))
			{
				return;
			}
			bool flag = false;
			foreach (PrefabLevelInfo prefabLevelInfo in prefabLevelInfos)
			{
				if (prefabLevelInfo.flag == SceneBakingFlag.BakingFlag.Stable)
				{
					continue;
				}
				int runtimeTileSize = prefabLevelInfo.GetRuntimeTileSize();
				if (runtimeTileSize > 0)
				{
					float num = 1f / (float)runtimeTileSize;
					int num2 = Mathf.FloorToInt(cameraPos.x * num);
					int num3 = Mathf.FloorToInt(cameraPos.z * num);
					int num4 = Mathf.FloorToInt(m_lastCameraPos.x * num);
					int num5 = Mathf.FloorToInt(m_lastCameraPos.z * num);
					if (num2 != num4 || num3 != num5)
					{
						flag = true;
						break;
					}
				}
			}
			m_lastCameraPos = cameraPos;
			if (!flag)
			{
				return;
			}
		}
		dynamicVisibleDirty = true;
	}

	public HashSet<int> GetDynamicVisiblePrefabs()
	{
		if (dynamicVisibleDirty)
		{
			cachedDynamicVisiblePrefabs.Clear();
			CollectVisiblePrefabsCore(m_lastCameraPos, cachedDynamicVisiblePrefabs, includeStable: false);
			dynamicVisibleDirty = false;
		}
		return cachedDynamicVisiblePrefabs;
	}

	private void CollectVisiblePrefabsCore(Vector3 cameraPos, HashSet<int> outVisiblePrefabs, bool includeStable)
	{
		foreach (KeyValuePair<int, TileMap> item in tileMapByLevel)
		{
			int key = item.Key;
			if (!GetLevelVisible(key))
			{
				continue;
			}
			PrefabLevelInfo prefabLevelInfo = prefabLevelInfos.get_Item(key);
			if (prefabLevelInfo.flag == SceneBakingFlag.BakingFlag.Stable)
			{
				if (includeStable)
				{
					for (int i = 0; i < stablePrefabIdList.Count; i++)
					{
						outVisiblePrefabs.Add(stablePrefabIdList.get_Item(i));
					}
				}
				continue;
			}
			int runtimeTileSize = prefabLevelInfo.GetRuntimeTileSize();
			int num = Math.Max(0, prefabLevelInfo.GetRuntimeLoadingRange());
			float num2 = 1f / (float)runtimeTileSize;
			Vector2Int vector2Int = new Vector2Int(Mathf.FloorToInt(cameraPos.x * num2), Mathf.FloorToInt(cameraPos.z * num2));
			for (int j = -num; j <= num; j++)
			{
				for (int k = -num; k <= num; k++)
				{
					Vector2Int key2 = new Vector2Int(vector2Int.x + k, vector2Int.y + j);
					if (!item.Value.smallTiles.TryGetValue(key2, out var value) || value < 0 || value >= tiles.Count)
					{
						continue;
					}
					foreach (int prefabIndex in tiles.get_Item(value).prefabIndices)
					{
						if (CheckVisibilityCondition(prefabIndex))
						{
							outVisiblePrefabs.Add(prefabIndex);
						}
					}
				}
			}
			if (item.Value.largeTileQuadtree != null)
			{
				int num3 = num * 2;
				CoordRange queryRange = new CoordRange
				{
					coord = new Vector2Int(vector2Int.x - num, vector2Int.y - num),
					extent = new Vector2Int(num3, num3)
				};
				item.Value.largeTileQuadtree.QueryIntersectingPrefab(ref queryRange, rangeTiles, outVisiblePrefabs, checkVisibilityConditionFunc);
			}
		}
	}

	public List<string> GetLevelInfoNames()
	{
		List<string> list = new List<string>(prefabLevelInfos.Count);
		foreach (PrefabLevelInfo prefabLevelInfo in prefabLevelInfos)
		{
			list.Add(prefabLevelInfo.levelName);
		}
		return list;
	}

	public List<int> GetStablePrefabIndices()
	{
		return stablePrefabIdList;
	}

	public bool GetLevelVisible(string levelName)
	{
		int num = prefabLevelInfos.FindIndex((PrefabLevelInfo levelInfo) => levelInfo.levelName == levelName);
		if (num >= 0)
		{
			return GetLevelVisible(num);
		}
		return false;
	}

	public void SetLevelVisible(string levelName, bool visible)
	{
		int num = prefabLevelInfos.FindIndex((PrefabLevelInfo levelInfo) => levelInfo.levelName == levelName);
		if (num >= 0)
		{
			SetLevelVisible(num, visible);
		}
	}

	public bool GetLevelVisible(int levelIndex)
	{
		if (levelIndex < 0 || levelIndex >= 32)
		{
			return false;
		}
		return (levelVisibleMask & (1 << levelIndex)) != 0;
	}

	public void SetLevelVisible(int levelIndex, bool visible)
	{
		if (levelIndex >= 0 && levelIndex < 32)
		{
			bool flag = (levelVisibleMask & (1 << levelIndex)) != 0;
			if (visible)
			{
				levelVisibleMask |= 1 << levelIndex;
			}
			else
			{
				levelVisibleMask &= ~(1 << levelIndex);
			}
			if (flag != visible)
			{
				dynamicVisibleDirty = true;
			}
		}
	}

	public void ShowHomeLevel(int level, bool enable)
	{
		homeVisibleCondition.OnVisibilityChanged(level, enable);
		dynamicVisibleDirty = true;
	}

	public void ShowHomeTreeLevel(int level, bool enable)
	{
		homeTreeVisibleCondition.OnVisibilityChanged(level, enable);
		dynamicVisibleDirty = true;
	}

	private bool CheckVisibilityCondition(int pix)
	{
		if (prefabInfos == null)
		{
			return false;
		}
		int controlId = prefabInfos.get_Item(pix).controlId;
		if (controlId == 0)
		{
			return true;
		}
		if (!homeVisibleCondition.CheckVisible(controlId))
		{
			return homeTreeVisibleCondition.CheckVisible(controlId);
		}
		return true;
	}
}
