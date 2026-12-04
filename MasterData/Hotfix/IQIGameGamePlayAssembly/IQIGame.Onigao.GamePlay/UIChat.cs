using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay.Param;
using NetProtocol.Enum;
using NetProtocol.POD;
using UnityEngine;
using UnityEngine.UI;

namespace IQIGame.Onigao.GamePlay;

public class UIChat : UIBaseWindow
{
	protected class UIB_UIChat
	{
		public ExButton button_Close { get; protected set; }

		public ExLoopVerticalScrollRect privatePlayerList { get; protected set; }

		public ExToggle roomToggle { get; protected set; }

		public ExButton btnBubble { get; protected set; }

		public ExInputField chatInput { get; protected set; }

		public ExButton btnExpression { get; protected set; }

		public ExButton btnSend { get; protected set; }

		public GameObject chatRoom { get; protected set; }

		public GameObject expressionView { get; protected set; }

		public ExToggleGroup privateToggleGroup { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExButton>("button_Close", out var value);
			button_Close = value;
			__binding.TryGetVariableValue<ExLoopVerticalScrollRect>("privatePlayerList", out var value2);
			privatePlayerList = value2;
			__binding.TryGetVariableValue<ExToggle>("roomToggle", out var value3);
			roomToggle = value3;
			__binding.TryGetVariableValue<ExButton>("btnBubble", out var value4);
			btnBubble = value4;
			__binding.TryGetVariableValue<ExInputField>("chatInput", out var value5);
			chatInput = value5;
			__binding.TryGetVariableValue<ExButton>("btnExpression", out var value6);
			btnExpression = value6;
			__binding.TryGetVariableValue<ExButton>("btnSend", out var value7);
			btnSend = value7;
			__binding.TryGetVariableValue<GameObject>("chatRoom", out var value8);
			chatRoom = value8;
			__binding.TryGetVariableValue<GameObject>("expressionView", out var value9);
			expressionView = value9;
			__binding.TryGetVariableValue<ExToggleGroup>("privateToggleGroup", out var value10);
			privateToggleGroup = value10;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UIChat",
		parentPath = "UIChat/Chat",
		layer = EUILayer.Normal,
		blurType = UIBlurType.All,
		blurDownSampling = 4
	};

	private LoopScrollAdapter<UIN_ChatPrivatePlayerCell> _privatePlayerListAdapter;

	private IReadOnlyList<PrivateChatPlayerData> _privatePlayerList;

	private UIN_ChatRoom _chatRoom;

	private UIN_ExpressionView _expressionView;

	private long _currentChatPid = -1L;

	private bool _isRoomChat = true;

	private int _currentChatIndex = -1;

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UIChat ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIChat();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		isUpdate = true;
		_privatePlayerListAdapter = InitLoopScroll<UIN_ChatPrivatePlayerCell>(ui.privatePlayerList, OnPrivatePlayerCellChanged);
		_privatePlayerListAdapter.InitSelector(UnitSelectType.ByExToggle, OnPrivatePlayerCellSelected);
		_chatRoom = InitChildNode<UIN_ChatRoom>(ui.chatRoom, showFollowParent: true);
		_expressionView = InitChildNode<UIN_ExpressionView>(ui.expressionView);
	}

	protected override void OnShow(UIBaseData data)
	{
		if (data is UD_UIChat uD_UIChat && uD_UIChat.targetPid > 0)
		{
			_currentChatPid = uD_UIChat.targetPid;
			RefreshPlayerList();
			return;
		}
		long haveNewMessagePlayer = Singleton<ChatModule>.Instance.GetHaveNewMessagePlayer();
		if (haveNewMessagePlayer > 0)
		{
			_currentChatPid = haveNewMessagePlayer;
			RefreshPlayerList();
		}
		else
		{
			RefreshPlayerList();
			ui.roomToggle.isOn = true;
		}
	}

	protected override void OnHide()
	{
		ui.roomToggle.isOn = false;
		Singleton<ChatModule>.Instance.Save();
	}

	protected override UIBaseData OnGetLeaveData()
	{
		return null;
	}

	protected override void AddUGUIListener()
	{
		ui.button_Close.onClick.AddListener(OnClickCloseBtn);
		ui.btnSend.onClick.AddListener(OnClickSendBtn);
		ui.btnExpression.onClick.AddListener(OnClickExpressionBtn);
		ui.btnBubble.onClick.AddListener(OnClickBubbleBtn);
		ui.roomToggle.onValueChanged.AddListener(OnRoomSelected);
		ui.roomToggle.funcCheckIsCanClick = CheckRoomToggleCanClick;
	}

	protected override void AddMsgListeners()
	{
		uiMsgDispatcher.AddListener(MsgEventType.ChatPrivateListRefresh, RefreshPlayerList);
	}

	protected override void OnDispose()
	{
	}

	private void OnPrivatePlayerCellChanged(UIN_ChatPrivatePlayerCell cell, int index)
	{
		cell.ShowInfo(_privatePlayerList.get_Item(index));
	}

	private void OnPrivatePlayerCellSelected(int index, UIN_ChatPrivatePlayerCell item, bool isOn)
	{
		if (isOn)
		{
			ui.roomToggle.isOn = false;
			_currentChatIndex = index;
			_currentChatPid = _privatePlayerList.get_Item(index).player.pid;
			_isRoomChat = false;
			_chatRoom.ShowRoomInfo(_currentChatPid);
			Singleton<ChatModule>.Instance.PrivateChatNewMsgState(_currentChatPid, haveNewMsg: false, notify: false);
			item.SetRedDotActive(active: false);
		}
	}

	private async UniTaskVoid SendChatMessage(ChatType chatType, int emojiId = -1)
	{
		string text = ((chatType == ChatType.TEXT) ? ui.chatInput.text : emojiId.ToString());
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		if (_isRoomChat)
		{
			if (await Singleton<ChatModule>.Instance.SendWorldChatMessage(chatType, text))
			{
				ui.chatInput.text = string.Empty;
			}
			return;
		}
		CChatPOD cChatPOD = PODPool<CChatPOD>.Get();
		cChatPOD.channel = ChatChannel.PRIVATE;
		cChatPOD.content = text;
		cChatPOD.targetId = _currentChatPid;
		cChatPOD.type = chatType;
		if ((await ChatModule.NetCore.CS_sendChat(cChatPOD)).IsSuccess)
		{
			ui.chatInput.text = string.Empty;
		}
	}

	private void OnRoomSelected(bool isOn)
	{
		if (isOn)
		{
			ui.privateToggleGroup.SetAllTogglesOff();
			_currentChatPid = -1L;
			_isRoomChat = true;
			_currentChatIndex = -1;
			_chatRoom.ShowRoomInfo(_currentChatPid);
		}
	}

	private void RefreshPlayerList()
	{
		_privatePlayerList = Singleton<ChatModule>.Instance.GetPrivatePlayerList();
		if (_currentChatPid > 0)
		{
			for (int i = 0; i < _privatePlayerList.Count; i++)
			{
				if (_privatePlayerList.get_Item(i).player.pid == _currentChatPid)
				{
					_currentChatIndex = i;
					break;
				}
			}
		}
		if (_privatePlayerList.Count > 0)
		{
			int defaultSelect = Math.Min(_currentChatIndex, _privatePlayerList.Count - 1);
			_privatePlayerListAdapter.RefillCells(_privatePlayerList.Count, defaultSelect);
		}
		else
		{
			_privatePlayerListAdapter.RefillCells(0);
			ui.roomToggle.isOn = true;
		}
	}

	private void OnClickCloseBtn()
	{
		Close();
	}

	private void SendEmoji(int emojiId)
	{
		SendChatMessage(ChatType.EMOJI, emojiId).Forget();
		Singleton<ChatModule>.Instance.AddUsedChatEmoji(emojiId);
	}

	private void OnClickSendBtn()
	{
		SendChatMessage(ChatType.TEXT).Forget();
	}

	private void OnClickExpressionBtn()
	{
		_expressionView.Show(SendEmoji);
	}

	private void OnClickBubbleBtn()
	{
		OpenUI<UIChatBubble>();
	}

	private bool CheckRoomToggleCanClick(ExToggle toggle)
	{
		return !_isRoomChat;
	}
}
