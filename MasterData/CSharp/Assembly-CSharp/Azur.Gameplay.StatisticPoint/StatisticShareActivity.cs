using Azur.Gameplay.Core;

namespace Azur.Gameplay.StatisticPoint;

public class StatisticShareActivity : IStatistic
{
	public int activity_id;

	public int share_channel;

	public int is_playerinfo;

	public string custom_data;

	public int is_first_share;

	public void SetVarData(VarList vars)
	{
		share_channel = vars.GetInt(0);
		is_playerinfo = vars.GetInt(1);
		activity_id = vars.GetInt(2);
		custom_data = vars.GetString(3);
		is_first_share = vars.GetInt(4);
	}

	public void Clear()
	{
		share_channel = 0;
		is_playerinfo = 0;
		activity_id = 0;
		custom_data = null;
		is_first_share = 0;
	}
}
