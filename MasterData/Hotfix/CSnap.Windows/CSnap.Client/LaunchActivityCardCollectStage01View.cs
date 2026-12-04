using System;
using System.Collections.Generic;
using CSnap.Core;
using CSnap.UIFramework;
using DG.Tweening;
using Model;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class LaunchActivityCardCollectStage01View : AUIItemView
{
	private MonoLaunchActivityCardCollectStage01View _monoData;

	private ModelCardCollect _modelCollect;

	private List<LaunchActivityCommonCardItem> carItemList = new List<LaunchActivityCommonCardItem>();

	private int _stageId;

	[SerializeField]
	private Animation _anima;

	private string viewinAnim = "Ani_LaunchActivityCardCollectStage0{0}View_In";

	private string fadeoutAnimName = "Ani_LaunchActivityCardCollectStage0{0}Windows_In";

	private string fadeinAnim = "Ani_LaunchActivityCardCollectStage0{0}View_Out";

	private uint cardAnim;

	private uint _timerId;

	private List<GameObject> showObjs = new List<GameObject>();

	protected override void OnInit()
	{
		base.OnInit();
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoLaunchActivityCardCollectStage01View>();
		}
		if (_modelCollect == null)
		{
			_modelCollect = ModelFacade4Lobby.GetModel<ModelCardCollect>();
		}
		carItemList.Add(_monoData.goCardCircle01.GetComponentInChildren<LaunchActivityCommonCardItem>());
		carItemList.Add(_monoData.goCardCircle02.GetComponentInChildren<LaunchActivityCommonCardItem>());
		carItemList.Add(_monoData.goCardCircle03.GetComponentInChildren<LaunchActivityCommonCardItem>());
		carItemList.Add(_monoData.goCardCircle04.GetComponentInChildren<LaunchActivityCommonCardItem>());
		carItemList.Add(_monoData.goCardCircle05.GetComponentInChildren<LaunchActivityCommonCardItem>());
		carItemList.Add(_monoData.goCardCircle06.GetComponentInChildren<LaunchActivityCommonCardItem>());
		if (_monoData.goCardCircle07 != null)
		{
			carItemList.Add(_monoData.goCardCircle07.GetComponentInChildren<LaunchActivityCommonCardItem>());
		}
		AddListener();
	}

	protected override void OnOpen()
	{
		base.OnOpen();
		AudioManager.Instance.PostVFXEvent("play_ui_openingceremony_collect");
	}

	private void AddListener()
	{
		_monoData.btnExchange.onClick.AddListener(ClickExchange);
		_monoData.btnOpen.onClick.AddListener(ClickUsePocket);
		Signals.Get<CardCollectSelectCardRefreshSignal>().AddListener(SetItemState);
		Signals.Get<CardCollectShowRecordSignal>().AddListener(PlayAnim);
	}

	private void RemoveListener()
	{
		_monoData.btnExchange.onClick.RemoveListener(ClickExchange);
		_monoData.btnOpen.onClick.RemoveListener(ClickUsePocket);
		Signals.Get<CardCollectSelectCardRefreshSignal>().RemoveListener(SetItemState);
		Signals.Get<CardCollectShowRecordSignal>().RemoveListener(PlayAnim);
	}

	protected override void OnClose()
	{
		base.OnClose();
		_anima.Play(fadeoutAnimName);
		carItemList.Clear();
		RemoveListener();
		ClearAnim();
		ClearTimer();
	}

	private void PlayAnim(int param1, int param2, GameObject obj = null)
	{
		switch (param1)
		{
		case 0:
			_anima.Play(viewinAnim);
			break;
		default:
			if (param2 != -1)
			{
				_anima.Play(fadeoutAnimName);
				break;
			}
			goto case -1;
		case -1:
			_anima.Play(fadeinAnim);
			SetItemState(-1);
			break;
		}
	}

	public void SetData(int actid)
	{
		_stageId = actid;
		RefreshTime();
		RefreshUI();
		int num = _stageId % 3;
		if (num == 0)
		{
			num = 3;
		}
		viewinAnim = string.Format(viewinAnim, num);
		fadeoutAnimName = string.Format(fadeoutAnimName, num);
		fadeinAnim = string.Format(fadeinAnim, num);
		PlayAnim(0, 0);
	}

	private void RefreshTime()
	{
		if (_modelCollect.GetStageState(_stageId) == 1)
		{
			AddTimer();
		}
	}

	private void OnRefreshTimer()
	{
		long stageLeftTime = _modelCollect.GetStageLeftTime(_stageId);
		string text = LocalizationManager.Instance.GetLanguage(8016uL) + UIUtils.TimeSpan2StringAbbreviations(TimeSpan.FromMilliseconds(stageLeftTime));
		_monoData.txtCollect.SetText(text);
		if (stageLeftTime <= 0)
		{
			Signals.Get<TimeEndRefreshCollectCard>().Dispatch();
		}
	}

	private void AddTimer()
	{
		ClearTimer();
		_timerId = MonoSingleton<TimerManager>.Instance.AddTimer(OnRefreshTimer, 0f, -1, 1f);
	}

	private void ClearTimer()
	{
		if (_timerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_timerId);
			_timerId = 0u;
		}
	}

	public void RefreshUI(List<int> showList = null)
	{
		if (showList != null)
		{
			ClearAnim();
			RefreshBtn();
			AudioManager.Instance.PostVFXEvent("play_ui_openingceremony_collect_lighten");
			cardAnim = MonoSingleton<TimerManager>.Instance.AddTimer(AnimEndLogic, 1f);
			StartRewardAnim(showList);
		}
		else
		{
			RefreshLogic();
		}
	}

	private void ClearAnim()
	{
		if (cardAnim != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(cardAnim);
			AudioManager.Instance.PostVFXEvent("stop_ui_openingceremony_collect_lighten");
			cardAnim = 0u;
		}
	}

	private void StartRewardAnim(List<int> showList)
	{
		List<int> actCarIDList = _modelCollect.GetActCarIDList(_stageId);
		for (int i = 0; i < showList.Count; i++)
		{
			int num = actCarIDList.IndexOf(showList.get_Item(i));
			if (num != -1)
			{
				GameObject gameObject = AssetFacade4Lobby.InstantiateGameObject("FX_Trail_01", _monoData.btnOpen.transform);
				gameObject.transform.localPosition = Vector2.zero;
				Vector3 position = carItemList.get_Item(num).transform.position;
				gameObject.transform.DOMove(position, 0.83f).SetEase(Ease.Linear);
				showObjs.Add(gameObject);
			}
		}
	}

	private void AnimEndLogic()
	{
		RefreshLogic();
	}

	private void RefreshLogic()
	{
		if (showObjs.Count > 0)
		{
			foreach (GameObject showObj in showObjs)
			{
				AssetFacade4Lobby.DestroyGameObject(showObj);
			}
			showObjs.Clear();
		}
		List<int> actCarIDList = _modelCollect.GetActCarIDList(_stageId);
		_modelCollect.SetCheckShow(needShow: false);
		for (int i = 0; i < actCarIDList.Count; i++)
		{
			int singleCardCount = _modelCollect.GetSingleCardCount(actCarIDList.get_Item(i));
			if (i < carItemList.Count)
			{
				carItemList.get_Item(i).SetIndex(i, singleCardCount, actCarIDList.get_Item(i));
			}
		}
		RefreshBtn();
		int stageState = _modelCollect.GetStageState(_stageId);
		SetState(stageState);
	}

	public void SetState(int state)
	{
		_monoData.goLock.SetActive(state == 0);
		_monoData.goCountDown.SetActive(state == 1);
		_monoData.goEnd.SetActive(state == 2);
		_monoData.txtEndHint.gameObject.SetActive(state == 2);
		switch (state)
		{
		case 0:
			_monoData.goLock.GetComponentInChildren<UITextMeshPro>().SetTBText(8538);
			break;
		case 1:
			_monoData.goCountDown.GetComponentInChildren<UITextMeshPro>().SetTBText(51);
			break;
		case 2:
			_monoData.goEnd.GetComponentInChildren<UITextMeshPro>().SetTBText(12019);
			break;
		}
	}

	private void RefreshBtn()
	{
		OpenServerCelebration openServerCelebration = PbConfigManager.GetTables().TbOpenServerCelebration.Get(_stageId);
		int cardpacket = openServerCelebration.Cardpacket;
		int num = (int)ModelFacade4All.GetModel<ModelItem>().GetItemCount(cardpacket);
		_monoData.txtBagNum.text = "×" + num;
		int stageState = _modelCollect.GetStageState(_stageId);
		int canExchangeTimes = _modelCollect.GetCanExchangeTimes(_stageId);
		int exchangeTimes = _modelCollect.GetExchangeTimes(_stageId);
		if (stageState == 0)
		{
			_monoData.btnExchange.isGrey = true;
			_monoData.btnExchange.interactable = false;
			_monoData.goExchangeNum.SetActive(value: false);
			_monoData.btnOpen.isGrey = true;
			_monoData.btnOpen.interactable = false;
			_monoData.goCardBag.SetActive(value: false);
		}
		else
		{
			_monoData.btnOpen.isGrey = false;
			_monoData.btnOpen.interactable = true;
			_monoData.goCardBag.SetActive(num >= 1);
			if (canExchangeTimes < 0)
			{
				_monoData.btnExchange.isGrey = true;
				_monoData.btnExchange.interactable = false;
				_monoData.goExchangeNum.SetActive(value: false);
			}
			else if (canExchangeTimes == 0)
			{
				_monoData.btnExchange.isGrey = false;
				_monoData.btnExchange.interactable = true;
				_monoData.goExchangeNum.SetActive(value: false);
			}
			else
			{
				_monoData.btnExchange.isGrey = false;
				_monoData.btnExchange.interactable = true;
				_monoData.goExchangeNum.SetActive(value: true);
				_monoData.txtExchangeNum.text = $"×{canExchangeTimes}";
			}
		}
		_monoData.txtExchangeHint.gameObject.SetActive(value: true);
		_monoData.txtExchangeHint.SetText(string.Format(UIUtils.GetLanguageText(8529), openServerCelebration.Limit - exchangeTimes, openServerCelebration.Limit));
	}

	private void SetItemState(int index)
	{
		for (int i = 0; i < carItemList.Count; i++)
		{
			carItemList.get_Item(i).SetSelectState(i == index);
		}
		if (PbConfigManager.GetTables().TbOpenServerCelebration.Get(_stageId).TimeType != 2 && index != -1 && !MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("LaunchActivityCardCollectUnFoldPanelController"))
		{
			MonoSingleton<UIViewManager>.Instance.OpenScreen("LaunchActivityCardCollectUnFoldPanelController");
			Signals.Get<CardCollectShowRecordSignal>().Dispatch(_stageId, 0, gameObject);
		}
	}

	private void ClickExchange()
	{
		PbConfigManager.GetTables().TbOpenServerCelebration.Get(_stageId);
		if (_modelCollect.GetCanExchangeTimes(_stageId) <= 0)
		{
			MonoSingleton<UIViewManager>.Instance.ShowMessageTips(193020uL);
		}
		else
		{
			_modelCollect.Req_ExchangeReward(_stageId);
		}
	}

	private void ClickUsePocket()
	{
		int cardpacket = PbConfigManager.GetTables().TbOpenServerCelebration.Get(_stageId).Cardpacket;
		int num = (int)ModelFacade4All.GetModel<ModelItem>().GetItemCount(cardpacket);
		ItemInfo itemDataByItemID = ModelFacade4All.GetModel<ModelItem>().GetItemDataByItemID(cardpacket);
		if (num == 0 || itemDataByItemID == null)
		{
			MonoSingleton<UIViewManager>.Instance.ShowMessageTips(193020uL);
			return;
		}
		_modelCollect.SetCheckShow(needShow: true);
		ModelFacade4All.GetModel<ModelItem>().Req_UseItems(itemDataByItemID.guid, (ulong)num);
	}
}
