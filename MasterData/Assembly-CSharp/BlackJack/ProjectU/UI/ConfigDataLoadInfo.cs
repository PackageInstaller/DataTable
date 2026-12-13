using System;
using System.Collections.Generic;
using System.Reflection;
using BlackJack.BJFramework.Runtime.ConfigData;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public class ConfigDataLoadInfo
{
	private string m_configName;

	private FieldInfo m_deserializerFieldInfo;

	private FieldInfo m_dataFieldInfo;

	private int m_allConfigNum;

	private int m_allLoadedConfigNum;

	private int m_usedConfigNum;

	private int m_allAssetNum;

	private int m_loadedAssetNum;

	public string ConfigName => m_configName;

	public int AllConfigNum => m_allConfigNum;

	public int AllLoadedConfigNum => m_allLoadedConfigNum;

	public int UsedConfigNum => m_usedConfigNum;

	public int AllAssetNum => m_allAssetNum;

	public int LoadedAssetNum => m_loadedAssetNum;

	public void Init(string _1, FieldInfo _1, FieldInfo _1)
	{
		m_configName = _1;
		m_deserializerFieldInfo = _1;
		m_dataFieldInfo = _1;
		if (m_deserializerFieldInfo == null || m_dataFieldInfo == null)
		{
			Debug.Log($"[GmConfigData] {m_configName} config is error");
		}
	}

	public void UpdateData(List<ClientConfigDataLoaderBase.LazyLoadConfigAssetInfo> _1)
	{
		object value = m_deserializerFieldInfo.GetValue(ConfigDataLoader.Instance);
		m_allLoadedConfigNum = GetDictionaryCount(value);
		object value2 = m_dataFieldInfo.GetValue(ConfigDataLoader.Instance);
		m_usedConfigNum = GetDictionaryCount(value2);
		m_allLoadedConfigNum = Math.Max(m_allLoadedConfigNum, m_usedConfigNum);
		if (_1 != null)
		{
			m_allAssetNum = _1.Count;
			m_loadedAssetNum = 0;
			foreach (ClientConfigDataLoaderBase.LazyLoadConfigAssetInfo item in _1)
			{
				if (item.m_state == ClientConfigDataLoaderBase.LazyLoadConfigAsssetState.Loaded)
				{
					m_loadedAssetNum++;
				}
			}
		}
		if (m_usedConfigNum == 0)
		{
			m_usedConfigNum = GetUsedCntInDeserializerDict(value);
		}
		m_allConfigNum = m_allLoadedConfigNum;
		if (m_allAssetNum > 0 && m_loadedAssetNum > 0)
		{
			m_allConfigNum = m_allLoadedConfigNum / m_loadedAssetNum * m_allAssetNum;
		}
	}

	private int GetDictionaryCount(object _1)
	{
		if (_1 == null)
		{
			return 0;
		}
		PropertyInfo property = _1.GetType().GetProperty("Count");
		if (property == null)
		{
			Debug.Log("[GmConfigData] dictionary PropertyInfo Count is not exist");
			return 0;
		}
		return (int)property.GetValue(_1, null);
	}

	private int GetUsedCntInDeserializerDict(object _1)
	{
		if (_1 == null || m_allLoadedConfigNum == 0)
		{
			return 0;
		}
		FieldInfo field = _1.GetType().GetField("entries", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		if (field == null)
		{
			Debug.LogError("[GmConfigData] valueSlots FieldInfo is not exist");
			return 0;
		}
		object value = field.GetValue(_1);
		MethodInfo method = value.GetType().GetMethod("Get", BindingFlags.Instance | BindingFlags.Public);
		if (method == null)
		{
			Debug.LogError("[GmConfigData] Get MethodInfo is not exist");
			return 0;
		}
		int num = 0;
		for (int i = 0; i < m_allLoadedConfigNum; i++)
		{
			object obj = method.Invoke(value, new object[1] { i });
			num += ((GetValueFromDeserializeObj(obj) != null) ? 1 : 0);
		}
		return num;
	}

	private object GetValueFromDeserializeObj(object _1)
	{
		if (_1 == null)
		{
			return null;
		}
		FieldInfo field = _1.GetType().GetField("value", BindingFlags.Instance | BindingFlags.Public);
		if (field == null)
		{
			return null;
		}
		object value = field.GetValue(_1);
		if (value == null)
		{
			return null;
		}
		FieldInfo field2 = value.GetType().GetField("_configData", BindingFlags.Instance | BindingFlags.NonPublic);
		if (field2 == null)
		{
			Debug.LogError("[GmConfigData] configDataPropertyInfo is not exist");
			return null;
		}
		return field2.GetValue(value);
	}

	public void FromSaveData(ConfigDataLoadSaveData _1)
	{
		m_configName = _1.ConfigName;
		m_allConfigNum = _1.AllConfigNum;
		m_allLoadedConfigNum = _1.AllLoadedConfigNum;
		m_usedConfigNum = _1.UsedConfigNum;
		m_allAssetNum = _1.AllAssetNum;
		m_loadedAssetNum = _1.LoadedAssetNum;
	}
}
