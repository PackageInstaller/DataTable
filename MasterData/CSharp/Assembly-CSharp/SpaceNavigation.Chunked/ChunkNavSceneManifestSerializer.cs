using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace SpaceNavigation.Chunked;

public static class ChunkNavSceneManifestSerializer
{
	private const uint Magic = 1297101651u;

	private const ushort Version = 1;

	private const int MaxPackCount = 1024;

	private const int MaxNameBytes = 512;

	private const int MaxSerializedBytes = 528400;

	public static void WriteAtomic(string path, IReadOnlyList<string> packFiles)
	{
		if (string.IsNullOrEmpty(path) || packFiles == null || packFiles.Count > 1024)
		{
			throw new ArgumentException("Invalid Chunk scene manifest");
		}
		List<string> list = new List<string>(packFiles);
		list.Sort(StringComparer.Ordinal);
		for (int i = 0; i < list.Count; i++)
		{
			ValidateName(list.get_Item(i));
			if (i > 0 && list.get_Item(i) == list.get_Item(i - 1))
			{
				throw new InvalidDataException("Duplicate Chunk pack name");
			}
		}
		using MemoryStream memoryStream = new MemoryStream();
		using (BinaryWriter binaryWriter = new BinaryWriter(memoryStream, Encoding.UTF8, leaveOpen: true))
		{
			binaryWriter.Write(1297101651u);
			binaryWriter.Write((ushort)1);
			binaryWriter.Write((ushort)0);
			binaryWriter.Write(list.Count);
			foreach (string item in list)
			{
				byte[] bytes = Encoding.UTF8.GetBytes(item);
				if (bytes.Length > 512)
				{
					throw new InvalidDataException("Chunk pack name is too long");
				}
				binaryWriter.Write(bytes.Length);
				binaryWriter.Write(bytes);
			}
			binaryWriter.Flush();
			binaryWriter.Write(Checksum(memoryStream.GetBuffer(), checked((int)memoryStream.Length)));
		}
		string directoryName = Path.GetDirectoryName(path);
		if (!string.IsNullOrEmpty(directoryName))
		{
			Directory.CreateDirectory(directoryName);
		}
		string text = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
		try
		{
			File.WriteAllBytes(text, memoryStream.ToArray());
			Read(text);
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

	public static string[] Read(string path)
	{
		long length = new FileInfo(path).Length;
		if (length < 16 || length > 528400)
		{
			throw new InvalidDataException("Invalid Chunk scene manifest length");
		}
		byte[] array = File.ReadAllBytes(path);
		if (array.Length < 16 || ReadUInt32(array, array.Length - 4) != Checksum(array, array.Length - 4))
		{
			throw new InvalidDataException("Invalid Chunk scene manifest checksum");
		}
		using MemoryStream memoryStream = new MemoryStream(array, writable: false);
		using BinaryReader binaryReader = new BinaryReader(memoryStream, Encoding.UTF8);
		if (binaryReader.ReadUInt32() != 1297101651 || binaryReader.ReadUInt16() != 1 || binaryReader.ReadUInt16() != 0)
		{
			throw new NotSupportedException("Unsupported Chunk scene manifest; rebake the scene");
		}
		int num = binaryReader.ReadInt32();
		if (num < 0 || num > 1024)
		{
			throw new InvalidDataException("Invalid Chunk pack count");
		}
		string[] array2 = new string[num];
		for (int i = 0; i < num; i++)
		{
			int num2 = binaryReader.ReadInt32();
			if (num2 <= 0 || num2 > 512 || num2 > memoryStream.Length - memoryStream.Position - 4)
			{
				throw new InvalidDataException("Invalid Chunk pack name length");
			}
			array2[i] = Encoding.UTF8.GetString(binaryReader.ReadBytes(num2));
			ValidateName(array2[i]);
			if (i > 0 && string.CompareOrdinal(array2[i - 1], array2[i]) >= 0)
			{
				throw new InvalidDataException("Chunk pack names are not uniquely sorted");
			}
		}
		if (memoryStream.Position != memoryStream.Length - 4)
		{
			throw new InvalidDataException("Chunk scene manifest has trailing data");
		}
		return array2;
	}

	private static void ValidateName(string name)
	{
		if (string.IsNullOrEmpty(name) || name.Length > 512 || Path.GetFileName(name) != name || !name.StartsWith("SpaceChunkPack_", StringComparison.Ordinal) || !name.EndsWith(".bytes", StringComparison.Ordinal))
		{
			throw new InvalidDataException("Invalid Chunk pack file name");
		}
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

	private static uint ReadUInt32(byte[] bytes, int offset)
	{
		return (uint)(bytes[offset] | (bytes[offset + 1] << 8) | (bytes[offset + 2] << 16) | (bytes[offset + 3] << 24));
	}
}
