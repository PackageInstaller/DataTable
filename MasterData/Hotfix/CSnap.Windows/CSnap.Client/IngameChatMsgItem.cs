using System.Collections;
using System.Collections.Generic;
using CSnap.Core;
using Model;
using UnityEngine;
using cfg.client;
using cfg.common;

namespace CSnap.Client;

public class IngameChatMsgItem : AUILoopCell
{
	private MonoIngameChatMsgItem monoData;

	private LobbyUserDecorationInfo m_bubbleGoInfo;

	private ModelPlayer _modelPlayer;

	private ModelFriend _modelFriend;

	private ModelChat _modelChat;

	private long MaxMsgTimeInterval = 60000L;

	public override void OnInitCell()
	{
		base.OnInitCell();
		if (monoData == null)
		{
			monoData = GetComponent<MonoIngameChatMsgItem>();
		}
		_modelPlayer = ModelFacade4All.GetModel<ModelPlayer>();
		_modelChat = ModelFacade4All.GetModel<ModelChat>();
		UIUtils.SetActive(monoData.goIndex, flag: false);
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
		bool showTime = false;
		if (dataList is List<UserChatMsg>)
		{
			UserChatMsg data = (dataList as List<UserChatMsg>).get_Item(index);
			DrawItem(data, showTime);
		}
		else if (dataList is List<SimpleChatMsg>)
		{
			SimpleChatMsg data2 = (dataList as List<SimpleChatMsg>).get_Item(index);
			DrawItem(data2, showTime);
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

	private void DrawItem(UserChatMsg data, bool showTime)
	{
		bool flag = data.userData.UserId == 0 || data.userData.UserId == _modelPlayer.UserData.userId;
		if (flag)
		{
			DrawHead(flag, _modelPlayer.UserData.UserName, 0);
			DrawMsg(flag, data.msgType, data.cfgId, data.content);
			return;
		}
		if (string.IsNullOrEmpty(data.userData.UserName))
		{
			if (_modelFriend == null)
			{
				_modelFriend = ModelFacade4All.GetModel<ModelFriend>();
			}
			if (!_modelFriend.TryGetFriendInfo(data.userData.UserId, out var info))
			{
				return;
			}
			DrawHead(flag, UIUtils.ClientDisplayUserName(info.BaseSimpleShow.UserName), 0);
		}
		else
		{
			DrawHead(flag, UIUtils.ClientDisplayUserName(data.userData.UserName), 0);
		}
		DrawMsg(flag, data.msgType, data.cfgId, data.content);
	}

	private void DrawItem(SimpleChatMsg data, bool showTime)
	{
		if (data.isOwner)
		{
			DrawHead(data.isOwner, _modelPlayer.UserData.UserName, 0);
			DrawMsg(data.isOwner, data.msgType, data.cfgId, data.content);
			return;
		}
		if (_modelFriend == null)
		{
			_modelFriend = ModelFacade4All.GetModel<ModelFriend>();
		}
		if (_modelFriend.TryGetFriendInfo(_modelChat.CurChatUid, out var info))
		{
			DrawHead(data.isOwner, UIUtils.ClientDisplayUserName(info.BaseSimpleShow.UserName), 0);
			DrawMsg(data.isOwner, data.msgType, data.cfgId, data.content);
		}
	}

	private void DrawHead(bool isOwner, string userName, int index)
	{
		if (isOwner)
		{
			LocalizationManager.Instance.TryGetLanguage(12150uL, out var _);
			monoData.txtName.SetText(12150uL);
		}
		else
		{
			monoData.txtName.SetText(12151uL, userName);
		}
	}

	private void DrawMsg(bool isOwner, short msgType, int cfgId, string content)
	{
		switch (msgType)
		{
		case 1:
			monoData.txtContent.SetText(content);
			SetImgShowOrHide(isShow: false);
			break;
		case 2:
			DrawMsg_Emoji(cfgId);
			break;
		case 4:
		{
			ChatQuickMsgConfig chatQuickMsgConfig = PbConfigManager.GetTables().TbChatQuickMsgConfig.Get(cfgId);
			if (chatQuickMsgConfig.Content.HasValue)
			{
				monoData.txtContent.SetText((ulong)chatQuickMsgConfig.Content.Value);
			}
			SetImgShowOrHide(isShow: false);
			break;
		}
		case 3:
			break;
		}
	}

	private void DrawMsg_Emoji(int emojiId)
	{
		bool flag = false;
		bool flag2 = false;
		ulong text = 12149uL;
		DecorationConfig decorationConfig = PbConfigManager.GetTables().TbDecoration.Get(emojiId);
		if (decorationConfig != null)
		{
			ChatEmojiConfig chatEmojiConfig = PbConfigManager.GetTables().TbChatEmojiConfig.Get(decorationConfig.RelevanceId);
			if (chatEmojiConfig != null && chatEmojiConfig.Icon > 0)
			{
				flag = true;
				UIUtils.SetImageAsync(chatEmojiConfig.Icon, monoData.imgEmoji);
				flag2 = chatEmojiConfig.IsGIF;
				if (chatEmojiConfig.IconName.HasValue && chatEmojiConfig.IconName > 0)
				{
					text = (ulong)chatEmojiConfig.IconName.Value;
				}
			}
		}
		SetImgShowOrHide(flag);
		if (!flag)
		{
			monoData.txtContent.SetText(text);
		}
		else if (flag2)
		{
			monoData.imgEmoji.material = UIUtils.GifMaterial;
		}
		else
		{
			monoData.imgEmoji.material = null;
		}
	}

	private void SetImgShowOrHide(bool isShow)
	{
		if (isShow)
		{
			monoData.txtContent.transform.localScale = Vector3.zero;
			monoData.imgEmoji.transform.localScale = Vector3.one;
		}
		else
		{
			monoData.txtContent.transform.localScale = Vector3.one;
			monoData.imgEmoji.transform.localScale = Vector3.zero;
		}
	}
}
