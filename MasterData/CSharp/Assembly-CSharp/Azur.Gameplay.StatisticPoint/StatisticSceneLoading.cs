using Azur.Gameplay.Core;

namespace Azur.Gameplay.StatisticPoint;

public class StatisticSceneLoading : IStatistic
{
	public int map_before;

	public int map_after;

	public int time;

	public int ImageQuality
	{
		set
		{
			map_before = value;
		}
	}

	public int RenderingQuality
	{
		set
		{
			map_after = value;
		}
	}

	public int FrameRate
	{
		set
		{
			time = value;
		}
	}

	public void SetVarData(VarList vars)
	{
		map_before = vars.GetInt(0);
		map_after = vars.GetInt(1);
		time = vars.GetInt(2);
	}

	public void Clear()
	{
		map_before = 0;
		map_after = 0;
		time = 0;
	}
}
