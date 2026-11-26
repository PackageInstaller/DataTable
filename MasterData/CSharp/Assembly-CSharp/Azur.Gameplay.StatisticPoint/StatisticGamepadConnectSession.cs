using Azur.Gameplay.Core;

namespace Azur.Gameplay.StatisticPoint;

public class StatisticGamepadConnectSession : IStatistic
{
	public int act_type;

	public string controller_device;

	public string trigger_key;

	public string sys_list;

	public int map_id;

	public string custom_data;

	public void SetVarData(VarList vars)
	{
		act_type = vars.GetInt(0);
		controller_device = vars.GetString(1);
		trigger_key = vars.GetString(2);
		sys_list = vars.GetString(3);
		map_id = vars.GetInt(4);
		custom_data = vars.GetString(5);
	}

	public void Clear()
	{
		act_type = 0;
		controller_device = null;
		trigger_key = null;
		sys_list = null;
		map_id = 0;
		custom_data = null;
	}
}
