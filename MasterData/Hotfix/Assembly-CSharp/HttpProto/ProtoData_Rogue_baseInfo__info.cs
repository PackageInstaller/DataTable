using System;

namespace HttpProto;

[Serializable]
public class ProtoData_Rogue_baseInfo__info
{
	public ProtoData_Rogue_baseInfo__infoTeam[] team;

	public ProtoData_Rogue_baseInfo__history[] history;

	public int[] talents;

	public int talentPoint;

	public long termRefreshTime;

	public long termRefreshTimeNext;
}
