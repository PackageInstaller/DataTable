using System.Collections.Generic;
using CSnap.Core;
using CSnap.Gameplay;
using CSnap.UIFramework;
using Model;
using ProtoObject;
using UnityEngine;
using cfg;
using cfg.common;

namespace CSnap.Client;

public class FriendMainWindowController : AWindowController
{
	private enum LanguageID
	{
		ChangeBatch = 325,
		FriendNum = 326,
		SecondTimer = 917
	}

	private MonoFriendMainWindowController monoData;

	private ModelFriend _modelFriend;

	private FRIEND_VIEW_TYPE _currentPage;

	private List<CommonTabData> _tabListData;

	private List<uint> _currInfoList;

	private uint timerId;

	private int[] _tempTabId = new int[5] { 1810, 1820, 1830, 1840, 1850 };

	private FRIEND_VIEW_TYPE[] _selectSeverPageType = new FRIEND_VIEW_TYPE[5]
	{
		FRIEND_VIEW_TYPE.ViewFriend,
		FRIEND_VIEW_TYPE.ViewApply,
		FRIEND_VIEW_TYPE.ViewRecommend,
		FRIEND_VIEW_TYPE.ViewBlack,
		FRIEND_VIEW_TYPE.ViewRecentBattle
	};

	private Dictionary<FRIEND_VIEW_TYPE, ulong> EmptyTips = new Dictionary<FRIEND_VIEW_TYPE, ulong>
	{
		[FRIEND_VIEW_TYPE.ViewFriend] = 334uL,
		[FRIEND_VIEW_TYPE.ViewApply] = 379uL,
		[FRIEND_VIEW_TYPE.ViewRecommend] = 377uL,
		[FRIEND_VIEW_TYPE.ViewBlack] = 378uL,
		[FRIEND_VIEW_TYPE.ViewRecentBattle] = 380uL
	};

	private const int MaxFriendSlot_GameConstId = 10019;

	private const int FriendRecommendClickGap_GameConstId = 10018;

	private int _friendRecommendClickGap;

	private long _friendRecommendClickTimer;

	private const int _maxLength = 30;

	private uint _refreshTimer;

	private int _refreshCD;

	private string _refreshCDStr = string.Empty;

	protected override void OnOpen()
	{
		if (_modelFriend == null)
		{
			_modelFriend = ModelFacade4All.GetModel<ModelFriend>();
		}
		if (Data != null)
		{
			FriendMainWindowData friendMainWindowData = Data as FriendMainWindowData;
			_currentPage = friendMainWindowData.tabType;
		}
		if (_friendRecommendClickGap <= 0)
		{
			_friendRecommendClickGap = PbConfigManager.GetTables().TbGameConst.Get(10018).IntData;
		}
		UIUtils.SetActive(monoData.scrollList.gameObject, flag: false);
		UIUtils.SetActive(monoData.goEmpty.gameObject, flag: false);
		UIUtils.SetActive(monoData.goInput, flag: false);
		UIUtils.SetActive(monoData.goControlBtn, flag: false);
		UIUtils.SetActive(monoData.goFriendNum, flag: false);
		UIUtils.SetActive(monoData.goBlacklistInfo, flag: false);
		UIUtils.SetActive(monoData.goApplicationBtnGrp, flag: false);
		UIUtils.SetActive(monoData.btnRefresh.gameObject, flag: false);
		Signals.Get<UpdateFriendDataRefresh>().AddListener(OnUpdateFriendDataRefresh);
		Signals.Get<UpdateFriendInfoRefresh>().AddListener(OnUpdateSingleFriend);
		Signals.Get<FriendPanelRefresh>().AddListener(OnFriendPanelRefresh);
		Signals.Get<SearchFriendSignal>().AddListener(OnSearchFriendSignal);
		_modelFriend.IsControlMode = false;
		UIUtils.SetActive(monoData.btnDelete.gameObject, monoData.inputText.text.Length > 0);
	}

	protected override void OnClose()
	{
		Signals.Get<UpdateFriendDataRefresh>().RemoveListener(OnUpdateFriendDataRefresh);
		Signals.Get<UpdateFriendInfoRefresh>().RemoveListener(OnUpdateSingleFriend);
		Signals.Get<FriendPanelRefresh>().RemoveListener(OnFriendPanelRefresh);
		Signals.Get<SearchFriendSignal>().RemoveListener(OnSearchFriendSignal);
		StopRefreshTimer();
	}

	protected override void OnReset()
	{
		RefreshTopTab();
	}

	public List<CommonTabData> GetMainTabListData()
	{
		List<CommonTabData> list = new List<CommonTabData>();
		Tables tables = PbConfigManager.GetTables();
		ModelFunction model = ModelFacade4Lobby.GetModel<ModelFunction>();
		for (int i = 0; i < _tempTabId.Length; i++)
		{
			if (model.IsfunctionOpen(_tempTabId[i]))
			{
				FunctionOpen functionOpen = tables.TbFunctionOpen.Get(_tempTabId[i]);
				CommonTabData commonTabData = new CommonTabData((int)_selectSeverPageType[i], (ulong)functionOpen.FunctionName);
				_ = _selectSeverPageType[i];
				commonTabData.redDot = _modelFriend.GetRedDotNames(_selectSeverPageType[i]);
				list.Add(commonTabData);
			}
		}
		return list;
	}

	protected void RefreshTopTab()
	{
		_tabListData = GetMainTabListData();
		monoData.ComTitleBar.ClearSelect();
		monoData.ComTitleBar.SetSelectChangeCallback(OnClickTabBtn);
		monoData.ComTitleBar.UpdateScrollView(_tabListData, (int)_currentPage);
	}

	private void OnFriendPanelRefresh(int curIndex)
	{
		if (_currentPage == (FRIEND_VIEW_TYPE)curIndex)
		{
			RefreshCurrentPage();
		}
	}

	private void OnUpdateSingleFriend(uint uid)
	{
		int num = _currInfoList.IndexOf(uid);
		if (num >= 0)
		{
			monoData.scrollList.UpdateItem(num);
		}
	}

	private void OnUpdateFriendDataRefresh(int type)
	{
		if (_currentPage == (FRIEND_VIEW_TYPE)type)
		{
			FriendRequestData((FRIEND_VIEW_TYPE)type);
		}
	}

	private void RefreshCurrentPage()
	{
		_currInfoList = _modelFriend.GetViewTypeList(_currentPage);
		_currInfoList.Sort(_modelFriend.FriendListSort);
		List<FriendCellData> list = new List<FriendCellData>();
		for (int i = 0; i < _currInfoList.Count; i++)
		{
			list.Add(new FriendCellData
			{
				friendUID = _currInfoList.get_Item(i),
				viewType = _currentPage
			});
		}
		RefreshList(list);
		monoData.inputText.text = string.Empty;
		UIUtils.SetActive(monoData.goInput, _currentPage == FRIEND_VIEW_TYPE.ViewRecommend);
		UIUtils.SetActive(monoData.goFriendNum, _currentPage == FRIEND_VIEW_TYPE.ViewFriend);
		UIUtils.SetActive(monoData.goApplicationBtnGrp, _currentPage == FRIEND_VIEW_TYPE.ViewApply && _currInfoList.Count > 0);
		UIUtils.SetActive(monoData.btnRefresh.gameObject, _currentPage == FRIEND_VIEW_TYPE.ViewRecommend);
		if (_currentPage == FRIEND_VIEW_TYPE.ViewRecommend)
		{
			UpdateRefreshBtn();
		}
		UIUtils.SetActive(monoData.goBlacklistInfo, _currentPage == FRIEND_VIEW_TYPE.ViewBlack);
		if (_currentPage == FRIEND_VIEW_TYPE.ViewFriend && _currInfoList.Count > 0)
		{
			UIUtils.SetActive(monoData.goControlBtn, flag: true);
			OnClickBtnControlOut();
		}
		else
		{
			UIUtils.SetActive(monoData.goControlBtn, flag: false);
		}
		GameConst gameConst = PbConfigManager.GetTables().TbGameConst.Get(10019);
		int num = 0;
		int count = _currInfoList.Count;
		if (gameConst != null && gameConst.IntData > 0)
		{
			num = gameConst.IntData;
		}
		LocalizationManager.Instance.TryGetLanguage(Util.EnumValue(LanguageID.FriendNum), out var value);
		monoData.txtFriendNum.SetText($"[  {value}  {count}<color=#787878>/{num}</color>  ]");
	}

	private void RefreshList(List<FriendCellData> list)
	{
		if (list.Count > 0)
		{
			UIUtils.SetActive(monoData.scrollList.gameObject, flag: true);
			UIUtils.SetActive(monoData.goEmpty.gameObject, flag: false);
			monoData.scrollList.InitScrollView();
			monoData.scrollList.scrollView.velocity = Vector2.zero;
			monoData.scrollList.UpdateScrollView(list);
			return;
		}
		monoData.scrollList.Clear();
		UIUtils.SetActive(monoData.scrollList.gameObject, flag: false);
		UIUtils.SetActive(monoData.goEmpty.gameObject, flag: true);
		if (EmptyTips.ContainsKey(_currentPage))
		{
			monoData.txtEmpty.SetText(EmptyTips.get_Item(_currentPage));
		}
		else if (_currentPage == FRIEND_VIEW_TYPE.ViewRecommend)
		{
			if (monoData.inputText.text.Length > 0)
			{
				monoData.txtEmpty.SetText(EmptyTips.get_Item(FRIEND_VIEW_TYPE.ViewFriend));
			}
			else
			{
				monoData.txtEmpty.SetText(987uL);
			}
		}
		else
		{
			monoData.txtEmpty.SetText(EmptyTips.get_Item(FRIEND_VIEW_TYPE.ViewFriend));
		}
	}

	private void FriendRequestData(FRIEND_VIEW_TYPE type)
	{
		_modelFriend.SetRedArrayChecked(type);
		_currentPage = type;
		_modelFriend.Req_ViewFriend(_currentPage);
	}

	private void OnInputValueChanged(string newValue)
	{
		string text = newValue.Replace("\n", string.Empty).Replace(" ", string.Empty);
		if (text.Length > 30)
		{
			text = text.Substring(0, 30);
		}
		if (monoData.inputText.text != text)
		{
			monoData.inputText.text = text;
		}
		UIUtils.SetActive(monoData.btnDelete.gameObject, text.Length > 0);
	}

	private void OnSearchFriendSignal()
	{
		if (_currentPage == FRIEND_VIEW_TYPE.ViewRecommend)
		{
			List<uint> serchList = _modelFriend.GetSerchList();
			List<FriendCellData> list = new List<FriendCellData>();
			if (serchList.Count <= 0)
			{
				MonoSingleton<UIViewManager>.Instance.ShowMessageTips(9039uL);
			}
			for (int i = 0; i < serchList.Count; i++)
			{
				list.Add(new FriendCellData
				{
					friendUID = serchList.get_Item(i),
					viewType = _currentPage
				});
			}
			RefreshList(list);
		}
	}

	private void OnRefreshBtnCoolDown()
	{
		MonoSingleton<TimerManager>.Instance.RemoveTimer(timerId);
	}

	private void OnClickTabBtn(int oldIndex, int newIndex)
	{
		if (newIndex >= 0)
		{
			if (oldIndex > -1)
			{
				GetComponent<Animation>().Play("Ani_FriendMainWindowController_Cut");
			}
			FriendRequestData((FRIEND_VIEW_TYPE)_tabListData.get_Item(newIndex).index);
		}
	}

	private void OnClickAgreeAllBtn()
	{
		if (_currInfoList != null && _currInfoList.Count != 0)
		{
			_modelFriend.Req_DealAllFriendApplication(isAgree: true);
		}
	}

	private void OnClickRefuseAllBtn()
	{
		if (_currInfoList != null && _currInfoList.Count != 0)
		{
			_modelFriend.Req_DealAllFriendApplication(isAgree: false);
		}
	}

	private void OnClickAddDeleteBtn()
	{
		if (!string.IsNullOrEmpty(monoData.inputText.text))
		{
			monoData.inputText.text = string.Empty;
			UIUtils.SetActive(monoData.btnRefresh.gameObject, flag: true);
			_modelFriend.Req_ViewFriend(_currentPage);
		}
	}

	private void OnClickAddSearchBtn()
	{
		string text = monoData.inputText.text;
		if (string.IsNullOrEmpty(text))
		{
			MonoSingleton<UIViewManager>.Instance.ShowMessageTips(798uL);
			return;
		}
		UIUtils.SetActive(monoData.btnRefresh.gameObject, flag: false);
		_modelFriend.Req_SearchFriend(text);
	}

	private void OnClickRefreshBtn()
	{
		long serverTimeStamp = Util.GetServerTimeStamp();
		if (serverTimeStamp < _friendRecommendClickTimer + _friendRecommendClickGap)
		{
			MonoSingleton<UIViewManager>.Instance.ShowMessageTips(381uL);
			return;
		}
		_modelFriend.Req_RecommendFriends();
		_friendRecommendClickTimer = serverTimeStamp;
		StartRefreshTimer();
	}

	private void UpdateRefreshBtn()
	{
		if (_refreshCD > 0)
		{
			if (string.IsNullOrEmpty(_refreshCDStr))
			{
				LocalizationManager.Instance.TryGetLanguage(325uL, out var value);
				LocalizationManager.Instance.TryGetLanguage(917uL, out var value2);
				_refreshCDStr = value + value2;
			}
			monoData.txtRefresh.SetText(string.Format(_refreshCDStr, IntToStringCache.ToStringCached(_refreshCD)));
			_refreshCD--;
		}
		else
		{
			StopRefreshTimer();
		}
	}

	private void StartRefreshTimer()
	{
		if (_refreshTimer == 0)
		{
			_refreshCD = _friendRecommendClickGap;
			monoData.btnRefresh.isGrey = true;
			monoData.btnRefresh.interactable = false;
			_refreshTimer = MonoSingleton<TimerManager>.Instance.AddTimer(UpdateRefreshBtn, 0f, -1, 1f);
		}
	}

	private void StopRefreshTimer()
	{
		_refreshCD = 0;
		monoData.btnRefresh.isGrey = false;
		monoData.btnRefresh.interactable = true;
		monoData.txtRefresh.SetText(325uL);
		if (_refreshTimer != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_refreshTimer);
			_refreshTimer = 0u;
		}
	}

	private void OnClickBtnControl()
	{
		UIUtils.SetActive(monoData.btnControl.gameObject, flag: false);
		UIUtils.SetActive(monoData.btnControlOut.gameObject, flag: true);
		if (!_modelFriend.IsControlMode)
		{
			_modelFriend.IsControlMode = true;
			Signals.Get<UpdateFriendCellBtn>().Dispatch();
		}
	}

	private void OnClickBtnControlOut()
	{
		UIUtils.SetActive(monoData.btnControl.gameObject, flag: true);
		UIUtils.SetActive(monoData.btnControlOut.gameObject, flag: false);
		if (_modelFriend.IsControlMode)
		{
			_modelFriend.IsControlMode = false;
			Signals.Get<UpdateFriendCellBtn>().Dispatch();
		}
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoFriendMainWindowController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.inputText.onValueChanged.AddListener(OnInputValueChanged);
		monoData.btnControl.onClick.AddListener(OnClickBtnControl);
		monoData.btnControlOut.onClick.AddListener(OnClickBtnControlOut);
		monoData.btnDelete.onClick.AddListener(OnClickAddDeleteBtn);
		monoData.btnSearch.onClick.AddListener(OnClickAddSearchBtn);
		monoData.btnRefresh.onClick.AddListener(OnClickRefreshBtn);
		monoData.btnAgreeAll.onClick.AddListener(OnClickAgreeAllBtn);
		monoData.btnRefuseAll.onClick.AddListener(OnClickRefuseAllBtn);
	}

	protected override void RemoveListeners()
	{
		monoData.inputText.onValueChanged.RemoveListener(OnInputValueChanged);
		monoData.btnControl.onClick.RemoveListener(OnClickBtnControl);
		monoData.btnControlOut.onClick.RemoveListener(OnClickBtnControlOut);
		monoData.btnDelete.onClick.RemoveListener(OnClickAddDeleteBtn);
		monoData.btnSearch.onClick.RemoveListener(OnClickAddSearchBtn);
		monoData.btnRefresh.onClick.RemoveListener(OnClickRefreshBtn);
		monoData.btnAgreeAll.onClick.RemoveListener(OnClickAgreeAllBtn);
		monoData.btnRefuseAll.onClick.RemoveListener(OnClickRefuseAllBtn);
	}
}
