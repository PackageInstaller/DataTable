using System;

namespace HttpProto;

[Serializable]
public class ProtoData_NewAbyss_EndResult
{
	public int current_rank;

	public int total_score;

	public int free_attempts;

	public bool rank_unlocked;

	public int new_rank;

	public ProtoData_NewAbyss_StageRecord[] stage_records;
}
