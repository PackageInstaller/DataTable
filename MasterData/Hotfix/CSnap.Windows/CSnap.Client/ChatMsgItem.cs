using System;
using System.Collections;
using System.Collections.Generic;
using CSnap.Core;
using Model;
using ProtoObject;
using UnityEngine;
using cfg.client;
using cfg.common;

namespace CSnap.Client;

public class ChatMsgItem : AUILoopCell
{
	private long MaxMsgTimeInterval = 60000L;

	private int PaddingX = 280;

	private MonoChatMsgItem monoData;

	private RectTransform rect;

	private UserHeadItemView userHeadItem;

	private UserHeadItemView userHeadItem_local;

	private ComUserNameItem userNameItem;

	private ComUserNameItem userNameItem_local;

	private ChatBroadcastItem chatBroadcastItem;

	private LobbyUserDecorationInfo m_bubbleGoInfo;

	private ModelPlayer _modelPlayer;

	private ModelFriend _modelFriend;

	private ModelChat _modelChat;

	private uint m_uid;

	public override void OnInitCell()
	{
		base.OnInitCell();
		if (monoData == null)
		{
			monoData = GetComponent<MonoChatMsgItem>();
			rect = transform as RectTransform;
			userHeadItem = monoData.goUserHeadItem.GetComponent<UserHeadItemView>();
			userHeadItem_local = monoData.goUserHeadItemLocal.GetComponent<UserHeadItemView>();
			userNameItem = monoData.ComUserNameItem.GetComponent<ComUserNameItem>();
			userNameItem_local = monoData.ComUserNameItemLocal.GetComponent<ComUserNameItem>();
			userHeadItem.SetButtonAction(OnClickHeadBtn);
			chatBroadcastItem = monoData.goBroadcastGrey.GetComponent<ChatBroadcastItem>();
		}
		_modelPlayer = ModelFacade4All.GetModel<ModelPlayer>();
		_modelChat = ModelFacade4All.GetModel<ModelChat>();
	}

	public override void OnReleaseCell()
	{
		base.OnReleaseCell();
		if (m_bubbleGoInfo.gObj != null)
		{
			MonoSingleton<LobbyFactory>.Instance.RecycleUserDecoration(m_bubbleGoInfo);
			m_bubbleGoInfo = default;
		}
	}

	public override void OnUpdateCell(IList dataList, int index)
	{
		base.OnUpdateCell(dataList, index);
		bool flag = false;
		if (dataList is List<UserChatMsg>)
		{
			List<UserChatMsg> list = dataList as List<UserChatMsg>;
			UserChatMsg data = list.get_Item(index);
			if (index == 0)
			{
				flag = true;
			}
			else
			{
				int index2 = index - 1;
				flag = CheckShowTimeStamp(data.timeStamp, list.get_Item(index2).timeStamp);
			}
			DrawItem(data, flag);
		}
		else if (dataList is List<SimpleChatMsg>)
		{
			List<SimpleChatMsg> list2 = dataList as List<SimpleChatMsg>;
			SimpleChatMsg data2 = list2.get_Item(index);
			if (index == 0)
			{
				flag = true;
			}
			else
			{
				int index3 = index - 1;
				flag = CheckShowTimeStamp(data2.timeStamp, list2.get_Item(index3).timeStamp);
			}
			DrawItem(data2, flag);
		}
	}

	public override void OnRecycleCell()
	{
		base.OnRecycleCell();
		if (m_bubbleGoInfo.gObj != null)
		{
			MonoSingleton<LobbyFactory>.Instance.RecycleUserDecoration(m_bubbleGoInfo);
			m_bubbleGoInfo = default;
		}
	}

	private bool CheckShowTimeStamp(long timeStamp, long lastTimeStamp)
	{
		bool result = false;
		if (lastTimeStamp == 0L)
		{
			result = true;
		}
		else if (timeStamp - lastTimeStamp > MaxMsgTimeInterval)
		{
			result = true;
		}
		return result;
	}

	private void DrawItem(UserChatMsg data, bool showTime)
	{
		m_uid = data.userData.UserId;
		bool flag = data.userData.UserId == 0 || data.userData.UserId == _modelPlayer.UserData.userId;
		DrawTimeStamp(showTime, data.timeStamp);
		monoData.rectMsgBox.offsetMin = new Vector2(140f, 0f);
		monoData.rectMsgBox.offsetMax = new Vector2(-140f, -66f);
		if (data.msgType == 5)
		{
			DrawBroadcast(data, showTime);
			return;
		}
		UIUtils.SetActive(monoData.goBroadcastGrey, flag: false);
		UIUtils.SetActive(monoData.grpMain.gameObject, flag: true);
		if (flag)
		{
			UIUtils.SetActive(monoData.ComUserNameItemLocal.gameObject, flag: true);
			DrawOwnerHead(_modelPlayer.UserData.UserName, _modelPlayer.UserData.Level, _modelPlayer.UserData.head.headId, _modelPlayer.UserData.head.frameId);
			DrawMsg(flag, _modelPlayer.UserData.head.bubbleId, data.msgType, data.cfgId, data.content);
		}
		else
		{
			UIUtils.SetActive(monoData.ComUserNameItem.gameObject, flag: true);
			DrawHead(data.userData);
			DrawMsg(flag, data.userData.Head.ChatBubbleId, data.msgType, data.cfgId, data.content);
		}
	}

	private void DrawItem(SimpleChatMsg data, bool showTime)
	{
		m_uid = _modelChat.CurChatUid;
		DrawTimeStamp(showTime, data.timeStamp);
		monoData.rectMsgBox.offsetMin = new Vector2(130f, 0f);
		monoData.rectMsgBox.offsetMax = new Vector2(-130f, -24f);
		UIUtils.SetActive(monoData.goBroadcastGrey, flag: false);
		UIUtils.SetActive(monoData.grpMain.gameObject, flag: true);
		if (data.isOwner)
		{
			UIUtils.SetActive(monoData.ComUserNameItemLocal.gameObject, flag: false);
			DrawOwnerHead(_modelPlayer.UserData.UserName, _modelPlayer.UserData.Level, _modelPlayer.UserData.head.headId, _modelPlayer.UserData.head.frameId, isPrivate: true);
			DrawMsg(data.isOwner, _modelPlayer.UserData.head.bubbleId, data.msgType, data.cfgId, data.content);
			return;
		}
		if (_modelFriend == null)
		{
			_modelFriend = ModelFacade4All.GetModel<ModelFriend>();
		}
		if (_modelFriend.TryGetFriendInfo(_modelChat.CurChatUid, out var info))
		{
			UIUtils.SetActive(monoData.ComUserNameItem.gameObject, flag: false);
			DrawHead(info.BaseSimpleShow, isPrivate: true);
			DrawMsg(data.isOwner, info.BaseSimpleShow.Head.ChatBubbleId, data.msgType, data.cfgId, data.content);
		}
	}

	private void DrawTimeStamp(bool showTime, long timeStamp)
	{
		if (showTime)
		{
			UIUtils.SetActive(monoData.txtTime.gameObject, flag: true);
			DateTime dateTime = Util.TimeStamp2DateTimeLocal(timeStamp);
			monoData.txtTime.SetText(dateTime.ToString("g"));
		}
		else
		{
			UIUtils.SetActive(monoData.txtTime.gameObject, flag: false);
		}
	}

	private void DrawOwnerHead(string userName, int level, int headId, int frameId, bool isPrivate = false)
	{
		bool flag = true;
		UIUtils.SetActive(monoData.grpPlayerDataLocal.gameObject, flag);
		UIUtils.SetActive(monoData.grpPlayerData.gameObject, !flag);
		userHeadItem_local.Refresh(headId, frameId, level);
		if (!isPrivate)
		{
			userNameItem_local.RefreshSelfData(showRank: true, hideEmptyTitle: true);
		}
	}

	private void DrawHead(UserBaseSimpleShow info, bool isPrivate = false)
	{
		UIUtils.SetActive(monoData.grpPlayerDataLocal.gameObject, flag: false);
		UIUtils.SetActive(monoData.grpPlayerData.gameObject, flag: true);
		userHeadItem.Refresh(info.Head.HeadId, info.Head.FrameId, info.Level);
		if (!isPrivate)
		{
			userNameItem.RefreshData(info, showRank: true, hideEmptyTitle: true);
		}
	}

	private void DrawMsg(bool isOwner, int bubbleId, short msgType, int cfgId, string content)
	{
		if (m_bubbleGoInfo.gObj != null)
		{
			MonoSingleton<LobbyFactory>.Instance.RecycleUserDecoration(m_bubbleGoInfo);
			m_bubbleGoInfo = default;
		}
		float maxWidth = rect.sizeDelta.x - (float)PaddingX;
		RectTransform rectTransform = null;
		switch (msgType)
		{
		case 1:
		{
			UIUtils.SetActive(monoData.rectEmoji.gameObject, flag: false);
			UserBubbleItemView userBubbleItemView3 = DrawMsg_Bubble(bubbleId);
			if (userBubbleItemView3 != null)
			{
				rectTransform = userBubbleItemView3.transform as RectTransform;
				userBubbleItemView3.SetText(content);
				userBubbleItemView3.CalcuRect(maxWidth);
			}
			break;
		}
		case 2:
		{
			if (DrawMsg_Emoji(cfgId, out var lanId))
			{
				UIUtils.SetActive(monoData.rectEmoji.gameObject, flag: true);
				rectTransform = monoData.rectEmoji;
				break;
			}
			UIUtils.SetActive(monoData.rectEmoji.gameObject, flag: false);
			UserBubbleItemView userBubbleItemView2 = DrawMsg_Bubble(bubbleId);
			if (userBubbleItemView2 != null)
			{
				rectTransform = userBubbleItemView2.transform as RectTransform;
				userBubbleItemView2.SetText(lanId);
				userBubbleItemView2.CalcuRect(maxWidth);
			}
			break;
		}
		case 4:
		{
			UIUtils.SetActive(monoData.rectEmoji.gameObject, flag: false);
			UserBubbleItemView userBubbleItemView = DrawMsg_Bubble(bubbleId);
			if (userBubbleItemView != null)
			{
				rectTransform = userBubbleItemView.transform as RectTransform;
				ChatQuickMsgConfig chatQuickMsgConfig = PbConfigManager.GetTables().TbChatQuickMsgConfig.Get(cfgId);
				if (chatQuickMsgConfig.Content.HasValue)
				{
					userBubbleItemView.SetText((ulong)chatQuickMsgConfig.Content.Value);
				}
				userBubbleItemView.CalcuRect(maxWidth);
			}
			break;
		}
		}
		RectTransform rectTransform2 = rectTransform;
		if (isOwner)
		{
			rectTransform2.anchorMin = Vector2.one;
			rectTransform2.anchorMax = Vector2.one;
			rectTransform2.pivot = Vector2.one;
		}
		else
		{
			rectTransform2.anchorMin = Vector2.up;
			rectTransform2.anchorMax = Vector2.up;
			rectTransform2.pivot = Vector2.up;
		}
		rectTransform2.anchoredPosition = Vector2.zero;
	}

	private UserBubbleItemView DrawMsg_Bubble(int bubbleId)
	{
		UserBubbleItemView result = null;
		m_bubbleGoInfo = MonoSingleton<LobbyFactory>.Instance.PopUserDecoration(bubbleId, monoData.rectMsgBox, UnityEngine.Vector3.zero, UnityEngine.Vector3.zero, UnityEngine.Vector3.one);
		if (m_bubbleGoInfo.gObj != null)
		{
			result = m_bubbleGoInfo.gObj.GetComponent<UserBubbleItemView>();
		}
		return result;
	}

	private bool DrawMsg_Emoji(int emojiId, out ulong lanId)
	{
		bool result = false;
		lanId = 12149uL;
		DecorationConfig decorationConfig = PbConfigManager.GetTables().TbDecoration.Get(emojiId);
		if (decorationConfig != null)
		{
			ChatEmojiConfig chatEmojiConfig = PbConfigManager.GetTables().TbChatEmojiConfig.Get(decorationConfig.RelevanceId);
			if (chatEmojiConfig != null)
			{
				if (UIUtils.SetImage(chatEmojiConfig.Icon, monoData.imgEmoji))
				{
					if (chatEmojiConfig.IsGIF)
					{
						monoData.imgEmoji.material = UIUtils.GifMaterial;
					}
					else
					{
						monoData.imgEmoji.material = null;
					}
					result = true;
				}
				if (chatEmojiConfig.IconName.HasValue && chatEmojiConfig.IconName > 0)
				{
					lanId = (ulong)chatEmojiConfig.IconName.Value;
				}
			}
		}
		return result;
	}

	private void DrawMsgEmoji()
	{
	}

	private void DrawBroadcast(UserChatMsg data, bool showTime)
	{
		UIUtils.SetActive(monoData.goBroadcastGrey, flag: true);
		UIUtils.SetActive(monoData.grpMain.gameObject, flag: false);
		chatBroadcastItem.RefreshData(data.userData, data.itemId, data.navigateId);
	}

	private void OnClickHeadBtn()
	{
		if (m_uid != 0)
		{
			if (_modelFriend == null)
			{
				_modelFriend = ModelFacade4All.GetModel<ModelFriend>();
			}
			_modelFriend.OpenFriendInfoWindow(m_uid, monoData.goUserHeadItem.transform);
		}
	}

	private void OnClickHeadBtn_Local()
	{
		if (_modelFriend == null)
		{
			_modelFriend = ModelFacade4All.GetModel<ModelFriend>();
		}
		_modelFriend.OpenFriendInfoWindow(_modelPlayer.UserData.userId, monoData.goUserHeadItemLocal.transform);
	}
}
