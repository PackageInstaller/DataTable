using Azur.Gameplay.Core;

namespace Azur.Gameplay.StatisticPoint;

public class StatisticRechargeReceiveMall : IStatistic
{
	public string gameorder;

	public int stage_time;

	public void SetVarData(VarList vars)
	{
		gameorder = vars.GetString(0);
		stage_time = vars.GetInt(1);
	}

	public void Clear()
	{
		gameorder = null;
		stage_time = 0;
	}
}
