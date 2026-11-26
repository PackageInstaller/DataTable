using Azur.Gameplay.Core;

namespace Azur.Gameplay.StatisticPoint;

public class StatisticPamiLetterClick : IStatistic
{
	public int sequence_num;

	public int act_result;

	public string custom_data;

	public void SetVarData(VarList vars)
	{
		sequence_num = vars.GetInt(0);
		act_result = vars.GetInt(1);
		custom_data = vars.GetString(2);
	}

	public void Clear()
	{
		sequence_num = 0;
		act_result = 0;
		custom_data = null;
	}
}
