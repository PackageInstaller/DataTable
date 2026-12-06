using System;
using System.Collections.Generic;
using System.IO;
using Framework.Helper;
using Framework.Resource;
using UnityEngine;

namespace Framework.Data;

public class DataManagerGeneric<T> : DataManager where T : class, DataBase
{
	private readonly Dictionary<int, T> _data = new Dictionary<int, T>();

	private List<int> _keys;

	private List<T> _values;

	private string _resName;

	public void Load(string dataFile)
	{
		_data.Clear();
		_keys = null;
		_values = null;
		_resName = dataFile;
		TextAsset textAsset = Singleton<AssetsManager>.Get().Load<TextAsset>(dataFile);
		using (MemoryStream memoryStream = new MemoryStream(textAsset.bytes))
		{
			Type typeFromHandle = typeof(T);
			while (memoryStream.ReadByte() != -1)
			{
				T val = Activator.CreateInstance(typeFromHandle) as T;
				memoryStream.Seek(-1L, SeekOrigin.Current);
				val.Decode(memoryStream);
				if (_data.ContainsKey(val.Key()))
				{
					Debug.LogError("Same key (" + val.Key() + ") already existed in file: " + dataFile);
				}
				else
				{
					_data.Add(val.Key(), val);
				}
			}
		}
		Resources.UnloadAsset(textAsset);
	}

	public void Reload()
	{
		if (!string.IsNullOrEmpty(_resName))
		{
			Load(_resName);
		}
	}

	public DataBase GetData(int key)
	{
		return _data.ContainsKey(key) ? _data.get_Item(key) : null;
	}

	public void GetDataList(out object dataList)
	{
		if (_values == null)
		{
			_values = new List<T>(_data.Values);
		}
		dataList = _values;
	}

	public void GetKeyList(out List<int> keyList)
	{
		if (_keys == null)
		{
			_keys = new List<int>(_data.Keys);
		}
		keyList = _keys;
	}

	public int GetDataCount()
	{
		return _data.Count;
	}
}
