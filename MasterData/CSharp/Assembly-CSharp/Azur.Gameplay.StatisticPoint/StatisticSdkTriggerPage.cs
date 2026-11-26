using Azur.Gameplay.Core;

namespace Azur.Gameplay.StatisticPoint;

public class StatisticSdkTriggerPage : IStatistic
{
	public int scene_id;

	public string custom_data;

	public void SetVarData(VarList vars)
	{
		scene_id = vars.GetInt(0);
		custom_data = vars.GetString(1);
	}

	public void Clear()
	{
		scene_id = 0;
		custom_data = null;
	}
}
