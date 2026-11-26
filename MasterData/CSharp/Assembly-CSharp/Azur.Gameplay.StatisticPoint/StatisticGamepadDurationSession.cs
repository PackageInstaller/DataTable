using Azur.Gameplay.Core;

namespace Azur.Gameplay.StatisticPoint;

public class StatisticGamepadDurationSession : IStatistic
{
	public string controller_device;

	public int controller_duration;

	public int keyboardmouse_duration;

	public string custom_data;

	public void SetVarData(VarList vars)
	{
		controller_device = vars.GetString(0);
		controller_duration = vars.GetInt(1);
		keyboardmouse_duration = vars.GetInt(2);
		custom_data = vars.GetString(3);
	}

	public void Clear()
	{
		controller_device = null;
		controller_duration = 0;
		keyboardmouse_duration = 0;
		custom_data = null;
	}
}
