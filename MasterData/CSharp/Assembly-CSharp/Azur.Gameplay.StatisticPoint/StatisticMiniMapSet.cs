using Azur.Gameplay.Core;

namespace Azur.Gameplay.StatisticPoint;

public class StatisticMiniMapSet : IStatistic
{
	public int mini_map_type;

	public string custom_data;

	public void SetVarData(VarList vars)
	{
		mini_map_type = vars.GetInt(0);
		custom_data = vars.GetString(1);
	}

	public void Clear()
	{
		mini_map_type = 0;
		custom_data = null;
	}
}
