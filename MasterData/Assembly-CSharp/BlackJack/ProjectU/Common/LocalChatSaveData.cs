using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

[Serializable]
public class LocalChatSaveData
{
	public string m_userId;

	public List<LocalUserSummary> m_recentWisperPlayers = new List<LocalUserSummary>();

	public Dictionary<string, List<LocalChatInfo>> m_wisperChatDataDict = new Dictionary<string, List<LocalChatInfo>>();

	public static LocalChatSaveData _0024gGb(ChatSaveData _1)
	{
		if (_1 == null)
		{
			return null;
		}
		LocalChatSaveData localChatSaveData = new LocalChatSaveData();
		_1.m_recentWisperPlayers.ForEach((UserSummary userSummary) =>
		{
			localChatSaveData.m_recentWisperPlayers.Add(LocalUserSummary._0024iGb(userSummary));
		});
		foreach (KeyValuePair<string, List<ChatInfo>> item in _1.m_wisperChatDataDict)
		{
			localChatSaveData.m_wisperChatDataDict.set_Item(item.Key, new List<LocalChatInfo>());
			foreach (ChatInfo item2 in item.Value)
			{
				LocalChatInfo localChatInfo = LocalChatInfo._0024jGb(item2);
				if (localChatInfo != null)
				{
					localChatSaveData.m_wisperChatDataDict.get_Item(item.Key).Add(localChatInfo);
				}
			}
		}
		localChatSaveData.m_userId = _1.m_userId;
		return localChatSaveData;
	}

	public static ChatSaveData _0024GGb(LocalChatSaveData _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ChatSaveData chatSaveData = new ChatSaveData();
		_1.m_recentWisperPlayers.ForEach((LocalUserSummary localUserSummary) =>
		{
			chatSaveData.m_recentWisperPlayers.Add(LocalUserSummary._0024IGb(localUserSummary));
		});
		foreach (KeyValuePair<string, List<LocalChatInfo>> item in _1.m_wisperChatDataDict)
		{
			chatSaveData.m_wisperChatDataDict.set_Item(item.Key, new List<ChatInfo>());
			foreach (LocalChatInfo item2 in item.Value)
			{
				ChatInfo chatInfo = LocalChatInfo._0024JGb(item2);
				if (chatInfo != null)
				{
					chatSaveData.m_wisperChatDataDict.get_Item(item.Key).Add(chatInfo);
				}
			}
		}
		chatSaveData.m_userId = _1.m_userId;
		return chatSaveData;
	}
}
