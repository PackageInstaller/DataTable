using System;
using System.Collections.Generic;
using Lens.Gameplay.Utility;
using UnityEngine;

namespace Lens.Gameplay.Managers.I18NManager;

[Serializable]
public class LangAssetManifest
{
	[Serializable]
	private class ImageAtlasPair
	{
		public string key;

		public string value;
	}

	private const int DefaultBufferSize = 10485760;

	private const int MaxBufferSize = 104857600;

	public string Version = "1.0";

	public string[] AssetList;

	[SerializeField]
	private List<ImageAtlasPair> ImageAtlasPairs = new List<ImageAtlasPair>();

	public Dictionary<string, string> ImageAtlasMap = new Dictionary<string, string>();

	private void UpdateImageAtlasPairs()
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
		if (AssetList != null)
		{
			string[] assetList = AssetList;
			foreach (string text in assetList)
			{
				num += text.Length * 2 + 4;
			}
		}
		num += 4;
		if (ImageAtlasMap != null)
		{
			foreach (KeyValuePair<string, string> item in ImageAtlasMap)
			{
				num += item.Key.Length * 2 + 4;
				num += item.Value.Length * 2 + 4;
			}
		}
		return Math.Min(num, 104857600);
	}

	public BufferWriter SerializeToBufferWriter()
	{
		UpdateImageAtlasPairs();
		int val = EstimateBufferSize();
		BufferWriter bufferWriter = new BufferWriter(Math.Max(10485760, val));
		bufferWriter.WriteUTF8(Version);
		bufferWriter.WriteUTF8Array(AssetList);
		bufferWriter.WriteInt32(ImageAtlasMap.Count);
		foreach (KeyValuePair<string, string> item in ImageAtlasMap)
		{
			bufferWriter.WriteUTF8(item.Key);
			bufferWriter.WriteUTF8(item.Value);
		}
		return bufferWriter;
	}

	public static LangAssetManifest DeserializeFromBinary(byte[] binaryData)
	{
		LangAssetManifest langAssetManifest = new LangAssetManifest();
		BufferReader bufferReader = new BufferReader(binaryData);
		langAssetManifest.Version = bufferReader.ReadUTF8();
		langAssetManifest.AssetList = bufferReader.ReadUTF8Array();
		int num = bufferReader.ReadInt32();
		for (int i = 0; i < num; i++)
		{
			string key = bufferReader.ReadUTF8();
			string value = bufferReader.ReadUTF8();
			langAssetManifest.ImageAtlasMap.set_Item(key, value);
		}
		return langAssetManifest;
	}
}
