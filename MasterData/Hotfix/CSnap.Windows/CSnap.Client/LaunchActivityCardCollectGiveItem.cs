using System;
using System.Collections;
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Gameplay;
using Model;
using ProtoObject;
using UnityEngine;
using UnityEngine.UI;
using cfg.common;

namespace CSnap.Client;

public class LaunchActivityCardCollectGiveItem : AUILoopCell
{
	private MonoLaunchActivityCardCollectGiveItem monoData;

	private ModelFriend _modelFriend;

	private ModelCardCollect _modelCollect;

	private FriendBaseInfo _curInfo;

	private FriendCollectData _data;

	private uint userUid;

	private int collectID;

	private int _selectCardID;

	private int _cardId;

	private int _curIndex;

	private List<LobbyUserDecorationInfo> userDecorationInfos = new List<LobbyUserDecorationInfo>();

	private int _curSelectCardId;

	public override void OnInitCell()
	{
		base.OnInitCell();
		monoData = GetComponent<MonoLaunchActivityCardCollectGiveItem>();
		Signals.Get<CardCollectGiveItemSelectSignal>().AddListener(OnSelectCard);
		Signals.Get<CardCollectRefreshUISignal>().AddListener(CheckGiveBtn);
		Signals.Get<CardCollectScrollRefreshSignal>().AddListener(DrawCardList);
		monoData.btnGive.onClick.AddListener(ClickGive);
		monoData.btnChat.onClick.AddListener(ClickChat);
	}

	public override void OnReleaseCell()
	{
		base.OnReleaseCell();
		Signals.Get<CardCollectGiveItemSelectSignal>().RemoveListener(OnSelectCard);
		Signals.Get<CardCollectRefreshUISignal>().RemoveListener(CheckGiveBtn);
		Signals.Get<CardCollectScrollRefreshSignal>().RemoveListener(DrawCardList);
		monoData.btnGive.onClick.RemoveListener(ClickGive);
		monoData.btnChat.onClick.AddListener(ClickChat);
	}

	public override void OnUpdateCell(IList dataList, int index)
	{
		base.OnUpdateCell(dataList, index);
		Signals.Get<CardCollectScrollSignal>().Dispatch(index);
		_data = (FriendCollectData)dataList.get_Item(index);
		if (_data != null)
		{
			userUid = _data.uid;
			_cardId = _data.cardId;
			collectID = _data.collectId;
		}
		_curIndex = index;
		RefreshUI();
	}

	private void RefreshUI()
	{
		if (_modelFriend == null)
		{
			_modelFriend = ModelFacade4All.GetModel<ModelFriend>();
		}
		if (_modelCollect == null)
		{
			_modelCollect = ModelFacade4Lobby.GetModel<ModelCardCollect>();
		}
		_modelFriend.TryGetFriendInfo(userUid, out _curInfo);
		if (_curInfo != null)
		{
			monoData.btnChat.gameObject.SetActive(_data.dataType == 1);
			monoData.UserHeadItemView.GetComponent<UserHeadItemView>().Refresh(_curInfo.BaseSimpleShow.Head.HeadId, _curInfo.BaseSimpleShow.Head.FrameId, _curInfo.BaseSimpleShow.Level);
			monoData.ComUserNameItem.GetComponent<ComUserNameItem>().RefreshData(_curInfo.BaseSimpleShow);
			monoData.ComUserTitleItem.GetComponent<ComUserTitleItemView>().Refresh(_curInfo.BaseSimpleShow.Head.HonorificId);
			monoData.ComUserTitleItem.GetComponent<ComUserTitleItemView>().ResetRectTransLeftMid();
			DrawFriendState();
			DrawCardList();
			DrawUserCard();
		}
	}

	private void DrawUserCard()
	{
		MonoSingleton<LobbyFactory>.Instance.RecycleUserDecorationList(userDecorationInfos);
		userDecorationInfos.Clear();
		DecorationConfig decorationConfig = PbConfigManager.GetTables().TbDecoration.Get(_curInfo.BaseSimpleShow.Head.ProfileCardId);
		if (decorationConfig != null)
		{
			LobbyUserDecorationInfo item = MonoSingleton<LobbyFactory>.Instance.PopUserDecoration(decorationConfig.Id, monoData.transFriendPopCard, UnityEngine.Vector3.zero, UnityEngine.Vector3.zero, UnityEngine.Vector3.one);
			if (item.gObj != null)
			{
				RectTransform rectTransform = item.gObj.transform as RectTransform;
				if (rectTransform != null)
				{
					rectTransform.anchorMin = Vector2.zero;
					rectTransform.anchorMax = Vector2.one;
					rectTransform.offsetMin = Vector2.zero;
					rectTransform.offsetMax = Vector2.zero;
				}
			}
			UIUtils.SetActive(monoData.transFriendPopCard.gameObject, flag: true);
			userDecorationInfos.Add(item);
		}
		else
		{
			UIUtils.SetActive(monoData.transFriendPopCard.gameObject, flag: false);
		}
	}

	private void DrawCardList()
	{
		monoData.btnGive.gameObject.SetActive(_data.dataType == 0);
		monoData.transList.GetComponent<UIList_New>().IdleAll();
		monoData.txtReceiveRecord.gameObject.SetActive(_data.dataType != 0);
		CheckRecive();
		if (_data.dataType != 0)
		{
			monoData.transList.GetComponent<UIList_New>().AddListItem().GetComponent<LaunchActivityCardCollectGiveListItem>()
				.SetData(_data.cardId, 1, _curIndex);
			FormateRecordStr(_data.dataType == 1);
			return;
		}
		List<int> actCarIDList = _modelCollect.GetActCarIDList(collectID);
		if (actCarIDList.Count > 6)
		{
			monoData.transList.GetComponent<GridLayoutGroup>().cellSize = new Vector2(68f, 84f);
			monoData.transList.GetComponent<GridLayoutGroup>().spacing = new Vector2(4f, 0f);
		}
		else
		{
			monoData.transList.GetComponent<GridLayoutGroup>().cellSize = new Vector2(75f, 92f);
			monoData.transList.GetComponent<GridLayoutGroup>().spacing = new Vector2(7f, 0f);
		}
		for (int i = 0; i < actCarIDList.Count; i++)
		{
			int friendCardCount = _modelCollect.GetFriendCardCount(userUid, actCarIDList.get_Item(i));
			LaunchActivityCardCollectGiveListItem component = monoData.transList.GetComponent<UIList_New>().AddListItem().GetComponent<LaunchActivityCardCollectGiveListItem>();
			component.SetData(actCarIDList.get_Item(i), friendCardCount, _curIndex);
			if (_data.dataType != 0)
			{
				component.SetSelect(isSelect: false);
				continue;
			}
			_curSelectCardId = _modelCollect.GetSelectCard();
			component.SetSelect(_curSelectCardId == actCarIDList.get_Item(i));
		}
		if (_data.dataType != 0)
		{
			monoData.btnGive.interactable = false;
			monoData.btnGive.isGrey = true;
		}
		else
		{
			int singleCardCount = _modelCollect.GetSingleCardCount(_curSelectCardId);
			monoData.btnGive.interactable = singleCardCount > 0;
			monoData.btnGive.isGrey = singleCardCount <= 0;
		}
	}

	private void FormateRecordStr(bool isSend = true)
	{
		string arg = ConvertTimestampToDateTime(_data.time);
		string language = LocalizationManager.Instance.GetLanguage(193017uL);
		if (!isSend)
		{
			language = LocalizationManager.Instance.GetLanguage(194180uL);
		}
		monoData.txtReceiveRecord.text = $"{arg} {language}";
	}

	private void CheckRecive()
	{
		uint recordUserId = _modelCollect.GetRecordUserId();
		monoData.goReceiveHint.SetActive(_data.dataType == 0 && recordUserId == _data.uid);
	}

	public string ConvertTimestampToDateTime(long timestamp)
	{
		return new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc).AddMilliseconds(timestamp).ToLocalTime().ToString("yyyy/MM/dd HH:mm");
	}

	private void OnSelectCard(int cardid, int index)
	{
		if (_data.dataType != 0)
		{
			foreach (GameObject child in monoData.transList.GetComponent<UIList_New>().GetChildList())
			{
				child.GetComponent<LaunchActivityCardCollectGiveListItem>().SetSelect(isSelect: false);
			}
			return;
		}
		if (_modelCollect.GetSingleCardCount(cardid) > 0)
		{
			monoData.btnGive.interactable = true;
			monoData.btnGive.isGrey = false;
		}
		else
		{
			monoData.btnGive.interactable = false;
			monoData.btnGive.isGrey = true;
		}
		_selectCardID = cardid;
		foreach (GameObject child2 in monoData.transList.GetComponent<UIList_New>().GetChildList())
		{
			LaunchActivityCardCollectGiveListItem component = child2.GetComponent<LaunchActivityCardCollectGiveListItem>();
			component.SetSelect(component.cardID == cardid);
		}
	}

	private void CheckGiveBtn(List<int> list = null)
	{
		if (_selectCardID != 0)
		{
			if (_modelCollect.GetSingleCardCount(_selectCardID) > 0)
			{
				monoData.btnGive.interactable = true;
				monoData.btnGive.isGrey = false;
			}
			else
			{
				monoData.btnGive.interactable = false;
				monoData.btnGive.isGrey = true;
			}
		}
	}

	private void DrawFriendState()
	{
		switch ((UserOnlineState)_curInfo.State)
		{
		case UserOnlineState.Offline:
			monoData.txtState.text = AddBrackets(Util.GetPlayerOutlineTime(_curInfo.LastOnlineTime));
			UIUtils.SetTextColor(monoData.txtState, "969696");
			break;
		case UserOnlineState.Online:
			monoData.txtState.SetText(AddBrackets(Util.EnumValue(LocalizationConst.PLAYER_ACTIVITY_STATE.Online)));
			UIUtils.SetTextColor(monoData.txtState, "00bda0");
			break;
		case UserOnlineState.Matching:
			monoData.txtState.SetText(AddBrackets(Util.EnumValue(LocalizationConst.PLAYER_ACTIVITY_STATE.Matching)));
			UIUtils.SetTextColor(monoData.txtState, "259fdf");
			break;
		case UserOnlineState.InBattle:
		{
			if (_modelFriend.TryGetFriendStateInfo(userUid, out var info2))
			{
				int value = (int)((Util.GetServerTimeStampMs() - info2.startTime) / 60000);
				string text2 = string.Format(AddBrackets(Util.EnumValue(LocalizationConst.PLAYER_ACTIVITY_STATE.InGame)), IntToStringCache.ToStringCached(value));
				monoData.txtState.SetText(text2);
			}
			else
			{
				monoData.txtState.SetText(AddBrackets(Util.EnumValue(LocalizationConst.PLAYER_ACTIVITY_STATE.InBattle)));
			}
			UIUtils.SetTextColor(monoData.txtState, "ff5f2e");
			break;
		}
		case UserOnlineState.InTeam:
		case UserOnlineState.InRoom:
		{
			if (!_modelFriend.TryGetFriendStateInfo(userUid, out var info) || info.memberCount == 0)
			{
				monoData.txtState.SetText(Util.EnumValue(LocalizationConst.PLAYER_ACTIVITY_STATE.InTeamNoNum));
			}
			else
			{
				string text = string.Format(AddBrackets(Util.EnumValue((_curInfo.State == 4) ? LocalizationConst.PLAYER_ACTIVITY_STATE.InTeam : LocalizationConst.PLAYER_ACTIVITY_STATE.InTeam)), info.memberCount, info.maxMemberCount);
				monoData.txtState.SetText(text);
			}
			UIUtils.SetTextColor(monoData.txtState, "259fdf");
			break;
		}
		}
	}

	public static string AddBrackets(ulong input)
	{
		LocalizationManager.Instance.TryGetLanguage(input, out var value);
		return AddBrackets(value);
	}

	public static string AddBrackets(string input)
	{
		return "[" + input + "]";
	}

	private void ClickGive()
	{
		PbConfigManager.GetTables().TbOpenServerCelebration.Get(collectID);
		_modelCollect.Req_PresendCard(userUid, _selectCardID, collectID);
	}

	private void ClickChat()
	{
		if (_modelFriend.CheckFriendType(userUid) == EFriendType.Friend)
		{
			if (MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("ChatPanelController"))
			{
				Signals.Get<ChatSelectFriendSignal>().Dispatch(_curInfo.BaseSimpleShow.UserId);
				return;
			}
			ChatPanelParam chatPanelParam = GenericPool<ChatPanelParam>.Get();
			chatPanelParam.ChatType = CHAT_CHANNEL_TYPE.Friend;
			chatPanelParam.iParam = _curInfo.BaseSimpleShow.UserId;
			MonoSingleton<UIViewManager>.Instance.OpenScreen("ChatPanelController", chatPanelParam);
		}
		else
		{
			MonoSingleton<UIViewManager>.Instance.ShowErrorTips(1251);
		}
	}
}
