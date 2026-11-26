using Azur.Gameplay.Core;

namespace Azur.Gameplay.StatisticPoint;

public class StatisticMainPage1 : IStatistic
{
	public int type;

	public string pre_page_names;

	public string custom_data;

	public void SetVarData(VarList vars)
	{
		type = vars.GetInt(0);
		pre_page_names = vars.GetString(1);
		custom_data = vars.GetString(2);
	}

	public void Clear()
	{
		type = 0;
		pre_page_names = null;
		custom_data = null;
	}
}
