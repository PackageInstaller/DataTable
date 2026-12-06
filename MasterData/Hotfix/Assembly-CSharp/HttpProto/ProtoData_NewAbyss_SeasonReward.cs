using System;

namespace HttpProto;

[Serializable]
public class ProtoData_NewAbyss_SeasonReward
{
	public bool success;

	public int season_id;

	public int old_rank;

	public int new_rank;

	public ProtoData_Item[] rewards;

	public int last_total_score;

	public string error;
}
