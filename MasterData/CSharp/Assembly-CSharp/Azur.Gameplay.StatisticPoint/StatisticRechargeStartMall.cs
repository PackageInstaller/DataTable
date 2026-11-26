using Azur.Gameplay.Core;

namespace Azur.Gameplay.StatisticPoint;

public class StatisticRechargeStartMall : IStatistic
{
	public int sdk_id;

	public string item_id;

	public int stage_time;

	public int goods_id;

	public string gameorder;

	public void SetVarData(VarList vars)
	{
		sdk_id = vars.GetInt(0);
		item_id = vars.GetString(1);
		stage_time = vars.GetInt(2);
		goods_id = vars.GetInt(3);
		gameorder = vars.GetString(4);
	}

	public void Clear()
	{
		sdk_id = 0;
		item_id = null;
		stage_time = 0;
		goods_id = 0;
		gameorder = null;
	}
}
