using System;

namespace BlackJack.ProjectU.Common;

public static class ChatContentFactory
{
	public static ChatInfo _0024FGb(ChatContentType _1, ChatSrcType _1, UserSummary _1, DateTime _1)
	{
		ChatInfo chatInfo = null;
		switch (_1)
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
			chatInfo.m_contentType = _1;
			chatInfo.m_srcType = _1;
			chatInfo.m_sendTime = _1;
			if (_1 != null)
			{
				chatInfo.m_playerInfo = _1._0024Rib();
			}
		}
		return chatInfo;
	}
}
