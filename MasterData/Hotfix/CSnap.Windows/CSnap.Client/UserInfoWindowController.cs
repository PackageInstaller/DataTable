using System;
using System.Collections.Generic;
using CSnap.Core;
using CSnap.UIFramework;
using Model;
using ProtoObject;
using UnityEngine;
using UnityEngine.EventSystems;

namespace CSnap.Client;

public class UserInfoWindowController : AWindowController
{
	private List<CommonTabData> _listTopTab;

	private List<CommonTabData> _listLeftTab;

	private int _topTabIndex;

	private int _leftTabIndex;

	private UserBaseSimpleShow _userBaseSimple;

	private MonoUserInfoWindowController monoData;

	protected override void OnOpen()
	{
		_listTopTab = CollectionPool<List<CommonTabData>, CommonTabData>.Get();
		_listLeftTab = CollectionPool<List<CommonTabData>, CommonTabData>.Get();
		if (Data is UIUserInfoParamData uIUserInfoParamData)
		{
			_topTabIndex = uIUserInfoParamData.tabIndex;
			_userBaseSimple = uIUserInfoParamData.userBaseSimple;
		}
		Signals.Get<SetLobbyTimeTxtSignal>().Dispatch(arg1: false);
		Signals.Get<GainedLevelRewardSignal>().AddListener(OnGainLevelRewardSignal);
		Signals.Get<ShowDecorationSignal>().AddListener(OnShowDecorationSignal);
		Signals.Get<UserInfoBtnViewClickSignal>().AddListener(OnUserInfoBtnViewClickSignal);
		Signals.Get<UserInfoGBShowSignal>().AddListener(OnUserInfoGBShowSignal);
		Signals.Get<UserInfoWindowRefresh>().AddListener(OnUserInfoWindowRefresh);
	}

	protected override void OnClose()
	{
		Signals.Get<UpdateMatchTeamSignal>().Dispatch();
		Signals.Get<GainedLevelRewardSignal>().RemoveListener(OnGainLevelRewardSignal);
		Signals.Get<ShowDecorationSignal>().RemoveListener(OnShowDecorationSignal);
		Signals.Get<UserInfoBtnViewClickSignal>().RemoveListener(OnUserInfoBtnViewClickSignal);
		Signals.Get<UserInfoGBShowSignal>().RemoveListener(OnUserInfoGBShowSignal);
		Signals.Get<UserInfoWindowRefresh>().RemoveListener(OnUserInfoWindowRefresh);
		if (_listTopTab != null)
		{
			foreach (CommonTabData item in _listTopTab)
			{
				if (item != null)
				{
					GenericPool<CommonTabData>.Release(item);
				}
			}
			CollectionPool<List<CommonTabData>, CommonTabData>.Release(_listTopTab);
			_listTopTab = null;
		}
		if (_listLeftTab != null)
		{
			foreach (CommonTabData item2 in _listLeftTab)
			{
				if (item2 != null)
				{
					GenericPool<CommonTabData>.Release(item2);
				}
			}
			CollectionPool<List<CommonTabData>, CommonTabData>.Release(_listLeftTab);
			_listLeftTab = null;
		}
		OnOldTopTap(_topTabIndex);
	}

	protected override void OnReset()
	{
		Refresh();
	}

	private void Refresh()
	{
		if (_listTopTab.Count == 0)
		{
			CommonTabData commonTabData = GenericPool<CommonTabData>.Get();
			commonTabData.SetBaseInfo(0, 133uL, 0);
			ModelFacade4All.GetModel<ModelRedDot>();
			if (_userBaseSimple == null)
			{
				commonTabData.redDot = "MAIN_ACCOUNT/HEAD";
			}
			_listTopTab.Add(commonTabData);
			CommonTabData commonTabData2 = GenericPool<CommonTabData>.Get();
			commonTabData2.SetBaseInfo(1, 967uL, 0);
			_listTopTab.Add(commonTabData2);
			if (_userBaseSimple == null)
			{
				CommonTabData commonTabData3 = GenericPool<CommonTabData>.Get();
				commonTabData3.SetBaseInfo(2, 968uL, 0);
				commonTabData3.redDot = "MAIN_ACCOUNT/LEVEL";
				_listTopTab.Add(commonTabData3);
				CommonTabData commonTabData4 = GenericPool<CommonTabData>.Get();
				commonTabData4.SetBaseInfo(3, 2248uL, 0);
				if (_userBaseSimple == null)
				{
					commonTabData4.redDot = "MAIN_ACCOUNT/HEAD";
				}
				_listTopTab.Add(commonTabData4);
				CommonTabData commonTabData5 = GenericPool<CommonTabData>.Get();
				commonTabData5.SetBaseInfo(4, 110193uL, 0);
				_listTopTab.Add(commonTabData5);
			}
		}
		monoData.ComTitleBar.ScrollClear();
		monoData.ComTitleBar.ClearSelect();
		monoData.ComTitleBar.SetTitle(889);
		monoData.ComTitleBar.SetReturnCallBack(OnButtonReturnClick);
		monoData.ComTitleBar.SetSelectChangeCallback(OnTopTabSelectChange);
		monoData.ComTitleBar.UpdateScrollView(_listTopTab, _topTabIndex);
		if (monoData.ComTitleBar.gameObject.GetComponent<Canvas>() == null)
		{
			monoData.ComTitleBar.gameObject.AddComponent<Canvas>();
		}
		Canvas component = monoData.ComTitleBar.gameObject.GetComponent<Canvas>();
		component.overrideSorting = true;
		component.sortingLayerName = "UI";
		component.sortingOrder = SortingOrder + 21;
		Component[] components = GetComponents<BaseRaycaster>();
		Component[] array = components;
		for (int i = 0; i < array.Length; i++)
		{
			Type type = array[i].GetType();
			if (monoData.ComTitleBar.GetComponent(type) == null)
			{
				monoData.ComTitleBar.gameObject.AddComponent(type);
			}
		}
	}

	private void OnTopTabSelectChange(int oldIndex, int newIndex)
	{
		OnOldTopTap(oldIndex);
		ChildLayerOffset = 0;
		switch (newIndex)
		{
		case 0:
			MonoSingleton<UIViewManager>.Instance.SafeOpenScreen("UserInfoPanelController", Data, "UserInfoWindowController");
			monoData.goBg.SetActive(value: false);
			monoData.goBg2.SetActive(value: true);
			break;
		case 1:
		{
			UIPerformanceHistoryParamData uIPerformanceHistoryParamData = GenericPool<UIPerformanceHistoryParamData>.Get();
			if (_userBaseSimple == null)
			{
				ModelPlayer model = ModelFacade4All.GetModel<ModelPlayer>();
				uIPerformanceHistoryParamData.userId = model.UserData.userId;
			}
			else
			{
				uIPerformanceHistoryParamData.userId = _userBaseSimple.UserId;
			}
			MonoSingleton<UIViewManager>.Instance.SafeOpenScreen("PerformanceHistoryPanelController", uIPerformanceHistoryParamData, "UserInfoWindowController");
			monoData.goBg.SetActive(value: true);
			monoData.goBg2.SetActive(value: true);
			break;
		}
		case 2:
			MonoSingleton<UIViewManager>.Instance.SafeOpenScreen("LevelRewardPanelController", "UserInfoWindowController");
			monoData.goBg.SetActive(value: false);
			monoData.goBg2.SetActive(value: false);
			break;
		case 3:
			monoData.goBg.SetActive(value: true);
			monoData.goBg2.SetActive(value: true);
			monoData.goIndividuation.SetActive(value: true);
			_leftTabIndex = 0;
			RefreshLeftTab();
			break;
		case 4:
			MonoSingleton<UIViewManager>.Instance.SafeOpenScreen("UserCreditPanelController", "UserInfoWindowController");
			monoData.goBg.SetActive(value: true);
			monoData.goBg2.SetActive(value: false);
			break;
		}
		_topTabIndex = newIndex;
	}

	private void OnOldTopTap(int oldIndex)
	{
		switch (oldIndex)
		{
		case 0:
			MonoSingleton<UIViewManager>.Instance.CloseScreen("UserInfoPanelController");
			MonoSingleton<UIViewManager>.Instance.CloseScreen("UserViewPanelController");
			break;
		case 1:
			MonoSingleton<UIViewManager>.Instance.CloseScreen("PerformanceHistoryPanelController");
			break;
		case 2:
			MonoSingleton<UIViewManager>.Instance.CloseScreen("LevelRewardPanelController");
			break;
		case 3:
			monoData.goIndividuation.SetActive(value: false);
			OnOldLeftTab(_leftTabIndex);
			break;
		case 4:
			MonoSingleton<UIViewManager>.Instance.CloseScreen("UserCreditPanelController");
			break;
		}
	}

	private void RefreshLeftTab()
	{
		if (_listLeftTab.Count == 0)
		{
			CommonTabData commonTabData = GenericPool<CommonTabData>.Get();
			commonTabData.SetBaseInfo(0, 131uL, 2133);
			commonTabData.SetTabRedDot("MAIN_ACCOUNT/HEAD/DECORATION", 1);
			_listLeftTab.Add(commonTabData);
			CommonTabData commonTabData2 = GenericPool<CommonTabData>.Get();
			commonTabData2.SetBaseInfo(1, 132uL, 2134);
			commonTabData2.SetTabRedDot("MAIN_ACCOUNT/HEAD/DECORATION", 2);
			_listLeftTab.Add(commonTabData2);
			CommonTabData commonTabData3 = GenericPool<CommonTabData>.Get();
			commonTabData3.SetBaseInfo(2, 882uL, 2136);
			commonTabData3.SetTabRedDot("MAIN_ACCOUNT/HEAD/DECORATION", 3);
			_listLeftTab.Add(commonTabData3);
			CommonTabData commonTabData4 = GenericPool<CommonTabData>.Get();
			commonTabData4.SetBaseInfo(3, 883uL, 2131);
			commonTabData4.SetTabRedDot("MAIN_ACCOUNT/HEAD/DECORATION", 4);
			_listLeftTab.Add(commonTabData4);
			CommonTabData commonTabData5 = GenericPool<CommonTabData>.Get();
			commonTabData5.SetBaseInfo(4, 5225uL, 0);
			commonTabData5.SetTabRedDot("MAIN_ACCOUNT/HEAD/DECORATION", 5);
			_listLeftTab.Add(commonTabData5);
			CommonTabData commonTabData6 = GenericPool<CommonTabData>.Get();
			commonTabData6.SetBaseInfo(5, 5226uL, 2132);
			commonTabData6.SetTabRedDot("MAIN_ACCOUNT/HEAD/DECORATION", 6);
			_listLeftTab.Add(commonTabData6);
			CommonTabData commonTabData7 = GenericPool<CommonTabData>.Get();
			commonTabData7.SetBaseInfo(6, 5227uL, 0);
			commonTabData7.SetTabRedDot("MAIN_ACCOUNT/HEAD/DECORATION", 7);
			_listLeftTab.Add(commonTabData7);
			CommonTabData commonTabData8 = GenericPool<CommonTabData>.Get();
			commonTabData8.SetBaseInfo(7, 5228uL, 0);
			commonTabData8.SetTabRedDot("MAIN_ACCOUNT/HEAD/DECORATION", 8);
			_listLeftTab.Add(commonTabData8);
		}
		monoData.scrollLeftTab.ClearSelect();
		monoData.scrollLeftTab.Clear();
		monoData.scrollLeftTab.SetSelectChangeCallback(OnLeftTabSelectChange);
		monoData.scrollLeftTab.UpdateScrollView(_listLeftTab, _leftTabIndex);
	}

	private void OnLeftTabSelectChange(int oldIndex, int newIndex)
	{
		OnOldLeftTab(oldIndex);
		monoData.goBg.SetActive(newIndex != 7);
		_leftTabIndex = newIndex;
		switch (newIndex)
		{
		case 0:
			MonoSingleton<UIViewManager>.Instance.OpenScreen("UserHeadPanelController", "UserInfoWindowController");
			break;
		case 1:
			MonoSingleton<UIViewManager>.Instance.OpenScreen("UserHeadFramePanelController", "UserInfoWindowController");
			break;
		case 2:
			MonoSingleton<UIViewManager>.Instance.OpenScreen("UserPersonalCardPanelController", "UserInfoWindowController");
			break;
		case 3:
			MonoSingleton<UIViewManager>.Instance.OpenScreen("UserBubblePanelController", "UserInfoWindowController");
			break;
		case 4:
			MonoSingleton<UIViewManager>.Instance.OpenScreen("UserTitlePanelController", "UserInfoWindowController");
			break;
		case 5:
			MonoSingleton<UIViewManager>.Instance.OpenScreen("UserLoadingBroderPanelController", "UserInfoWindowController");
			break;
		case 6:
			MonoSingleton<UIViewManager>.Instance.OpenScreen("UserEntryPanelController", "UserInfoWindowController");
			break;
		case 7:
			MonoSingleton<UIViewManager>.Instance.OpenScreen("UserActionPanelController", "UserInfoWindowController");
			break;
		}
	}

	private void OnOldLeftTab(int index)
	{
		switch (index)
		{
		case 0:
			MonoSingleton<UIViewManager>.Instance.CloseScreen("UserHeadPanelController");
			break;
		case 1:
			MonoSingleton<UIViewManager>.Instance.CloseScreen("UserHeadFramePanelController");
			break;
		case 2:
			MonoSingleton<UIViewManager>.Instance.CloseScreen("UserPersonalCardPanelController");
			break;
		case 3:
			MonoSingleton<UIViewManager>.Instance.CloseScreen("UserBubblePanelController");
			break;
		case 4:
			MonoSingleton<UIViewManager>.Instance.CloseScreen("UserTitlePanelController");
			break;
		case 5:
			MonoSingleton<UIViewManager>.Instance.CloseScreen("UserLoadingBroderPanelController");
			break;
		case 6:
			MonoSingleton<UIViewManager>.Instance.CloseScreen("UserEntryPanelController");
			break;
		case 7:
			MonoSingleton<UIViewManager>.Instance.CloseScreen("UserActionPanelController");
			break;
		}
	}

	private void OnGainLevelRewardSignal()
	{
		monoData.ComTitleBar.UpdateScrollView(_listTopTab, _topTabIndex);
	}

	private void OnShowDecorationSignal(int tabIndex)
	{
		monoData.ComTitleBar.SetSelect(3);
		monoData.scrollLeftTab.SetSelect(tabIndex);
	}

	private void OnUserInfoBtnViewClickSignal(uint userId)
	{
		UIUserViewPanelParamData uIUserViewPanelParamData = new UIUserViewPanelParamData();
		uIUserViewPanelParamData.userId = userId;
		MonoSingleton<UIViewManager>.Instance.CloseScreen("UserInfoPanelController");
		MonoSingleton<UIViewManager>.Instance.OpenScreen("UserViewPanelController", uIUserViewPanelParamData, "UserInfoWindowController");
	}

	private void OnUserInfoGBShowSignal(bool bValue)
	{
		monoData.goBg.SetActive(bValue);
	}

	private void OnUserInfoWindowRefresh(UIUserInfoParamData paramData)
	{
		if (paramData != null)
		{
			_topTabIndex = paramData.tabIndex;
			_userBaseSimple = paramData.userBaseSimple;
		}
		monoData.ComTitleBar.SetSelect(_topTabIndex);
	}

	private void OnButtonBgClick()
	{
		Signals.Get<OnUserInfoBtnBgClickSignal>().Dispatch();
	}

	private void OnButtonReturnClick()
	{
		if (_topTabIndex == 0 && MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("UserViewPanelController"))
		{
			MonoSingleton<UIViewManager>.Instance.CloseScreen("UserViewPanelController");
			MonoSingleton<UIViewManager>.Instance.OpenScreen("UserInfoPanelController", Data, "UserInfoWindowController");
		}
		else
		{
			CloseUI();
		}
	}

	protected override void AddMonoData()
	{
		base.AddMonoData();
		monoData = GetComponent<MonoUserInfoWindowController>();
	}

	protected override void AddListeners()
	{
		monoData.btnBg.onClick.AddListener(OnButtonBgClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnBg.onClick.RemoveListener(OnButtonBgClick);
	}
}
