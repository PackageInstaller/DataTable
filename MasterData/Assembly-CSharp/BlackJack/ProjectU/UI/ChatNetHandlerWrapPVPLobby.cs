using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class ChatNetHandlerWrapPVPLobby : ChatNetHandlerWrapBase
{
	private bool m_isInBattle;

	public ChatNetHandlerWrapPVPLobby(bool p1)
	{
		m_isInBattle = p1;
	}

	public override void RegisterEvents(Action<ChatChannelType, ChatInfo> p1, Action<ChatChannelType, string, int> p2)
	{
		GameStaticVar.playerContext.EventOnReceiveChatMsg += OnReceiveChatMsg;
		GameStaticVar.playerContext.EventOnPVPLobbyChatNtf += OnReceivePVPLobbyMsg;
		base.RegisterEvents(p1, p2);
	}

	public override void UnRegisterEvents()
	{
		GameStaticVar.playerContext.EventOnReceiveChatMsg -= OnReceiveChatMsg;
		GameStaticVar.playerContext.EventOnPVPLobbyChatNtf -= OnReceivePVPLobbyMsg;
		base.UnRegisterEvents();
	}

	public override void SendChatMsg(ChatChannelType p1, ChatInfo p2, string p3 = "")
	{
		if (m_isInBattle || p1 == ChatChannelType.Team)
		{
			switch (p1)
			{
			case ChatChannelType.World:
				WorldChatMessageNetTask(p2);
				break;
			case ChatChannelType.Wisper:
				WisperChatMessageNetTask(p3, p2);
				break;
			case ChatChannelType.Guild:
				GuideChatMessageNetTask(p2);
				break;
			case ChatChannelType.Team:
				PVPLobbyChatMessageNetTask(p2);
				break;
			}
		}
	}

	public override IEnumerable<ChatInfo> GetLocalChatInfo(ChatChannelType p1)
	{
		switch (p1)
		{
		case ChatChannelType.Guild:
		case ChatChannelType.World:
		case ChatChannelType.System:
		case ChatChannelType.Recruit:
			return GameStaticVar.gamePlayer._0024IVd(p1);
		case ChatChannelType.Wisper:
		{
			UserSummary userSummary = GameStaticVar.gamePlayer._0024kVd();
			if (userSummary != null)
			{
				return GameStaticVar.gamePlayer._0024IVd(ChatChannelType.Wisper, userSummary.UserId);
			}
			break;
		}
		case ChatChannelType.Team:
			return GameStaticVar.gamePlayer._0024daD(PVPLobbyRoomUtil.GetRoomId());
		}
		return m_emptyList;
	}

	public override bool CheckChatInChannel(ChatChannelType p1, out int p2)
	{
		if (p1 == ChatChannelType.Team)
		{
			p2 = 0;
			return true;
		}
		return GameStaticVar.gamePlayer._0024ZOD(p1, out p2);
	}

	public override bool CanChangeChannel(ChatChannelType p1, bool p2)
	{
		bool flag = true;
		if (p1 == ChatChannelType.Guild)
		{
			flag = GameStaticVar.gamePlayer._0024szD();
			if (!flag & p2)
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

	private void PVPLobbyChatMessageNetTask(ChatInfo p1)
	{
		SendPVPLobbyChatReqNetTask sendPVPLobbyChatReqNetTask = new SendPVPLobbyChatReqNetTask(p1);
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

	private void OnReceiveChatMsg(ChatChannelType p1, ChatInfo p2)
	{
		if (m_isInBattle && p1 != ChatChannelType.Team && m_msgRecvCallBack != null)
		{
			m_msgRecvCallBack(p1, p2);
		}
	}

	private void OnReceivePVPLobbyMsg(int p1, string p2, ChatInfo p3)
	{
		if (m_msgRecvCallBack != null)
		{
			m_msgRecvCallBack(ChatChannelType.Team, p3);
		}
	}
}
