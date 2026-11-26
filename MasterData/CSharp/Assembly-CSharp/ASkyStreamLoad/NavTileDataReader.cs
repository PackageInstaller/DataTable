using System;
using System.Collections.Generic;
using System.IO;
using AstarPathfindingProject.MjPatch;
using Azur.Gameplay.Log;
using Pathfinding;
using Pathfinding.Collections;
using Pathfinding.Graphs.Navmesh;
using Pathfinding.Pooling;
using Unity.Collections;
using Unity.Mathematics;

namespace ASkyStreamLoad;

public class NavTileDataReader : IDisposable
{
	public const int Version = 2;

	private BlockMeta m_BlockMeta;

	private string m_SceneName;

	private uint m_GraphIndex;

	private string m_AreaName;

	private BinaryReader m_TileDataStreamReader;

	private long[] m_TileOffsets;

	private long[] m_TileLengths;

	private Dictionary<uint, TriangleMeshNode> m_NodeCache = new Dictionary<uint, TriangleMeshNode>();

	private int m_TileMinX;

	private int m_TileMinZ;

	private int m_TileCountX;

	private int m_TileCountZ;

	public bool IsValid
	{
		get
		{
			if (m_TileDataStreamReader != null)
			{
				return m_TileOffsets != null;
			}
			return false;
		}
	}

	public void Init(BlockMeta blockMeta, string sceneName, uint graphIndex, string areaName = null)
	{
		Dispose();
		m_BlockMeta = blockMeta;
		m_SceneName = sceneName;
		m_GraphIndex = ((!(sceneName == "LocalSpace") && !sceneName.Contains("wp/cell")) ? graphIndex : 0u);
		m_AreaName = areaName;
		string graphTileFilePath = NavFileHelper.GetGraphTileFilePath(m_SceneName, m_GraphIndex, m_AreaName);
		string graphTileOffsetFilePath = NavFileHelper.GetGraphTileOffsetFilePath(m_SceneName, m_GraphIndex, m_AreaName);
		if (File.Exists(graphTileFilePath) && File.Exists(graphTileOffsetFilePath))
		{
			try
			{
				m_TileDataStreamReader = new BinaryReader(File.OpenRead(graphTileFilePath));
				using BinaryReader binaryReader = new BinaryReader(File.OpenRead(graphTileOffsetFilePath));
				m_TileMinX = binaryReader.ReadInt32();
				m_TileMinZ = binaryReader.ReadInt32();
				m_TileCountX = binaryReader.ReadInt32();
				m_TileCountZ = binaryReader.ReadInt32();
				long num = (long)m_TileCountX * (long)m_TileCountZ;
				if (m_TileMinX < 0 || m_TileMinZ < 0 || m_TileCountX <= 0 || m_TileCountZ <= 0 || num > int.MaxValue || binaryReader.BaseStream.Length - 16 != num * 16 || (long)m_TileMinX + (long)m_TileCountX > int.MaxValue || (long)m_TileMinZ + (long)m_TileCountZ > int.MaxValue)
				{
					throw new InvalidDataException("Invalid tile offset header.");
				}
				long[] array = new long[(int)num];
				long[] array2 = new long[(int)num];
				long length = m_TileDataStreamReader.BaseStream.Length;
				for (int i = 0; i < array.Length; i++)
				{
					array[i] = binaryReader.ReadInt64();
					array2[i] = binaryReader.ReadInt64();
					if (array[i] < 0 || array2[i] < 12 || array[i] > length - array2[i])
					{
						throw new InvalidDataException("Invalid tile offset/length.");
					}
				}
				m_TileOffsets = array;
				m_TileLengths = array2;
				return;
			}
			catch (Exception ex)
			{
				Dispose();
				MJLog.LogError("加载meta失败：{0}", ex.Message, ELogModule.World);
				return;
			}
		}
		MJLog.LogError("[NavTileDataReader] 不存在文件{0}和{1}", graphTileFilePath, graphTileOffsetFilePath, ELogModule.World);
	}

	public void Dispose()
	{
		m_TileDataStreamReader?.Dispose();
		m_TileDataStreamReader = null;
		m_TileOffsets = null;
		m_TileLengths = null;
		m_NodeCache.Clear();
	}

	public NavmeshTile Read(RecastGraph graph, int tileIndexX, int tileIndexZ)
	{
		if (!IsValid && m_SceneName != null)
		{
			Init(m_BlockMeta, m_SceneName, m_GraphIndex, m_AreaName);
		}
		if (!IsValid)
		{
			return null;
		}
		NavmeshTile navmeshTile = null;
		try
		{
			long num = (long)tileIndexX - (long)m_TileMinX;
			long num2 = (long)tileIndexZ - (long)m_TileMinZ;
			if (num < 0 || num >= m_TileCountX || num2 < 0 || num2 >= m_TileCountZ)
			{
				throw new InvalidDataException("Tile coordinate is outside the offset table.");
			}
			int num3 = (int)(num + num2 * m_TileCountX);
			long num4 = m_TileOffsets[num3] + m_TileLengths[num3];
			m_TileDataStreamReader.BaseStream.Position = m_TileOffsets[num3];
			navmeshTile = ReadDetachedTile(m_TileDataStreamReader, num4, graph, tileIndexX, tileIndexZ, m_NodeCache);
			if (m_TileDataStreamReader.BaseStream.Position != num4)
			{
				throw new InvalidDataException("Tile length does not match its offset entry.");
			}
			NavmeshTile result = navmeshTile;
			navmeshTile = null;
			return result;
		}
		catch (Exception ex)
		{
			MJLog.LogError("加载tile失败：{0}", ex.Message, ELogModule.World);
			return null;
		}
		finally
		{
			DisposeUncommittedTile(navmeshTile);
			m_NodeCache.Clear();
		}
	}

	public static void DisposeUncommittedTile(NavmeshTile tile)
	{
		if (tile == null)
		{
			return;
		}
		if (tile.nodes != null)
		{
			TriangleMeshNode[] nodes = tile.nodes;
			foreach (TriangleMeshNode triangleMeshNode in nodes)
			{
				if (triangleMeshNode != null)
				{
					ArrayPool<Connection>.Release(ref triangleMeshNode.connections, allowNonPowerOfTwo: true);
				}
			}
		}
		tile.nodes = null;
		tile.Dispose();
	}

	internal static void RequireBytes(BinaryReader reader, long end, long count)
	{
		if (count < 0 || end > reader.BaseStream.Length || reader.BaseStream.Position > end - count)
		{
			throw new InvalidDataException("Truncated navmesh data.");
		}
	}

	internal static NavmeshTile ReadDetachedTile(BinaryReader reader, long end, RecastGraph graph, int x, int z, Dictionary<uint, TriangleMeshNode> nodes)
	{
		if (graph == null || x < 0 || z < 0 || x >= graph.tileXCount || z >= graph.tileZCount || x + (long)z * (long)graph.tileXCount > 524287)
		{
			throw new InvalidDataException("Invalid graph tile coordinate.");
		}
		RequireBytes(reader, end, 12L);
		int num = reader.ReadInt32();
		int num2 = reader.ReadInt32();
		int num3 = reader.ReadInt32();
		if (num < 0 || num % 3 != 0 || num3 != num / 3 || num3 > 4095 || num2 < 0 || (long)num2 > 4096L)
		{
			throw new InvalidDataException("Invalid tile counts.");
		}
		RequireBytes(reader, end, (long)num * 4L + (long)num2 * 12L + (long)num3 * 17L);
		NavmeshTile navmeshTile = new NavmeshTile
		{
			x = x,
			z = z,
			w = 1,
			d = 1,
			graph = graph
		};
		try
		{
			navmeshTile.tris = new UnsafeSpan<int>(Allocator.Persistent, num);
			for (int i = 0; i < num; i++)
			{
				int num4 = reader.ReadInt32();
				if (num4 < 0 || num4 >= num2)
				{
					throw new InvalidDataException("Triangle vertex index is out of range.");
				}
				navmeshTile.tris.get_Item(i) = num4;
			}
			navmeshTile.vertsInGraphSpace = new UnsafeSpan<Int3>(Allocator.Persistent, num2);
			for (int j = 0; j < num2; j++)
			{
				navmeshTile.vertsInGraphSpace.get_Item(j) = new Int3(reader.ReadInt32(), reader.ReadInt32(), reader.ReadInt32());
			}
			navmeshTile.verts = navmeshTile.vertsInGraphSpace.Clone(Allocator.Persistent);
			graph.transform.Transform(navmeshTile.verts);
			navmeshTile.nodes = new TriangleMeshNode[num3];
			int num5 = x + z * graph.tileXCount << 12;
			for (int k = 0; k < num3; k++)
			{
				RequireBytes(reader, end, 17L);
				uint key = reader.ReadUInt32();
				if (!nodes.TryGetValue(key, out var value))
				{
					value = new TriangleMeshNode();
					nodes.Add(key, value);
				}
				if (!value.Destroyed || value.connections != null)
				{
					throw new InvalidDataException("Duplicate or registered node in detached tile.");
				}
				navmeshTile.nodes[k] = value;
				value.v0 = navmeshTile.tris.get_Item(k * 3) | num5;
				value.v1 = navmeshTile.tris.get_Item(k * 3 + 1) | num5;
				value.v2 = navmeshTile.tris.get_Item(k * 3 + 2) | num5;
				value.Ctor(navmeshTile);
				value.GraphIndex = graph.graphIndex;
				byte b = reader.ReadByte();
				if (b > 1)
				{
					throw new InvalidDataException("Invalid walkable flag.");
				}
				value.Flags = (value.Flags & 0xFFFFFFFEu) | b;
				value.Penalty = reader.ReadUInt32();
				value.Tag = reader.ReadUInt32();
				int num6 = reader.ReadInt32();
				if (num6 < 0)
				{
					throw new InvalidDataException("Negative connection count.");
				}
				RequireBytes(reader, end, (long)num6 * 9L + (long)(num3 - k - 1) * 17L);
				value.connections = ArrayPool<Connection>.ClaimWithExactLength(num6);
				for (int l = 0; l < num6; l++)
				{
					uint key2 = reader.ReadUInt32();
					if (!nodes.TryGetValue(key2, out var value2))
					{
						value2 = new TriangleMeshNode();
						nodes.Add(key2, value2);
					}
					value.connections[l] = new Connection
					{
						node = value2,
						cost = reader.ReadUInt32(),
						shapeEdgeInfo = reader.ReadByte()
					};
				}
			}
			BBTree.Build(ref navmeshTile.tris, ref navmeshTile.vertsInGraphSpace, out navmeshTile.bbTree, Allocator.Persistent);
			return navmeshTile;
		}
		catch
		{
			DisposeUncommittedTile(navmeshTile);
			throw;
		}
	}

	public static WaterDepthGrid DeserializeWaterDepthData(string filePath)
	{
		try
		{
			if (!File.Exists(filePath))
			{
				return null;
			}
			using BinaryReader binaryReader = new BinaryReader(File.OpenRead(filePath));
			if (binaryReader.ReadInt32() != 826754135 || binaryReader.ReadInt32() != 1)
			{
				throw new InvalidDataException("Unsupported water depth grid format. Please rebake water depth data.");
			}
			float num = binaryReader.ReadSingle();
			int num2 = binaryReader.ReadInt32();
			if (num <= 0f || num2 < 0)
			{
				throw new InvalidDataException("Invalid water depth grid header.");
			}
			WaterDepthGrid waterDepthGrid = new WaterDepthGrid(num);
			for (int i = 0; i < num2; i++)
			{
				WaterDepthTileKey key = new WaterDepthTileKey(binaryReader.ReadUInt32(), binaryReader.ReadInt32(), binaryReader.ReadInt32());
				int num3 = binaryReader.ReadInt32();
				int num4 = binaryReader.ReadInt32();
				bool flag = binaryReader.ReadBoolean();
				ulong num5 = binaryReader.ReadUInt64();
				int num6 = binaryReader.ReadInt32();
				if (num3 <= 0 || num4 <= 0)
				{
					throw new InvalidDataException("Invalid water depth tile dimensions.");
				}
				int num7 = (flag ? checked((num3 + 1) * (num4 + 1)) : (math.countbits(num5) * 8 * 8));
				if (num6 != num7)
				{
					throw new InvalidDataException("Invalid water depth tile data length.");
				}
				ushort[] array = new ushort[num6];
				for (int j = 0; j < array.Length; j++)
				{
					array[j] = binaryReader.ReadUInt16();
				}
				waterDepthGrid.Add(key, new WaterDepthTile(num3, num4, flag, num5, array));
			}
			return waterDepthGrid;
		}
		catch (Exception ex)
		{
			MJLog.LogError("反序列化水深数据失败：{0}", ex.Message, ELogModule.World);
			return null;
		}
	}
}
