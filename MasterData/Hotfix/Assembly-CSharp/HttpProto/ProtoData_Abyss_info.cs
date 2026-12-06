using System;

namespace HttpProto;

[Serializable]
public class ProtoData_Abyss_info
{
	public int current_rank;

	public int total_score;

	public int free_attempts;

	public ProtoData_NewAbyss_RewardInfo[] rewardList;

	public ProtoData_Abyss_season current => new ProtoData_Abyss_season
	{
		rank = current_rank,
		score = total_score,
		level = 1,
		isStart = 1
	};

	public int times => free_attempts;

	public int isOpen => 1;
}
