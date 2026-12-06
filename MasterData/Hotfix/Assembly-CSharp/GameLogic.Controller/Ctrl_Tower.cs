using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;

namespace GameLogic.Controller;

public class Ctrl_Tower : UIController<TowerModel>
{
	protected override void SubscribeSignal()
	{
	}

	protected override void UnsubscribeSignal()
	{
	}

	public void SetTrainType(TowerTrainType type)
	{
		Model.CurrTrainType = type;
	}

	public TowerTrainType GetTrainType()
	{
		return Model.CurrTrainType;
	}

	public void InitTrainData()
	{
		int towerProgress = GetTowerProgress(Model.CurrTrainType);
		GameData_TowerFloor towerFloorData = DataMisc.GetTowerFloorData(Model.CurrTrainType, towerProgress);
		Singleton<SignalManager>.Get().Find<Signal_Tower_Train_InitPanel>()?.Invoke(Model.CurrTrainType, towerProgress, towerFloorData);
		FlushData_RefreshExtraReward();
	}

	public void FlushData_RefreshExtraReward()
	{
		int towerProgress = GetTowerProgress(Model.CurrTrainType);
		GameData_TowerFloor towerFloorData = DataMisc.GetTowerFloorData(Model.CurrTrainType, towerProgress);
		if (towerFloorData == null)
		{
			Singleton<SignalManager>.Get().Find<Signal_Tower_Train_RefreshExtraReward>()?.Invoke(null);
			return;
		}
		List<GameData_TowerFloor> towerFloorDataList = DataMisc.GetTowerFloorDataList(Model.CurrTrainType);
		for (int i = 0; i < towerFloorDataList.Count; i++)
		{
			if (towerFloorDataList.get_Item(i).ID > towerFloorData.ID && towerFloorDataList.get_Item(i).StageRewardShow == 1)
			{
				Singleton<SignalManager>.Get().Find<Signal_Tower_Train_RefreshExtraReward>()?.Invoke(towerFloorDataList.get_Item(i));
				return;
			}
		}
		Singleton<SignalManager>.Get().Find<Signal_Tower_Train_RefreshExtraReward>()?.Invoke(null);
	}

	public void RP_EnterDungeon()
	{
		int towerProgress = GetTowerProgress(Model.CurrTrainType);
		GameData_TowerFloor towerFloorData = DataMisc.GetTowerFloorData(Model.CurrTrainType, towerProgress);
		if (towerFloorData != null)
		{
			GameData_Dungeon data = Singleton<DataHub>.Get().GetData<GameData_Dungeon>(towerFloorData.ID);
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_DungeonEntrancePop });
			Singleton<SignalManager>.Get().Find<Signal_Flush_Dungeon_RefreshTower>()?.Invoke(data);
		}
	}

	public int GetTowerProgress(TowerTrainType type)
	{
		if (Model.DictTowerProgress.ContainsKey(type))
		{
			return Model.DictTowerProgress.get_Item(type);
		}
		return 0;
	}

	public bool IsTowerTrainOpen(TowerTrainType type)
	{
		if (!IsTowerFloorOpen(type, 0))
		{
			return false;
		}
		int dayOfWeek = (int)Misc.LocalDateTime().DayOfWeek;
		GameData_Tower data = Singleton<DataHub>.Get().GetData<GameData_Tower>((int)type);
		if (data != null)
		{
			if (string.IsNullOrEmpty(data.Week))
			{
				return true;
			}
			List<int> list = data.Week.ParseIntFromStr_noCache();
			for (int i = 0; i < list.Count; i++)
			{
				if (list.get_Item(i) == dayOfWeek)
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool IsTowerFloorOpen(TowerTrainType type, int floor)
	{
		GameData_TowerFloor towerFloorData = DataMisc.GetTowerFloorData(type, floor);
		if (towerFloorData != null)
		{
			if (towerFloorData.PreDungeon != 0 && !Singleton<DungeonDataManager>.Get().IsDungeonPassed(towerFloorData.PreDungeon))
			{
				return false;
			}
			if (Singleton<PlayerManager>.Get().Master.Level < towerFloorData.PlayerLevel)
			{
				return false;
			}
		}
		return true;
	}

	public string GetTrainTitle(TowerTrainType trainType)
	{
		return trainType switch
		{
			TowerTrainType.Major => GLMisc.StringText("TowerTrainType1"), 
			TowerTrainType.Fire => GLMisc.StringText("TowerTrainType2"), 
			TowerTrainType.Ice => GLMisc.StringText("TowerTrainType3"), 
			TowerTrainType.Light => GLMisc.StringText("TowerTrainType4"), 
			TowerTrainType.Wind => GLMisc.StringText("TowerTrainType5"), 
			_ => string.Empty, 
		};
	}
}
