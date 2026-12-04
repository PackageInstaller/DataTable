using System.Text.RegularExpressions;
using CSnap.Core;
using CSnap.UIFramework;
using Model;
using ProtoObject;
using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client.Chat;

public class SimpleChatItem : AUIItemView
{
	[SerializeField]
	private UIButton btn_self;

	[SerializeField]
	private RedDotItem redDot_self;

	[SerializeField]
	private UITextMeshPro txt_chatType;

	[SerializeField]
	private UITextMeshPro txt_content;

	private const long Interval = 200L;

	private ModelChat _modelChat;

	private long lastTimeStamp;

	private CHAT_CHANNEL_TYPE lastChatType;

	protected override void OnInit()
	{
		base.OnInit();
		_modelChat = ModelFacade4All.GetModel<ModelChat>();
		redDot_self.BindRedDot("MAIN_CHAT");
		UIUtils.SetActive(redDot_self.gameObject, flag: true);
		btn_self.onClick.AddListener(OnClickChat);
		txt_content.richText = false;
	}

	protected override void OnClear()
	{
		base.OnClear();
		btn_self.onClick.RemoveListener(OnClickChat);
	}

	protected override void OnShow()
	{
		base.OnShow();
		lastTimeStamp = 0L;
		txt_content.text = string.Empty;
		Signals.Get<RefreshLastChatMsg>().AddListener(OnRefreshChatMsg);
		Signals.Get<LanguageSwitchSignal>().AddListener(OnLanguageSwitch);
		OnRefreshChatMsg();
	}

	protected override void OnHide()
	{
		base.OnHide();
		Signals.Get<RefreshLastChatMsg>().RemoveListener(OnRefreshChatMsg);
		Signals.Get<LanguageSwitchSignal>().RemoveListener(OnLanguageSwitch);
		CleatMsg();
	}

	private void OnLanguageSwitch()
	{
		if (_modelChat.LastMsg.timeStamp == 0L)
		{
			CleatMsg();
		}
		else if (!SetChatContent(force: true))
		{
			SetEmpty();
		}
	}

	private void OnRefreshChatMsg()
	{
		if (_modelChat.LastMsg.timeStamp == 0L)
		{
			CleatMsg();
		}
		else if (!SetChatContent())
		{
			SetEmpty();
		}
	}

	private void CleatMsg()
	{
		lastTimeStamp = 0L;
		lastChatType = CHAT_CHANNEL_TYPE.Null;
		SetEmpty();
	}

	private void OnClickChat()
	{
		ChatPanelParam chatPanelParam = GenericPool<ChatPanelParam>.Get();
		ModelRoom model = ModelFacade4Lobby.GetModel<ModelRoom>();
		if (model != null)
		{
			if (model.GetBattleTeam().teamId != 0)
			{
				chatPanelParam.ChatType = CHAT_CHANNEL_TYPE.Team;
			}
			else if (model.GetCurRoomData().roomId != 0)
			{
				chatPanelParam.ChatType = CHAT_CHANNEL_TYPE.Room;
			}
			else
			{
				chatPanelParam.ChatType = lastChatType;
			}
		}
		else
		{
			chatPanelParam.ChatType = lastChatType;
		}
		MonoSingleton<UIViewManager>.Instance.OpenScreen("ChatPanelController", chatPanelParam);
	}

	private void SetEmpty()
	{
		LocalizationManager.Instance.TryGetLanguage(110249uL, out var value);
		if (ModelFacade4Lobby.GetModel<ModelBanPick>().IsInBattleBanPick)
		{
			PublicChatBox teamChatData = _modelChat.GetTeamChatData();
			if (teamChatData != null)
			{
				int roomType = _modelChat.GetRoomType(teamChatData.chatRoomId);
				SetChatType((CHAT_CHANNEL_TYPE)roomType);
			}
			LocalizationManager.Instance.TryGetLanguage(110250uL, out var value2);
			txt_content.SetText(" | " + value + ":" + value2);
			return;
		}
		SetChatType(CHAT_CHANNEL_TYPE.World);
		LocalizationManager.Instance.TryGetLanguage(110251uL, out var value3);
		PublicChatBox wordChatData = _modelChat.GetWordChatData();
		if (wordChatData.chatRoomId == 0)
		{
			_modelChat.ReqRoomInfo(CHAT_CHANNEL_TYPE.World);
		}
		int num = wordChatData.chatRoomId % 100;
		value3 = string.Format(value3, num);
		txt_content.SetText(" | " + value + ":" + value3);
	}

	private bool SetChatContent(bool force = false)
	{
		if (force || lastTimeStamp < _modelChat.LastMsg.timeStamp)
		{
			SetChatType(_modelChat.LastMsgType);
			switch (_modelChat.LastMsg.msgType)
			{
			case 1:
				SetChatContent_Internal(_modelChat.LastMsg.content);
				break;
			case 2:
				SetChatContent_Internal(_modelChat.GetEmojiLan(_modelChat.LastMsg.cfgId));
				break;
			case 4:
				SetChatContent_Internal(_modelChat.GetQuickMsgLan(_modelChat.LastMsg.cfgId));
				break;
			case 5:
				SetChatContent_Internal(_modelChat.GetBroadcastMsgShortText(_modelChat.LastMsg.cfgId, _modelChat.LastMsg.content, _modelChat.LastMsg.navId));
				break;
			}
			lastTimeStamp = _modelChat.LastMsg.timeStamp + 200;
			lastChatType = _modelChat.LastMsgType;
			return true;
		}
		return false;
	}

	private void SetChatContent_Internal(ulong lanId)
	{
		LocalizationManager.Instance.TryGetLanguage(lanId, out var value);
		SetChatContent_Internal(value);
	}

	private void SetChatContent_Internal(string content)
	{
		if (string.IsNullOrEmpty(_modelChat.LastMsgUser))
		{
			txt_content.SetText(" | " + content);
		}
		else
		{
			txt_content.SetText(" | " + _modelChat.LastMsgUser + ":" + content);
		}
	}

	private void SetChatType(CHAT_CHANNEL_TYPE chatType)
	{
		ulong num;
		switch (chatType)
		{
		case CHAT_CHANNEL_TYPE.World:
			num = 110252uL;
			break;
		case CHAT_CHANNEL_TYPE.Team:
		case CHAT_CHANNEL_TYPE.Room:
			num = 110253uL;
			break;
		case CHAT_CHANNEL_TYPE.Friend:
			num = 110254uL;
			break;
		default:
			num = 0uL;
			break;
		}
		if (num == 0L)
		{
			txt_chatType.SetText(string.Empty);
		}
		else
		{
			txt_chatType.SetText(num);
		}
		LayoutElement component = txt_chatType.GetComponent<LayoutElement>();
		if (component != null)
		{
			float preferredWidth = txt_chatType.preferredWidth;
			component.minWidth = preferredWidth;
		}
	}

	private string StripRichTextTags(string input)
	{
		if (string.IsNullOrEmpty(input))
		{
			return input;
		}
		string pattern = "<\\/?[^>]+>";
		return Regex.Replace(input, pattern, string.Empty);
	}
}
