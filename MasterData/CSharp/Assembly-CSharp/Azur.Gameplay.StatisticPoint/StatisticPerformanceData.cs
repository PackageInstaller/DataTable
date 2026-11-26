using Azur.Gameplay.Core;

namespace Azur.Gameplay.StatisticPoint;

public class StatisticPerformanceData : IStatistic
{
	public int stage_type;

	public int stage_id;

	public int map_id;

	public string coordinate;

	public int avg_fps;

	public int min_fps;

	public int duration;

	public int jank;

	public int big_jank;

	public string custom_data;

	public int StageType
	{
		set
		{
			stage_type = value;
		}
	}

	public int StageId
	{
		set
		{
			stage_id = value;
		}
	}

	public int MapId
	{
		set
		{
			map_id = value;
		}
	}

	public string Coordinate
	{
		set
		{
			coordinate = value;
		}
	}

	public int AvgFps
	{
		set
		{
			avg_fps = value;
		}
	}

	public int MinFps
	{
		set
		{
			min_fps = value;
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

	public int Jank
	{
		set
		{
			jank = value;
		}
	}

	public int BigJank
	{
		set
		{
			big_jank = value;
		}
	}

	public void SetVarData(VarList vars)
	{
		StageType = vars.GetInt(0);
		stage_id = vars.GetInt(1);
		map_id = vars.GetInt(2);
		coordinate = vars.GetString(3);
		avg_fps = vars.GetInt(4);
		min_fps = vars.GetInt(5);
		duration = vars.GetInt(6);
		jank = vars.GetInt(7);
		big_jank = vars.GetInt(8);
		custom_data = vars.GetString(9);
	}

	public void Clear()
	{
		stage_type = 0;
		stage_id = 0;
		map_id = 0;
		coordinate = null;
		avg_fps = 0;
		min_fps = 0;
		duration = 0;
		custom_data = null;
		jank = 0;
		big_jank = 0;
	}
}
