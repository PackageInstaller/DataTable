using Azur.Gameplay.Core;

namespace Azur.Gameplay.StatisticPoint;

public class StatisticMainPage2 : IStatistic
{
	public string page_name;

	public int type;

	public string page_param;

	public string custom_data;

	public void SetVarData(VarList vars)
	{
		page_name = vars.GetString(0);
		type = vars.GetInt(1);
		page_param = vars.GetString(2);
		custom_data = vars.GetString(3);
	}

	public void Clear()
	{
		page_name = null;
		type = 0;
		page_param = null;
		custom_data = null;
	}
}
