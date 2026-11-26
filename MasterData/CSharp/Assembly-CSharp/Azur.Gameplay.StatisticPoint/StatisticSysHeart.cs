using Azur.Gameplay.Core;

namespace Azur.Gameplay.StatisticPoint;

public class StatisticSysHeart : IStatistic
{
	public string sys_list;

	public int map_id;

	public string custom_data;

	public void SetVarData(VarList vars)
	{
		sys_list = vars.GetString(0);
		map_id = vars.GetInt(1);
		custom_data = vars.GetString(2);
	}

	public void Clear()
	{
		sys_list = null;
		custom_data = null;
		map_id = 0;
	}
}
