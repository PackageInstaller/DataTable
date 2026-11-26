using Azur.Gameplay.Core;

namespace Azur.Gameplay.StatisticPoint;

public class StatisticActivityQuickUnlcok : IStatistic
{
	public int activity_id;

	public string custom_data;

	public void SetVarData(VarList vars)
	{
		activity_id = vars.GetInt(0);
		custom_data = vars.GetString(1);
	}

	public void Clear()
	{
		activity_id = 0;
		custom_data = null;
	}
}
