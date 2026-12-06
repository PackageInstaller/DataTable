using System;

namespace HttpProto;

[Serializable]
public class ProtoData_NewAbyss_RankLeaderboard
{
	public ProtoData_Abyss_groupPlayerInfo[] list;

	public int self_rank;
}
