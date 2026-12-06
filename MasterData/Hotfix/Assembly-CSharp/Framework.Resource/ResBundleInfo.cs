using System;
using System.Collections.Generic;

namespace Framework.Resource;

[Serializable]
public class ResBundleInfo
{
	public string version;

	public string gameVer;

	public ResBundle[] main;

	public ResBundle[] video;

	public ResBundle[] audio;

	public ResBundle[] data;

	public ResBundle[] dhao;

	public CombineResBundleInfo combineRes;

	public string Uri { get; set; }

	public ResBundle[][] totalBundle => new ResBundle[5][] { main, video, audio, data, dhao };

	public List<ResBundle> ResBundleList
	{
		get
		{
			List<ResBundle> list = new List<ResBundle>();
			for (int i = 0; i < totalBundle.Length; i++)
			{
				list.AddRange(totalBundle[i]);
			}
			return list;
		}
	}

	public Dictionary<string, ResBundle> ResBundleDic
	{
		get
		{
			Dictionary<string, ResBundle> dictionary = new Dictionary<string, ResBundle>();
			ResBundle[][] array = totalBundle;
			foreach (ResBundle[] array2 in array)
			{
				foreach (ResBundle resBundle in array2)
				{
					dictionary.Add(resBundle.path, resBundle);
				}
			}
			return dictionary;
		}
	}

	public List<CombineResBundle> GetCombineResBundleList(List<ResBundle> downloadPool)
	{
		Dictionary<string, ResBundle> dictionary = new Dictionary<string, ResBundle>();
		foreach (ResBundle item in downloadPool)
		{
			dictionary.Add(item.path, item);
		}
		List<CombineResBundle> list = new List<CombineResBundle>();
		if (combineRes != null && combineRes.bundles != null)
		{
			Dictionary<string, ResBundle> resBundleDic = ResBundleDic;
			for (int i = 0; i < combineRes.bundles.Length; i++)
			{
				CombineResBundle combineResBundle = combineRes.bundles[i];
				bool flag = false;
				int num = combineResBundle.bundlePaths.Length;
				for (int j = 0; j < num; j++)
				{
					string key = combineResBundle.bundlePaths[j];
					if (dictionary.ContainsKey(key))
					{
						flag = true;
						dictionary.Remove(key);
					}
				}
				if (flag)
				{
					combineResBundle.bundles = new ResBundle[num];
					for (int k = 0; k < num; k++)
					{
						string key2 = combineResBundle.bundlePaths[k];
						combineResBundle.bundles[k] = resBundleDic.get_Item(key2);
					}
					list.Add(combineResBundle);
				}
			}
		}
		foreach (KeyValuePair<string, ResBundle> item2 in dictionary)
		{
			list.Add(new CombineResBundle
			{
				length = item2.Value.length,
				path = item2.Value.path,
				bundles = new ResBundle[1] { item2.Value }
			});
		}
		return list;
	}
}
