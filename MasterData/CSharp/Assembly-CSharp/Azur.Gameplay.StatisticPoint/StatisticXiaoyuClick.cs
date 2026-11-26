using Azur.Gameplay.Core;

namespace Azur.Gameplay.StatisticPoint;

public class StatisticXiaoyuClick : IStatistic
{
	public int click_times;

	public string custom_data;

	public void SetVarData(VarList vars)
	{
		click_times = vars.GetInt(0);
		custom_data = vars.GetString(1);
	}

	public void Clear()
	{
		click_times = 0;
		custom_data = null;
	}
}
