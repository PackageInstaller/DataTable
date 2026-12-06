using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;

namespace GameLogic.Model;

public class ActivityExploreSupModel : IDataModel
{
	private GameData_Dungeon _currentBase;

	private GameData_DungeonGeneralActivity _currentDungeon;

	private CommonActivityData _activity;

	private List<GameData_ExploreMark> _listMark = new List<GameData_ExploreMark>();

	private List<int> _listExploreItem = new List<int>();

	public int MaxProg
	{
		get
		{
			if (_listMark == null)
			{
				return 0;
			}
			return _listMark.Count;
		}
	}

	public GameData_Dungeon CurrentBase => _currentBase;

	public GameData_DungeonGeneralActivity CurrentDungeon => _currentDungeon;

	public CommonActivityData Activity => _activity;

	public List<int> ExploreItemList => _listExploreItem;

	public void InitData(int activityId)
	{
		_listMark.Clear();
		_currentBase = null;
		_currentDungeon = null;
		_listExploreItem.Clear();
		_activity = Singleton<ActivityCharacterManager>.Get().GetExploreActivity(activityId);
		if (_activity == null)
		{
			return;
		}
		Singleton<DataHub>.Get().GetDataList(out List<GameData_DungeonGeneralActivity> dataList);
		if (dataList != null)
		{
			for (int i = 0; i < dataList.Count; i++)
			{
				if (dataList.get_Item(i).activityId == _activity.csvData.ID)
				{
					_currentDungeon = dataList.get_Item(i);
					break;
				}
			}
		}
		if (_currentDungeon == null)
		{
			return;
		}
		Singleton<DataHub>.Get().GetDataList(out List<GameData_ExploreMark> dataList2);
		if (dataList2 != null)
		{
			for (int j = 0; j < dataList2.Count; j++)
			{
				if (dataList2.get_Item(j).dungeonID != _currentDungeon.ID || string.IsNullOrEmpty(dataList2.get_Item(j).rewards))
				{
					continue;
				}
				_listMark.Add(dataList2.get_Item(j));
				string[] array = dataList2.get_Item(j).rewards.Split('|');
				for (int k = 0; k < array.Length; k++)
				{
					if (string.IsNullOrEmpty(array[k]))
					{
						continue;
					}
					string[] array2 = array[k].Split(';');
					if (array2.Length >= 2)
					{
						int.TryParse(array2[0], out var result);
						if (result > 0 && !_listExploreItem.Contains(result))
						{
							_listExploreItem.Add(result);
						}
					}
				}
			}
		}
		_currentBase = Singleton<DataHub>.Get().GetData<GameData_Dungeon>(_currentDungeon.ID);
	}

	public int GetCurrentProg()
	{
		int num = 0;
		if (_listMark != null)
		{
			for (int i = 0; i < _listMark.Count; i++)
			{
				if (Singleton<ExploreManager>.Get().IsMarkComplete(_listMark.get_Item(i).ID))
				{
					num++;
				}
			}
		}
		return num;
	}

	public void Reset()
	{
		_currentBase = null;
		_currentDungeon = null;
		_activity = null;
		_listMark.Clear();
		_listExploreItem.Clear();
	}

	public void Dispose()
	{
		_currentBase = null;
		_currentDungeon = null;
		_activity = null;
		_listMark.Clear();
		_listMark = null;
		_listExploreItem.Clear();
		_listExploreItem = null;
	}
}
