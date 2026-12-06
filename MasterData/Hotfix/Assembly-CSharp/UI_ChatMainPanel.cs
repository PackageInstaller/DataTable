using System;
using System.Collections.Generic;
using System.Text;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using HttpProto;
using UnityEngine;

public class UI_ChatMainPanel : UIBase
{
	private enum PanelType
	{
		WorldChannel,
		FriendChat
	}

	public Transform trans_btnBack;

	public UILabel label_topChannel;

	public UILabel label_topTime;

	public UI2DSprite uiSprite_battery;

	public DEffect_Toggle _toggleGroup;

	public Transform trans_ToggleGroup;

	public Transform trans_btnWorld;

	public Transform trans_btnFriend;

	public Transform trans_worldChannelPanel;

	public Transform trans_FriendChatPanel;

	public Transform trans_NoFriendChat;

	public Transform trans_chatItem;

	public Transform trans_ChatInputPanel;

	public Transform trans_btnFace;

	public Transform trans_btnSend;

	public Transform trans_btnNewChat;

	public UIInput uIInput;

	public Transform trans_ChannelListPanel;

	private CommonLoopRandomScrollList _worldChatList;

	private CommonLoopRandomScrollList _friendChatList;

	public Transform trans_FriendList;

	public UILabel label_ListName;

	public Transform trans_btnSwitch;

	private PanelType _currPanelType;

	private int _chatMinWidth = 90;

	private int _chatMaxWidth = 600;

	private List<ChatData> _worldChatDataList = new List<ChatData>();

	private List<float> _worldChatLengthList = new List<float>();

	private bool isAutoScrollEnd = true;

	private bool hasNewChat;

	private List<ChatData> _friendChatDataList = new List<ChatData>();

	private List<float> _chatLengthList = new List<float>();

	private bool isChannelListOpen;

	private List<ProtoData_Friend__brief> showFriendList = new List<ProtoData_Friend__brief>();

	public override void Init()
	{
		base.Init();
		AddButtonEvent();
		InitInputLabel();
		RegHandler();
		SetShowFriendName();
		InitWorldChatDataList();
		RefreshWorldChannelPanel();
	}

	public override void Term()
	{
		base.Term();
		UnregHandler();
	}

	private void AddButtonEvent()
	{
		GLMisc.AddButtonListener(trans_btnWorld, CallBack_ClickWorldChannelBtn);
		GLMisc.AddButtonListener(trans_btnFriend, CallBack_ClickFriendChatBtn);
		GLMisc.AddButtonListener(trans_btnBack, CallBack_ClickCloseBtn);
		GLMisc.AddButtonListener(trans_btnFace, CallBack_ClickFaceBtn);
		GLMisc.AddButtonListener(trans_btnSend, CallBack_ClickSendBtn);
		GLMisc.AddButtonListener(trans_btnNewChat, CallBack_ClickNewChatBtn);
		GLMisc.AddButtonListener(trans_btnSwitch, CallBack_ClickSwitchBtn);
	}

	private void RegHandler()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Chat_GetNewWorldChat>(CallBack_GetNewWorldChat);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Chat_SendWorldChatMsg>(CallBack_SendWorldChat);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Chat_GetNewFriendChat>(CallBack_GetNewFrienddChat);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Chat_SendFriendChatMsg>(CallBack_SendFriendChat);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_MainMenu_SetTime>(CallBack_SetTime);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_MainMenu_SetBattery>(CallBack_SetBattery);
	}

	private void UnregHandler()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Chat_GetNewWorldChat>(CallBack_GetNewWorldChat);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Chat_SendWorldChatMsg>(CallBack_SendWorldChat);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Chat_GetNewFriendChat>(CallBack_GetNewFrienddChat);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Chat_SendFriendChatMsg>(CallBack_SendFriendChat);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_MainMenu_SetTime>(CallBack_SetTime);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_MainMenu_SetBattery>(CallBack_SetBattery);
	}

	private void SetTopChannelName()
	{
		if (_currPanelType != PanelType.WorldChannel)
		{
			GLMisc.SetText(label_topChannel, "");
		}
	}

	private void CallBack_SetTime(string time)
	{
		GLMisc.SetText(label_topTime, time);
	}

	private void CallBack_SetBattery(float ratio)
	{
		if ((bool)uiSprite_battery)
		{
			uiSprite_battery.fillAmount = ratio;
		}
	}

	private void CallBack_ClickWorldChannelBtn()
	{
		_currPanelType = PanelType.WorldChannel;
		_toggleGroup.SwitchTo(0, () =>
		{
		});
		SwitchChannelListPanel();
		RefreshWorldChannelPanel();
		SetNewChatBtnShow();
	}

	private void CallBack_GetNewWorldChat(ChatData _newChatData)
	{
		CallBack_SendWorldChat(_newChatData);
	}

	private void CallBack_SendWorldChat(ChatData _newChatData)
	{
		int chatItemHeight = GetChatItemHeight(_newChatData.msgContent);
		_worldChatDataList.Add(_newChatData);
		_worldChatLengthList.Add(chatItemHeight);
		if (_currPanelType == PanelType.WorldChannel)
		{
			if (isAutoScrollEnd)
			{
				_worldChatList.AddOneItemAtLast(chatItemHeight);
				return;
			}
			_worldChatList.AddOneItemAtLast(chatItemHeight, noScroll: true);
			hasNewChat = true;
			SetNewChatBtnShow();
		}
	}

	private void RefreshWorldChannelPanel()
	{
		GLMisc.SetActive(trans_worldChannelPanel, in_enable: true);
		GLMisc.SetActive(trans_FriendChatPanel, in_enable: false);
		GLMisc.SetActive(trans_btnSwitch, in_enable: false);
		RefreshWorldChatList();
	}

	private void RefreshWorldChatList()
	{
		isAutoScrollEnd = true;
	}

	private void RefreshWorldChatItem(int _dataIndex, Transform trans)
	{
		ChatData chatData = _worldChatDataList.get_Item(_dataIndex);
		RefreshChatItem(chatData, _dataIndex, trans);
	}

	private void InitWorldChatDataList()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		_worldChatDataList.Clear();
		_worldChatLengthList.Clear();
		Queue<ChatData> worldChatHistoryList = Singleton<ChatManager>.Get().WorldChatHistoryList;
		if (worldChatHistoryList == null)
		{
			return;
		}
		Enumerator<ChatData> enumerator = worldChatHistoryList.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				ChatData current = enumerator.Current;
				_worldChatDataList.Add(current);
				_worldChatLengthList.Add(GetChatItemHeight(current.msgContent));
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
	}

	private void CallBack_ClickFriendChatBtn()
	{
		_currPanelType = PanelType.FriendChat;
		_toggleGroup.SwitchTo(1, () =>
		{
		});
		Singleton<ChatManager>.Get().CheckFriendHistoryListLoad();
		RefreshFriendChatPanel();
		SetNewChatBtnShow();
	}

	private void OnWorldChatListDragEnd()
	{
		float maxScrollPos = _worldChatList.GetMaxScrollPos();
		float y = _worldChatList.transform.localPosition.y;
		if (maxScrollPos - y > 100f)
		{
			isAutoScrollEnd = false;
		}
		else
		{
			isAutoScrollEnd = true;
		}
	}

	private void SetNewChatBtnShow()
	{
		if (_currPanelType == PanelType.WorldChannel)
		{
			GLMisc.SetActive(trans_btnNewChat, hasNewChat);
		}
		else
		{
			GLMisc.SetActive(trans_btnNewChat, in_enable: false);
		}
	}

	private void RefreshFriendChatPanel()
	{
		GLMisc.SetActive(trans_worldChannelPanel, in_enable: false);
		GLMisc.SetActive(trans_FriendChatPanel, in_enable: true);
		GLMisc.SetActive(trans_btnSwitch, in_enable: true);
		InitFriendChatDataList();
		RefreshFriendChatList();
		CheckCurrChatPlayerRed();
	}

	private void RefreshFriendChatList()
	{
		SetNoChatShow();
	}

	private void RefreshFriendChatItem(int _dataIndex, Transform trans)
	{
		ChatData chatData = _friendChatDataList.get_Item(_dataIndex);
		RefreshChatItem(chatData, _dataIndex, trans, Singleton<ChatManager>.Get().LastChatPlayer);
	}

	private void RefreshChatItem(ChatData chatData, int _dataIndex, Transform trans, ProtoData_Friend__brief playerInfo = null)
	{
		if (!(trans == null) && chatData != null)
		{
			string userCode = chatData.userCode;
			MasterPlayer master = Singleton<PlayerManager>.Get().Master;
			if (userCode == master.Code)
			{
				GLMisc.SetActive(trans, "Type_Left", in_enable: false);
				GLMisc.SetActive(trans, "Type_Right", in_enable: true);
				Transform child = GLMisc.GetChild(trans, "Type_Right");
				GLMisc.SetPlayerPortrait(GLMisc.GetUI2DSprite(child, "sprite_Head"), spriteBox: GLMisc.GetUI2DSprite(child, "sprite_Frame"), portrait: master.Portrait_headId, box: master.Portrait_boxId);
				GLMisc.SetText(child, "label_PlayerName", master.Name);
				UILabel uILabel = GLMisc.GetUILabel(child, "label_ChatContent");
				uILabel.width = GetChatLabelWidth(uILabel.trueTypeFont, chatData.msgContent);
				GLMisc.SetText(uILabel, chatData.msgContent);
				string chatTimeLine = GetChatTimeLine(isOnline: false, Misc.GetTimestamp() - long.Parse(chatData.sendTime.ToString()));
				GLMisc.SetText(child, "label_Time", chatTimeLine);
			}
			else if (userCode != null && userCode != string.Empty)
			{
				GLMisc.SetActive(trans, "Type_Right", in_enable: false);
				GLMisc.SetActive(trans, "Type_Left", in_enable: true);
				Transform child2 = GLMisc.GetChild(trans, "Type_Left");
				GLMisc.GetUI2DSprite(child2, "sprite_Head");
				GLMisc.GetUI2DSprite(child2, "sprite_Frame");
				GLMisc.SetText(child2, "label_PlayerName", chatData.userName);
				UILabel uILabel2 = GLMisc.GetUILabel(child2, "label_ChatContent");
				uILabel2.width = GetChatLabelWidth(uILabel2.trueTypeFont, chatData.msgContent);
				GLMisc.SetText(uILabel2, chatData.msgContent);
				string chatTimeLine2 = GetChatTimeLine(isOnline: false, Misc.GetTimestamp() - long.Parse(chatData.sendTime.ToString()));
				GLMisc.SetText(child2, "label_Time", chatTimeLine2);
			}
			else
			{
				GLMisc.SetActive(trans, "Type_Right", in_enable: false);
				GLMisc.SetActive(trans, "Type_Left", in_enable: false);
			}
		}
	}

	private void SetNoChatShow()
	{
		GLMisc.SetActive(trans_FriendChatPanel, "NoChat", _friendChatDataList.Count == 0);
	}

	private void SetShowFriendName()
	{
		if (Singleton<ChatManager>.Get().LastChatPlayer == null)
		{
			GLMisc.SetText(trans_btnFriend, "Select/labelText", GLMisc.StringText("UI_ChatText3"));
			GLMisc.SetText(trans_btnFriend, "Unselect/labelText", GLMisc.StringText("UI_ChatText3"));
		}
	}

	private void InitFriendChatDataList()
	{
		_friendChatDataList.Clear();
		_chatLengthList.Clear();
		_ = Singleton<ChatManager>.Get().LastChatPlayer;
	}

	private void AddOneFriendChatData(ChatData _chatData)
	{
		_friendChatDataList.Add(_chatData);
		_chatLengthList.Add(GetChatItemHeight(_chatData.msgContent));
	}

	private void CallBack_GetNewFrienddChat(string _userCode, ChatData _chatData)
	{
		CallBack_SendFriendChat(_userCode, _chatData);
	}

	private void CallBack_SendFriendChat(string _userCode, ChatData _chatData)
	{
		SetNoChatShow();
	}

	private int GetChatLabelWidth(Font font, string str)
	{
		int num = GLMisc.GetStringWidthByFont(font, str, 30);
		if (num < _chatMinWidth)
		{
			num = _chatMinWidth;
		}
		if (num > _chatMaxWidth)
		{
			num = _chatMaxWidth;
		}
		return num;
	}

	private int GetChatItemHeight(string str)
	{
		int num = 280;
		if (str != null)
		{
			int num2 = (int)Math.Ceiling((double)Encoding.UTF8.GetByteCount(str) / 60.0) - 4;
			num += ((num2 >= 0) ? (num2 * 30) : 0);
		}
		return num;
	}

	private void CallBack_ClickSwitchBtn()
	{
		SwitchChannelListPanel();
	}

	private void SwitchChannelListPanel()
	{
		switch (_currPanelType)
		{
		case PanelType.WorldChannel:
			PlaySwitchAnim(newState: false);
			break;
		case PanelType.FriendChat:
			PlaySwitchAnim(!isChannelListOpen);
			GLMisc.SetText(label_ListName, GLMisc.StringText("UI_ChatText7"));
			break;
		}
	}

	private void PlaySwitchAnim(bool newState)
	{
		if (newState != isChannelListOpen)
		{
			isChannelListOpen = newState;
			if (isChannelListOpen)
			{
				PlayAnim("ChannelListOpen", 1);
			}
			else
			{
				PlayAnim("ChannelListClose", 1);
			}
		}
	}

	public void AnimCallBack_ChannelListOpen()
	{
		GLMisc.SetActive(label_ListName, isChannelListOpen);
		GLMisc.SetActive(trans_FriendList, in_enable: true);
		GLMisc.SetActive(trans_ChannelListPanel, "spriteMask", in_enable: true);
		RefreshFriendList();
	}

	public void AnimCallBack_ChannelListClose()
	{
		GLMisc.SetActive(label_ListName, isChannelListOpen);
		GLMisc.SetActive(trans_ChannelListPanel, "spriteMask", in_enable: false);
		GLMisc.SetActive(trans_FriendList, in_enable: false);
	}

	private void RefreshFriendList()
	{
	}

	private void InitShowFriendList()
	{
		showFriendList.Clear();
		foreach (ProtoData_Friend__brief item in Singleton<FriendManager>.Get().ListFriend)
		{
			showFriendList.Add(item);
		}
	}

	private void RefreshFriendItemFunc(int dataIndex, Transform trans)
	{
		if (showFriendList.get_Item(dataIndex) != null)
		{
			_ = trans == null;
		}
	}

	private void InitInputLabel()
	{
		uIInput.value = string.Empty;
		uIInput.defaultText = GLMisc.StringText("UI_ChatText4");
	}

	private string GetChatTimeLine(bool isOnline, long time)
	{
		string empty = string.Empty;
		if (isOnline)
		{
			return Localization.Get("Code_UI_OnlineText");
		}
		TimeSpan timeSpan = new TimeSpan(time * 10000000);
		if (timeSpan.Days >= 1)
		{
			return GLMisc.StringText("Code_UI_OfflineText2", timeSpan.Days.ToString());
		}
		if (timeSpan.Hours >= 1)
		{
			return GLMisc.StringText("Code_UI_OfflineText", timeSpan.Hours.ToString());
		}
		if (timeSpan.Minutes >= 5)
		{
			return GLMisc.StringText("UI_ChatText13", timeSpan.Minutes.ToString());
		}
		return Localization.Get("UI_JustNow");
	}

	private void CallBack_ClickSendBtn()
	{
		string value = uIInput.value;
		if (string.IsNullOrEmpty(value))
		{
			CommonUI.ShowFloatText(GLMisc.StringText("UI_ChatText11"));
			return;
		}
		if (MonoSingleton<VGMain>.Get().HasBlackWords(value))
		{
			CommonUI.ShowFloatText(Localization.Get("ServerHandler_Error10101_SensitiveWord"));
			return;
		}
		switch (_currPanelType)
		{
		case PanelType.WorldChannel:
			Singleton<ChatManager>.Get().SendWorldChatMsg(value);
			break;
		}
		InitInputLabel();
	}

	private void CallBack_ClickFaceBtn()
	{
		CommonUI.ShowFloatText(GLMisc.StringText("UI_ChatText12"));
	}

	private void CallBack_ClickNewChatBtn()
	{
		isAutoScrollEnd = true;
		hasNewChat = false;
		SetNewChatBtnShow();
		if (_currPanelType == PanelType.WorldChannel)
		{
			RefreshWorldChatList();
		}
	}

	public void CheckCurrChatPlayerRed()
	{
		_ = Singleton<ChatManager>.Get().LastChatPlayer;
	}

	public void CallBack_ClickCloseBtn()
	{
		CB_BottomBack();
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}

	protected override void setupDelegateCmd()
	{
	}
}
