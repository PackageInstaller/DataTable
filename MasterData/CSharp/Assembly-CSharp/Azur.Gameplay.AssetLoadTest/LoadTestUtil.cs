using System;
using System.Collections.Generic;
using System.IO;
using Azur.Gameplay.Log;
using UnityEngine;

namespace Azur.Gameplay.AssetLoadTest;

public class LoadTestUtil
{
	public static bool IsAssetsType(string assetsName, LoadTestConst.AssetsType typeFilter)
	{
		return typeFilter switch
		{
			LoadTestConst.AssetsType.Prefab => assetsName.EndsWith(".prefab"), 
			LoadTestConst.AssetsType.ScriptObj => assetsName.EndsWith(".asset"), 
			LoadTestConst.AssetsType.Timeline => assetsName.EndsWith(".asset"), 
			_ => false, 
		};
	}

	public static string[] GetAssetExtension(LoadTestConst.AssetsType typeFilter)
	{
		return typeFilter switch
		{
			LoadTestConst.AssetsType.Prefab => new string[1] { ".prefab" }, 
			LoadTestConst.AssetsType.ScriptObj => new string[1] { ".asset" }, 
			LoadTestConst.AssetsType.Timeline => new string[1] { ".playable" }, 
			_ => new string[0], 
		};
	}

	public static void FindAssets(ref List<string> res, LoadTestConst.AssetsType type, string folder, bool recursive)
	{
		string[] assetExtension = GetAssetExtension(type);
		foreach (string text in assetExtension)
		{
			SearchOption searchOption = (recursive ? SearchOption.AllDirectories : SearchOption.TopDirectoryOnly);
			string[] files = Directory.GetFiles(folder, "*" + text, searchOption);
			for (int j = 0; j < files.Length; j++)
			{
				string text2 = ConvertToUnityPath(files[j]);
				if (!string.IsNullOrEmpty(text2))
				{
					res.Add(text2);
				}
			}
		}
	}

	public static string ConvertToUnityPath(string absolutePath)
	{
		string text = Application.dataPath + "/ResourcesAssets/";
		if (absolutePath.StartsWith(text))
		{
			return absolutePath.Substring(text.Length).Replace("\\", "/");
		}
		MJLog.LogError("资源不在可加载路径中 {0}", absolutePath, ELogModule.AssetLoadTest);
		return null;
	}

	public static long GetFileSize(string assetPath)
	{
		try
		{
			string text = Path.Combine(Application.dataPath + "/ResourcesAssets/", assetPath);
			if (File.Exists(text))
			{
				return new FileInfo(text).Length;
			}
		}
		catch (Exception)
		{
		}
		return 0L;
	}
}
