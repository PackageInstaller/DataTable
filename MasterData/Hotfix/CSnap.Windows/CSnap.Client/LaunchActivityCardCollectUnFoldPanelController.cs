using System.Collections.Generic;
using CSnap.Core;
using CSnap.UIFramework;
using Model;
using ProtoCsmsg;
using ProtoObject;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class LaunchActivityCardCollectUnFoldPanelController : APanelController
{
	private MonoLaunchActivityCardCollectUnFoldPanelController monoData;

	private ModelCardCollect _modelCollect;

	private int _actID;

	[SerializeField]
	private Animation _anima;

	private List<CommonTabData> tabList = new List<CommonTabData>();

	private GameObject btn1;

	private GameObject btn2;

	private List<uint> friendList;

	private List<int> numbers;

	private int _curSelectTab;

	private int _curPageIndex = -1;

	protected override void OnOpen()
	{
		base.OnOpen();
		if (monoData == null)
		{
			monoData = GetComponent<MonoLaunchActivityCardCollectUnFoldPanelController>();
		}
		if (_modelCollect == null)
		{
			_modelCollect = ModelFacade4Lobby.GetModel<ModelCardCollect>();
		}
		if (_anima != null)
		{
			_anima.Play();
		}
		ModelFacade4All.GetModel<ModelFriend>().RefreshFriend(InitTopTab);
		Signals.Get<CardCollectShowRecordSignal>().AddListener(ShowGiftView);
		Signals.Get<ReciveRecordRefrshRedDot>().AddListener(InitTopTab);
		Signals.Get<CardCollectRefreshUISignal>().AddListener(RefreshBtn);
		Signals.Get<CardCollectScrollSignal>().AddListener(ScrollCellUpdated);
		Signals.Get<CardCollectRefreshUISignal>().AddListener(CardChangeRefreshMsg);
		monoData.btnClose.onClick.AddListener(ClickLeftClose);
		monoData.btnSimpleclose.onClick.AddListener(ClickLeftClose);
		AudioManager.Instance.PostVFXEvent("play_ui_entertype_big");
	}

	protected override void OnReset()
	{
		base.OnReset();
	}

	protected override void OnClose()
	{
		base.OnClose();
		Signals.Get<CardCollectShowRecordSignal>().RemoveListener(ShowGiftView);
		Signals.Get<ReciveRecordRefrshRedDot>().RemoveListener(InitTopTab);
		Signals.Get<CardCollectRefreshUISignal>().RemoveListener(RefreshBtn);
		Signals.Get<CardCollectScrollSignal>().RemoveListener(ScrollCellUpdated);
		Signals.Get<CardCollectRefreshUISignal>().RemoveListener(CardChangeRefreshMsg);
		monoData.btnClose.onClick.RemoveListener(ClickLeftClose);
		monoData.btnSimpleclose.onClick.RemoveListener(ClickLeftClose);
		_curSelectTab = 0;
	}

	private void InitTopTab()
	{
		tabList.Clear();
		monoData.scrollLeftTab.Clear();
		CommonTabData item = new CommonTabData(0, 53305uL);
		CommonTabData item2 = new CommonTabData(1, 8525uL);
		CommonTabData commonTabData = new CommonTabData(2, 8526uL);
		commonTabData.SetRedDotFunc(() => _modelCollect.GetRecordRedDot() > 0);
		tabList.Add(item);
		tabList.Add(item2);
		tabList.Add(commonTabData);
		monoData.scrollLeftTab.UpdateScrollView(tabList);
		monoData.scrollLeftTab.SetSelectChangeCallback(SelectTopTabChangeCallback);
		if (_curSelectTab == 0)
		{
			RefreshToGift();
		}
		else
		{
			monoData.scrollLeftTab.SetSelect(_curSelectTab);
		}
	}

	private void SelectTopTabChangeCallback(int oldIndex, int newIndex)
	{
		if (newIndex >= 0)
		{
			ChangeTab(newIndex);
		}
	}

	private void ShowGiftView(int actID, int type, GameObject obj = null)
	{
		if (actID == -1 || type == -1)
		{
			return;
		}
		if (obj != null)
		{
			MonoLaunchActivityCardCollectStage01View component = obj.GetComponent<MonoLaunchActivityCardCollectStage01View>();
			btn1 = Object.Instantiate(component.btnOpen.gameObject);
			btn1.GetComponent<UIButton>().onClick.AddListener(OnBtnOpenClick);
			btn2 = Object.Instantiate(component.btnExchange.gameObject);
			btn2.GetComponent<UIButton>().onClick.AddListener(OnBtnExchangeClick);
			for (int num = monoData.goListBtn.transform.childCount - 1; num >= 0; num--)
			{
				Object.Destroy(monoData.goListBtn.transform.GetChild(num).gameObject);
			}
			btn1.transform.SetParent(monoData.goListBtn.transform);
			btn1.transform.localScale = UnityEngine.Vector3.one;
			btn2.transform.SetParent(monoData.goListBtn.transform);
			btn2.transform.localScale = UnityEngine.Vector3.one;
		}
		if (monoData == null)
		{
			monoData = GetComponent<MonoLaunchActivityCardCollectUnFoldPanelController>();
		}
		monoData.goLeft.SetActive(value: true);
		monoData.goEmpty.SetActive(value: false);
		_actID = actID;
		monoData.scrollLeftTab.SetSelect(type);
		ChangeTab(type);
		RefreshBtn();
	}

	private void RefreshBtn(List<int> list = null)
	{
		int actID = _actID;
		OpenServerCelebration openServerCelebration = PbConfigManager.GetTables().TbOpenServerCelebration.Get(actID);
		int cardpacket = openServerCelebration.Cardpacket;
		int num = (int)ModelFacade4All.GetModel<ModelItem>().GetItemCount(cardpacket);
		UIButton component = btn1.GetComponent<UIButton>();
		UIButton component2 = btn2.GetComponent<UIButton>();
		GameObject gameObject = btn2.transform.GetChild(0).Find("#go_CardBag").gameObject;
		GameObject gameObject2 = btn1.transform.GetChild(0).Find("#go_CardBag").gameObject;
		UITextMeshPro component3 = gameObject2.transform.Find("#txt_Num").GetComponent<UITextMeshPro>();
		UITextMeshPro component4 = gameObject.transform.Find("#txt_Num").GetComponent<UITextMeshPro>();
		UITextMeshPro component5 = btn2.transform.GetChild(0).Find("#txt_ExchangeHint").GetComponent<UITextMeshPro>();
		component3.text = "×" + num;
		int stageState = _modelCollect.GetStageState(actID);
		int canExchangeTimes = _modelCollect.GetCanExchangeTimes(actID);
		int exchangeTimes = _modelCollect.GetExchangeTimes(actID);
		if (stageState == 0)
		{
			component2.isGrey = true;
			component2.interactable = false;
			gameObject.SetActive(value: false);
			component.isGrey = true;
			component.interactable = false;
			gameObject2.SetActive(value: false);
		}
		else
		{
			component.isGrey = false;
			component.interactable = true;
			gameObject2.SetActive(num >= 1);
			if (canExchangeTimes < 0)
			{
				component2.isGrey = true;
				component2.interactable = false;
				gameObject.SetActive(value: false);
			}
			else if (canExchangeTimes == 0)
			{
				component2.isGrey = false;
				component2.interactable = true;
				gameObject.SetActive(value: false);
			}
			else
			{
				component2.isGrey = false;
				component2.interactable = true;
				gameObject.SetActive(value: true);
				component4.text = $"×{canExchangeTimes}";
			}
		}
		component5.gameObject.SetActive(value: true);
		component5.SetText(string.Format(UIUtils.GetLanguageText(8529), openServerCelebration.Limit - exchangeTimes, openServerCelebration.Limit));
	}

	private void ChangeTab(int type)
	{
		_curSelectTab = type;
		switch (type)
		{
		case 0:
			RefreshToGift();
			break;
		case 1:
			RefreshToSendRecord();
			break;
		case 2:
			_modelCollect.SetRecordRedDot();
			RefreshToReceiveRecord();
			break;
		}
	}

	private void RefreshToGift()
	{
		friendList = ModelFacade4All.GetModel<ModelFriend>().GetViewTypeList(FRIEND_VIEW_TYPE.ViewFriend);
		monoData.scrollList.gameObject.SetActive(value: true);
		monoData.goEmpty.SetActive(value: false);
		List<FriendCollectData> list = new List<FriendCollectData>();
		uint recordUserId = _modelCollect.GetRecordUserId();
		FriendCollectData item = new FriendCollectData(0u, 0, 0, 0L);
		foreach (uint friend in friendList)
		{
			if (recordUserId == friend)
			{
				item = new FriendCollectData(friend, _actID, 0, 0L);
			}
			else
			{
				list.Add(new FriendCollectData(friend, _actID, 0, 0L));
			}
		}
		if (recordUserId != 0)
		{
			list.Insert(0, item);
		}
		monoData.scrollList.UpdateScrollView(list);
	}

	private void RefreshToSendRecord()
	{
		List<PresentCardRecord> record = _modelCollect.GetRecord(0);
		if (record.Count == 0)
		{
			monoData.scrollList.gameObject.SetActive(value: false);
			monoData.goEmpty.SetActive(value: true);
			return;
		}
		monoData.goEmpty.SetActive(value: false);
		monoData.scrollList.gameObject.SetActive(value: true);
		List<FriendCollectData> list = new List<FriendCollectData>();
		foreach (PresentCardRecord item in record)
		{
			list.Add(new FriendCollectData(item.ToUid, _actID, 1, item.Time, item.CardItemId));
		}
		monoData.scrollList.UpdateScrollView(list);
	}

	private void RefreshToReceiveRecord()
	{
		List<PresentCardRecord> record = _modelCollect.GetRecord(1);
		if (record.Count == 0)
		{
			monoData.scrollList.gameObject.SetActive(value: false);
			monoData.goEmpty.SetActive(value: true);
			return;
		}
		monoData.scrollList.gameObject.SetActive(value: true);
		monoData.goEmpty.SetActive(value: false);
		List<FriendCollectData> list = new List<FriendCollectData>();
		foreach (PresentCardRecord item in record)
		{
			list.Add(new FriendCollectData(item.FromUid, _actID, 2, item.Time, item.CardItemId));
		}
		monoData.scrollList.UpdateScrollView(list);
	}

	private void ScrollCellUpdated(int index)
	{
		if (_curSelectTab == 0)
		{
			if (friendList == null)
			{
				friendList = ModelFacade4All.GetModel<ModelFriend>().GetViewTypeList(FRIEND_VIEW_TYPE.ViewFriend);
			}
			int num = index / 3;
			if (_curPageIndex != num)
			{
				_curPageIndex = num;
				LoadPageInfo(_curPageIndex);
			}
		}
	}

	private void LoadPageInfo(int curpageId)
	{
		int num = (curpageId - 1) * 3;
		int num2 = (curpageId + 1) * 3;
		if (num < 0)
		{
			num = 0;
		}
		if (num2 > friendList.Count - 1)
		{
			num2 = friendList.Count - 1;
		}
		List<uint> list = new List<uint>();
		for (int i = num; i <= num2; i++)
		{
			list.Add(friendList.get_Item(i));
		}
		_modelCollect.Req_QueryFriendMsg(list);
	}

	private void CardChangeRefreshMsg(List<int> list = null)
	{
		_ = _curSelectTab;
	}

	private void ReqFriendMsg(int startIndex, int gap)
	{
		if (friendList.Count != 0 && startIndex <= friendList.Count)
		{
			if (startIndex + gap > friendList.Count - 1)
			{
				gap = friendList.Count - 1 - startIndex;
			}
			if (gap > 0)
			{
				friendList.GetRange(startIndex, gap);
			}
		}
	}

	private void ClickLeftClose()
	{
		MonoSingleton<UIViewManager>.Instance.CloseScreen("LaunchActivityCardCollectUnFoldPanelController");
		Signals.Get<CardCollectShowRecordSignal>().Dispatch(-1, -1, null);
		AudioManager.Instance.PostVFXEvent("play_ui_openingceremony_collect_back");
	}

	private void OnBtnCloseClick()
	{
	}

	private void OnBtnOpenClick()
	{
		ClickUsePocket();
	}

	private void OnBtnExchangeClick()
	{
		ClickExchange();
	}

	private void ClickExchange()
	{
		PbConfigManager.GetTables().TbOpenServerCelebration.Get(_actID);
		if (_modelCollect.GetCanExchangeTimes(_actID) <= 0)
		{
			MonoSingleton<UIViewManager>.Instance.ShowMessageTips(193020uL);
		}
		else
		{
			_modelCollect.Req_ExchangeReward(_actID);
		}
	}

	private void ClickUsePocket()
	{
		int cardpacket = PbConfigManager.GetTables().TbOpenServerCelebration.Get(_actID).Cardpacket;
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

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoLaunchActivityCardCollectUnFoldPanelController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnClose.onClick.AddListener(OnBtnCloseClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnClose.onClick.RemoveListener(OnBtnCloseClick);
	}
}
