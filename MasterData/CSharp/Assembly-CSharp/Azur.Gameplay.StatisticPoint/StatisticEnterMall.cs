using System.Collections.Generic;
using Azur.Gameplay.Core;

namespace Azur.Gameplay.StatisticPoint;

public class StatisticEnterMall : IStatistic
{
	public int shop_type;

	public int shop_group_id_before;

	public int shop_group_id_after;

	public int shop_id_before;

	public int shop_id_after;

	public int goods_id;

	public int act_type;

	public int stage_time;

	public List<int> goods_list;

	public void SetVarData(VarList vars)
	{
		shop_type = vars.GetInt(0);
		shop_group_id_before = vars.GetInt(1);
		shop_group_id_after = vars.GetInt(2);
		shop_id_before = vars.GetInt(3);
		shop_id_after = vars.GetInt(4);
		goods_id = vars.GetInt(5);
		act_type = vars.GetInt(6);
		stage_time = vars.GetInt(7);
		goods_list = vars.GetObject(8) as List<int>;
	}

	public void Clear()
	{
		shop_type = 0;
		shop_group_id_before = 0;
		shop_group_id_after = 0;
		shop_id_before = 0;
		shop_id_after = 0;
		goods_id = 0;
		act_type = 0;
		stage_time = 0;
		goods_list = null;
	}
}
