using System;

namespace HttpProto;

[Serializable]
public class ProtoData_Activity_TaskScore
{
	public int activity_id;

	public int daily_score;

	public int[] daily_rewards;
}
