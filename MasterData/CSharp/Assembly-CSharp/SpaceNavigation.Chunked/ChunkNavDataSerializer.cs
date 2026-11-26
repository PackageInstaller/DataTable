using System;
using System.Buffers;
using System.IO;
using System.Text;
using Unity.Mathematics;

namespace SpaceNavigation.Chunked;

public static class ChunkNavDataSerializer
{
	private const uint Magic = 1262695251u;

	private const ushort Version = 4;

	public const int MinSerializedBytes = 56;

	public const int MaxSerializedBytes = 67108864;

	private static bool StoresClearance(ChunkNavConfig config)
	{
		return config.MaxAgentRadius > 0.01f;
	}

	public static void WriteAtomic(string path, ChunkNavData data)
	{
		if (string.IsNullOrEmpty(path))
		{
			throw new ArgumentException("Output path is empty", "path");
		}
		data.Validate();
		byte[] bytes = Serialize(data);
		string directoryName = Path.GetDirectoryName(path);
		if (!string.IsNullOrEmpty(directoryName))
		{
			Directory.CreateDirectory(directoryName);
		}
		string text = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
		try
		{
			File.WriteAllBytes(text, bytes);
			ChunkNavData b = Read(text);
			if (!Equivalent(data, b))
			{
				throw new InvalidDataException("Chunk read-back validation failed");
			}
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

	public static ChunkNavData Read(string path)
	{
		long length = new FileInfo(path).Length;
		if (length < 56 || length > 67108864)
		{
			throw new InvalidDataException("Invalid chunk file length");
		}
		return Deserialize(File.ReadAllBytes(path));
	}

	public static byte[] Serialize(ChunkNavData data)
	{
		data.Validate();
		bool flag = StoresClearance(data.Config);
		long serializedBytes = GetSerializedBytes(data.FreeMasks.Length, data.Occupancy.Length, flag);
		if (serializedBytes > 67108864)
		{
			throw new InvalidDataException("Chunk file exceeds configured limit");
		}
		using MemoryStream memoryStream = new MemoryStream((int)serializedBytes);
		using (BinaryWriter binaryWriter = new BinaryWriter(memoryStream, Encoding.UTF8, leaveOpen: true))
		{
			binaryWriter.Write(1262695251u);
			binaryWriter.Write((ushort)4);
			binaryWriter.Write((ushort)0);
			binaryWriter.Write(data.Config.Origin.x);
			binaryWriter.Write(data.Config.Origin.y);
			binaryWriter.Write(data.Config.Origin.z);
			binaryWriter.Write(data.Config.MaxY);
			binaryWriter.Write(data.Config.MaxAgentRadius);
			binaryWriter.Write(data.Config.CoarseY);
			binaryWriter.Write(data.Config.FineSize);
			binaryWriter.Write(data.Coord.x);
			binaryWriter.Write(data.Coord.y);
			binaryWriter.Write(data.FreeMasks.Length);
			binaryWriter.Write(data.Occupancy.Length);
			ulong[] freeMasks = data.FreeMasks;
			foreach (ulong value in freeMasks)
			{
				binaryWriter.Write(value);
			}
			freeMasks = data.RefinedMasks;
			foreach (ulong value2 in freeMasks)
			{
				binaryWriter.Write(value2);
			}
			uint[] refinedPrefixes = data.RefinedPrefixes;
			foreach (uint value3 in refinedPrefixes)
			{
				binaryWriter.Write(value3);
			}
			freeMasks = data.Occupancy;
			foreach (ulong value4 in freeMasks)
			{
				binaryWriter.Write(value4);
			}
			if (flag)
			{
				binaryWriter.Write(data.Clearances);
			}
			else
			{
				ValidatePointAgentClearances(data);
			}
			binaryWriter.Flush();
			binaryWriter.Write(Checksum(memoryStream.GetBuffer(), checked((int)memoryStream.Length)));
		}
		return memoryStream.ToArray();
	}

	public static ChunkNavData Deserialize(byte[] bytes)
	{
		if (bytes == null)
		{
			throw new ArgumentNullException("bytes");
		}
		using MemoryStream stream = new MemoryStream(bytes, writable: false);
		return Deserialize(stream, bytes.Length);
	}

	public static ChunkNavData Deserialize(Stream stream, int length, uint? expectedChecksum = null)
	{
		if (stream == null)
		{
			throw new ArgumentNullException("stream");
		}
		if (!stream.CanRead || !stream.CanSeek)
		{
			throw new ArgumentException("Stream must be readable and seekable");
		}
		if (length < 56 || length > 67108864 || stream.Position < 0 || stream.Position > stream.Length - length)
		{
			throw new InvalidDataException("Invalid chunk file length");
		}
		long position = stream.Position;
		int num = length - 4;
		stream.Position = position + num;
		uint num2;
		using (BinaryReader binaryReader = new BinaryReader(stream, Encoding.UTF8, leaveOpen: true))
		{
			num2 = binaryReader.ReadUInt32();
		}
		if ((expectedChecksum.HasValue && num2 != expectedChecksum.Value) || num2 != Checksum(stream, position, num))
		{
			throw new InvalidDataException("Chunk checksum mismatch");
		}
		stream.Position = position;
		using BinaryReader binaryReader2 = new BinaryReader(stream, Encoding.UTF8, leaveOpen: true);
		if (binaryReader2.ReadUInt32() != 1262695251)
		{
			throw new NotSupportedException("Unsupported SpaceChunk data; rebake the scene");
		}
		ushort num3 = binaryReader2.ReadUInt16();
		if (num3 != 4 || binaryReader2.ReadUInt16() != 0)
		{
			throw new NotSupportedException($"Unsupported SpaceChunk data version {num3} (expected {(ushort)4}); rebake the scene");
		}
		float3 origin = new float3(binaryReader2.ReadSingle(), binaryReader2.ReadSingle(), binaryReader2.ReadSingle());
		float maxY = binaryReader2.ReadSingle();
		float maxAgentRadius = binaryReader2.ReadSingle();
		int num4 = binaryReader2.ReadInt32();
		float fineSize = binaryReader2.ReadSingle();
		ChunkNavConfig config = ChunkNavConfig.Create(origin, maxY, maxAgentRadius, fineSize);
		if (config.CoarseY != num4)
		{
			throw new InvalidDataException("Chunk Y configuration mismatch");
		}
		int2 coord = new int2(binaryReader2.ReadInt32(), binaryReader2.ReadInt32());
		int num5 = binaryReader2.ReadInt32();
		int num6 = binaryReader2.ReadInt32();
		if (num5 != config.MaskWordCount || num6 < 0)
		{
			throw new InvalidDataException("Invalid chunk section count");
		}
		bool flag = StoresClearance(config);
		if (GetSerializedBytes(num5, num6, flag) != length)
		{
			throw new InvalidDataException("Chunk section lengths do not match file size");
		}
		ulong[] freeMasks = ReadUlongs(binaryReader2, num5);
		ulong[] refinedMasks = ReadUlongs(binaryReader2, num5);
		uint[] refinedPrefixes = ReadUInts(binaryReader2, num5 + 1);
		ulong[] occupancy = ReadUlongs(binaryReader2, num6);
		byte[] clearances = (flag ? binaryReader2.ReadBytes(checked(num6 * 64)) : Array.Empty<byte>());
		ChunkNavData chunkNavData = new ChunkNavData
		{
			Config = config,
			Coord = coord,
			FreeMasks = freeMasks,
			RefinedMasks = refinedMasks,
			RefinedPrefixes = refinedPrefixes,
			Occupancy = occupancy,
			Clearances = clearances
		};
		if (stream.Position != position + num)
		{
			throw new InvalidDataException("Unexpected chunk payload data");
		}
		stream.Position = position + length;
		chunkNavData.Validate();
		return chunkNavData;
	}

	private static long GetSerializedBytes(int wordCount, int occupancyCount, bool storeClearance)
	{
		if (wordCount < 0 || occupancyCount < 0)
		{
			throw new InvalidDataException("Invalid chunk section count");
		}
		int num = (storeClearance ? 64 : 0);
		checked
		{
			return 52 + unchecked((long)wordCount) * 8L * 2 + (unchecked((long)wordCount) + 1L) * 4 + occupancyCount * (8L + unchecked((long)num)) + 4;
		}
	}

	private static void ValidatePointAgentClearances(ChunkNavData data)
	{
		if (data.Clearances.Length == 0)
		{
			return;
		}
		for (int i = 0; i < data.Occupancy.Length; i++)
		{
			ulong num = data.Occupancy[i];
			int num2 = i * 64;
			for (int j = 0; j < 64; j++)
			{
				byte b = (byte)(((num & (ulong)(1L << j)) == 0L) ? byte.MaxValue : 0);
				if (data.Clearances[num2 + j] != b)
				{
					throw new InvalidDataException("Point-agent chunk clearances must be binary; rebake with a real radius");
				}
			}
		}
	}

	private static ulong[] ReadUlongs(BinaryReader reader, int count)
	{
		ulong[] array = new ulong[count];
		for (int i = 0; i < count; i++)
		{
			array[i] = reader.ReadUInt64();
		}
		return array;
	}

	private static uint[] ReadUInts(BinaryReader reader, int count)
	{
		uint[] array = new uint[count];
		for (int i = 0; i < count; i++)
		{
			array[i] = reader.ReadUInt32();
		}
		return array;
	}

	private static uint Checksum(byte[] bytes, int length)
	{
		uint num = 2166136261u;
		for (int i = 0; i < length; i++)
		{
			num = (num ^ bytes[i]) * 16777619;
		}
		return num;
	}

	private static uint Checksum(Stream stream, long offset, int length)
	{
		uint num = 2166136261u;
		byte[] array = ArrayPool<byte>.Shared.Rent(Math.Min(8192, Math.Max(1, length)));
		try
		{
			stream.Position = offset;
			int num2 = length;
			while (num2 > 0)
			{
				int num3 = stream.Read(array, 0, Math.Min(array.Length, num2));
				if (num3 == 0)
				{
					throw new EndOfStreamException();
				}
				for (int i = 0; i < num3; i++)
				{
					num = (num ^ array[i]) * 16777619;
				}
				num2 -= num3;
			}
			return num;
		}
		finally
		{
			ArrayPool<byte>.Shared.Return(array);
		}
	}

	private static bool Equivalent(ChunkNavData a, ChunkNavData b)
	{
		if (math.all(a.Config.Origin == b.Config.Origin) && a.Config.MaxY == b.Config.MaxY && a.Config.MaxAgentRadius == b.Config.MaxAgentRadius && a.Config.FineSize == b.Config.FineSize && a.Config.CoarseY == b.Config.CoarseY && math.all(a.Coord == b.Coord) && Equal(a.FreeMasks, b.FreeMasks) && Equal(a.RefinedMasks, b.RefinedMasks) && Equal(a.RefinedPrefixes, b.RefinedPrefixes) && Equal(a.Occupancy, b.Occupancy))
		{
			if (StoresClearance(a.Config))
			{
				return Equal(a.Clearances, b.Clearances);
			}
			return true;
		}
		return false;
	}

	private static bool Equal<T>(T[] a, T[] b) where T : IEquatable<T>
	{
		if (a.Length != b.Length)
		{
			return false;
		}
		for (int i = 0; i < a.Length; i++)
		{
			ref readonly T reference = ref a[i];
			T other = b[i];
			if (!reference.Equals(other))
			{
				return false;
			}
		}
		return true;
	}
}
