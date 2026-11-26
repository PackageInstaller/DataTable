using Azur.Gameplay.Core;

namespace Azur.Gameplay.StatisticPoint;

public class StatisticRechargeClickMall : IStatistic
{
	public int purchase_sdk_id;

	public string purchase_item_id;

	public int stage_time;

	public int goods_id;

	public string custom_data;

	public void SetVarData(VarList vars)
	{
		purchase_sdk_id = vars.GetInt(0);
		purchase_item_id = vars.GetString(1);
		stage_time = vars.GetInt(2);
		goods_id = vars.GetInt(3);
		custom_data = vars.GetString(4);
	}

	public void Clear()
	{
		purchase_sdk_id = 0;
		purchase_item_id = null;
		stage_time = 0;
		goods_id = 0;
		custom_data = null;
	}
}
