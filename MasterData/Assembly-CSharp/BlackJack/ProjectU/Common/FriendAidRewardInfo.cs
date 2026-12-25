using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class FriendAidRewardInfo
{
	public int Reputation;

	public string FriendUserId;

	public string FriendUserName;

	public bool IsFriend;

	public int CharId;

	public int CharLevel;

	public long HeadIcon;

	public object _0024Ajb()
	{
		return new Dictionary<string, string>
		{
			["friendid"] = FriendUserId,
			["heroid"] = CharId.ToString()
		};
	}
}
