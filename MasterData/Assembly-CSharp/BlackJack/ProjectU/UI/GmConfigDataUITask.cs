using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.ConfigData;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class GmConfigDataUITask(string _1) : UITask(_1)
{
	private List<GMCaptureFileInfo> m_compareCaptures;

	private GMConfigUIViewType m_viewType;

	private ConfigDataSortType m_sortType;

	private Dictionary<string, int> m_subMeterData;

	private Dictionary<string, ConfigDataLoadInfo> m_configDataLoadInfos;

	private Dictionary<string, List<ClientConfigDataLoaderBase.LazyLoadConfigAssetInfo>> m_lazyLoadDict;

	private GMConfigDataUIController m_mainCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "GMConfigDataUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/GmPrefab_ABS/GmConfigDataUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "GMConfigDataUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.GMConfigDataUIController"),
			m_ctrlName = "GMConfigDataUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static GmConfigDataUITask StartTask()
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(GmConfigDataUITask).Name);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, true) is GmConfigDataUITask result))
		{
			Debug.LogError("start GmConfigDataUITask error");
			return null;
		}
		return result;
	}

	protected override bool IsNeedUpdateDataCache()
	{
		if (!m_currPipeLineCtx.m_isInitPipeLine)
		{
			return m_currPipeLineCtx.m_isTaskResume;
		}
		return true;
	}

	protected override void UpdateDataCache()
	{
		InitConfigDataInfo();
		base.UpdateDataCache();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AutomationInitUIControllers();
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
		UIUtility.SetLayerProperty(MainLayer, 100);
	}

	protected override void UpdateView()
	{
		RefreshUIView(m_viewType);
	}

	private void AutomationInitUIControllers()
	{
		if (m_uiCtrlDescArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as GMConfigDataUIController;
			if (m_mainCtrl != null)
			{
				m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
				m_mainCtrl.SetButtonClickListener("m_refreshButton", OnRefreshBtnClick);
				m_mainCtrl.SetButtonClickListener("m_captureBtn", OnCaptureBtnClick);
				m_mainCtrl.SetButtonClickListener("m_configInfoBtn", OnConfigInfoBtnClick);
				m_mainCtrl.SetButtonClickListener("m_captureListBtn", OnCaptureListBtnClick);
				m_mainCtrl.SetButtonClickListener("m_clearCaptureBtn", OnClearCaptureBtnClick);
				m_mainCtrl.SetButtonClickListener("m_compareCaptureBtn", OnCompareCaptureBtnClick);
				m_mainCtrl.m_sortDropdown.onValueChanged.AddListener(OnSortDropDownValueChange);
			}
		}
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		Stop();
		ReturnPrevUITask();
	}

	private void OnRefreshBtnClick(UIControllerBase _1)
	{
		InitConfigDataInfo();
		m_mainCtrl.UpdateConfigInfoUI(m_configDataLoadInfos, m_sortType);
	}

	private void OnCaptureBtnClick(UIControllerBase _1)
	{
		Debug.Log("OnCaptureBtnClick");
		InitConfigDataInfo();
		m_mainCtrl.UpdateConfigInfoUI(m_configDataLoadInfos, m_sortType);
		GMConfigDataHelper.Save(GMConfigCapture.Create(m_configDataLoadInfos.Values.ToList()));
	}

	private void OnConfigInfoBtnClick(UIControllerBase _1)
	{
		Debug.Log("OnConfigInfoBtnClick");
		RefreshUIView(GMConfigUIViewType.ConfigInfo);
	}

	private void OnCaptureListBtnClick(UIControllerBase _1)
	{
		Debug.Log("OnCaptureListBtnClick");
		RefreshUIView(GMConfigUIViewType.CaptureList);
	}

	private void OnClearCaptureBtnClick(UIControllerBase _1)
	{
		Debug.Log("OnClearCaptureBtnClick");
		GMConfigDataHelper.ClearCaptureFile();
		RefreshUIView(m_viewType);
	}

	private void OnCompareCaptureBtnClick(UIControllerBase _1)
	{
		Debug.Log("OnCompareCaptureBtnClick");
		m_compareCaptures = m_mainCtrl.m_captureListUI.m_compareCaptures;
		RefreshUIView(GMConfigUIViewType.CaptureCompare);
	}

	private void OnSortDropDownValueChange(int _1)
	{
		Debug.Log("OnSortDropDownValueChange" + _1);
		m_sortType = (ConfigDataSortType)_1;
		RefreshUIView(m_viewType);
	}

	private void RefreshUIView(GMConfigUIViewType _1)
	{
		m_viewType = _1;
		m_mainCtrl.m_configInfo.SetActiveSafely(_1: false);
		m_mainCtrl.m_captureListInfo.SetActiveSafely(_1: false);
		m_mainCtrl.m_captureCompareInfo.SetActiveSafely(_1: false);
		m_mainCtrl.m_refreshButton.SetActiveSafely(_1: false);
		m_mainCtrl.m_sortDropdown.SetActiveSafely(_1: false);
		m_mainCtrl.m_captureBtn.SetActiveSafely(_1: false);
		m_mainCtrl.m_clearCaptureBtn.SetActiveSafely(_1: false);
		m_mainCtrl.m_searchInputField.SetActiveSafely(_1: false);
		switch (m_viewType)
		{
		case GMConfigUIViewType.ConfigInfo:
			m_mainCtrl.m_configInfo.SetActiveSafely(_1: true);
			m_mainCtrl.m_refreshButton.SetActiveSafely(_1: true);
			m_mainCtrl.m_sortDropdown.SetActiveSafely(_1: true);
			m_mainCtrl.m_captureBtn.SetActiveSafely(_1: true);
			m_mainCtrl.m_searchInputField.SetActiveSafely(_1: true);
			InitConfigDataInfo();
			m_mainCtrl.UpdateConfigInfoUI(m_configDataLoadInfos, m_sortType);
			break;
		case GMConfigUIViewType.CaptureList:
			m_mainCtrl.m_captureListInfo.SetActiveSafely(_1: true);
			m_mainCtrl.m_clearCaptureBtn.SetActiveSafely(_1: true);
			m_mainCtrl.UpdateCaptureListUI();
			break;
		case GMConfigUIViewType.CaptureCompare:
			m_mainCtrl.m_captureCompareInfo.SetActiveSafely(_1: true);
			m_mainCtrl.m_sortDropdown.SetActiveSafely(_1: true);
			m_mainCtrl.UpdateCompareCaptureUI(m_compareCaptures, m_sortType);
			break;
		}
	}

	private void InitConfigDataInfo()
	{
		BindingFlags bindingAttr = BindingFlags.Instance | BindingFlags.NonPublic;
		Type type = ConfigDataLoader.Instance.GetType();
		if (m_lazyLoadDict == null)
		{
			FieldInfo field = type.GetField("m_lazyLoadConfigDataAssetPathDict", bindingAttr);
			if (field == null && type.BaseType != null)
			{
				field = type.BaseType.GetField("m_lazyLoadConfigDataAssetPathDict", bindingAttr);
			}
			if (field != null)
			{
				m_lazyLoadDict = field.GetValue(ConfigDataLoader.Instance) as Dictionary<string, List<ClientConfigDataLoaderBase.LazyLoadConfigAssetInfo>>;
			}
			if (m_lazyLoadDict == null)
			{
				m_lazyLoadDict = new Dictionary<string, List<ClientConfigDataLoaderBase.LazyLoadConfigAssetInfo>>();
			}
		}
		if (m_configDataLoadInfos == null)
		{
			Regex regex = new Regex("m_ConfigData(.*?)Deserializer");
			IEnumerable<FieldInfo> enumerable = from fieldInfo in type.GetFields(bindingAttr)
				where regex.IsMatch(fieldInfo.Name)
				select fieldInfo;
			m_configDataLoadInfos = new Dictionary<string, ConfigDataLoadInfo>();
			foreach (FieldInfo item in enumerable)
			{
				ConfigDataLoadInfo configDataLoadInfo = new ConfigDataLoadInfo();
				string text = item.Name.Replace("m_", "").Replace("Deserializer", "");
				m_configDataLoadInfos.Add(text, configDataLoadInfo);
				string name = item.Name.Replace("Deserializer", "Data");
				FieldInfo field2 = type.GetField(name, bindingAttr);
				configDataLoadInfo.Init(text, item, field2);
			}
		}
		foreach (KeyValuePair<string, ConfigDataLoadInfo> configDataLoadInfo2 in m_configDataLoadInfos)
		{
			List<ClientConfigDataLoaderBase.LazyLoadConfigAssetInfo> value = null;
			m_lazyLoadDict.TryGetValue(configDataLoadInfo2.Key, out value);
			configDataLoadInfo2.Value.UpdateData(value);
		}
	}

	private void AnalysisConfigData()
	{
		int num = 0;
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		Dictionary<string, ConfigDataLoadInfo> dictionary2 = new Dictionary<string, ConfigDataLoadInfo>();
		Dictionary<string, ConfigDataLoadInfo> dictionary3 = new Dictionary<string, ConfigDataLoadInfo>();
		foreach (KeyValuePair<string, ConfigDataLoadInfo> configDataLoadInfo in m_configDataLoadInfos)
		{
			num += configDataLoadInfo.Value.AllConfigNum;
			if (configDataLoadInfo.Value.AllLoadedConfigNum > 0 && configDataLoadInfo.Value.UsedConfigNum == 0 && configDataLoadInfo.Value.AllAssetNum == 0)
			{
				dictionary.set_Item(configDataLoadInfo.Key, configDataLoadInfo.Value.AllLoadedConfigNum);
			}
			if (configDataLoadInfo.Value.AllAssetNum > 1)
			{
				dictionary2.set_Item(configDataLoadInfo.Key, configDataLoadInfo.Value);
			}
			if (configDataLoadInfo.Value.AllAssetNum == 1)
			{
				dictionary3.set_Item(configDataLoadInfo.Key, configDataLoadInfo.Value);
			}
		}
		Debug.Log($"[GmConfigDataAnalysis] totalConfigNum = {num}");
		num = 0;
		foreach (KeyValuePair<string, int> item in dictionary)
		{
			Debug.Log($"[GmConfigDataAnalysis] can lazy = {item.Key}");
			num += item.Value;
		}
		Debug.Log($"[GmConfigDataAnalysis] can lazy totalConfigNum = {num}");
		foreach (KeyValuePair<string, ConfigDataLoadInfo> item2 in dictionary2)
		{
			Debug.Log($"[GmConfigDataAnalysis] subMeter {item2.Key}: allAsset={item2.Value.AllAssetNum}, loadAsset={item2.Value.LoadedAssetNum}, loadedConfig={item2.Value.AllLoadedConfigNum}, usedConfig={item2.Value.UsedConfigNum}");
		}
		foreach (KeyValuePair<string, ConfigDataLoadInfo> item3 in dictionary3)
		{
			Debug.Log($"[GmConfigDataAnalysis] lazyConfig {item3.Key}: allAsset={item3.Value.AllAssetNum}, loadAsset={item3.Value.LoadedAssetNum}, loadedConfig={item3.Value.AllLoadedConfigNum}, usedConfig={item3.Value.UsedConfigNum}");
		}
	}

	private void InitSubMeterData()
	{
		if (!m_subMeterData.IsNullOrEmpty())
		{
			return;
		}
		m_subMeterData = new Dictionary<string, int>();
		foreach (KeyValuePair<int, ConfigDataConfigIDRangeInfo> item in ConfigDataLoader.Instance.GetAllConfigDataConfigIDRangeInfo())
		{
			m_subMeterData.set_Item(item.Value.ConfigObjectName, item.Value.ConfigIDRange.Count >> 2);
		}
	}
}
