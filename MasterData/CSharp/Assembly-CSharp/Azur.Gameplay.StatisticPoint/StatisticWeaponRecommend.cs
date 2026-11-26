using System.Collections.Generic;
using Azur.Gameplay.Core;
using LitJson;

namespace Azur.Gameplay.StatisticPoint;

public class StatisticWeaponRecommend : IStatistic
{
	public ulong hero_id;

	public int recomd_act_type;

	public int recomd_type;

	public JsonData recomd_list;

	public List<int> equip_list;

	public string custom_data;

	public void SetVarData(VarList vars)
	{
		hero_id = vars.GetUlong(0);
		recomd_act_type = vars.GetInt(1);
		recomd_type = vars.GetInt(2);
		string text = vars.GetString(3);
		recomd_list = (string.IsNullOrEmpty(text) ? null : JsonMapper.ToObject(text));
		equip_list = vars.GetObject(4) as List<int>;
		custom_data = vars.GetString(5);
	}

	public void Clear()
	{
		hero_id = 0uL;
		recomd_act_type = 0;
		recomd_type = 0;
		recomd_list = null;
		equip_list = null;
		custom_data = null;
	}
}
