using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using CSnap.UIFramework;
using Model;
using ProtoCsmsg;
using ProtoObject;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class RankMainWindowController : AWindowController
{
	private struct RankPageData(int curStart, int cellGap)
	{
		public int curStart = curStart;

		public int cellGap = cellGap;
	}

	private MonoRankMainWindowController monoData;

	private ModelRank _modelRank;

	private RankPageData _curPageData;

	private int _curRankType;

	private List<int> _rankIndexList;

	private List<RankRule> _subTypeList;

	private RankInfo _curRankData;

	private List<CommonTabData> _topTabDataList;

	private List<CommonTabData> _leftTabDataList;

	private RankListPlayerInfoItem _selfRankItem;

	private int _curRankGap;

	private int totalCount;

	private int curIndex;

	private ScrollView scrollView;

	private uint scrollTimer;

	private int cellGap = 5;

	private bool isOnReq;

	private float position;

	private uint _timerId;

	private bool _isUp;

	protected override void OnOpen()
	{
		InitData();
		InitGO();
		InitTab();
		InitListeners();
	}

	protected override void OnReset()
	{
	}

	private void UpdateRankLimit()
	{
		RankRule rankRule = PbConfigManager.GetTables().TbRankRule.Get(_curRankType);
		_curRankGap = rankRule.RequestLimit;
	}

	protected override void OnClose()
	{
		DestroyTimer();
		ClearListeners();
		ClearData();
	}

	private void OnBtnReturnClick()
	{
		_curRankType = 0;
		MonoSingleton<UIViewManager>.Instance.CloseScreen("RankMainWindowController");
	}

	private void InitData()
	{
		if (_modelRank == null)
		{
			_modelRank = ModelFacade4Lobby.GetModel<ModelRank>();
		}
		_rankIndexList = CollectionPool<List<int>, int>.Get();
		_subTypeList = CollectionPool<List<RankRule>, RankRule>.Get();
		_topTabDataList = CollectionPool<List<CommonTabData>, CommonTabData>.Get();
		_leftTabDataList = CollectionPool<List<CommonTabData>, CommonTabData>.Get();
		position = 0f;
		curIndex = 0;
		DestroyTimer();
	}

	private void InitTab()
	{
		List<RankRule> tabList = CollectionPool<List<RankRule>, RankRule>.Get();
		_modelRank.GetRankTabCfgList(ref tabList);
		if (Data != null)
		{
			RankWindowParam rankWindowParam = Data as RankWindowParam;
			_curRankType = rankWindowParam.rankType;
		}
		int defIndex = 0;
		for (int i = 0; i < tabList.Count; i++)
		{
			RankRule rankRule = tabList.get_Item(i);
			CommonTabData commonTabData = new CommonTabData(rankRule.Id, (ulong)rankRule.RankGroupName, rankRule.TableIcon);
			commonTabData.SetClickFunc(IsRankTypeSelect);
			_topTabDataList.Add(commonTabData);
			if (_curRankType == rankRule.Id)
			{
				defIndex = i;
			}
		}
		monoData.ComTitleBar.UpdateScrollView(_topTabDataList, defIndex);
	}

	private void InitGO()
	{
		scrollView = monoData.scrollRankList.GetComponent<ScrollView>();
		_selfRankItem = monoData.RankListPlayerInfoItem.GetComponent<RankListPlayerInfoItem>();
		UIUtils.SetActive(_selfRankItem.gameObject, flag: false);
	}

	private void InitListeners()
	{
		Signals.Get<RankOpenWindow>().AddListener(ChangeRankType);
		Signals.Get<RankScrollViewCellChanged>().AddListener(ScrollCellUpdated);
		Signals.Get<RankServerDataUpdated>().AddListener(UpdateRankListData);
		Signals.Get<TimeDay4Signal>().AddListener(NewDayCheck);
		monoData.ComTitleBar.SetTitle(43014);
		monoData.ComTitleBar.SetReturnCallBack(OnBtnReturnClick);
	}

	private void ClearData()
	{
		ClearRankData();
		CollectionPool<List<int>, int>.Release(_rankIndexList);
		CollectionPool<List<RankRule>, RankRule>.Release(_subTypeList);
		CollectionPool<List<CommonTabData>, CommonTabData>.Release(_leftTabDataList);
		CollectionPool<List<CommonTabData>, CommonTabData>.Release(_topTabDataList);
	}

	private void ClearListeners()
	{
		Signals.Get<RankOpenWindow>().RemoveListener(ChangeRankType);
		Signals.Get<RankServerDataUpdated>().RemoveListener(UpdateRankListData);
		Signals.Get<RankScrollViewCellChanged>().RemoveListener(ScrollCellUpdated);
		Signals.Get<TimeDay4Signal>().RemoveListener(NewDayCheck);
	}

	private void IsRankTypeSelect(int index, bool isSelect)
	{
		if (isSelect)
		{
			if (_curRankType != index)
			{
				GetComponent<Animation>().Play("Ani_RankMainWindowController_Cut");
			}
			OnChangeRankType(index, isMainTypeChanged: true);
		}
	}

	private void IsSubRankTypeSelect(int index, bool isSelect)
	{
		if (isSelect)
		{
			OnChangeRankType(index);
		}
	}

	private void ChangeRankType(int newRankType)
	{
		List<RankRule> tabList = CollectionPool<List<RankRule>, RankRule>.Get();
		_modelRank.GetRankTabCfgList(ref tabList);
		int mainRankType = _modelRank.GetRankTypeBySubType(newRankType);
		int num = tabList.FindIndex((RankRule rule) => rule.Id == mainRankType);
		if (num >= 0)
		{
			monoData.ComTitleBar.SetSelect(num);
			OnChangeRankType(newRankType, isMainTypeChanged: true);
		}
	}

	private void OnChangeRankType(int rankType, bool isMainTypeChanged = false)
	{
		DestroyTimer();
		ClearRankData();
		_curRankType = rankType;
		UpdateRankLimit();
		_curPageData = new RankPageData(1, 5);
		_modelRank.ReqRankDataByNum(rankType, _curPageData.curStart, _curRankGap);
		UIUtils.SetActive(monoData.goPVPHint, _curRankType == 17);
		if (_curRankType == 0)
		{
			int mainRankType = _modelRank.GetRankTypeBySubType(rankType);
			List<RankRule> tabList = CollectionPool<List<RankRule>, RankRule>.Get();
			_modelRank.GetRankTabCfgList(ref tabList);
			tabList.FindIndex((RankRule rule) => rule.Id == mainRankType);
			monoData.ComTitleBar.SetSelect(rankType);
		}
		if (isMainTypeChanged)
		{
			RefreshSubType();
		}
		RefreshRatingName();
		ClearPosition();
	}

	private void RefreshSubType()
	{
	}

	private void RefreshRatingName()
	{
		RankRule rankRule = PbConfigManager.GetTables().TbRankRule.Get(_curRankType);
		LocalizationManager.Instance.TryGetLanguage((ulong)rankRule.RatingName, out var value);
		monoData.txtLevel.SetText(value);
	}

	private void UpdateSelfRank()
	{
		RankData selfRankData = _curRankData.GetSelfRankData();
		_selfRankItem.RefreshSelfData(selfRankData, _curRankType);
	}

	private void UpdateRankListData(SC_GetRank msg = null)
	{
		SetIsOnReq(isOn: false);
		UIUtils.SetActive(_selfRankItem.gameObject, flag: true);
		if (msg != null && _curRankType == msg.RankType)
		{
			if (_curRankData == null)
			{
				_curRankData = new RankInfo(msg, _curRankGap);
			}
			else
			{
				_curRankData.UpdateRankList(msg);
			}
			RefreshRankListUI();
		}
	}

	private void RefreshRankListUI()
	{
		if (_timerId == 0)
		{
			monoData.goLoadingB.SetActive(value: false);
			monoData.goLoadingT.SetActive(value: false);
			monoData.scrollRankList.InitScrollView();
			monoData.scrollRankList.Clear();
			monoData.scrollRankList.UpdateScrollView(_curRankData.showRankList);
			SetPosition();
			monoData.scrollRankList.GetComponent<ScrollView>();
			scrollView.enabled = true;
			bool active = _curRankData == null || _curRankData.showRankList.Count == 0;
			monoData.goEmpty.SetActive(active);
			UpdateSelfRank();
		}
	}

	private void ClearRankData()
	{
		if (_curRankData != null)
		{
			_curRankData.Dispose();
			_curRankData = null;
		}
		if (_rankIndexList != null && _rankIndexList.Count > 0)
		{
			_rankIndexList.Clear();
		}
		curIndex = 0;
		monoData.scrollRankList.Clear();
	}

	private void ScrollCellUpdated(int index)
	{
		if (position != -1f)
		{
			return;
		}
		if (index == 0)
		{
			curIndex = 0;
		}
		if ((index + 1) % _curRankGap != 0 || index == curIndex)
		{
			return;
		}
		bool flag = index < curIndex;
		curIndex = index;
		int num = _curRankData.totalCount;
		if (index != 0 && index != num - 1)
		{
			int num2 = (flag ? (index + 1 - _curRankGap + 1) : (index + 2));
			position = GetPosition();
			int filters = PbConfigManager.GetTables().TbRankRule.Get(_curRankType).Filters;
			if (num2 <= filters)
			{
				_modelRank.ReqRankDataByNum(_curRankType, num2, _curRankGap);
				SetIsOnReq(isOn: true, flag);
			}
		}
	}

	private void ScrollCellUpdated_old(int index)
	{
		if (isOnReq)
		{
			return;
		}
		int filters = PbConfigManager.GetTables().TbRankRule.Get(_curRankType).Filters;
		if (_rankIndexList.Count < cellGap)
		{
			_rankIndexList.Add(index);
			if ((index + 1 + _curRankGap - cellGap) % _curRankGap == 0)
			{
				int num = index + _curRankGap - cellGap + 2;
				if (num < filters)
				{
					math.min(index + _curRankGap - cellGap + _curRankGap + 1, filters);
					SetIsOnReq(isOn: true);
					_modelRank.ReqRankDataByNum(_curRankType, num, _curRankGap);
					position = GetPosition();
				}
			}
		}
		else if (index < _rankIndexList.get_Item(0))
		{
			_rankIndexList.Insert(0, index);
			_rankIndexList.RemoveAt(_rankIndexList.Count - 1);
			if ((index + 1 + cellGap) % _curRankGap == 0 && index + 1 + cellGap - _curRankGap > 1)
			{
				int start = math.max(1, index - _curRankGap + cellGap - _curRankGap + 2);
				SetIsOnReq(isOn: true);
				_modelRank.ReqRankDataByNum(_curRankType, start, _curRankGap);
				monoData.scrollRankList.GetComponent<ScrollView>();
				position = GetPosition();
			}
		}
		else
		{
			if (index <= _rankIndexList.get_Item(_rankIndexList.Count - 1))
			{
				return;
			}
			_rankIndexList.Add(index);
			_rankIndexList.RemoveAt(0);
			if ((index + 1 + _curRankGap - cellGap) % _curRankGap == 0)
			{
				int num2 = index + _curRankGap - cellGap + 2;
				if (num2 < filters)
				{
					math.min(index + _curRankGap - cellGap + _curRankGap + 1, filters);
					SetIsOnReq(isOn: true);
					_modelRank.ReqRankDataByNum(_curRankType, num2, _curRankGap);
					monoData.scrollRankList.GetComponent<ScrollView>();
					position = GetPosition();
				}
			}
		}
	}

	private float GetPosition()
	{
		ScrollView component = monoData.scrollRankList.GetComponent<ScrollView>();
		return (1f - component.verticalNormalizedPosition) * component.content.rect.height;
	}

	private void SetPosition()
	{
		ScrollView component = monoData.scrollRankList.GetComponent<ScrollView>();
		component.verticalNormalizedPosition = 1f - position / component.content.rect.height;
		ClearPosition();
	}

	private void ClearPosition()
	{
		position = -1f;
	}

	private void SetIsOnReq(bool isOn, bool isUp = false)
	{
		if (isOn)
		{
			if (_timerId == 0)
			{
				isOnReq = isOn;
				_isUp = isUp;
				monoData.goLoadingT.SetActive(isUp);
				monoData.goLoadingB.SetActive(!isUp);
				monoData.scrollRankList.GetComponent<ScrollView>();
				scrollView.enabled = false;
				scrollView.velocity = Vector2.zero;
				_timerId = MonoSingleton<TimerManager>.Instance.AddTimer(CheckData, 0.5f, -1, 0.5f);
			}
		}
		else
		{
			isOnReq = isOn;
		}
	}

	private void CheckData()
	{
		DestroyTimer();
		if (!isOnReq)
		{
			RefreshRankListUI();
		}
	}

	private void DestroyTimer()
	{
		if (_timerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_timerId);
			_timerId = 0u;
		}
	}

	private void NewDayCheck()
	{
		if (_curRankType == 17)
		{
			MessageBoxData messageBoxData = new MessageBoxData(6, 104, 8112);
			messageBoxData.closeCallBack = OnBtnReturnClick;
			messageBoxData.confirmCallBack = OnBtnReturnClick;
			MonoSingleton<UIViewManager>.Instance.ShowMessageBox(messageBoxData);
		}
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoRankMainWindowController>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
