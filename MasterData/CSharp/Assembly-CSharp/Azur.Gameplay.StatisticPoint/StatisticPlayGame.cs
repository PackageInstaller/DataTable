using Azur.Gameplay.Core;

namespace Azur.Gameplay.StatisticPoint;

public class StatisticPlayGame : IStatistic
{
	public long stage_time;

	public void SetVarData(VarList vars)
	{
		stage_time = vars.GetLong(0);
	}

	public void Clear()
	{
		stage_time = 0L;
	}
}
