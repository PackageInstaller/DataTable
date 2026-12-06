using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;

namespace GameLogic.Model;

public class ActivityBossModel : IDataModel
{
	private List<GameData_DungeonGeneralActivity> _listDungeonActData = new List<GameData_DungeonGeneralActivity>();

	private CommonActivityData _activity;

	private GameData_ActivityBossChallenge _seasonData;

	public int Index { get; set; }

	public GameData_DungeonGeneralActivity Current
	{
		get
		{
			if (_listDungeonActData == null || Index < 0 || Index >= _listDungeonActData.Count)
			{
				return null;
			}
			return _listDungeonActData.get_Item(Index);
		}
	}

	public List<GameData_DungeonGeneralActivity> DungeonActDataList => _listDungeonActData;

	public CommonActivityData Activity => _activity;

	public GameData_ActivityBossChallenge Season => _seasonData;

	public void InitData(int activityId)
	{
		_listDungeonActData.Clear();
		_seasonData = null;
		_activity = Singleton<ActivityCharacterManager>.Get().GetBossFightActivity(activityId);
		if (_activity != null)
		{
			Singleton<DataHub>.Get().GetDataList(out List<GameData_DungeonGeneralActivity> dataList);
			if (dataList != null)
			{
				for (int i = 0; i < dataList.Count; i++)
				{
					if (dataList.get_Item(i).activityId == _activity.csvData.ID)
					{
						_listDungeonActData.Add(dataList.get_Item(i));
					}
				}
			}
			_seasonData = Singleton<DataHub>.Get().GetData<GameData_ActivityBossChallenge>(_activity.csvData.ID);
			Singleton<ActivityCharacterManager>.Get().Proto_ActivityTickets(new List<int> { _activity.csvData.ID }, null, null);
		}
		Index = 0;
	}

	public GameData_DungeonGeneralActivity GetDungeonActData(int index)
	{
		GameData_DungeonGeneralActivity result = null;
		if (_listDungeonActData != null && index >= 0 && index < _listDungeonActData.Count)
		{
			result = _listDungeonActData.get_Item(index);
		}
		return result;
	}

	public void Reset()
	{
		Index = 0;
		_listDungeonActData.Clear();
		_activity = null;
		_seasonData = null;
	}

	public void Dispose()
	{
		_listDungeonActData.Clear();
		_listDungeonActData = null;
		_activity = null;
		_seasonData = null;
	}
}
