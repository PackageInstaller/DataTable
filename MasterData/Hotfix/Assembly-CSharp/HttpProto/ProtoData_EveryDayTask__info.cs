using System;

namespace HttpProto;

[Serializable]
public class ProtoData_EveryDayTask__info
{
	public int[] daily_rewards;

	public int[] weekly_rewards;

	public int daily_score;

	public int weekly_score;

	public int[] _daily_rewards => daily_rewards ?? new int[0];

	public int[] _target_rewards => weekly_rewards ?? new int[0];
}
