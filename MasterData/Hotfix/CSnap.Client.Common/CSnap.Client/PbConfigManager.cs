using System;
using System.Collections.Generic;
using Luban.Serialization;
using UnityEngine;
using cfg;
using com.csnap.framework.asset;

namespace CSnap.Client;

public static class PbConfigManager
{
	private static bool _inited;

	private static Tables tables;

	private const string _dataPath = "Assets/GameRes/Configs/bin/{0}.bytes";

	private const string _dataPathWithCountry = "Assets/GameRes/Configs/bin/{0}_{1}.bytes";

	private static List<IUserAsset> assets = new List<IUserAsset>();

	private static string CurrentGameRegion = "31";

	private static ByteBuf _LoadTable(string path)
	{
		string text = $"Assets/GameRes/Configs/bin/{path}.bytes";
		string text2 = string.Format("Assets/GameRes/Configs/bin/{0}_{1}.bytes", "region_" + CurrentGameRegion, path);
		string executePath = text;
		if (AssetBundleManager.Exist(text2))
		{
			executePath = text2;
		}
		return LoadTableInternal(executePath);
	}

	private static ByteBuf LoadTableInternal(string executePath)
	{
		IUserAsset userAsset = AssetBundleManager.LoadAssetSync(executePath, typeof(TextAsset));
		ByteBuf result = null;
		if (userAsset.GetAssetObject() != null)
		{
			TextAsset textAsset = userAsset.GetAssetObject() as TextAsset;
			if (textAsset != null)
			{
				result = new ByteBuf(textAsset.bytes);
			}
		}
		assets.Add(userAsset);
		return result;
	}

	public static void SetGameRegion(int zoneId)
	{
		CurrentGameRegion = zoneId.ToString();
	}

	public static void InitializeEditor(Tables tab)
	{
		if (!_inited)
		{
			tables = tab;
			_inited = true;
		}
	}

	public static void Initialize()
	{
		if (_inited)
		{
			return;
		}
		assets.Clear();
		tables = new Tables((Func<string, ByteBuf>)_LoadTable);
		_inited = true;
		foreach (IUserAsset asset in assets)
		{
			asset.Release();
		}
		assets.Clear();
	}

	public static Tables GetTables()
	{
		Initialize();
		return tables;
	}

	public static void Release<T>() where T : class
	{
		if (tables != null)
		{
			tables.Release<T>();
		}
	}

	public static void ShutDown()
	{
		_inited = false;
		tables = null;
		foreach (IUserAsset asset in assets)
		{
			asset.Release();
		}
		assets.Clear();
	}
}
