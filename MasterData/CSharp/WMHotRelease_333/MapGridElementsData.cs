using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using UnityEngine;

public class MapGridElementsData
{
	public const string JSON_HOT_PATH = "Scenes/BattleMapData/MapElementsData/MapElementsData.json.txt";

	private Dictionary<string, BattleEdit_ElementData> _dicDatas;

	private static MapGridElementsData _instance;

	public Dictionary<string, BattleEdit_ElementData> dicDatas
	{
		[CompilerGenerated]
		get
		{
			return _dicDatas;
		}
	}

	public static MapGridElementsData inst
	{
		get
		{
			if (_instance == null || _instance._dicDatas == null)
			{
				_instance = new MapGridElementsData();
				_instance.Load();
			}
			return _instance;
		}
	}

	private MapGridElementsData()
	{
	}

	public void Load()
	{
		try
		{
			Dictionary<string, BattleEdit_ElementData> dictionary = new Dictionary<string, BattleEdit_ElementData>();
			TextAsset textAsset = WMResources.Load<TextAsset>("Scenes/BattleMapData/MapElementsData/MapElementsData.json.txt", showErrorIfNotExisted: false);
			if (textAsset != null)
			{
				Dictionary<string, object> dictionary2 = WMJson.Deserialize(textAsset.text) as Dictionary<string, object>;
				foreach (KeyValuePair<string, object> item in dictionary2)
				{
					dictionary.Add(item.Key, BattleEdit_ElementData.DeSerialize(item.Value));
				}
			}
			_dicDatas = dictionary;
		}
		catch (Exception ex)
		{
			Debug.LogError(ex.ToString());
		}
	}

	public void Save()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		foreach (KeyValuePair<string, BattleEdit_ElementData> dicData in _dicDatas)
		{
			dictionary.set_Item(dicData.Key, dicData.Value.Serialize());
		}
		string text = WMJson.Serialize(dictionary);
		string text2 = Path.Combine(Application.dataPath, "./ResourcesHot/Scenes/BattleMapData/MapElementsData/MapElementsData.json.txt");
		Debug.LogError("文件保存成功，请提交SVN即可。文件字符数：" + text.Length + "，文件路径：" + text2);
		WMUtilFile.IOWriteUTF8(text2, text);
		EditorHelper.RefreshDataBase();
	}

	public BattleEdit_ElementData GetById(string id)
	{
		if (_dicDatas.ContainsKey(id))
		{
			return _dicDatas.get_Item(id);
		}
		return null;
	}

	public bool IsEnable(string id)
	{
		return _dicDatas.ContainsKey(id);
	}

	public void Add(BattleEdit_ElementData data)
	{
		_dicDatas.Add(data.id, data);
	}

	public void Remove(string id)
	{
		_dicDatas.Remove(id);
	}

	public static void Clear()
	{
		_instance = null;
	}
}
