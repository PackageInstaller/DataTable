using System;

namespace HttpProto;

[Serializable]
public class ProtoData_NewAbyss_Info
{
	public int current_rank;

	public int total_score;

	public int free_attempts;

	public ProtoData_NewAbyss_StageRecord[] stage_records;

	public int current_rank_leaderboard_rank;

	public int total_leaderboard_rank;

	public ProtoData_NewAbyss_RewardInfo[] reward_list;
}
