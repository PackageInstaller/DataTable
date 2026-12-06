using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;

namespace GameLogic.Model;

public class RogueEntranceModel : IDataModel
{
	private GameData_Rogue _currentRogue;

	private List<GameData_DungeonEnemy> _listEnemy = new List<GameData_DungeonEnemy>();

	private GameData_DungeonEnemy _boss;

	public GameData_Rogue Rogue => _currentRogue;

	public List<GameData_DungeonEnemy> EnemyList => _listEnemy;

	public GameData_DungeonEnemy Boss => _boss;

	public void RefreshRogueData(GameData_Rogue rogueData)
	{
		_currentRogue = rogueData;
		if (_currentRogue != null)
		{
			int.TryParse(rogueData.BossShow, out var result);
			_boss = Singleton<DataHub>.Get().GetData<GameData_DungeonEnemy>(result);
			_listEnemy.Clear();
			string[] array = rogueData.MonstersShow.Split('|');
			for (int i = 0; i < array.Length; i++)
			{
				int.TryParse(array[i], out var result2);
				GameData_DungeonEnemy data = Singleton<DataHub>.Get().GetData<GameData_DungeonEnemy>(result2);
				if (data != null)
				{
					_listEnemy.Add(data);
				}
			}
		}
		else
		{
			_boss = null;
			_listEnemy.Clear();
		}
	}

	public List<GameData_DungeonEnemy> GetDogueEnemy()
	{
		List<GameData_DungeonEnemy> list = new List<GameData_DungeonEnemy>();
		if (_boss != null)
		{
			list.Add(_boss);
		}
		if (_listEnemy != null)
		{
			list.AddRange(_listEnemy);
		}
		return list;
	}

	public void Dispose()
	{
		_currentRogue = null;
		_boss = null;
		_listEnemy.Clear();
		_listEnemy = null;
	}

	public void Reset()
	{
	}
}
