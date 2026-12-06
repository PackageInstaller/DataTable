using System;
using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using HttpProto;
using UnityEngine;

public class UIPop_Chat : UIBase
{
	public DEffect_Toggle dEffect_Toggle;

	[Header("世界频道")]
	public Transform trans_worldChatPanel;

	public Transform trans_worldNoChat;

	public CommonLoopRandomScrollList _worldChatLoopScrollList;

	[Header("好友聊天")]
	public Transform trans_friendChatPanel;

	public Transform trans_friendNoChat;

	public Transform trans_btnChange;

	public CommonLoopRandomScrollList _friendChatLoopScrollList;

	public UILabel uilabel_chatContent;

	[Header("聊天输入")]
	public Transform trans_inputPanel;

	public Transform trans_newChat;

	public UIInput uIInput;

	public UI2DSprite spriteSendBtn;

	[Header("好友聊天记录")]
	public Transform trans_friendListPanel;

	public NewCommonLoopScrollList _friendHistoryLoopScrollList;

	[Header("红点")]
	public Transform trans_btnFriend;

	public Transform trans_btnSwitch;

	private ChatType _currChatType;

	private MasterPlayer _selfPlayerData;

	private List<ChatData> _worldChatDataList = new List<ChatData>();

	private List<float> _worldChatLengthList = new List<float>();

	private bool isAutoScrollEnd = true;

	private bool hasNewChat;

	private List<ProtoData_Friend__brief> _friendChatHistoryList = new List<ProtoData_Friend__brief>();

	private List<ChatData> _friendChatDataList = new List<ChatData>();

	private List<float> _friendChatLengthList = new List<float>();

	public override void Init()
	{
		base.Init();
		_worldChatLoopScrollList.refreshFunc = RefreshWorldChatItem;
		_friendChatLoopScrollList.refreshFunc = RefreshFriendChatItem;
		_friendHistoryLoopScrollList.refreshFunc = RefreshFriendHistoryItem;
		_selfPlayerData = Singleton<PlayerManager>.Get().Master;
		InitInputLabel();
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Chat_GetNewWorldChat>(CallBack_GetNewWorldChat);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Chat_SendWorldChatMsg>(CallBack_SendWorldChat);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Chat_GetNewFriendChat>(CallBack_GetNewFrienddChat);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Chat_SendFriendChatMsg>(CallBack_SendFriendChat);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Chat_SwitchPanel>(CallBack_SwitchPanel);
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Chat_GetNewWorldChat>(CallBack_GetNewWorldChat);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Chat_SendWorldChatMsg>(CallBack_SendWorldChat);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Chat_GetNewFriendChat>(CallBack_GetNewFrienddChat);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Chat_SendFriendChatMsg>(CallBack_SendFriendChat);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Chat_SwitchPanel>(CallBack_SwitchPanel);
	}

	public void CallBack_SwitchPanel(ChatType chatType)
	{
		_currChatType = chatType;
		if (_currChatType == ChatType.World)
		{
			CB_ClickWorldChatBtn();
		}
		else
		{
			CB_ClickFriendChatBtn();
		}
	}

	private void ShowWorldChatPanel()
	{
		GLMisc.SetActive(trans_worldChatPanel, in_enable: true);
		GLMisc.SetActive(trans_inputPanel, in_enable: true);
		GLMisc.SetActive(trans_friendChatPanel, in_enable: false);
		GLMisc.SetActive(trans_friendListPanel, in_enable: false);
		InitWorldChatDataList();
		RefreshWorldChatLoopList();
		CheckWorldChatNoItem();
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

	private void RefreshWorldChatLoopList()
	{
		if (_worldChatLoopScrollList != null)
		{
			_worldChatLoopScrollList.Reset();
			_worldChatLoopScrollList.RefreshList(_worldChatDataList.Count, _worldChatLengthList, isLast: true);
			isAutoScrollEnd = true;
		}
	}

	private void RefreshWorldChatItem(int _dataIndex, Transform trans)
	{
		if (_worldChatDataList.Count > _dataIndex)
		{
			UI_ChatItem uI_ChatItem = trans.gameObject.SafeAddComponent<UI_ChatItem>();
			ChatData chatData = _worldChatDataList.get_Item(_dataIndex);
			string userCode = chatData.userCode;
			if (userCode == _selfPlayerData.Code)
			{
				uI_ChatItem.RefreshSelfChatItem(chatData);
			}
			else if (!string.IsNullOrEmpty(userCode))
			{
				uI_ChatItem.RefreshWorldPlayerChatItem(chatData);
			}
		}
	}

	private void CallBack_GetNewWorldChat(ChatData _newChatData)
	{
		CallBack_SendWorldChat(_newChatData);
	}

	private void CallBack_SendWorldChat(ChatData _newChatData)
	{
		if (_currChatType == ChatType.World)
		{
			int chatItemHeight = GetChatItemHeight(_newChatData.msgContent);
			_worldChatDataList.Add(_newChatData);
			_worldChatLengthList.Add(chatItemHeight);
			if (isAutoScrollEnd)
			{
				_worldChatLoopScrollList.AddOneItemAtLast(chatItemHeight);
			}
			else
			{
				_worldChatLoopScrollList.AddOneItemAtLast(chatItemHeight, noScroll: true);
				hasNewChat = true;
				SetNewChatBtnShow();
			}
			CheckWorldChatNoItem();
		}
	}

	private void OnWorldChatListDragEnd()
	{
		float maxScrollPos = _worldChatLoopScrollList.GetMaxScrollPos();
		float y = _worldChatLoopScrollList.transform.localPosition.y;
		if (maxScrollPos - y > 100f)
		{
			isAutoScrollEnd = false;
		}
		else
		{
			isAutoScrollEnd = true;
		}
	}

	private void CheckWorldChatNoItem()
	{
		GLMisc.SetActive(trans_worldNoChat, _worldChatDataList.Count == 0);
	}

	private void ShowFriendChatHistoryList()
	{
		GLMisc.SetActive(trans_worldChatPanel, in_enable: false);
		GLMisc.SetActive(trans_inputPanel, in_enable: false);
		GLMisc.SetActive(trans_friendChatPanel, in_enable: false);
		GLMisc.SetActive(trans_friendListPanel, in_enable: true);
		GLMisc.SetActive(trans_btnChange, in_enable: false);
		InitFriendHistoryDataList();
		RefreshFriendHistoryLoopList();
	}

	private void InitFriendHistoryDataList()
	{
		_friendChatHistoryList.Clear();
		Dictionary<string, List<ChatData>> allFriendChatHistoryList = Singleton<ChatManager>.Get().GetAllFriendChatHistoryList();
		if (allFriendChatHistoryList == null)
		{
			return;
		}
		foreach (KeyValuePair<string, List<ChatData>> item in allFriendChatHistoryList)
		{
			ProtoData_Friend__brief friendProtoData = Singleton<FriendManager>.Get().GetFriendProtoData(item.Key);
			if (friendProtoData != null)
			{
				_friendChatHistoryList.Add(friendProtoData);
			}
		}
	}

	private void RefreshFriendHistoryLoopList()
	{
		_friendHistoryLoopScrollList.RefreshList(_friendChatHistoryList.Count);
		GLMisc.SetActive(trans_friendListPanel, "NoChat", _friendChatHistoryList.Count == 0);
	}

	private void RefreshFriendHistoryItem(int dataIndex, Transform trans)
	{
		if (_friendChatHistoryList.Count > dataIndex)
		{
			ProtoData_Friend__brief friendData = _friendChatHistoryList.get_Item(dataIndex);
			GLMisc.GetUI2DSprite(trans, "sprite_Head");
			GLMisc.GetUI2DSprite(trans, "sprite_Frame");
			GLMisc.AddButtonListener(trans, () =>
			{
				Singleton<ChatManager>.Get().LastChatPlayer = friendData;
				ShowFriendChatPanel();
			});
		}
	}

	private void ShowFriendChatPanel()
	{
		GLMisc.SetActive(trans_worldChatPanel, in_enable: false);
		GLMisc.SetActive(trans_inputPanel, in_enable: true);
		GLMisc.SetActive(trans_friendChatPanel, in_enable: true);
		GLMisc.SetActive(trans_friendListPanel, in_enable: false);
		GLMisc.SetActive(trans_btnChange, in_enable: true);
		InitFriendChatDataList();
		RefreshFriendChatLoopList();
		CheckCurrChatPlayerRed();
	}

	private void InitFriendChatDataList()
	{
		_friendChatDataList.Clear();
		_friendChatLengthList.Clear();
		_ = Singleton<ChatManager>.Get().LastChatPlayer;
	}

	private void RefreshFriendChatLoopList()
	{
		if (_friendChatLoopScrollList != null)
		{
			_friendChatLoopScrollList.Reset();
			_friendChatLoopScrollList.RefreshList(_friendChatDataList.Count, _friendChatLengthList, isLast: true);
		}
	}

	private void RefreshFriendChatItem(int _dataIndex, Transform trans)
	{
		if (_friendChatDataList.Count > _dataIndex)
		{
			UI_ChatItem uI_ChatItem = trans.gameObject.SafeAddComponent<UI_ChatItem>();
			ChatData chatData = _friendChatDataList.get_Item(_dataIndex);
			string userCode = chatData.userCode;
			if (userCode == _selfPlayerData.Code)
			{
				uI_ChatItem.RefreshSelfChatItem(chatData);
			}
			else if (userCode != null && userCode != string.Empty)
			{
				uI_ChatItem.RefreshFriendChatItem(chatData, Singleton<ChatManager>.Get().LastChatPlayer);
			}
		}
	}

	private void CallBack_GetNewFrienddChat(string _userCode, ChatData _chatData)
	{
		CallBack_SendFriendChat(_userCode, _chatData);
	}

	private void CallBack_SendFriendChat(string _userCode, ChatData _chatData)
	{
	}

	private void InitInputLabel()
	{
		uIInput.value = string.Empty;
		uIInput.defaultText = GLMisc.StringText("UI_ChatText4");
	}

	public void OnInputLabelValueChange()
	{
		if (string.IsNullOrEmpty(uIInput.value))
		{
			spriteSendBtn.color = CommonColor.C_929292;
		}
		else
		{
			spriteSendBtn.color = CommonColor.C_FF8560;
		}
	}

	private void SetNewChatBtnShow()
	{
		if (_currChatType == ChatType.World)
		{
			GLMisc.SetActive(trans_newChat, hasNewChat);
		}
		else
		{
			GLMisc.SetActive(trans_newChat, in_enable: false);
		}
	}

	public void CheckCurrChatPlayerRed()
	{
		_ = Singleton<ChatManager>.Get().LastChatPlayer;
	}

	public void CB_ClickWorldChatBtn()
	{
		dEffect_Toggle.SwitchTo(0, () =>
		{
			_currChatType = ChatType.World;
			ShowWorldChatPanel();
		});
	}

	public void CB_ClickFriendChatBtn()
	{
		dEffect_Toggle.SwitchTo(1, () =>
		{
			_currChatType = ChatType.Friend;
			if (Singleton<ChatManager>.Get().LastChatPlayer == null)
			{
				ShowFriendChatHistoryList();
			}
			else
			{
				ShowFriendChatPanel();
			}
		});
	}

	public void CB_ClickChangeBtn()
	{
		Singleton<ChatManager>.Get().LastChatPlayer = null;
		ShowFriendChatHistoryList();
	}

	public void CB_ClickCreateChatBtn()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_ChatFriendList });
	}

	public void CB_ClickSendChatBtn()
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
		switch (_currChatType)
		{
		case ChatType.World:
			Singleton<ChatManager>.Get().SendWorldChatMsg(value);
			break;
		}
		InitInputLabel();
	}

	public void CB_ClickFaceBtn()
	{
		CommonUI.ShowFloatText(GLMisc.StringText("UI_ChatText12"));
	}

	private int GetChatItemHeight(string str)
	{
		int num = 210;
		if (str != null)
		{
			int num2 = (int)Mathf.Ceil((float)GLMisc.GetStringWidthByFont(uilabel_chatContent.trueTypeFont, str, 30) / 536f);
			num += Mathf.Max(0, (num2 - 2) * 32);
		}
		return num;
	}

	protected override void setupDelegateCmd()
	{
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}
}
