using System.Collections.Generic;
using ProtoObject;

namespace Model;

public struct RecruitTeamData
{
	public ulong TeamId;

	public int RoomType;

	public Dictionary<int, int> LimitType;

	public int Dan;

	public int InvalidReason;

	public List<UserMatchBattleViewInfo> PlayerList;
}
