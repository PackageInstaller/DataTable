using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;

namespace GameLogic.Model;

public class DungeonModel : IDataModel
{
	private GameData_Dungeon _latestMainDungeon;

	private GameData_Dungeon _dungeonData;

	public bool IsHard;

	public int CurrentMainLine
	{
		get
		{
			if (_dungeonData == null)
			{
				return 0;
			}
			return _dungeonData.ID;
		}
	}

	public GameData_Dungeon LatestMainDungeon => _latestMainDungeon;

	public GameData_Dungeon DungeonData => _dungeonData;

	public EnumDungeonType DungeonType => EnumDungeonType.Main;

	public bool AutoBattleTutorial { get; set; }

	public int LevelClockID
	{
		get
		{
			if (_dungeonData == null)
			{
				return 0;
			}
			return _dungeonData.ID;
		}
	}

	public void Reset()
	{
		IsHard = false;
	}

	public void RefreshDungeon(GameData_Dungeon data)
	{
		if (_dungeonData != null && (_dungeonData.subType == 3 || _dungeonData.subType == 1 || _dungeonData.subType == 2 || _dungeonData.subType == 10))
		{
			_latestMainDungeon = _dungeonData;
		}
		_dungeonData = data;
	}

	public void Dispose()
	{
		_dungeonData = null;
	}
}
