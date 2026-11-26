using Azur.Gameplay.Core;

namespace Azur.Gameplay.StatisticPoint;

public class StatisticXiaoyuSession : IStatistic
{
	public int activity_id;

	public string xiaoyu_uuid;

	public int act_type;

	public long start_timestamp;

	public string custom_data;

	public void SetVarData(VarList vars)
	{
		activity_id = vars.GetInt(0);
		xiaoyu_uuid = vars.GetString(1);
		act_type = vars.GetInt(2);
		start_timestamp = vars.GetLong(3);
		custom_data = vars.GetString(4);
	}

	public void Clear()
	{
		activity_id = 0;
		xiaoyu_uuid = null;
		act_type = 0;
		start_timestamp = 0L;
		custom_data = null;
	}
}
