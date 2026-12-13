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

	public static LocalChatInfo _0024jGb(ChatInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		LocalChatInfo localChatInfo = new LocalChatInfo
		{
			m_srcType = _1.m_srcType,
			m_contentType = _1.m_contentType,
			m_playerInfo = LocalUserSummary._0024iGb(_1.m_playerInfo),
			m_sendTime = _1.m_sendTime,
			m_isRead = _1.m_isRead
		};
		if (_1.m_contentType == ChatContentType.Text)
		{
			localChatInfo.m_text = ((ChatContentText)_1).m_text;
		}
		else if (_1.m_contentType == ChatContentType.VoiceFile)
		{
			localChatInfo.m_text = ((ChatContentVoiceFile)_1).m_text;
			localChatInfo.m_fileUrl = ((ChatContentVoiceFile)_1).m_fileUrl;
			localChatInfo.m_duration = ((ChatContentVoiceFile)_1).m_duration;
		}
		return localChatInfo;
	}

	public static ChatInfo _0024JGb(LocalChatInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		if (_1.m_contentType == ChatContentType.Text)
		{
			return new ChatContentText
			{
				m_srcType = _1.m_srcType,
				m_contentType = _1.m_contentType,
				m_playerInfo = LocalUserSummary._0024IGb(_1.m_playerInfo),
				m_sendTime = _1.m_sendTime,
				m_isRead = _1.m_isRead,
				m_text = (string.IsNullOrEmpty(_1.m_text) ? "" : _1.m_text)
			};
		}
		if (_1.m_contentType == ChatContentType.VoiceFile)
		{
			return new ChatContentVoiceFile
			{
				m_srcType = _1.m_srcType,
				m_contentType = _1.m_contentType,
				m_playerInfo = LocalUserSummary._0024IGb(_1.m_playerInfo),
				m_sendTime = _1.m_sendTime,
				m_isRead = _1.m_isRead,
				m_text = (string.IsNullOrEmpty(_1.m_text) ? "" : _1.m_text),
				m_fileUrl = _1.m_fileUrl,
				m_duration = _1.m_duration
			};
		}
		return null;
	}
}
