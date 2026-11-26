using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using Unity.Mathematics;

namespace SpaceNavigation.Chunked;

public static class ChunkNavPackSerializer
{
	private const uint Magic = 1263547219u;

	private const ushort Version = 4;

	private const int HeaderBytes = 80;

	private const int EntryBytes = 24;

	private const int IndexChecksumBytes = 4;

	public const int MaxChunkCount = 1048576;

	public static void WriteAtomic(string path, ChunkNavConfig config, float3 boundsMin, float3 boundsMax, IReadOnlyList<ChunkNavData> chunks)
	{
		if (chunks == null || chunks.Count <= 0 || chunks.Count > 1048576)
		{
			throw new ArgumentException("Invalid chunk count", "chunks");
		}
		List<ChunkNavData> sorted = new List<ChunkNavData>(chunks.Count);
		for (int i = 0; i < chunks.Count; i++)
		{
			ChunkNavData chunkNavData = chunks.get_Item(i) ?? throw new ArgumentException("Chunk is null", "chunks");
			chunkNavData.Validate();
			if (!SameConfig(config, chunkNavData.Config))
			{
				throw new InvalidDataException("Chunk config does not match pack config");
			}
			sorted.Add(chunkNavData);
		}
		sorted.Sort((ChunkNavData a, ChunkNavData b) => (a.Coord.y == b.Coord.y) ? a.Coord.x.CompareTo(b.Coord.x) : a.Coord.y.CompareTo(b.Coord.y));
		for (int num = 1; num < sorted.Count; num++)
		{
			if (math.all(sorted.get_Item(num - 1).Coord == sorted.get_Item(num).Coord))
			{
				throw new InvalidDataException("Duplicate chunk coordinate");
			}
		}
		WriteAtomic(path, config, boundsMin, boundsMax, sorted.Count, (int index) => sorted.get_Item(index));
	}

	public static void WriteAtomic(string path, ChunkNavConfig config, float3 boundsMin, float3 boundsMax, int chunkCount, Func<int, ChunkNavData> produceChunk, Func<string, float, bool> status = null, Action<string> diagnostics = null)
	{
		if (string.IsNullOrEmpty(path))
		{
			throw new ArgumentException("Output path is empty", "path");
		}
		config.Validate();
		if (!math.all(math.isfinite(boundsMin)) || !math.all(math.isfinite(boundsMax)) || math.any(boundsMax <= boundsMin))
		{
			throw new ArgumentException("Invalid pack bounds");
		}
		if (chunkCount <= 0 || chunkCount > 1048576 || produceChunk == null)
		{
			throw new ArgumentException("Invalid chunk producer");
		}
		string directoryName = Path.GetDirectoryName(path);
		if (!string.IsNullOrEmpty(directoryName))
		{
			Directory.CreateDirectory(directoryName);
		}
		string text = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
		try
		{
			Stopwatch stopwatch = Stopwatch.StartNew();
			ChunkNavPackEntry[] array = WriteTempPack(text, config, boundsMin, boundsMax, chunkCount, produceChunk, status, diagnostics);
			_ = stopwatch.Elapsed.TotalMilliseconds;
			stopwatch.Restart();
			using (FileStream stream = new FileStream(text, FileMode.Open, FileAccess.Read, FileShare.None))
			{
				ChunkNavPackManifest chunkNavPackManifest = ReadManifest(stream);
				if (chunkNavPackManifest.Entries.Length != array.Length)
				{
					throw new InvalidDataException("Pack read-back entry count mismatch");
				}
				for (int i = 0; i < array.Length; i++)
				{
					if (status != null && status($"校验回读: {i + 1}/{array.Length}", (float)(i + 1) / (float)array.Length))
					{
						throw new OperationCanceledException("Chunk pack bake cancelled");
					}
					if (!math.all(ReadChunk(stream, chunkNavPackManifest.Entries[i]).Coord == array[i].Coord))
					{
						throw new InvalidDataException("Pack read-back coordinate mismatch");
					}
				}
			}
			_ = stopwatch.Elapsed.TotalMilliseconds;
			if (File.Exists(path))
			{
				File.Replace(text, path, null);
			}
			else
			{
				File.Move(text, path);
			}
		}
		finally
		{
			if (File.Exists(text))
			{
				File.Delete(text);
			}
		}
	}

	public static ChunkNavPackManifest ReadManifest(string path)
	{
		using FileStream stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
		return ReadManifest(stream);
	}

	public static ChunkNavPackManifest ReadManifest(Stream stream)
	{
		ValidateReadableStream(stream);
		stream.Position = 0L;
		using BinaryReader binaryReader = new BinaryReader(stream, Encoding.UTF8, leaveOpen: true);
		if (stream.Length < 80 || binaryReader.ReadUInt32() != 1263547219)
		{
			throw new NotSupportedException("Unsupported SpaceChunk pack; rebake the scene");
		}
		ushort num = binaryReader.ReadUInt16();
		if (num != 4 || binaryReader.ReadUInt16() != 0)
		{
			throw new NotSupportedException($"Unsupported SpaceChunk pack version {num} (expected {(ushort)4}); rebake the scene");
		}
		float3 origin = new float3(binaryReader.ReadSingle(), binaryReader.ReadSingle(), binaryReader.ReadSingle());
		float maxY = binaryReader.ReadSingle();
		float maxAgentRadius = binaryReader.ReadSingle();
		int num2 = binaryReader.ReadInt32();
		float fineSize = binaryReader.ReadSingle();
		ChunkNavConfig config = ChunkNavConfig.Create(origin, maxY, maxAgentRadius, fineSize);
		if (config.CoarseY != num2)
		{
			throw new InvalidDataException("Pack Y configuration mismatch");
		}
		float3 float5 = new float3(binaryReader.ReadSingle(), binaryReader.ReadSingle(), binaryReader.ReadSingle());
		float3 float6 = new float3(binaryReader.ReadSingle(), binaryReader.ReadSingle(), binaryReader.ReadSingle());
		if (!math.all(math.isfinite(float5)) || !math.all(math.isfinite(float6)) || math.any(float6 <= float5))
		{
			throw new InvalidDataException("Invalid pack bounds");
		}
		int num3 = binaryReader.ReadInt32();
		long num4 = binaryReader.ReadInt64();
		int num5 = binaryReader.ReadInt32();
		uint value = binaryReader.ReadUInt32();
		ChunkNavPackEntry[] array;
		checked
		{
			if (num3 <= 0 || num3 > 1048576 || num5 < 24 || num5 > 536870912 || 80 + 24L * unchecked((long)num3) + 4 > stream.Length)
			{
				throw new InvalidDataException("Invalid pack chunk count");
			}
			array = new ChunkNavPackEntry[num3];
		}
		long num6 = 80 + 24L * (long)num3;
		long num7 = num6 + 4;
		int2 int5 = new int2(int.MinValue, int.MinValue);
		for (int i = 0; i < num3; i++)
		{
			ChunkNavPackEntry chunkNavPackEntry = new ChunkNavPackEntry
			{
				Coord = new int2(binaryReader.ReadInt32(), binaryReader.ReadInt32()),
				Offset = binaryReader.ReadInt64(),
				Length = binaryReader.ReadInt32(),
				Checksum = binaryReader.ReadUInt32()
			};
			if (chunkNavPackEntry.Length < 56 || chunkNavPackEntry.Length > 67108864 || chunkNavPackEntry.Offset != num7 || chunkNavPackEntry.Offset > stream.Length - chunkNavPackEntry.Length)
			{
				throw new InvalidDataException("Invalid pack chunk range");
			}
			if (i > 0 && (chunkNavPackEntry.Coord.y < int5.y || (chunkNavPackEntry.Coord.y == int5.y && chunkNavPackEntry.Coord.x <= int5.x)))
			{
				throw new InvalidDataException("Pack entries are not uniquely sorted");
			}
			array[i] = chunkNavPackEntry;
			num7 = checked(chunkNavPackEntry.Offset + chunkNavPackEntry.Length);
			int5 = chunkNavPackEntry.Coord;
		}
		if (binaryReader.ReadUInt32() != Checksum(stream, num6))
		{
			throw new InvalidDataException("Pack header/index checksum mismatch");
		}
		if (num7 != num4 || num4 > stream.Length - num5 || num4 + num5 != stream.Length)
		{
			throw new InvalidDataException("Invalid portal graph range");
		}
		stream.Position = num4;
		ChunkPortalGraph portalGraph = ChunkPortalGraphSerializer.Deserialize(stream, num5, value);
		return new ChunkNavPackManifest
		{
			Config = config,
			BoundsMin = float5,
			BoundsMax = float6,
			Entries = array,
			PortalGraph = portalGraph
		};
	}

	public static ChunkNavData ReadChunk(string path, ChunkNavPackEntry entry)
	{
		using FileStream stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
		return ReadChunk(stream, entry);
	}

	public static ChunkNavData ReadChunk(Stream stream, ChunkNavPackEntry entry)
	{
		ValidateReadableStream(stream);
		if (entry.Length < 56 || entry.Length > 67108864 || entry.Offset < 0 || entry.Offset > stream.Length - entry.Length)
		{
			throw new InvalidDataException("Invalid pack chunk range");
		}
		stream.Position = entry.Offset;
		ChunkNavData chunkNavData = ChunkNavDataSerializer.Deserialize(stream, entry.Length, entry.Checksum);
		if (!math.all(chunkNavData.Coord == entry.Coord))
		{
			throw new InvalidDataException("Pack entry coordinate mismatch");
		}
		return chunkNavData;
	}

	public static ChunkNavPackEntry[] WriteTempPack(string path, ChunkNavConfig config, float3 boundsMin, float3 boundsMax, int chunkCount, Func<int, ChunkNavData> produceChunk, Func<string, float, bool> status = null, Action<string> diagnostics = null)
	{
		Stopwatch stopwatch = Stopwatch.StartNew();
		Dictionary<int2, ChunkNavData> dictionary = new Dictionary<int2, ChunkNavData>(chunkCount);
		ChunkNavPackEntry[] array = new ChunkNavPackEntry[chunkCount];
		long num = 80 + 24L * (long)chunkCount;
		using (FileStream fileStream = new FileStream(path, FileMode.CreateNew, FileAccess.ReadWrite, FileShare.None))
		{
			using BinaryWriter binaryWriter = new BinaryWriter(fileStream);
			WriteHeader(binaryWriter, config, boundsMin, boundsMax, chunkCount);
			fileStream.Position = num + 4;
			int2 int5 = new int2(int.MinValue, int.MinValue);
			for (int i = 0; i < chunkCount; i++)
			{
				ChunkNavData chunkNavData = produceChunk(i) ?? throw new InvalidDataException("Chunk producer returned null");
				chunkNavData.Validate();
				if (!SameConfig(config, chunkNavData.Config))
				{
					throw new InvalidDataException("Chunk config does not match pack config");
				}
				if (i > 0 && (chunkNavData.Coord.y < int5.y || (chunkNavData.Coord.y == int5.y && chunkNavData.Coord.x <= int5.x)))
				{
					throw new InvalidDataException("Produced chunks are not uniquely sorted");
				}
				dictionary.Add(chunkNavData.Coord, chunkNavData);
				byte[] array2 = ChunkNavDataSerializer.Serialize(chunkNavData);
				array[i] = new ChunkNavPackEntry
				{
					Coord = chunkNavData.Coord,
					Offset = fileStream.Position,
					Length = array2.Length,
					Checksum = ReadLittleEndianUInt32(array2, array2.Length - 4)
				};
				binaryWriter.Write(array2);
				int5 = chunkNavData.Coord;
			}
			fileStream.Position = 80L;
			ChunkNavPackEntry[] array3 = array;
			for (int j = 0; j < array3.Length; j++)
			{
				ChunkNavPackEntry chunkNavPackEntry = array3[j];
				binaryWriter.Write(chunkNavPackEntry.Coord.x);
				binaryWriter.Write(chunkNavPackEntry.Coord.y);
				binaryWriter.Write(chunkNavPackEntry.Offset);
				binaryWriter.Write(chunkNavPackEntry.Length);
				binaryWriter.Write(chunkNavPackEntry.Checksum);
			}
			binaryWriter.Flush();
		}
		_ = stopwatch.Elapsed.TotalMilliseconds;
		stopwatch.Restart();
		ChunkPortalGraph graph = ChunkPortalGraphBuilder.Build(dictionary, config, array, (int done, int total) => status != null && status($"构建 Portal 图: {done}/{total}", (float)done / (float)total), diagnostics);
		_ = stopwatch.Elapsed.TotalMilliseconds;
		stopwatch.Restart();
		byte[] array4 = ChunkPortalGraphSerializer.Serialize(graph);
		_ = stopwatch.Elapsed.TotalMilliseconds;
		stopwatch.Restart();
		using (FileStream fileStream2 = new FileStream(path, FileMode.Open, FileAccess.ReadWrite, FileShare.None))
		{
			using BinaryWriter binaryWriter2 = new BinaryWriter(fileStream2);
			long value = (fileStream2.Position = fileStream2.Length);
			binaryWriter2.Write(array4);
			fileStream2.Position = 64L;
			binaryWriter2.Write(value);
			binaryWriter2.Write(array4.Length);
			binaryWriter2.Write(ReadLittleEndianUInt32(array4, array4.Length - 4));
			binaryWriter2.Flush();
			fileStream2.Position = num;
			binaryWriter2.Write(Checksum(fileStream2, num));
			binaryWriter2.Flush();
			fileStream2.Flush(flushToDisk: true);
		}
		_ = stopwatch.Elapsed.TotalMilliseconds;
		return array;
	}

	private static void WriteHeader(BinaryWriter writer, ChunkNavConfig config, float3 boundsMin, float3 boundsMax, int chunkCount)
	{
		writer.Write(1263547219u);
		writer.Write((ushort)4);
		writer.Write((ushort)0);
		writer.Write(config.Origin.x);
		writer.Write(config.Origin.y);
		writer.Write(config.Origin.z);
		writer.Write(config.MaxY);
		writer.Write(config.MaxAgentRadius);
		writer.Write(config.CoarseY);
		writer.Write(config.FineSize);
		writer.Write(boundsMin.x);
		writer.Write(boundsMin.y);
		writer.Write(boundsMin.z);
		writer.Write(boundsMax.x);
		writer.Write(boundsMax.y);
		writer.Write(boundsMax.z);
		writer.Write(chunkCount);
		writer.Write(0L);
		writer.Write(0);
		writer.Write(0u);
	}

	private static void ValidateReadableStream(Stream stream)
	{
		if (stream == null)
		{
			throw new ArgumentNullException("stream");
		}
		if (!stream.CanRead || !stream.CanSeek)
		{
			throw new ArgumentException("Pack stream must be readable and seekable", "stream");
		}
	}

	private static uint Checksum(Stream stream, long length)
	{
		long position = stream.Position;
		stream.Position = 0L;
		uint num = 2166136261u;
		for (long num2 = 0L; num2 < length; num2++)
		{
			int num3 = stream.ReadByte();
			if (num3 < 0)
			{
				throw new EndOfStreamException();
			}
			num = (num ^ (byte)num3) * 16777619;
		}
		stream.Position = position;
		return num;
	}

	private static uint ReadLittleEndianUInt32(byte[] bytes, int offset)
	{
		return (uint)(bytes[offset] | (bytes[offset + 1] << 8) | (bytes[offset + 2] << 16) | (bytes[offset + 3] << 24));
	}

	private static bool SameConfig(ChunkNavConfig a, ChunkNavConfig b)
	{
		if (math.all(a.Origin == b.Origin) && a.MaxY == b.MaxY && a.MaxAgentRadius == b.MaxAgentRadius && a.CoarseY == b.CoarseY)
		{
			return a.FineSize == b.FineSize;
		}
		return false;
	}
}
