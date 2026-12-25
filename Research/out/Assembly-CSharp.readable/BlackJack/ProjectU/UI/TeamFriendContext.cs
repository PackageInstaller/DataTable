using System;

namespace BlackJack.ProjectU.UI;

public struct TeamFriendContext
{
	public ETeamInviteType inviteType;

	public string playerId;

	public string playerName;

	public int level;

	public long headIconId;

	public bool isOnLine;

	public DateTime logoutTime;

	public int rank;

	public int seasonId;

	public bool isHeadFrameSet;
}
