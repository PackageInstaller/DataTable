using Azur.Gameplay.Core;

namespace Azur.Gameplay.StatisticPoint;

public class StatisticShare : IStatistic
{
	public int map_id;

	public int share_type;

	public int share_channel;

	public int is_playerinfo;

	public string custom_data;

	public int is_first_share;

	public void SetVarData(VarList vars)
	{
		map_id = vars.GetInt(0);
		share_type = vars.GetInt(1);
		share_channel = vars.GetInt(2);
		is_playerinfo = vars.GetInt(3);
		custom_data = vars.GetString(4);
		is_first_share = vars.GetInt(5);
	}

	public void Clear()
	{
		map_id = 0;
		share_type = 0;
		share_channel = 0;
		is_playerinfo = 0;
		custom_data = null;
		is_first_share = 0;
	}
}
