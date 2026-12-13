using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

[Serializable]
public class ChatSaveData
{
	public string m_userId;

	public List<UserSummary> m_recentWisperPlayers = new List<UserSummary>();

	public Dictionary<string, List<ChatInfo>> m_wisperChatDataDict = new Dictionary<string, List<ChatInfo>>();
}
