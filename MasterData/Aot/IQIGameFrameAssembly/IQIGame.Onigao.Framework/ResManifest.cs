using System;
using System.Collections.Generic;
using System.IO;

namespace IQIGame.Onigao.Framework;

public class ResManifest
{
	public struct ResBundleData
	{
		public int[] assets;

		public int[] deps;
	}

	private readonly Dictionary<string, int> a2bMap = new Dictionary<string, int>();

	private readonly Dictionary<string, ResBundleData> bMap = new Dictionary<string, ResBundleData>();

	public string[] allAssets { get; private set; }

	public string[] allBundles { get; private set; }

	public int version { get; private set; }

	public string GetBundleName(string assetPath)
	{
		return allBundles[a2bMap[assetPath]];
	}

	public bool ContainsBundle(string bundle)
	{
		return bMap.ContainsKey(bundle);
	}

	public bool ContainsAsset(string assetPath)
	{
		return a2bMap.ContainsKey(assetPath);
	}

	public void GetBundleDependences(string bundleName, List<string> depsList)
	{
		if (bMap.TryGetValue(bundleName, out var value))
		{
			for (int i = 0; i < value.deps.Length; i++)
			{
				int num = value.deps[i];
				depsList.Add(allBundles[num]);
			}
		}
	}

	public string[] GetBundleAssets(string bundleName)
	{
		return Array.ConvertAll(bMap[bundleName].assets, (int input) => allAssets[input]);
	}

	private void ResetData()
	{
		a2bMap.Clear();
		bMap.Clear();
		allAssets = null;
		allBundles = null;
		version = 0;
	}

	public void Load(BinaryReader br)
	{
		ResetData();
		char[] array = br.ReadChars(3);
		if (array[0] != 'A' || array[1] != 'B' || array[2] != 'D')
		{
			return;
		}
		version = br.ReadInt32();
		int num = br.ReadInt32();
		allAssets = new string[num];
		for (int i = 0; i < num; i++)
		{
			allAssets[i] = br.ReadString();
		}
		int num2 = br.ReadInt32();
		allBundles = new string[num2];
		for (int j = 0; j < num2; j++)
		{
			allBundles[j] = br.ReadString();
			ResBundleData value = default;
			int num3 = br.ReadInt32();
			value.assets = new int[num3];
			for (int k = 0; k < num3; k++)
			{
				int num4 = br.ReadInt32();
				value.assets[k] = num4;
				string key = allAssets[num4];
				if (!a2bMap.ContainsKey(key))
				{
					a2bMap.Add(key, j);
				}
			}
			int num5 = br.ReadInt32();
			value.deps = new int[num5];
			for (int l = 0; l < num5; l++)
			{
				int num6 = br.ReadInt32();
				value.deps[l] = num6;
			}
			bMap[allBundles[j]] = value;
		}
	}
}
