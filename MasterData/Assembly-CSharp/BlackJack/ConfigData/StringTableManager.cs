using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ConfigData;

public class StringTableManager : StringTableManagerBase, IStringTableProvider
{
	public StringTableManager(ClientConfigDataLoaderBase _1)
		: base(_1)
	{
		GameClientSetting gameClientSetting = GameManager.Instance.GameClientSetting;
		List<string> localizationList = gameClientSetting.StringTableSetting.LocalizationList;
		m_localizationList.AddRange(localizationList);
		m_isInitLoadDefaultStringTable = gameClientSetting.StringTableSetting.InitLoadDefaultStringTable;
	}

	public override void SetLocalization(string _1)
	{
		if (!string.IsNullOrEmpty(_1) && m_localizationList.Contains(_1) && !(m_currLocalization == _1))
		{
			ClearCurrentLocalizeion();
			m_currLocalization = _1;
			if (m_isInitLoadDefaultStringTable)
			{
				InitDefaultStringTable();
			}
		}
	}

	protected override void InitDefaultStringTable()
	{
		switch (m_currLocalization)
		{
		case "CN":
		{
			string text5 = "ConfigDataST_CN";
			string text6 = "ConfigData00";
			{
				foreach (string item in m_configLoader.GetLazyLoadConfigAssetNameListByConfigDataName(text6, text5))
				{
					if (!m_configLoader.LoadLazyLoadConfigDataAsset(text5, item))
					{
						Debug.LogWarning(StrExt.Format("InitDefaultStringTable Error: localization:{0} fileName:{1} load failed", m_currLocalization, item));
					}
				}
				break;
			}
		}
		case "EN":
		{
			string text3 = "ConfigDataST_EN";
			string text4 = "ConfigData00";
			{
				foreach (string item2 in m_configLoader.GetLazyLoadConfigAssetNameListByConfigDataName(text4, text3))
				{
					if (!m_configLoader.LoadLazyLoadConfigDataAsset(text3, item2))
					{
						Debug.LogWarning(StrExt.Format("InitDefaultStringTable Error: localization:{0} fileName:{1} load failed", m_currLocalization, item2));
					}
				}
				break;
			}
		}
		case "TW":
		{
			string text = "ConfigDataST_TW";
			string text2 = "ConfigData00";
			{
				foreach (string item3 in m_configLoader.GetLazyLoadConfigAssetNameListByConfigDataName(text2, text))
				{
					if (!m_configLoader.LoadLazyLoadConfigDataAsset(text, item3))
					{
						Debug.LogWarning(StrExt.Format("InitDefaultStringTable Error: localization:{0} fileName:{1} load failed", m_currLocalization, item3));
					}
				}
				break;
			}
		}
		default:
			Debug.LogError(StrExt.Format("InitDefaultStringTable error: localization: {0} not support", m_currLocalization));
			break;
		}
	}

	protected override void ClearCurrentLocalizeion()
	{
		if (m_currLocalization == null)
		{
			m_currLocalization = "";
			return;
		}
		switch (m_currLocalization)
		{
		case "CN":
		{
			string text3 = "ConfigDataST_CN";
			string text4 = "ConfigData00";
			foreach (string item in m_configLoader.GetLazyLoadConfigAssetNameListByConfigDataName(text4, text3))
			{
				ClientConfigDataLoaderBase.LazyLoadConfigAssetInfo lazyLoadConfigAssetInfo2 = (m_configLoader as ClientConfigDataLoader).GetLazyLoadConfigAssetInfo(text3, item);
				if (lazyLoadConfigAssetInfo2 != null)
				{
					lazyLoadConfigAssetInfo2.m_state = ClientConfigDataLoaderBase.LazyLoadConfigAsssetState.Unload;
				}
			}
			(m_configLoader as ClientConfigDataLoader).ClearConfigDataST_CN();
			break;
		}
		case "EN":
		{
			string text5 = "ConfigDataST_EN";
			string text6 = "ConfigData00";
			foreach (string item2 in m_configLoader.GetLazyLoadConfigAssetNameListByConfigDataName(text6, text5))
			{
				ClientConfigDataLoaderBase.LazyLoadConfigAssetInfo lazyLoadConfigAssetInfo3 = (m_configLoader as ClientConfigDataLoader).GetLazyLoadConfigAssetInfo(text5, item2);
				if (lazyLoadConfigAssetInfo3 != null)
				{
					lazyLoadConfigAssetInfo3.m_state = ClientConfigDataLoaderBase.LazyLoadConfigAsssetState.Unload;
				}
			}
			(m_configLoader as ClientConfigDataLoader).ClearConfigDataST_EN();
			break;
		}
		case "TW":
		{
			string text = "ConfigDataST_TW";
			string text2 = "ConfigData00";
			foreach (string item3 in m_configLoader.GetLazyLoadConfigAssetNameListByConfigDataName(text2, text))
			{
				ClientConfigDataLoaderBase.LazyLoadConfigAssetInfo lazyLoadConfigAssetInfo = (m_configLoader as ClientConfigDataLoader).GetLazyLoadConfigAssetInfo(text, item3);
				if (lazyLoadConfigAssetInfo != null)
				{
					lazyLoadConfigAssetInfo.m_state = ClientConfigDataLoaderBase.LazyLoadConfigAsssetState.Unload;
				}
			}
			(m_configLoader as ClientConfigDataLoader).ClearConfigDataST_TW();
			break;
		}
		default:
			Debug.LogError(StrExt.Format("ClearCurrentLocalizeion error: localization: {0} not support", m_currLocalization));
			break;
		}
		m_currLocalization = "";
	}

	public override string GetStringInDefaultStringTable(string _1)
	{
		if (string.IsNullOrEmpty(_1))
		{
			return string.Empty;
		}
		return GetStringInST(_1);
	}

	public string GetStringInST(string _1)
	{
		ParseStringKey(_1, out var _, out var _3);
		switch (m_currLocalization)
		{
		case "CN":
		{
			ConfigDataST_CN configDataST_CN = (m_configLoader as IConfigDataLoader).GetConfigDataST_CN(_3);
			if (configDataST_CN != null)
			{
				return configDataST_CN.Value;
			}
			break;
		}
		case "EN":
		{
			ConfigDataST_EN configDataST_EN = (m_configLoader as IConfigDataLoader).GetConfigDataST_EN(_3);
			if (configDataST_EN != null)
			{
				return configDataST_EN.Value;
			}
			break;
		}
		case "TW":
		{
			ConfigDataST_TW configDataST_TW = (m_configLoader as IConfigDataLoader).GetConfigDataST_TW(_3);
			if (configDataST_TW != null)
			{
				return configDataST_TW.Value;
			}
			break;
		}
		}
		return "";
	}

	private void ParseStringKey(string _1, out string _1, out int _1)
	{
		int num = _1.IndexOf(':');
		_1 = string.Empty;
		_1 = 0;
		if (num <= 0 || num == _1.Length - 1)
		{
			Debug.LogError(StrExt.Format("ParseStringKey error: key{0} format error", _1));
			return;
		}
		int num2 = 0;
		for (int i = num + 1; i < _1.Length; i++)
		{
			char c = _1.get_Chars(i);
			if (c < '0' || c > '9')
			{
				Debug.LogError(StrExt.Format("ParseStringKey error: key{0} contains invalid character", _1));
				return;
			}
			num2 = num2 * 10 + (c - 48);
		}
		_1 = num2;
	}
}
