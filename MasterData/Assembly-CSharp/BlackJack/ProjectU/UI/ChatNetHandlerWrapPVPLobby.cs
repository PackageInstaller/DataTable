using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class ChatNetHandlerWrapPVPLobby : ChatNetHandlerWrapBase
{
	private bool m_isInBattle;

	public ChatNetHandlerWrapPVPLobby(bool _1)
	{
		m_isInBattle = _1;
	}

	public override void RegisterEvents(Action<ChatChannelType, ChatInfo> _1, Action<ChatChannelType, string, int> _1)
	{
		GameStaticVar.playerContext.EventOnReceiveChatMsg += OnReceiveChatMsg;
		GameStaticVar.playerContext.EventOnPVPLobbyChatNtf += OnReceivePVPLobbyMsg;
		base.RegisterEvents(_1, _1);
	}

	public override void UnRegisterEvents()
	{
		GameStaticVar.playerContext.EventOnReceiveChatMsg -= OnReceiveChatMsg;
		GameStaticVar.playerContext.EventOnPVPLobbyChatNtf -= OnReceivePVPLobbyMsg;
		base.UnRegisterEvents();
	}

	public override void SendChatMsg(ChatChannelType _1, ChatInfo _1, string _1 = "")
	{
		if (m_isInBattle || _1 == ChatChannelType.Team)
		{
			switch (_1)
			{
			case ChatChannelType.World:
				WorldChatMessageNetTask(_1);
				break;
			case ChatChannelType.Wisper:
				WisperChatMessageNetTask(_1, _1);
				break;
			case ChatChannelType.Guild:
				GuideChatMessageNetTask(_1);
				break;
			case ChatChannelType.Team:
				PVPLobbyChatMessageNetTask(_1);
				break;
			}
		}
	}

	public override IEnumerable<ChatInfo> GetLocalChatInfo(ChatChannelType _1)
	{
		switch (_1)
		{
		case ChatChannelType.Guild:
		case ChatChannelType.World:
		case ChatChannelType.System:
		case ChatChannelType.Recruit:
			return GameStaticVar.gamePlayer._0024Cqd(_1);
		case ChatChannelType.Wisper:
		{
			UserSummary userSummary = GameStaticVar.gamePlayer._0024eqd();
			if (userSummary != null)
			{
				return GameStaticVar.gamePlayer._0024Cqd(ChatChannelType.Wisper, userSummary.UserId);
			}
			break;
		}
		case ChatChannelType.Team:
			return GameStaticVar.gamePlayer._0024rud(PVPLobbyRoomUtil.GetRoomId());
		}
		return m_emptyList;
	}

	public override bool CheckChatInChannel(ChatChannelType _1, out int _1)
	{
		if (_1 == ChatChannelType.Team)
		{
			_1 = 0;
			return true;
		}
		return GameStaticVar.gamePlayer._0024HID(_1, out _1);
	}

	public override bool CanChangeChannel(ChatChannelType _1, bool _1)
	{
		bool flag = true;
		if (_1 == ChatChannelType.Guild)
		{
			flag = GameStaticVar.gamePlayer._0024YSD();
			if (!flag & _1)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ChatOfNoGuide);
			}
		}
		return flag;
	}

	public override bool IsVoiceEnable()
	{
		return false;
	}

	private void PVPLobbyChatMessageNetTask(ChatInfo _1)
	{
		SendPVPLobbyChatReqNetTask sendPVPLobbyChatReqNetTask = new SendPVPLobbyChatReqNetTask(_1);
		sendPVPLobbyChatReqNetTask.EventOnStop += (Task task) =>
		{
			if (!(task is SendPVPLobbyChatReqNetTask sendPVPLobbyChatReqNetTask2))
			{
				Debug.LogError("TeamChatMessageSendNetTask == null");
			}
			else
			{
				if (sendPVPLobbyChatReqNetTask2.IsNetworkError)
				{
					TipWindowUITask.ShowTipWindow(sendPVPLobbyChatReqNetTask2.Result, TipWindowUITask.TipType.Normal);
				}
				if (m_msgSendCb != null)
				{
					m_msgSendCb(ChatChannelType.Team, string.Empty, sendPVPLobbyChatReqNetTask2.Result);
				}
			}
		};
		sendPVPLobbyChatReqNetTask.Start();
	}

	private void OnReceiveChatMsg(ChatChannelType _1, ChatInfo _1)
	{
		if (m_isInBattle && _1 != ChatChannelType.Team && m_msgRecvCallBack != null)
		{
			m_msgRecvCallBack(_1, _1);
		}
	}

	private void OnReceivePVPLobbyMsg(int _1, string _1, ChatInfo _1)
	{
		if (m_msgRecvCallBack != null)
		{
			m_msgRecvCallBack(ChatChannelType.Team, _1);
		}
	}
}
