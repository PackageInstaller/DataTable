using Azur.Gameplay.Core;

namespace Azur.Gameplay.StatisticPoint;

public class StatisticHomeCenter : IStatistic
{
	public int act_type;

	public int duration;

	public string custom_data;

	public int ActType
	{
		set
		{
			act_type = value;
		}
	}

	public int Duration
	{
		set
		{
			duration = value;
		}
	}

	public string CustomData
	{
		set
		{
			custom_data = value;
		}
	}

	public void SetVarData(VarList vars)
	{
		act_type = vars.GetInt(0);
		duration = vars.GetInt(1);
		custom_data = vars.GetString(2);
	}

	public void Clear()
	{
		act_type = 0;
		duration = 0;
		custom_data = null;
	}
}
