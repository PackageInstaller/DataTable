using Azur.Gameplay.Core;

namespace Azur.Gameplay.StatisticPoint;

public class StatisticShopRecommendJumpClick : IStatistic
{
	public int shop_rcmd_id;

	public string custom_data;

	public void SetVarData(VarList vars)
	{
		shop_rcmd_id = vars.GetInt(0);
		custom_data = vars.GetString(1);
	}

	public void Clear()
	{
		shop_rcmd_id = 0;
		custom_data = null;
	}
}
