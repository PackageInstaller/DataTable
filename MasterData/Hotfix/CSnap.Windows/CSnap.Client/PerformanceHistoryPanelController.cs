using System.Collections.Generic;
using CSnap.Core;
using CSnap.UIFramework;
using Model;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class PerformanceHistoryPanelController : APanelController
{
	private MonoPerformanceHistoryPanelController monoData;

	private Animation _rootAnim;

	private uint _userId;

	private int _gameModeGroupId;

	private int _leftTabIndex;

	private bool _bRequestMoreData;

	private List<CommonTabData> _listLeftTab;

	private List<FSettlementBaseShow> _listPerformanceData;

	private bool _bSelf
	{
		get
		{
			ModelPlayer model = ModelFacade4All.GetModel<ModelPlayer>();
			return _userId == model.UserData.userId;
		}
	}

	protected override void OnOpen()
	{
		_rootAnim = GetComponent<Animation>();
		if (Data is UIPerformanceHistoryParamData uIPerformanceHistoryParamData)
		{
			_userId = uIPerformanceHistoryParamData.userId;
		}
		if (_userId != 0)
		{
			_listLeftTab = CollectionPool<List<CommonTabData>, CommonTabData>.Get();
			_listPerformanceData = CollectionPool<List<FSettlementBaseShow>, FSettlementBaseShow>.Get();
			Signals.Get<QueryPerformanceHistorySignal>().AddListener(OnQueryPerformanceHistorySignal);
			Signals.Get<ShowPerformanceHistorySignal>().AddListener(OnShowPerformanceHistorySignal);
			Signals.Get<UserPHProhibitSignal>().AddListener(OnUserPHProhibitSignal);
			Refresh();
		}
	}

	protected override void OnClose()
	{
		if (_listLeftTab != null)
		{
			foreach (CommonTabData item in _listLeftTab)
			{
				GenericPool<CommonTabData>.Release(item);
			}
			CollectionPool<List<CommonTabData>, CommonTabData>.Release(_listLeftTab);
		}
		if (_listPerformanceData != null)
		{
			CollectionPool<List<FSettlementBaseShow>, FSettlementBaseShow>.Release(_listPerformanceData);
		}
		Signals.Get<QueryPerformanceHistorySignal>().RemoveListener(OnQueryPerformanceHistorySignal);
		Signals.Get<ShowPerformanceHistorySignal>().RemoveListener(OnShowPerformanceHistorySignal);
		Signals.Get<UserPHProhibitSignal>().RemoveListener(OnUserPHProhibitSignal);
		ModelFacade4Lobby.GetModel<ModelPerformanceHistory>().ClearPerformanceData();
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	private void Refresh()
	{
		if (_listLeftTab.Count == 0)
		{
			foreach (GameModeLobby data in PbConfigManager.GetTables().TbGameModeLobby.DataList)
			{
				if (data.ModeGroup == 0)
				{
					continue;
				}
				bool flag = false;
				foreach (CommonTabData item in _listLeftTab)
				{
					if (item.titleTxt == (ulong)data.ModeGroup)
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					CommonTabData commonTabData = GenericPool<CommonTabData>.Get();
					commonTabData.SetBaseInfo(_listLeftTab.Count, (ulong)data.ModeGroup, 2135);
					_listLeftTab.Add(commonTabData);
				}
			}
		}
		monoData.scrollLeftTab.ClearSelect();
		monoData.scrollLeftTab.Clear();
		monoData.scrollLeftTab.SetSelectChangeCallback(OnLeftTabSelectChange);
		monoData.scrollPerformanceHistory.Clear();
		monoData.scrollPerformanceHistory.SetUpdateFunc(OnUpdatePerformaceHistoryData);
		monoData.scrollPerformanceHistory.SetItemSizeFunc(OnUpdatePHCellSize);
		monoData.toggleShowHistory.gameObject.SetActive(_bSelf);
		if (_bSelf)
		{
			monoData.goHideData.SetActive(value: false);
			monoData.scrollLeftTab.UpdateScrollView(_listLeftTab, _leftTabIndex);
			ModelPlayer model = ModelFacade4All.GetModel<ModelPlayer>();
			monoData.toggleShowHistory.toggle.SetIsOnWithoutNotify(!model.UserData.bPHProhibit);
		}
		else
		{
			ModelFacade4Lobby.GetModel<ModelPerformanceHistory>().CS_UserBase(_userId);
		}
	}

	private void OnLeftTabSelectChange(int oldIndex, int newIndex)
	{
		if (newIndex < 0 || newIndex >= _listLeftTab.Count)
		{
			return;
		}
		CommonTabData commonTabData = _listLeftTab.get_Item(newIndex);
		_gameModeGroupId = (int)commonTabData.titleTxt;
		foreach (GameModeLobby data in PbConfigManager.GetTables().TbGameModeLobby.DataList)
		{
			if (data.ModeGroup == _gameModeGroupId)
			{
				monoData.txtRank.gameObject.SetActive(data.ModeLabel.Contains(3));
				monoData.imgGold.gameObject.SetActive(data.CombatType == 2);
				break;
			}
		}
		RefreshPerformanceData(_gameModeGroupId);
		_leftTabIndex = newIndex;
		ModelFacade4Lobby.GetModel<ModelPerformanceHistory>().CS_QueryPerformanceHistory(_userId, _gameModeGroupId, 0, 50);
	}

	private void OnUpdatePerformaceHistoryData(int index, AUILoopCell cell)
	{
		if (index >= 0)
		{
			if (index >= _listPerformanceData.Count)
			{
				ModelPerformanceHistory model = ModelFacade4Lobby.GetModel<ModelPerformanceHistory>();
				ModelFacade4All.GetModel<ModelPlayer>();
				model.CS_QueryPerformanceHistory(_userId, _gameModeGroupId, _listPerformanceData.Count, index);
			}
			else
			{
				(cell as TemplatePerformanceLoopCell).userId = _userId;
			}
		}
	}

	private Vector2 OnUpdatePHCellSize(int index)
	{
		RectTransform itemTemplate = monoData.scrollPerformanceHistory.itemTemplate;
		return new Vector2((monoData.scrollPerformanceHistory.transform as RectTransform).rect.width, itemTemplate.rect.height);
	}

	private void RefreshPerformanceData(int gameModeGroupId)
	{
		ModelPerformanceHistory model = ModelFacade4Lobby.GetModel<ModelPerformanceHistory>();
		_listPerformanceData.Clear();
		model.GetPerformanceData(gameModeGroupId, ref _listPerformanceData);
	}

	private void OnScrollPHEndDrag()
	{
		if (_listPerformanceData.Count != 50 && !_bRequestMoreData)
		{
			RectTransform rectTransform = monoData.scrollPerformanceHistory.transform as RectTransform;
			RectTransform rectTransform2 = monoData.Content as RectTransform;
			if (rectTransform2.sizeDelta.y - rectTransform2.anchoredPosition.y - rectTransform.sizeDelta.y < -120f)
			{
				ModelPerformanceHistory model = ModelFacade4Lobby.GetModel<ModelPerformanceHistory>();
				ModelFacade4All.GetModel<ModelPlayer>();
				model.CS_QueryPerformanceHistory(_userId, _gameModeGroupId, 0, _listPerformanceData.Count + 4);
				_bRequestMoreData = true;
			}
		}
	}

	private void OnQueryPerformanceHistorySignal()
	{
		RefreshPerformanceData(_gameModeGroupId);
		monoData.goHideData.SetActive(value: false);
		if (_listPerformanceData.Count == 0)
		{
			monoData.goContentInfo.SetActive(value: false);
			monoData.scrollPerformanceHistory.gameObject.SetActive(value: false);
			monoData.goNoData.SetActive(value: true);
		}
		else
		{
			monoData.goContentInfo.SetActive(value: true);
			monoData.scrollPerformanceHistory.gameObject.SetActive(value: true);
			monoData.goNoData.SetActive(value: false);
			monoData.scrollPerformanceHistory.UpdateScrollView(_listPerformanceData);
			_bRequestMoreData = false;
		}
		if (!IsFadeIn)
		{
			PlayAnimation("Ani_PerformanceHistoryPanelController_Cut");
		}
	}

	private void OnShowPerformanceHistorySignal(bool bValue)
	{
		monoData.toggleShowHistory.toggle.SetIsOnWithoutNotify(!bValue);
	}

	private void OnUserPHProhibitSignal(FPHUserBase fphUserBase)
	{
		if (fphUserBase.phProhibited)
		{
			monoData.goContentInfo.SetActive(value: false);
			monoData.goNoData.SetActive(value: false);
			monoData.goHideData.SetActive(value: true);
		}
		else
		{
			monoData.scrollLeftTab.UpdateScrollView(_listLeftTab, 0);
		}
	}

	private void PlayAnimation(string anim)
	{
		if (_rootAnim != null)
		{
			_rootAnim.Play(anim);
		}
	}

	private void OnToggleShowHistoryValueChange(bool bValue)
	{
		ModelFacade4Lobby.GetModel<ModelPerformanceHistory>().CS_BattleSettleProhibitedView(!bValue);
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoPerformanceHistoryPanelController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.toggleShowHistory.onValueChanged.AddListener(OnToggleShowHistoryValueChange);
	}

	protected override void RemoveListeners()
	{
		monoData.toggleShowHistory.onValueChanged.RemoveListener(OnToggleShowHistoryValueChange);
	}
}
