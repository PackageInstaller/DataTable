using System;

namespace BlackJack.ProjectU.Common;

[Serializable]
public class ChatInfo
{
	public ChatSrcType m_srcType;

	public ChatContentType m_contentType;

	public UserSummary m_playerInfo;

	public DateTime m_sendTime = DateTime.MinValue;

	public bool m_isRead;
}
