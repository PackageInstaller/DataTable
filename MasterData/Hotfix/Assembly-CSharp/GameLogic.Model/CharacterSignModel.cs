using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;

namespace GameLogic.Model;

public class CharacterSignModel : IDataModel
{
	private List<GameData_DailySignExtra> _listSignReward = new List<GameData_DailySignExtra>();

	private List<GameData_DailySignExtra> _listStageReward = new List<GameData_DailySignExtra>();

	public List<GameData_DailySignExtra> SignRewards => _listSignReward;

	public List<GameData_DailySignExtra> StageRewards => _listStageReward;

	public void InitData()
	{
		_listSignReward.Clear();
		_listStageReward.Clear();
		Singleton<DataHub>.Get().GetDataList(out List<GameData_DailySignExtra> dataList);
		for (int i = 0; i < dataList.Count; i++)
		{
			GameData_DailySignExtra gameData_DailySignExtra = dataList.get_Item(i);
			_listSignReward.Add(gameData_DailySignExtra);
			if (gameData_DailySignExtra.isExtra == 1)
			{
				_listStageReward.Add(gameData_DailySignExtra);
			}
		}
	}

	public void Reset()
	{
		_listSignReward.Clear();
		_listStageReward.Clear();
	}

	public void Dispose()
	{
		_listSignReward.Clear();
		_listStageReward.Clear();
		_listSignReward = null;
		_listStageReward = null;
	}
}
