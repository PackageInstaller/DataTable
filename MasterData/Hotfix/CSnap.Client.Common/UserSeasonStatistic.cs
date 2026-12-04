using Google.Protobuf.Collections;
using ProtoObject;

public struct UserSeasonStatistic
{
	public uint userId;

	public int seasonId;

	public int lobbyModeId;

	public SeasonStatisticsInfo seasonStatisticsInfo;

	public MapField<int, SeasonStatisticsInfo> mapRoleSeasonInfo;
}
