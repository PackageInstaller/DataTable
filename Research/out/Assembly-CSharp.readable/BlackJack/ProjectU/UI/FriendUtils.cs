using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public static class FriendUtils
{
	public static string GetServerNameByUserId(string p1)
	{
		List<LoginUIServerInfo.ServerInfo> serverList = LoginUITask.ServerList;
		_ = GameManager.Instance.PlayerContext;
		int bornChannelIdFromUserId = CommonUtility.GetBornChannelIdFromUserId(p1);
		foreach (LoginUIServerInfo.ServerInfo item in serverList)
		{
			if (item.m_bornChannelId == bornChannelIdFromUserId)
			{
				return item.m_serverName;
			}
		}
		return string.Empty;
	}
}
