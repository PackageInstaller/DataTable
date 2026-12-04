using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using Cysharp.Threading.Tasks;
using HybridCLR;
using UnityEngine;

namespace IQIGame.Onigao.Framework;

public static class LoadHotDlls
{
	private const string MetadataBundlePath = "res/10_dlls/aotmetadata.ab";

	private static readonly Dictionary<string, (string FileHash, string ContentHash)> LoadedMetadataHashes = new Dictionary<string, (string, string)>();

	private static bool _metadataLoadAttempted;

	public static bool IsMetadataLoaded { get; private set; }

	public static void LoadMetadataForAOTAssemblies()
	{
		LoadMetadataForAOTAssemblies(usePersistent: true);
	}

	public static void LoadMetadataForAOTAssemblies(bool usePersistent)
	{
		if (IsMetadataLoaded)
		{
			return;
		}
		if (_metadataLoadAttempted)
		{
			throw new InvalidOperationException("AOT 元数据此前加载失败，必须退出后重启，不能重试部分已加载的状态。");
		}
		_metadataLoadAttempted = true;
		AssetBundle assetBundle = LoadABUtility.LoadFromFile("res/10_dlls/aotmetadata.ab", usePersistent);
		if (assetBundle == null)
		{
			throw new InvalidDataException(string.Format("AOT 元数据 AB 加载失败：{0}, usePersistent:{1}", "res/10_dlls/aotmetadata.ab", usePersistent));
		}
		try
		{
			string path = "Assets/Res/10_Dlls/AOTMetadata/AotGenericList.bytes";
			foreach (string item2 in ReadMetadataNames(ReadRequiredBytes(assetBundle, path)))
			{
				string text = "Assets/Res/10_Dlls/AOTMetadata/" + item2;
				byte[] array = ReadRequiredBytes(assetBundle, text);
				string item = ComputeMetadataHash(array);
				LoadImageErrorCode loadImageErrorCode = RuntimeApi.LoadMetadataForAOTAssembly(array, HomologousImageMode.SuperSet);
				if (loadImageErrorCode != LoadImageErrorCode.OK)
				{
					throw new InvalidOperationException($"补充 AOT 元数据失败：{item2}, result:{loadImageErrorCode}。必须退出后重启。");
				}
				LoadedMetadataHashes.Add(text, (ComputeHash(array), item));
			}
			IsMetadataLoaded = true;
		}
		finally
		{
			assetBundle.Unload(unloadAllLoadedObjects: true);
		}
	}

	public static bool RequiresRestartAfterPatch()
	{
		if (_metadataLoadAttempted && !IsMetadataLoaded)
		{
			throw new InvalidOperationException("AOT 元数据未完整加载，不能继续进入游戏。");
		}
		return HasLoadedMetadataChanged();
	}

	private static bool HasLoadedMetadataChanged()
	{
		if (LoadedMetadataHashes.Count == 0)
		{
			return false;
		}
		AssetBundle assetBundle = LoadABUtility.LoadFromFile("res/10_dlls/aotmetadata.ab");
		if (assetBundle == null)
		{
			throw new InvalidDataException("安装后的 AOT 元数据 AB 无法加载：res/10_dlls/aotmetadata.ab");
		}
		try
		{
			string path = "Assets/Res/10_Dlls/AOTMetadata/AotGenericList.bytes";
			List<string> list = ReadMetadataNames(ReadRequiredBytes(assetBundle, path));
			bool result = list.Count != LoadedMetadataHashes.Count;
			foreach (string item in list)
			{
				string text = "Assets/Res/10_Dlls/AOTMetadata/" + item;
				byte[] bytes = ReadRequiredBytes(assetBundle, text);
				bool flag = LoadedMetadataHashes.TryGetValue(text, out (string, string) value);
				if (!flag || !(ComputeHash(bytes) == value.Item1))
				{
					string text2 = ComputeMetadataHash(bytes);
					if (!flag || text2 != value.Item2)
					{
						LogGame.LogWarning("AOT 元数据内容发生变化，需要重启：" + text);
						result = true;
					}
				}
			}
			if (list.Count != LoadedMetadataHashes.Count)
			{
				LogGame.LogWarning("AOT 元数据程序集集合发生变化，需要重启。");
			}
			return result;
		}
		finally
		{
			assetBundle.Unload(unloadAllLoadedObjects: true);
		}
	}

	private static List<string> ReadMetadataNames(byte[] bytes)
	{
		List<string> list = new List<string>();
		HashSet<string> hashSet = new HashSet<string>(StringComparer.Ordinal);
		using MemoryStream memoryStream = new MemoryStream(bytes);
		using BinaryReader binaryReader = new BinaryReader(memoryStream);
		int num = binaryReader.ReadInt32();
		if (num <= 0 || num > bytes.Length)
		{
			throw new InvalidDataException("AOT 元数据清单为空或数量无效。");
		}
		for (int i = 0; i < num; i++)
		{
			string text = binaryReader.ReadString();
			if (string.IsNullOrEmpty(text) || !hashSet.Add(text))
			{
				throw new InvalidDataException("AOT 元数据清单包含空名或重复项：" + text);
			}
			list.Add(text);
		}
		if (memoryStream.Position != memoryStream.Length)
		{
			throw new InvalidDataException("AOT 元数据清单包含多余数据。");
		}
		return list;
	}

	private static byte[] ReadRequiredBytes(AssetBundle bundle, string path)
	{
		TextAsset textAsset = bundle.LoadAsset<TextAsset>(path);
		if (textAsset == null || textAsset.bytes == null || textAsset.bytes.Length == 0)
		{
			throw new InvalidDataException("启动资源缺失或为空：" + path);
		}
		return textAsset.bytes;
	}

	private static string ComputeMetadataHash(byte[] bytes)
	{
		byte[] bytes2 = (byte[])bytes.Clone();
		using (MemoryStream input = new MemoryStream(bytes))
		{
			using BinaryReader reader = new BinaryReader(input);
			if (ReadUInt16(reader, 0) != 23117)
			{
				throw new InvalidDataException("AOT 元数据不是有效 PE 文件。");
			}
			int num = ReadOffset(reader, 60);
			if (ReadUInt32(reader, num) != 17744)
			{
				throw new InvalidDataException("AOT 元数据 PE 签名无效。");
			}
			int count = ReadUInt16(reader, num + 6);
			int num2 = ReadUInt16(reader, num + 20);
			int num3 = checked(num + 24);
			int num4 = ReadUInt16(reader, num3) switch
			{
				523 => 112, 
				267 => 96, 
				_ => 0, 
			};
			if (num4 == 0 || num2 < num4 + 120 || ReadUInt32(reader, num3 + num4 - 4) < 15)
			{
				throw new InvalidDataException("AOT 元数据缺少 CLI 数据目录。");
			}
			int sections = checked(num3 + num2);
			int num5 = RvaToOffset(reader, ReadUInt32(reader, num3 + num4 + 112), sections, count);
			int num6 = RvaToOffset(reader, ReadUInt32(reader, num5 + 8), sections, count);
			int num7 = ReadOffset(reader, num5 + 12);
			CheckRange(bytes.Length, num6, num7);
			if (ReadUInt32(reader, num6) != 1112167234)
			{
				throw new InvalidDataException("AOT 元数据 CLI 签名无效。");
			}
			int num8 = ReadOffset(reader, num6 + 12);
			int num9 = checked(num6 + ((16 + num8 + 3) & -4));
			int num10 = ReadUInt16(reader, num9 + 2);
			num9 = checked(num9 + 4);
			for (int i = 0; i < num10; i++)
			{
				int num11 = ReadOffset(reader, num9);
				int size = ReadOffset(reader, num9 + 4);
				num9 = checked(num9 + 8);
				int num12 = num9;
				for (; num9 < num6 + num7 && bytes[num9] != 0; num9++)
				{
				}
				if (num9 >= num6 + num7)
				{
					throw new InvalidDataException("AOT 元数据流名称未结束。");
				}
				string text = Encoding.ASCII.GetString(bytes, num12, num9 - num12);
				checked
				{
					num9 = (num9 + 4) & -4;
					CheckRange(num7, num11, size);
					if (text == "#GUID")
					{
						ClearRange(bytes2, num6 + num11, size);
					}
				}
			}
			ClearRange(bytes2, num + 8, 4);
			ClearRange(bytes2, num3 + 64, 4);
			int num13 = num3 + num4 + 48;
			uint rva = ReadUInt32(reader, num13);
			int num14 = ReadOffset(reader, num13 + 4);
			if (num14 != 0)
			{
				if (num14 % 28 != 0)
				{
					throw new InvalidDataException("AOT 元数据调试目录长度无效。");
				}
				int num15 = RvaToOffset(reader, rva, sections, count);
				CheckRange(bytes.Length, num15, num14);
				for (int j = num15; j < num15 + num14; j += 28)
				{
					ClearRange(bytes2, ReadOffset(reader, j + 24), ReadOffset(reader, j + 16));
				}
				ClearRange(bytes2, num15, num14);
			}
			ClearRange(bytes2, num13, 8);
		}
		return ComputeHash(bytes2);
	}

	private static string ComputeHash(byte[] bytes)
	{
		using SHA256 sHA = SHA256.Create();
		return Convert.ToBase64String(sHA.ComputeHash(bytes));
	}

	private static int RvaToOffset(BinaryReader reader, uint rva, int sections, int count)
	{
		for (int i = 0; i < count; i++)
		{
			int num = checked(sections + i * 40);
			uint num2 = ReadUInt32(reader, num + 12);
			uint num3 = ReadUInt32(reader, num + 16);
			if (rva >= num2 && (ulong)((long)rva - (long)num2) < (ulong)num3)
			{
				return checked(ReadOffset(reader, num + 20) + (int)(rva - num2));
			}
		}
		throw new InvalidDataException($"AOT 元数据 RVA 无对应文件区段：{rva}");
	}

	private static uint ReadUInt32(BinaryReader reader, int offset)
	{
		CheckRange(checked((int)reader.BaseStream.Length), offset, 4);
		reader.BaseStream.Position = offset;
		return reader.ReadUInt32();
	}

	private static int ReadUInt16(BinaryReader reader, int offset)
	{
		CheckRange(checked((int)reader.BaseStream.Length), offset, 2);
		reader.BaseStream.Position = offset;
		return reader.ReadUInt16();
	}

	private static int ReadOffset(BinaryReader reader, int offset)
	{
		return checked((int)ReadUInt32(reader, offset));
	}

	private static void CheckRange(int length, int offset, int size)
	{
		if (offset < 0 || size < 0 || offset > length - size)
		{
			throw new InvalidDataException("AOT 元数据文件范围无效。");
		}
	}

	private static void ClearRange(byte[] bytes, int offset, int size)
	{
		CheckRange(bytes.Length, offset, size);
		Array.Clear(bytes, offset, size);
	}

	public static async UniTask<Assembly> LoadHotUpdateAssembly(ResLoader resloader, string fileName, bool loadPdb)
	{
		string assetName = "Res/10_Dlls/" + fileName;
		TextAsset textAsset = await resloader.LoadABAssetAwait<TextAsset>(assetName);
		if (textAsset == null)
		{
			Debug.LogError("Load " + fileName + " Failed");
			return null;
		}
		byte[] assemblyData = textAsset.bytes;
		if (!loadPdb)
		{
			return Assembly.Load(assemblyData);
		}
		string text = Path.ChangeExtension(Path.GetFileNameWithoutExtension(fileName), ".pdb.bytes");
		string pdbPath = "Res/10_Dlls/" + text;
		TextAsset textAsset2 = await resloader.LoadABAssetAwait<TextAsset>(pdbPath);
		byte[] array = ((textAsset2 == null) ? null : textAsset2.bytes);
		if (array == null || array.Length == 0)
		{
			throw new InvalidOperationException("Load " + fileName + " PDB failed: " + pdbPath + " is missing or empty.");
		}
		return Assembly.Load(assemblyData, array);
	}
}
