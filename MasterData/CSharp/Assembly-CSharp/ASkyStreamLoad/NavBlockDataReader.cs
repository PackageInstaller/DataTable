using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using Pathfinding;
using Pathfinding.Graphs.Navmesh;
using UnityEngine;

namespace ASkyStreamLoad;

public static class NavBlockDataReader
{
	public static BlockMeta? DeserializeBlockMeta(byte[] bytes)
	{
		if (bytes == null || bytes.Length < 30)
		{
			return null;
		}
		try
		{
			ReadOnlySpan<byte> readOnlySpan = bytes;
			if (readOnlySpan.get_Item(0) != NavBlockData.Magic[0] || readOnlySpan.get_Item(1) != NavBlockData.Magic[1])
			{
				return null;
			}
			int num = ((BitConverter.ToInt32(readOnlySpan.Slice(2, 4)) == 0) ? BitConverter.ToInt32(readOnlySpan.Slice(14, 4)) : 0);
			if (num < 0 || num > 2 || (num != 0 && readOnlySpan.Length < 34))
			{
				throw new InvalidDataException("Invalid block meta version/header.");
			}
			int blockMaxTiles = 0;
			int num2 = 0;
			int num3 = 0;
			float num4 = 0f;
			float num5 = 0f;
			float num6 = 0f;
			float num7 = 0f;
			if (num < 2)
			{
				blockMaxTiles = BitConverter.ToInt32(readOnlySpan.Slice(18, 4));
				num6 = BitConverter.ToSingle(readOnlySpan.Slice(22, 4));
				num7 = BitConverter.ToSingle(readOnlySpan.Slice(26, 4));
			}
			else
			{
				num2 = BitConverter.ToInt32(readOnlySpan.Slice(18, 4));
				num3 = BitConverter.ToInt32(readOnlySpan.Slice(22, 4));
				num4 = BitConverter.ToSingle(readOnlySpan.Slice(26, 4));
				num5 = BitConverter.ToSingle(readOnlySpan.Slice(30, 4));
			}
			if (num < 2)
			{
				if (!(num6 > 0f) || !(num7 > 0f) || float.IsInfinity(num6) || float.IsInfinity(num7))
				{
					throw new InvalidDataException("Invalid block dimensions.");
				}
			}
			else if (num2 <= 0 || num3 <= 0 || (long)num2 * (long)num3 > int.MaxValue || !(num4 > 0f) || !(num5 > 0f) || float.IsInfinity(num4) || float.IsInfinity(num5))
			{
				throw new InvalidDataException("Invalid tile dimensions.");
			}
			HashSet<Vector2Int> hashSet = null;
			if (num == 1)
			{
				hashSet = new HashSet<Vector2Int>();
				int num8 = BitConverter.ToInt32(readOnlySpan.Slice(30, 4));
				if (num8 < 0 || num8 > (readOnlySpan.Length - 34) / 8)
				{
					throw new InvalidDataException("Invalid existing block count.");
				}
				int num9 = 34;
				for (int i = 0; i < num8; i++)
				{
					int x = BitConverter.ToInt32(readOnlySpan.Slice(num9, 4));
					num9 += 4;
					int y = BitConverter.ToInt32(readOnlySpan.Slice(num9, 4));
					num9 += 4;
					hashSet.Add(new Vector2Int(x, y));
				}
			}
			return new BlockMeta
			{
				Version = num,
				BlockMaxTiles = blockMaxTiles,
				BlockMaxSizeX = num6,
				BlockMaxSizeZ = num7,
				ValidBlocks = hashSet,
				TileCountX = num2,
				TileCountZ = num3,
				TileSizeX = num4,
				TileSizeZ = num5
			};
		}
		catch (Exception arg)
		{
			Debug.LogError($"Error when Deserialize BlockMetaFile: {arg}");
			return null;
		}
	}

	public static BlockData? DeserializeAndBuildBlock(byte[] bytes, RecastGraph graph, Vector2Int coordinate, Dictionary<uint, TriangleMeshNode> nodeRef)
	{
		if (bytes == null || bytes.Length < 3)
		{
			return null;
		}
		try
		{
			ReadOnlySpan<byte> readOnlySpan = bytes;
			if (readOnlySpan.get_Item(0) != NavBlockData.Magic[0] || readOnlySpan.get_Item(1) != NavBlockData.Magic[1])
			{
				return null;
			}
			IntRect rect = default;
			if (readOnlySpan.get_Item(2) > 1)
			{
				throw new InvalidDataException("Invalid compression flag.");
			}
			bool compressed = readOnlySpan.get_Item(2) != 0;
			int length = bytes.Length - 3;
			NavmeshTile[] navmeshTiles = DeserializeAndBuildTile(readOnlySpan.Slice(3, length), graph, nodeRef, compressed, out rect);
			return new BlockData
			{
				Coord = coordinate,
				Rect = rect,
				NavmeshTiles = navmeshTiles
			};
		}
		catch (Exception arg)
		{
			Debug.LogError($"Error when Deserialize BlockFile: {arg}");
			return null;
		}
	}

	public static BlockData? DeserializeAndBuildBlockLegacy(byte[] bytes, RecastGraph graph, Vector2Int coordinate, Dictionary<uint, TriangleMeshNode> nodeRef)
	{
		if (bytes == null || bytes.Length < 58)
		{
			return null;
		}
		try
		{
			ReadOnlySpan<byte> readOnlySpan = bytes;
			if (readOnlySpan.get_Item(0) != NavBlockData.Magic[0] || readOnlySpan.get_Item(1) != NavBlockData.Magic[1])
			{
				return null;
			}
			new Vector3(BitConverter.ToSingle(readOnlySpan.Slice(18, 4)), BitConverter.ToSingle(readOnlySpan.Slice(22, 4)), BitConverter.ToSingle(readOnlySpan.Slice(26, 4)));
			Vector3 center = new Vector3(BitConverter.ToSingle(readOnlySpan.Slice(30, 4)), BitConverter.ToSingle(readOnlySpan.Slice(34, 4)), BitConverter.ToSingle(readOnlySpan.Slice(38, 4)));
			Vector3 size = new Vector3(BitConverter.ToSingle(readOnlySpan.Slice(42, 4)), BitConverter.ToSingle(readOnlySpan.Slice(46, 4)), BitConverter.ToSingle(readOnlySpan.Slice(50, 4)));
			new Bounds(center, size);
			IntRect rect = default;
			NavmeshTile[] navmeshTiles = Array.Empty<NavmeshTile>();
			int num = BitConverter.ToInt32(readOnlySpan.Slice(54, 4));
			if (num < 0)
			{
				throw new InvalidDataException("Negative triangle count.");
			}
			if (num != 0)
			{
				if (readOnlySpan.Length < 59 || readOnlySpan.get_Item(58) > 1)
				{
					throw new InvalidDataException("Invalid legacy block header.");
				}
				bool compressed = readOnlySpan.get_Item(58) != 0;
				int length = bytes.Length - 59;
				navmeshTiles = DeserializeAndBuildTile(readOnlySpan.Slice(59, length), graph, nodeRef, compressed, out rect);
			}
			return new BlockData
			{
				Coord = coordinate,
				Rect = rect,
				NavmeshTiles = navmeshTiles
			};
		}
		catch (Exception arg)
		{
			Debug.LogError($"Error when Deserialize BlockFile: {arg}");
			return null;
		}
	}

	private static NavmeshTile[] DeserializeAndBuildTile(ReadOnlySpan<byte> bytes, RecastGraph graph, Dictionary<uint, TriangleMeshNode> nodeRef, bool compressed, out IntRect rect)
	{
		NavmeshTile[] array = null;
		HashSet<uint> hashSet = new HashSet<uint>(nodeRef.Keys);
		try
		{
			using MemoryStream memoryStream = new MemoryStream(bytes.ToArray(), writable: false);
			using MemoryStream memoryStream2 = new MemoryStream();
			if (compressed)
			{
				using DeflateStream deflateStream = new DeflateStream(memoryStream, CompressionMode.Decompress, leaveOpen: true);
				deflateStream.CopyTo(memoryStream2);
				memoryStream2.Position = 0L;
			}
			using BinaryReader binaryReader = new BinaryReader(compressed ? memoryStream2 : memoryStream);
			long length = binaryReader.BaseStream.Length;
			NavTileDataReader.RequireBytes(binaryReader, length, 16L);
			int num = binaryReader.ReadInt32();
			int num2 = binaryReader.ReadInt32();
			int num3 = binaryReader.ReadInt32();
			int num4 = binaryReader.ReadInt32();
			if (graph == null || num < 0 || num3 < 0 || num2 < num || num4 < num3 || num2 >= graph.tileXCount || num4 >= graph.tileZCount)
			{
				throw new InvalidDataException("Invalid block tile rectangle.");
			}
			long num5 = ((long)num2 - (long)num + 1) * ((long)num4 - (long)num3 + 1);
			if (num5 > int.MaxValue || num5 > (length - binaryReader.BaseStream.Position) / 12)
			{
				throw new InvalidDataException("Invalid block tile count.");
			}
			rect = new IntRect(num, num3, num2, num4);
			array = new NavmeshTile[(int)num5];
			int num6 = 0;
			for (int i = num3; i <= num4; i++)
			{
				for (int j = num; j <= num2; j++)
				{
					array[num6++] = NavTileDataReader.ReadDetachedTile(binaryReader, length, graph, j, i, nodeRef);
				}
			}
			if (binaryReader.BaseStream.Position != length)
			{
				throw new InvalidDataException("Unexpected trailing block data.");
			}
			return array;
		}
		catch
		{
			if (array != null)
			{
				NavmeshTile[] array2 = array;
				for (int k = 0; k < array2.Length; k++)
				{
					NavTileDataReader.DisposeUncommittedTile(array2[k]);
				}
			}
			List<uint> list = new List<uint>();
			foreach (uint key in nodeRef.Keys)
			{
				if (!hashSet.Contains(key))
				{
					list.Add(key);
				}
			}
			foreach (uint item in list)
			{
				nodeRef.Remove(item);
			}
			throw;
		}
		finally
		{
		}
	}
}
