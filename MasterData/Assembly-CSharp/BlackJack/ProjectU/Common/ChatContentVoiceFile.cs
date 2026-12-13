using System;

namespace BlackJack.ProjectU.Common;

[Serializable]
public class ChatContentVoiceFile : ChatInfo
{
	public string m_text;

	public string m_fileUrl;

	public int m_duration;
}
