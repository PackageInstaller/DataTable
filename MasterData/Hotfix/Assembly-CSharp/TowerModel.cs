using System.Collections.Generic;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;

public class TowerModel : IDataModel
{
	private Dictionary<TowerTrainType, int> _dictTowerProgress = new Dictionary<TowerTrainType, int>();

	private TowerTrainType _currTrainType = TowerTrainType.Major;

	public Dictionary<TowerTrainType, int> DictTowerProgress => _dictTowerProgress;

	public TowerTrainType CurrTrainType
	{
		get
		{
			return _currTrainType;
		}
		set
		{
			_currTrainType = value;
		}
	}

	public void Dispose()
	{
	}

	public void Reset()
	{
		_currTrainType = TowerTrainType.Major;
		InitAllTowerProgress();
	}

	public void InitAllTowerProgress()
	{
		for (int i = 1; i <= 5; i++)
		{
			UpdateTowerProgress((TowerTrainType)i);
		}
	}

	public void UpdateTowerProgress(TowerTrainType type)
	{
		List<GameData_TowerFloor> towerFloorDataList = DataMisc.GetTowerFloorDataList(type);
		if (!_dictTowerProgress.ContainsKey(type))
		{
			_dictTowerProgress.Add(type, 0);
		}
		for (int i = 0; i < towerFloorDataList.Count; i++)
		{
			GameData_TowerFloor gameData_TowerFloor = towerFloorDataList.get_Item(i);
			if (Singleton<DungeonDataManager>.Get().IsDungeonPassed(gameData_TowerFloor.ID))
			{
				_dictTowerProgress.set_Item(type, i + 1);
				continue;
			}
			break;
		}
	}
}
