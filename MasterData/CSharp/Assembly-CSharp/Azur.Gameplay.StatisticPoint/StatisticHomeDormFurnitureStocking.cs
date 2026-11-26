using Azur.Gameplay.Core;

namespace Azur.Gameplay.StatisticPoint;

public class StatisticHomeDormFurnitureStocking : IStatistic
{
	public int building_id;

	public string building_guid;

	public string dor_name;

	public int hero_id;

	public int furniture_id;

	public int leg;

	public int sock_ratio_before;

	public int sock_ratio_after;

	public void SetVarData(VarList vars)
	{
		building_id = vars.GetInt(0);
		building_guid = vars.GetString(1);
		dor_name = vars.GetString(2);
		hero_id = vars.GetInt(3);
		furniture_id = vars.GetInt(4);
		leg = vars.GetInt(5);
		sock_ratio_before = vars.GetInt(6);
		sock_ratio_after = vars.GetInt(7);
	}

	public void Clear()
	{
		building_id = 0;
		building_guid = null;
		dor_name = null;
		hero_id = 0;
		furniture_id = 0;
		leg = 0;
		sock_ratio_before = 0;
		sock_ratio_after = 0;
	}
}
