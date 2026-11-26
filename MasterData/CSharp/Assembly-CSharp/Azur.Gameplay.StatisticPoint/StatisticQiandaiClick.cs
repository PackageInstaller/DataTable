using Azur.Gameplay.Core;

namespace Azur.Gameplay.StatisticPoint;

public class StatisticQiandaiClick : IStatistic
{
	public string custom_data;

	public void SetVarData(VarList vars)
	{
		custom_data = vars.GetString(0);
	}

	public void Clear()
	{
		custom_data = null;
	}
}
