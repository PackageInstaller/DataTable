using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class CameraTempleteReference
{
	private int maxId = 1;

	private Dictionary<int, CameraTempleteData> _dicCameraTemplete = new Dictionary<int, CameraTempleteData>();

	private static CameraTempleteReference _inst;

	public static CameraTempleteReference inst
	{
		get
		{
			if (_inst == null)
			{
				_inst = new CameraTempleteReference();
				_inst.Load();
			}
			return _inst;
		}
	}

	private CameraTempleteReference()
	{
	}

	public void Load()
	{
		_dicCameraTemplete.Clear();
		TextAsset textAsset = WMResources.Load<TextAsset>("Scenes/BattleMapData/CameraTemplete/CameraTemplete.json.txt", showErrorIfNotExisted: false);
		if (textAsset == null)
		{
			_dicCameraTemplete.Add(1, new CameraTempleteData());
			return;
		}
		object obj = WMJson.Deserialize(textAsset.text);
		Deserialize(obj);
	}

	public void Save()
	{
		object obj = Serialize();
		string text = WMJson.Serialize(obj);
		string text2 = Path.Combine(Application.dataPath, "./ResourcesHot/Scenes/BattleMapData/CameraTemplete/", "CameraTemplete.json.txt");
		Debug.LogError("文件保存成功，请提交SVN即可。文件字符数：" + text.Length + "，文件路径：" + text2);
		WMUtilFile.IOWriteUTF8(text2, text);
		EditorHelper.RefreshDataBase();
		AlertManager.ShowMini("参数保存成功!");
		Load();
	}

	public void Remove(int id)
	{
		if (_dicCameraTemplete.ContainsKey(id))
		{
			_dicCameraTemplete.Remove(id);
		}
	}

	public void Add(CameraTempleteData cameraTemplete)
	{
		if (_dicCameraTemplete.ContainsKey(cameraTemplete.id))
		{
			AlertManager.ShowMini("已经存在相同id的模板, id:" + cameraTemplete.id);
			return;
		}
		_dicCameraTemplete.Add(cameraTemplete.id, cameraTemplete);
		maxId = Mathf.Max(cameraTemplete.id, maxId);
	}

	public CameraTempleteData GetCameraTemplete(int id)
	{
		if (_dicCameraTemplete.ContainsKey(id))
		{
			return _dicCameraTemplete.get_Item(id);
		}
		Debug.LogError("不存在这个Id:" + id);
		return new CameraTempleteData();
	}

	public CameraTempleteData CreateTemplete()
	{
		CameraTempleteData cameraTempleteData = new CameraTempleteData();
		cameraTempleteData.id = ++maxId;
		Add(cameraTempleteData);
		return cameraTempleteData;
	}

	public Dictionary<int, CameraTempleteData> GetAllTemps(bool latest = true)
	{
		if (latest)
		{
			Load();
		}
		return _dicCameraTemplete;
	}

	private void Deserialize(object obj)
	{
		Dictionary<string, object> dictionary = obj as Dictionary<string, object>;
		foreach (KeyValuePair<string, object> item in dictionary)
		{
			int num = int.Parse(item.Key);
			maxId = Mathf.Max(num, maxId);
			CameraTempleteData cameraTempleteData = new CameraTempleteData();
			cameraTempleteData.DeSerialize(item.Value);
			_dicCameraTemplete.Add(num, cameraTempleteData);
		}
	}

	private object Serialize()
	{
		Dictionary<int, object> dictionary = new Dictionary<int, object>();
		foreach (KeyValuePair<int, CameraTempleteData> item in _dicCameraTemplete)
		{
			int key = item.Key;
			item.Value.id = key;
			dictionary.Add(item.Key, item.Value.Serialize());
		}
		return dictionary;
	}
}
