using Azur.Gameplay.Core;

namespace Azur.Gameplay.StatisticPoint;

public class StatisticClientKeyboard : IStatistic
{
	public string keypos_detail;

	public string custom_data;

	public void SetVarData(VarList vars)
	{
		keypos_detail = vars.GetString(0);
		custom_data = vars.GetString(1);
	}

	public void Clear()
	{
		keypos_detail = null;
		custom_data = null;
	}
}
