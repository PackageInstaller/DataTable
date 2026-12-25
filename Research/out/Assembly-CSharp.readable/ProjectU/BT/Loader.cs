using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.ConfigData;
using BlackJack.ProjectU;
using BlackJack.ProjectU.Common;
using UnityEngine;
using behaviac;

namespace ProjectU.BT;

public class Loader : Singleton<Loader>
{
	private static CacheFileManager _0024Kf;

	public void _0024mg(string p1, string p2)
	{
		_0024Kf = new CacheFileManager();
		Workspace.Instance.FileFormat = Workspace.EFileFormat.EFF_bson;
		Workspace.Instance.FilePath = p1;
		Workspace.Instance.MetaFile = "ProjectU";
		Config.IsHotReload = false;
		_0024Ng();
		_0024ng(ResourceManager.Instance.GetBundleDatas(p2));
		_0024Og(_0024og());
	}

	public void _0024Mg()
	{
		if (Workspace.Instance.IsInited)
		{
			Workspace.Instance._0024EE();
			_0024Kf._0024Lg();
			_0024Kf = null;
		}
	}

	private static void _0024ng(IEnumerable<string> p1)
	{
		foreach (string item in p1)
		{
			TextAsset textAsset = ResourceManager.Instance.LoadAssetSync<TextAsset>(item);
			_0024Kf._0024lg(item, textAsset.bytes);
		}
	}

	private static string _0024Ng()
	{
		string p = "";
		Workspace.EFileFormat p2 = Workspace.Instance.FileFormat;
		Workspace.Instance._0024uE("", ref p, ref p2);
		if (!(p == ".bson"))
		{
			return "*.xml";
		}
		return "*.bson.bytes";
	}

	private static List<string> _0024og()
	{
		List<string> list = new List<string>();
		Dictionary<BtName, bool> dictionary = new Dictionary<BtName, bool>();
		foreach (KeyValuePair<int, ConfigDataBtPsEnableTagInfo> item in ConfigDataLoader.Instance.GetAllConfigDataBtPsEnableTagInfo())
		{
			dictionary.set_Item(item.Value.BtName, item.Value.IsEnable);
		}
		foreach (BtName value2 in Enum.GetValues(typeof(BtName)))
		{
			if (value2 != BtName.BtName_Null)
			{
				list.Add(value2._0024VYA());
				if (dictionary.TryGetValue(value2, out var value) & value)
				{
					list.Add(value2._0024VYA() + BattleActorCompAI.PredictBTNameSuffix);
				}
			}
		}
		return list;
	}

	private static void _0024Og(IEnumerable<string> p1)
	{
		foreach (string item in p1)
		{
			if (!Workspace.Instance._0024UE(item))
			{
				throw new ArgumentException($"Load BT Tree:{item}, Failed");
			}
		}
	}
}
