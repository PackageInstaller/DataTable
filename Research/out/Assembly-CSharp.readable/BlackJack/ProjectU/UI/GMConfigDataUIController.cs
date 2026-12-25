using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GMConfigDataUIController : UIControllerBase
{
	public GMCompareCaptureScrollView m_compareCaptureListUI;

	public GMCaptureListScrollView m_captureListUI;

	public GMConfigInfoScrollView m_configDataListUI;

	public List<ConfigDataLoadInfo> m_configDataLoadInfoList;

	[AutoBind("./Margin/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./Margin/LeftRoot/RefreshButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_refreshButton;

	[AutoBind("./Margin/CenterRoot/ConfigInfo/CurrencyScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_ConfigInfoScrollView;

	[AutoBind("./Margin/RightRoot/SearchInputField", AutoBindAttribute.InitState.NotInit, false)]
	public InputField m_searchInputField;

	[AutoBind("./Margin/LeftRoot/CaptureBtn", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_captureBtn;

	[AutoBind("./Margin/CenterRoot/ConfigInfo", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_configInfo;

	[AutoBind("./Margin/CenterRoot/CaptureListInfo", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_captureListInfo;

	[AutoBind("./Margin/CenterRoot/CaptureListInfo/CurrencyScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_captureListScrollView;

	[AutoBind("./Margin/CenterRoot/CaptureCompareInfo", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_captureCompareInfo;

	[AutoBind("./Margin/CenterRoot/CaptureCompareInfo/CurrencyScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_captureCompareScrollView;

	[AutoBind("./Margin/RightRoot/ConfigInfoBtn", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_configInfoBtn;

	[AutoBind("./Margin/RightRoot/CaptureListBtn", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_captureListBtn;

	[AutoBind("./Margin/LeftRoot/ClearCaptureBtn", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_clearCaptureBtn;

	[AutoBind("./Margin/RightRoot/CompareCaptureBtn", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_compareCaptureBtn;

	[AutoBind("./Margin/LeftRoot/SortDropdown", AutoBindAttribute.InitState.NotInit, false)]
	public Dropdown m_sortDropdown;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_configDataListUI = GameObjectUtility.AddControllerToGameObject<GMConfigInfoScrollView>(m_ConfigInfoScrollView);
		m_searchInputField.onEndEdit.AddListener(OnSearchEnd);
		m_captureListUI = GameObjectUtility.AddControllerToGameObject<GMCaptureListScrollView>(m_captureListScrollView);
		m_compareCaptureListUI = GameObjectUtility.AddControllerToGameObject<GMCompareCaptureScrollView>(m_captureCompareScrollView);
	}

	public void UpdateConfigInfoUI(Dictionary<string, ConfigDataLoadInfo> p1, ConfigDataSortType p2 = ConfigDataSortType.LoadedConfig)
	{
		Debug.Log("GMConfigDataUIController UpdateConfigInfoUI");
		m_configDataLoadInfoList = p1.Values.ToList();
		Sort(p2);
		m_configDataListUI.ShowItemList(m_configDataLoadInfoList);
	}

	public void UpdateCaptureListUI()
	{
		Debug.Log("GMConfigDataUIController UpdateCaptureListUI");
		List<GMCaptureFileInfo> captureFileInfoList = GMConfigDataHelper.GetCaptureFileInfoList();
		m_captureListUI.ShowItemList(captureFileInfoList);
	}

	public void UpdateCompareCaptureUI(List<GMCaptureFileInfo> p1, ConfigDataSortType p2 = ConfigDataSortType.LoadedConfig)
	{
		Debug.Log("GMConfigDataUIController UpdateCompareCaptureUI");
		List<GMCompareConfigInfo> compareConfigInfoList = GMConfigDataHelper.GetCompareConfigInfoList(p1);
		compareConfigInfoList.Sort((GMCompareConfigInfo gMCompareConfigInfo2, GMCompareConfigInfo gMCompareConfigInfo) => p2 switch
		{
			ConfigDataSortType.LoadedAsset => Mathf.Clamp(gMCompareConfigInfo.NewInfo.LoadedAssetNum - gMCompareConfigInfo2.NewInfo.LoadedAssetNum, -1, 1), 
			ConfigDataSortType.UsedConfig => Mathf.Clamp(gMCompareConfigInfo.NewInfo.UsedConfigNum - gMCompareConfigInfo2.NewInfo.UsedConfigNum, -1, 1), 
			ConfigDataSortType.LoadedConfig => Mathf.Clamp(gMCompareConfigInfo.NewInfo.AllLoadedConfigNum - gMCompareConfigInfo2.NewInfo.AllLoadedConfigNum, -1, 1), 
			ConfigDataSortType.AllConfig => Mathf.Clamp(gMCompareConfigInfo.NewInfo.AllConfigNum - gMCompareConfigInfo2.NewInfo.AllConfigNum, -1, 1), 
			_ => Mathf.Clamp(gMCompareConfigInfo.NewInfo.LoadedAssetNum - gMCompareConfigInfo2.NewInfo.LoadedAssetNum, -1, 1), 
		});
		m_compareCaptureListUI.ShowItemList(compareConfigInfoList);
	}

	private void Sort(ConfigDataSortType p1)
	{
		m_configDataLoadInfoList.Sort((ConfigDataLoadInfo configDataLoadInfo2, ConfigDataLoadInfo configDataLoadInfo) => p1 switch
		{
			ConfigDataSortType.LoadedAsset => Mathf.Clamp(configDataLoadInfo.LoadedAssetNum - configDataLoadInfo2.LoadedAssetNum, -1, 1), 
			ConfigDataSortType.UsedConfig => Mathf.Clamp(configDataLoadInfo.UsedConfigNum - configDataLoadInfo2.UsedConfigNum, -1, 1), 
			ConfigDataSortType.LoadedConfig => Mathf.Clamp(configDataLoadInfo.AllLoadedConfigNum - configDataLoadInfo2.AllLoadedConfigNum, -1, 1), 
			ConfigDataSortType.AllConfig => Mathf.Clamp(configDataLoadInfo.AllConfigNum - configDataLoadInfo2.AllConfigNum, -1, 1), 
			_ => Mathf.Clamp(configDataLoadInfo.LoadedAssetNum - configDataLoadInfo2.LoadedAssetNum, -1, 1), 
		});
	}

	private void OnSearchEnd(string p1)
	{
		Debug.Log("OnSearchEnd text: " + p1);
		IEnumerable<ConfigDataLoadInfo> source = m_configDataLoadInfoList.Where((ConfigDataLoadInfo configDataLoadInfo) => configDataLoadInfo.ConfigName.IndexOf(p1, StringComparison.CurrentCultureIgnoreCase) >= 0);
		if (!source.Any())
		{
			m_configDataListUI.ShowItemList(m_configDataLoadInfoList);
		}
		else
		{
			m_configDataListUI.ShowItemList(source.ToList());
		}
	}
}
