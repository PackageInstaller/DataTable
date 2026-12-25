using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class ChatNetHandlerWrapNormal : ChatNetHandlerWrapBase
{
	public override void RegisterEvents(Action<ChatChannelType, ChatInfo> p1, Action<ChatChannelType, string, int> p2)
	{
		GameStaticVar.playerContext.EventOnReceiveChatMsg += OnReceiveChatMsg;
		base.RegisterEvents(p1, p2);
	}

	public override void UnRegisterEvents()
	{
		GameStaticVar.playerContext.EventOnReceiveChatMsg -= OnReceiveChatMsg;
		base.UnRegisterEvents();
	}

	public override void SendChatMsg(ChatChannelType p1, ChatInfo p2, string p3 = "")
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
			TeamChatMessageNetTask(p2);
			break;
		}
	}

	public override IEnumerable<ChatInfo> GetLocalChatInfo(ChatChannelType p1)
	{
		switch (p1)
		{
		case ChatChannelType.Team:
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
		}
		return m_emptyList;
	}

	public override bool CheckChatInChannel(ChatChannelType p1, out int p2)
	{
		return GameStaticVar.gamePlayer._0024ZOD(p1, out p2);
	}

	public override bool CanChangeChannel(ChatChannelType p1, bool p2)
	{
		bool flag = true;
		switch (p1)
		{
		case ChatChannelType.Team:
			flag = GameStaticVar.gamePlayer._0024pzD() || BattleStaticVar.isTeamUpMode;
			if (!flag & p2)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ChatOfNoTeam);
			}
			break;
		case ChatChannelType.Guild:
			flag = GameStaticVar.gamePlayer._0024szD();
			if (!flag & p2)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ChatOfNoGuide);
			}
			break;
		}
		return flag;
	}

	public override bool IsVoiceEnable()
	{
		return true;
	}

	private void OnReceiveChatMsg(ChatChannelType p1, ChatInfo p2)
	{
		if (m_msgRecvCallBack != null)
		{
			m_msgRecvCallBack(p1, p2);
		}
	}
}
