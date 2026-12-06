using System;
using System.IO;
using UnityEngine;

namespace Framework.Resource;

[Serializable]
public class CombineResBundleInfo
{
	public CombineResBundle[] bundles;

	public CombineResBundleInfo()
	{
	}

	public CombineResBundleInfo(string dir)
	{
		string path = dir + "/CombineResBundleInfo.json";
		if (File.Exists(path))
		{
			try
			{
				JsonUtility.FromJsonOverwrite(File.ReadAllText(path), this);
			}
			catch (Exception message)
			{
				Debug.LogError(message);
			}
		}
	}
}
