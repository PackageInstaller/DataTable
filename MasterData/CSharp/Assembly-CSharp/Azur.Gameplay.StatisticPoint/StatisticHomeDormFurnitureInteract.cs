using Azur.Gameplay.Core;

namespace Azur.Gameplay.StatisticPoint;

public class StatisticHomeDormFurnitureInteract : IStatistic
{
	public int building_id;

	public string building_guid;

	public string dor_name;

	public int hero_id;

	public int furniture_id;

	public int act_type;

	public int act_point_id;

	public void SetVarData(VarList vars)
	{
		building_id = vars.GetInt(0);
		building_guid = vars.GetString(1);
		dor_name = vars.GetString(2);
		hero_id = vars.GetInt(3);
		furniture_id = vars.GetInt(4);
		act_type = vars.GetInt(5);
		act_point_id = vars.GetInt(6);
	}

	public void Clear()
	{
		building_id = 0;
		building_guid = null;
		dor_name = null;
		hero_id = 0;
		furniture_id = 0;
		act_type = 0;
		act_point_id = 0;
	}
}
