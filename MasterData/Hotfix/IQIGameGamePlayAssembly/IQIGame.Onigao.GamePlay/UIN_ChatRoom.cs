using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.Client;
using NetProtocol.POD;
using UnityEngine;
using UnityEngine.UI;

namespace IQIGame.Onigao.GamePlay;

public class UIN_ChatRoom : UIBaseNode
{
	protected class UIB_UIN_ChatRoom
	{
		public ExText roomInfo { get; protected set; }

		public ExInputField roomNumInput { get; protected set; }

		public ExButton changeRoomBtn { get; protected set; }

		public ExText textPrivate { get; protected set; }

		public GameObject empty { get; protected set; }

		public ExLoopVerticalScrollRect chatList { get; protected set; }

		public ExText newChatCount { get; protected set; }

		public ExButton btnClosePrivate { get; protected set; }

		public ExButton newChat { get; protected set; }

		public RectTransform chatListRect { get; protected set; }

		public GameObject roomTitle { get; protected set; }

		public GameObject privateTitle { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExText>("roomInfo", out var value);
			roomInfo = value;
			__binding.TryGetVariableValue<ExInputField>("roomNumInput", out var value2);
			roomNumInput = value2;
			__binding.TryGetVariableValue<ExButton>("changeRoomBtn", out var value3);
			changeRoomBtn = value3;
			__binding.TryGetVariableValue<ExText>("textPrivate", out var value4);
			textPrivate = value4;
			__binding.TryGetVariableValue<GameObject>("empty", out var value5);
			empty = value5;
			__binding.TryGetVariableValue<ExLoopVerticalScrollRect>("chatList", out var value6);
			chatList = value6;
			__binding.TryGetVariableValue<ExText>("newChatCount", out var value7);
			newChatCount = value7;
			__binding.TryGetVariableValue<ExButton>("btnClosePrivate", out var value8);
			btnClosePrivate = value8;
			__binding.TryGetVariableValue<ExButton>("newChat", out var value9);
			newChat = value9;
			__binding.TryGetVariableValue<RectTransform>("chatListRect", out var value10);
			chatListRect = value10;
			__binding.TryGetVariableValue<GameObject>("roomTitle", out var value11);
			roomTitle = value11;
			__binding.TryGetVariableValue<GameObject>("privateTitle", out var value12);
			privateTitle = value12;
		}
	}

	private bool _beRoomChat;

	private long _targetId;

	private LoopScrollAdapter<UIN_ChatCell> _chatList;

	private IReadOnlyList<SChatPOD> _chatDataList;

	private int _newCount;

	private UIN_ChatCell _lastActiveCell;

	protected UIB_UIN_ChatRoom ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_ChatRoom();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_chatList = InitLoopScroll<UIN_ChatCell>(ui.chatList, OnChatCellChanged);
		_chatList.InitUnitUpdate();
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void AddUGUIListener()
	{
		ui.changeRoomBtn.onClick.AddListener(OnClickChangeRoom);
		ui.btnClosePrivate.onClick.AddListener(OnClickClosePrivate);
		ui.newChat.onClick.AddListener(OnClickNewChat);
		ui.roomNumInput.onValidateInput = ValidateRoomNumber;
	}

	protected override void AddMsgListeners()
	{
		uiMsgDispatcher.AddListener(MsgEventType.ChatRoomCountRefresh, RoomOnlineCountChange);
		uiMsgDispatcher.AddListener(MsgEventType.ChatRoomMsgRefresh, RoomChatRefresh);
		uiMsgDispatcher.AddListener<long>(MsgEventType.ChatPrivateMsgRefresh, PrivateListRefresh);
	}

	protected override void OnDispose()
	{
		ui.roomNumInput.onValidateInput = null;
	}

	public void ShowRoomInfo(long pid)
	{
		_beRoomChat = pid == -1;
		bool justRefresh = _targetId != pid;
		_targetId = pid;
		RefreshList(justRefresh);
		ShowTitle();
	}

	private void ShowTitle()
	{
		ui.privateTitle.SetActive(!_beRoomChat);
		ui.roomTitle.SetActive(_beRoomChat);
		if (!_beRoomChat)
		{
			PlayerSimplePOD privatePlayerInfo = Singleton<ChatModule>.Instance.GetPrivatePlayerInfo(_targetId);
			if (privatePlayerInfo != null)
			{
				ui.textPrivate.text = "私聊" + privatePlayerInfo.playerName;
			}
			else
			{
				ui.textPrivate.text = "私聊";
			}
		}
		else
		{
			ChatRoomPOD chatRoom = Singleton<ChatModule>.Instance.GetChatRoom();
			ui.roomInfo.text = APIUIChat.GetRoomInfo(chatRoom.roomNumber, chatRoom.onlineCount);
		}
	}

	private static char ValidateRoomNumber(string text, int charIndex, char addedChar)
	{
		if (addedChar < '0' || addedChar > '9')
		{
			return '\0';
		}
		return addedChar;
	}

	private void OnClickChangeRoom()
	{
		ChangeRoom().Forget();
	}

	private void OnClickClosePrivate()
	{
		Singleton<ChatModule>.Instance.RemovePrivateShowPlayer(_targetId);
	}

	private void OnClickNewChat()
	{
		ui.newChat.SetActive(isActive: false);
		_newCount = 0;
		RefreshListNow(scrollToEnd: true);
	}

	private async UniTaskVoid ChangeRoom()
	{
		string text = ui.roomNumInput.text;
		CNetCentralChat.SwitchRoomResultData switchRoomResultData = await ChatModule.NetCore.CS_switchRoom((!string.IsNullOrEmpty(text)) ? int.Parse(text) : 0);
		if (switchRoomResultData.IsSuccess)
		{
			Singleton<ChatModule>.Instance.UpdateChatRoomInfo(switchRoomResultData.chatRoom);
			_chatDataList = Singleton<ChatModule>.Instance.GetChatDataList(_targetId);
			ShowTitle();
			RefreshListNow();
		}
	}

	private void OnChatCellChanged(UIN_ChatCell cell, int index)
	{
		if (_chatDataList == null || _chatDataList.Count <= index)
		{
			return;
		}
		bool flag = index == _chatDataList.Count - 1;
		cell.ShowChat(_chatDataList.get_Item(index), flag);
		if (flag)
		{
			_lastActiveCell = cell;
		}
		if (_newCount > 0 && index == _chatDataList.Count - _newCount)
		{
			_newCount--;
			if (_newCount > 0)
			{
				ui.newChatCount.text = APIUIChat.GetUnreadString(_newCount);
			}
			else
			{
				ui.newChat.SetActive(isActive: false);
			}
		}
	}

	private void RoomOnlineCountChange()
	{
		if (_beRoomChat)
		{
			ChatRoomPOD chatRoom = Singleton<ChatModule>.Instance.GetChatRoom();
			ui.roomInfo.text = APIUIChat.GetRoomInfo(chatRoom.roomNumber, chatRoom.onlineCount);
		}
	}

	private void RoomChatRefresh()
	{
		if (_beRoomChat)
		{
			_newCount++;
			RefreshList();
		}
	}

	private void PrivateListRefresh(long pid)
	{
		if (!_beRoomChat && _targetId == pid)
		{
			_newCount++;
			RefreshList();
		}
	}

	private bool CheckEndItem()
	{
		if (_chatDataList == null || _chatDataList.Count <= 1)
		{
			return true;
		}
		if (_lastActiveCell == null || _lastActiveCell.activeTransform == null || !_lastActiveCell.isLast)
		{
			return false;
		}
		Vector3[] array = new Vector3[4];
		_lastActiveCell.activeTransform.GetWorldCorners(array);
		return ui.chatListRect.InverseTransformPoint(array[1]).y - ui.chatListRect.rect.min.y >= 0.1f;
	}

	private void RefreshList(bool justRefresh = false)
	{
		if (justRefresh || CheckEndItem())
		{
			_newCount = 0;
			ui.newChat.SetActive(isActive: false);
			_chatDataList = Singleton<ChatModule>.Instance.GetChatDataList(_targetId);
			_chatList.SetTotalCount(_chatDataList.Count);
			RefreshListNow();
		}
		else
		{
			_chatList.SetTotalCount(_chatDataList.Count);
			ui.newChat.SetActive(isActive: true);
			ui.newChatCount.text = APIUIChat.GetUnreadString(_newCount);
		}
	}

	private void RefreshListNow(bool scrollToEnd = false)
	{
		if (_chatDataList != null && _chatDataList.Count > 0)
		{
			_chatList.SetActive(isActive: true);
			if (scrollToEnd)
			{
				_chatList.ScrollToCellWithinTime(_chatDataList.Count - 1, 1f);
			}
			else
			{
				_chatList.RefillCellsToIndex(_chatDataList.Count, _chatDataList.Count - 1);
			}
			ui.empty.SetActive(value: false);
		}
		else
		{
			ui.empty.SetActive(value: true);
			_chatList.SetActive(isActive: false);
		}
	}
}
