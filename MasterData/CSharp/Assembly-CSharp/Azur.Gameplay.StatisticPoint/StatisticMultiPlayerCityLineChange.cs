using Azur.Gameplay.Core;

namespace Azur.Gameplay.StatisticPoint;

public class StatisticMultiPlayerCityLineChange : IStatistic
{
	public int request_mode;

	public int request_id;

	public int area_id;

	public int line_id_before;

	public int line_id_after;

	public string custom_data;

	public void SetVarData(VarList vars)
	{
		request_mode = vars.GetInt(0);
		request_id = vars.GetInt(1);
		area_id = vars.GetInt(2);
		line_id_before = vars.GetInt(3);
		line_id_after = vars.GetInt(4);
		custom_data = vars.GetString(5);
	}

	public void Clear()
	{
		request_mode = 0;
		request_id = 0;
		area_id = 0;
		line_id_before = 0;
		line_id_after = 0;
		custom_data = null;
	}
}
