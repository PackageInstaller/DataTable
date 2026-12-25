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

	public void Init(string p1, FieldInfo p2, FieldInfo p3)
	{
		m_configName = p1;
		m_deserializerFieldInfo = p2;
		m_dataFieldInfo = p3;
		if (m_deserializerFieldInfo == null || m_dataFieldInfo == null)
		{
			Debug.Log($"[GmConfigData] {m_configName} config is error");
		}
	}

	public void UpdateData(List<ClientConfigDataLoaderBase.LazyLoadConfigAssetInfo> p1)
	{
		object value = m_deserializerFieldInfo.GetValue(ConfigDataLoader.Instance);
		m_allLoadedConfigNum = GetDictionaryCount(value);
		object value2 = m_dataFieldInfo.GetValue(ConfigDataLoader.Instance);
		m_usedConfigNum = GetDictionaryCount(value2);
		m_allLoadedConfigNum = Math.Max(m_allLoadedConfigNum, m_usedConfigNum);
		if (p1 != null)
		{
			m_allAssetNum = p1.Count;
			m_loadedAssetNum = 0;
			foreach (ClientConfigDataLoaderBase.LazyLoadConfigAssetInfo item in p1)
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

	private int GetDictionaryCount(object p1)
	{
		if (p1 == null)
		{
			return 0;
		}
		PropertyInfo property = p1.GetType().GetProperty("Count");
		if (property == null)
		{
			Debug.Log("[GmConfigData] dictionary PropertyInfo Count is not exist");
			return 0;
		}
		return (int)property.GetValue(p1, null);
	}

	private int GetUsedCntInDeserializerDict(object p1)
	{
		if (p1 == null || m_allLoadedConfigNum == 0)
		{
			return 0;
		}
		FieldInfo field = p1.GetType().GetField("entries", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		if (field == null)
		{
			Debug.LogError("[GmConfigData] valueSlots FieldInfo is not exist");
			return 0;
		}
		object value = field.GetValue(p1);
		MethodInfo method = value.GetType().GetMethod("Get", BindingFlags.Instance | BindingFlags.Public);
		if (method == null)
		{
			Debug.LogError("[GmConfigData] Get MethodInfo is not exist");
			return 0;
		}
		int num = 0;
		for (int i = 0; i < m_allLoadedConfigNum; i++)
		{
			object p2 = method.Invoke(value, new object[1] { i });
			num += ((GetValueFromDeserializeObj(p2) != null) ? 1 : 0);
		}
		return num;
	}

	private object GetValueFromDeserializeObj(object p1)
	{
		if (p1 == null)
		{
			return null;
		}
		FieldInfo field = p1.GetType().GetField("value", BindingFlags.Instance | BindingFlags.Public);
		if (field == null)
		{
			return null;
		}
		object value = field.GetValue(p1);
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

	public void FromSaveData(ConfigDataLoadSaveData p1)
	{
		m_configName = p1.ConfigName;
		m_allConfigNum = p1.AllConfigNum;
		m_allLoadedConfigNum = p1.AllLoadedConfigNum;
		m_usedConfigNum = p1.UsedConfigNum;
		m_allAssetNum = p1.AllAssetNum;
		m_loadedAssetNum = p1.LoadedAssetNum;
	}
}
