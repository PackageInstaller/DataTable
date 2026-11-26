using Azur.Gameplay.Core;

namespace Azur.Gameplay.StatisticPoint;

public class StatisticPetPuzzle : IStatistic
{
	public int act_type;

	public ulong hero_guid;

	public int hero_id;

	public int pet_id;

	public ulong pet_guid;

	public int puzzle_id;

	public int map_id;

	public string coordinate;

	public string puzzle_coordinate;

	public string pet_coordinate;

	public int ActType
	{
		set
		{
			act_type = value;
		}
	}

	public ulong HeroGuid
	{
		set
		{
			hero_guid = value;
		}
	}

	public int HeroId
	{
		set
		{
			hero_id = value;
		}
	}

	public int PetId
	{
		set
		{
			pet_id = value;
		}
	}

	public ulong PetGuid
	{
		set
		{
			pet_guid = value;
		}
	}

	public int PuzzleId
	{
		set
		{
			puzzle_id = value;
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

	public string PuzzleCoordinate
	{
		set
		{
			puzzle_coordinate = value;
		}
	}

	public string PetCoordinate
	{
		set
		{
			pet_coordinate = value;
		}
	}

	public void SetVarData(VarList vars)
	{
		act_type = vars.GetInt(0);
		hero_guid = (ulong)vars.GetLong(1);
		pet_id = vars.GetInt(2);
		pet_guid = (ulong)vars.GetLong(3);
		puzzle_id = vars.GetInt(4);
		map_id = vars.GetInt(5);
		coordinate = vars.GetString(6);
		puzzle_coordinate = StatisticPointHelper.ToString(vars.GetV3(7));
		pet_coordinate = StatisticPointHelper.ToString(vars.GetV3(8));
		hero_id = vars.GetInt(9);
	}

	public void Clear()
	{
		act_type = 0;
		hero_id = 0;
		hero_guid = 0uL;
		pet_id = 0;
		pet_guid = 0uL;
		puzzle_id = 0;
		map_id = 0;
		coordinate = null;
		puzzle_coordinate = null;
		pet_coordinate = null;
	}
}
