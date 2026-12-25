using System;

namespace BlackJack.ProjectU.Common;

public static class ChatContentFactory
{
	public static ChatInfo _0024Lhb(ChatContentType p1, ChatSrcType p2, UserSummary p3, DateTime p4)
	{
		ChatInfo chatInfo = null;
		switch (p1)
		{
		case ChatContentType.Text:
			chatInfo = new ChatContentText();
			break;
		case ChatContentType.GuildDelegateMission:
			chatInfo = new ChatContentGuildDelegateMission();
			break;
		case ChatContentType.SharedArenaReport:
			chatInfo = new ChatContentArenaSharedReport();
			break;
		case ChatContentType.GuildHelpDelegateMission:
			chatInfo = new ChatContentGuildHelpDelegateMission();
			break;
		case ChatContentType.GuildRecruit:
			chatInfo = new ChatContentGuildRecruit();
			break;
		case ChatContentType.SharedBattleReportCommon:
			chatInfo = new ChatContentSharedBattleReportCommon();
			break;
		}
		if (chatInfo != null)
		{
			chatInfo.m_contentType = p1;
			chatInfo.m_srcType = p2;
			chatInfo.m_sendTime = p4;
			if (p3 != null)
			{
				chatInfo.m_playerInfo = p3._0024XIb();
			}
		}
		return chatInfo;
	}
}
