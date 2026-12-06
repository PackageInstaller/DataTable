using System;
using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;

public class DailyDungeonModel : IDataModel
{
	private int _dungeonType = -1;

	private int _dungeonCareer = 1;

	private GameData_Dungeon _gameDataDungeon;

	private Dictionary<int, List<GameData_DungeonGeneral>> _dictDungeonData = new Dictionary<int, List<GameData_DungeonGeneral>>();

	private int _dungeonBossIndex;

	private int _dailyBossMode;

	public int DungeonType => _dungeonType;

	public int DungeonCareer => _dungeonCareer;

	public GameData_Dungeon GameDataDungeon => _gameDataDungeon;

	public int DungeonBossIndex => _dungeonBossIndex;

	public int DailyBossMode => _dailyBossMode;

	public void Reset()
	{
		foreach (KeyValuePair<int, List<GameData_DungeonGeneral>> dictDungeonDatum in _dictDungeonData)
		{
			dictDungeonDatum.Value.Clear();
		}
		_dictDungeonData.Clear();
		Singleton<DataHub>.Get().GetDataList(out List<GameData_DungeonGeneral> dataList);
		for (int i = 0; i < dataList.Count; i++)
		{
			if (!_dictDungeonData.ContainsKey(dataList.get_Item(i).type))
			{
				_dictDungeonData.Add(dataList.get_Item(i).type, new List<GameData_DungeonGeneral>());
			}
			_dictDungeonData.get_Item(dataList.get_Item(i).type).Add(dataList.get_Item(i));
		}
	}

	public void Dispose()
	{
		if (_dictDungeonData == null)
		{
			return;
		}
		foreach (KeyValuePair<int, List<GameData_DungeonGeneral>> dictDungeonDatum in _dictDungeonData)
		{
			dictDungeonDatum.Value.Clear();
		}
		_dictDungeonData.Clear();
		_dictDungeonData = null;
	}

	public List<GameData_DungeonGeneral> GetDungeonDataGroups(bool needUnlock = false)
	{
		List<GameData_DungeonGeneral> list = new List<GameData_DungeonGeneral>();
		foreach (List<GameData_DungeonGeneral> value in _dictDungeonData.Values)
		{
			if (value.Count > 0)
			{
				GameData_DungeonGeneral gameData_DungeonGeneral = value.get_Item(0);
				if (needUnlock || !GetDungeonLockState(gameData_DungeonGeneral.type))
				{
					list.Add(value.get_Item(0));
				}
			}
		}
		return list;
	}

	public List<GameData_DungeonGeneral> GetDungeonDataInGroup(int type, int career = 0)
	{
		List<GameData_DungeonGeneral> list = null;
		if (_dictDungeonData.ContainsKey(type))
		{
			if (type == 4)
			{
				List<int> careerDungeonIdList = GetCareerDungeonIdList(career);
				List<GameData_DungeonGeneral> list2 = _dictDungeonData.get_Item(type);
				list = new List<GameData_DungeonGeneral>();
				for (int i = 0; i < list2.Count; i++)
				{
					if (careerDungeonIdList.Contains(list2.get_Item(i).ID))
					{
						list.Add(list2.get_Item(i));
					}
				}
			}
			else
			{
				list = _dictDungeonData.get_Item(type);
			}
		}
		return list;
	}

	public bool GetDungeonLockState(int type)
	{
		bool flag = true;
		if (type > 3)
		{
			return true;
		}
		List<GameData_DungeonGeneral> dungeonDataInGroup = GetDungeonDataInGroup(type);
		if (dungeonDataInGroup != null)
		{
			for (int i = 0; i < dungeonDataInGroup.Count; i++)
			{
				bool flag2 = true;
				bool flag3 = true;
				if (dungeonDataInGroup.get_Item(i).playerLevel <= Singleton<PlayerManager>.Get().Master.Level)
				{
					flag2 = false;
				}
				string[] array = dungeonDataInGroup.get_Item(i).weekN.Split('|');
				int[] array2 = new int[array.Length];
				for (int j = 0; j < array2.Length; j++)
				{
					array2[j] = Convert.ToInt32(array[j]);
				}
				DayOfWeek dayOfWeek = Misc.GetServerTime_dt().DayOfWeek;
				if (array2[(int)((dayOfWeek - 1 == (DayOfWeek)(-1)) ? DayOfWeek.Saturday : (dayOfWeek - 1))] == 1)
				{
					flag3 = false;
				}
				flag = flag2 | flag3;
				if (!flag)
				{
					break;
				}
			}
		}
		return flag;
	}

	public void SetNowGameDataDungeon(GameData_Dungeon gameDataDungeon)
	{
		_gameDataDungeon = gameDataDungeon;
	}

	public void SetDataGroupType(int type)
	{
		_dungeonType = type;
	}

	public void SetDungeonCareer(int career)
	{
		_dungeonCareer = career;
	}

	public void SetDungeonBossIndex(int bossIndex)
	{
		_dungeonBossIndex = bossIndex;
	}

	public void SwitchDailyBossMode(int mode)
	{
		_dailyBossMode = mode;
	}

	private List<int> GetCareerDungeonIdList(int career)
	{
		return GlobalConfig.GetIntList(GlobalConfigKey.GLOBAL_CONFIG_CAREER_DUNGEON_ID_LIST + career);
	}
}
