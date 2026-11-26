using Azur.Gameplay.Core;

namespace Azur.Gameplay.StatisticPoint;

public class StatisticMultiPlayerCityChange : IStatistic
{
	public int multi_mode;

	public int request_id;

	public int type;

	public int area_id_before;

	public int area_id_after;

	public int duration;

	public string custom_data;

	public void SetVarData(VarList vars)
	{
		int num = 0;
		multi_mode = vars.GetInt(num++);
		request_id = vars.GetInt(num++);
		type = vars.GetInt(num++);
		area_id_before = vars.GetInt(num++);
		area_id_after = vars.GetInt(num++);
		duration = vars.GetInt(num++);
		custom_data = vars.GetString(num++);
	}

	public void Clear()
	{
		multi_mode = 0;
		request_id = 0;
		type = 0;
		area_id_before = 0;
		area_id_after = 0;
		duration = 0;
		custom_data = null;
	}
}
