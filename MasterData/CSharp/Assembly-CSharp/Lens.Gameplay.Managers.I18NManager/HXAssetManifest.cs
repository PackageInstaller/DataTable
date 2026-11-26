using System;
using System.Collections.Generic;
using Lens.Gameplay.Utility;
using UnityEngine;

namespace Lens.Gameplay.Managers.I18NManager;

[Serializable]
public class HXAssetManifest
{
	[Serializable]
	private class ImageAtlasPair
	{
		public string key;

		public string value;
	}

	[Serializable]
	private class AssetMapPair
	{
		public string key;

		public EHXFolder value;
	}

	public enum EHXFolder : byte
	{
		ArtsHX = 1,
		ResourcesAssetsHX,
		ResourcesLangHX
	}

	private const int DefaultBufferSize = 10485760;

	private const int MaxBufferSize = 104857600;

	public string Version = "1.0";

	public Dictionary<string, EHXFolder> AssetMap = new Dictionary<string, EHXFolder>();

	public Dictionary<string, string> ImageAtlasMap = new Dictionary<string, string>();

	[SerializeField]
	private List<ImageAtlasPair> ImageAtlasPairs = new List<ImageAtlasPair>();

	[SerializeField]
	private List<AssetMapPair> AssetMapPairs;

	private void SerializeDictionary()
	{
		ImageAtlasPairs.Clear();
		foreach (KeyValuePair<string, string> item in ImageAtlasMap)
		{
			ImageAtlasPairs.Add(new ImageAtlasPair
			{
				key = item.Key,
				value = item.Value
			});
		}
		if (AssetMapPairs == null)
		{
			AssetMapPairs = new List<AssetMapPair>();
		}
		AssetMapPairs.Clear();
		foreach (KeyValuePair<string, EHXFolder> item2 in AssetMap)
		{
			AssetMapPairs.Add(new AssetMapPair
			{
				key = item2.Key,
				value = item2.Value
			});
		}
	}

	private void UpdateImageAtlasMap()
	{
		ImageAtlasMap.Clear();
		foreach (ImageAtlasPair imageAtlasPair in ImageAtlasPairs)
		{
			ImageAtlasMap.set_Item(imageAtlasPair.key, imageAtlasPair.value);
		}
	}

	private int EstimateBufferSize()
	{
		int num = 0;
		num += Version.Length * 2 + 4;
		num += 4;
		if (AssetMap != null)
		{
			foreach (KeyValuePair<string, EHXFolder> item in AssetMap)
			{
				num += item.Key.Length * 2 + 4;
				num++;
			}
		}
		num += 4;
		if (ImageAtlasMap != null)
		{
			foreach (KeyValuePair<string, string> item2 in ImageAtlasMap)
			{
				num += item2.Key.Length * 2 + 4;
				num += item2.Value.Length * 2 + 4;
			}
		}
		return Math.Min(num, 104857600);
	}

	public BufferWriter SerializeToBufferWriter()
	{
		SerializeDictionary();
		int val = EstimateBufferSize();
		BufferWriter bufferWriter = new BufferWriter(Math.Max(10485760, val));
		bufferWriter.WriteUTF8(Version);
		bufferWriter.WriteInt32(AssetMap.Count);
		foreach (KeyValuePair<string, EHXFolder> item in AssetMap)
		{
			bufferWriter.WriteUTF8(item.Key);
			bufferWriter.WriteByte((byte)item.Value);
		}
		bufferWriter.WriteInt32(ImageAtlasMap.Count);
		foreach (KeyValuePair<string, string> item2 in ImageAtlasMap)
		{
			bufferWriter.WriteUTF8(item2.Key);
			bufferWriter.WriteUTF8(item2.Value);
		}
		return bufferWriter;
	}

	public static HXAssetManifest DeserializeFromBinary(byte[] binaryData)
	{
		HXAssetManifest hXAssetManifest = new HXAssetManifest();
		BufferReader bufferReader = new BufferReader(binaryData);
		hXAssetManifest.Version = bufferReader.ReadUTF8();
		int num = bufferReader.ReadInt32();
		for (int i = 0; i < num; i++)
		{
			string key = bufferReader.ReadUTF8();
			byte value = bufferReader.ReadByte();
			hXAssetManifest.AssetMap.set_Item(key, (EHXFolder)value);
		}
		int num2 = bufferReader.ReadInt32();
		for (int j = 0; j < num2; j++)
		{
			string key2 = bufferReader.ReadUTF8();
			string value2 = bufferReader.ReadUTF8();
			hXAssetManifest.ImageAtlasMap.set_Item(key2, value2);
		}
		return hXAssetManifest;
	}
}
