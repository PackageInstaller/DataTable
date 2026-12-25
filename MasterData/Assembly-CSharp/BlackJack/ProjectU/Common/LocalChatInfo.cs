using System;

namespace BlackJack.ProjectU.Common;

[Serializable]
public class LocalChatInfo
{
	public ChatSrcType m_srcType;

	public ChatContentType m_contentType;

	public LocalUserSummary m_playerInfo;

	public DateTime m_sendTime = DateTime.MinValue;

	public bool m_isRead;

	public string m_text;

	public string m_fileUrl;

	public int m_duration;

	public static LocalChatInfo _0024phb(ChatInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		LocalChatInfo localChatInfo = new LocalChatInfo
		{
			m_srcType = p1.m_srcType,
			m_contentType = p1.m_contentType,
			m_playerInfo = LocalUserSummary._0024ohb(p1.m_playerInfo),
			m_sendTime = p1.m_sendTime,
			m_isRead = p1.m_isRead
		};
		if (p1.m_contentType == ChatContentType.Text)
		{
			localChatInfo.m_text = ((ChatContentText)p1).m_text;
		}
		else if (p1.m_contentType == ChatContentType.VoiceFile)
		{
			localChatInfo.m_text = ((ChatContentVoiceFile)p1).m_text;
			localChatInfo.m_fileUrl = ((ChatContentVoiceFile)p1).m_fileUrl;
			localChatInfo.m_duration = ((ChatContentVoiceFile)p1).m_duration;
		}
		return localChatInfo;
	}

	public static ChatInfo _0024Phb(LocalChatInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		if (p1.m_contentType == ChatContentType.Text)
		{
			return new ChatContentText
			{
				m_srcType = p1.m_srcType,
				m_contentType = p1.m_contentType,
				m_playerInfo = LocalUserSummary._0024Ohb(p1.m_playerInfo),
				m_sendTime = p1.m_sendTime,
				m_isRead = p1.m_isRead,
				m_text = (string.IsNullOrEmpty(p1.m_text) ? "" : p1.m_text)
			};
		}
		if (p1.m_contentType == ChatContentType.VoiceFile)
		{
			return new ChatContentVoiceFile
			{
				m_srcType = p1.m_srcType,
				m_contentType = p1.m_contentType,
				m_playerInfo = LocalUserSummary._0024Ohb(p1.m_playerInfo),
				m_sendTime = p1.m_sendTime,
				m_isRead = p1.m_isRead,
				m_text = (string.IsNullOrEmpty(p1.m_text) ? "" : p1.m_text),
				m_fileUrl = p1.m_fileUrl,
				m_duration = p1.m_duration
			};
		}
		return null;
	}
}
