using System;
using System.Collections.Generic;

namespace Azur.Gameplay.Flows;

public static class FlowDefine
{
	public static float OVERTIME_DURATION = 20f;

	public static float OVERTIME_NOTIFY_INTERVAL = 5f;

	public static float FAKE_PROGRESS_SPEED = 5f;

	public static float PROGRESS_SMOOTH_SPEED = 4f;

	public static int FINISH_FRAME_COUNT = 16;

	public static Dictionary<EFlowTaskType, int> taskProgressWeightDict = new Dictionary<EFlowTaskType, int>
	{
		{
			EFlowTaskType.ClearScene,
			5
		},
		{
			EFlowTaskType.LoadScene,
			100
		},
		{
			EFlowTaskType.WaitEnemyGroupData,
			5
		},
		{
			EFlowTaskType.UnloadAsset,
			8
		},
		{
			EFlowTaskType.ClearPlayer,
			3
		},
		{
			EFlowTaskType.LoadPlayer,
			45
		},
		{
			EFlowTaskType.PrepareProxy,
			2
		},
		{
			EFlowTaskType.WorldAOIForce,
			3
		},
		{
			EFlowTaskType.WorldAOI,
			15
		},
		{
			EFlowTaskType.LoadHome,
			20
		},
		{
			EFlowTaskType.WorldAOIUpdate,
			5
		},
		{
			EFlowTaskType.TransPlayerStart,
			3
		},
		{
			EFlowTaskType.TransPlayerEnd,
			3
		},
		{
			EFlowTaskType.TransferScene,
			80
		},
		{
			EFlowTaskType.KiboDuelPreload,
			15
		},
		{
			EFlowTaskType.PlayStoryStart,
			2
		},
		{
			EFlowTaskType.UnloadPreviousWorldMapTable,
			3
		},
		{
			EFlowTaskType.InitGameMgrs,
			2
		},
		{
			EFlowTaskType.KiboDuelLoadPlayer,
			30
		},
		{
			EFlowTaskType.ClientReady,
			2
		},
		{
			EFlowTaskType.ReloadScene,
			50
		},
		{
			EFlowTaskType.TryCreatePlayer,
			5
		},
		{
			EFlowTaskType.ClearOtherPlayer,
			3
		},
		{
			EFlowTaskType.MultiPlayerCityChangeReady,
			2
		},
		{
			EFlowTaskType.LevelSimulatorCache,
			2
		},
		{
			EFlowTaskType.PurifyLoadPlayer,
			30
		},
		{
			EFlowTaskType.AssetCheck,
			2
		}
	};

	public static Dictionary<EFlowType, Type> flowTypeDict = new Dictionary<EFlowType, Type>
	{
		{
			EFlowType.EnterGame,
			typeof(EnterGameFlow)
		},
		{
			EFlowType.LogoutGame,
			typeof(LogoutFlow)
		},
		{
			EFlowType.CutWorld,
			typeof(CutWorldFlow)
		},
		{
			EFlowType.SameSceneTransfer,
			typeof(TransferFlow)
		},
		{
			EFlowType.SameSceneTransfer_Near,
			typeof(TransferNearFlow)
		},
		{
			EFlowType.ReloadWorld,
			typeof(ReloadWorldFlow)
		},
		{
			EFlowType.ToSimulate,
			typeof(ToSimulateFlow)
		},
		{
			EFlowType.ToLevelSimulate,
			typeof(ToLevelSimulateFlow)
		},
		{
			EFlowType.ToGameWithoutGameplay,
			typeof(ToGameWithoutGameplayFlow)
		},
		{
			EFlowType.CutWorld_KiboDuel,
			typeof(CutWorldKiboDuelFlow)
		},
		{
			EFlowType.SameSceneTransfer_KiboDuel,
			typeof(TransferKiboDuelFlow)
		},
		{
			EFlowType.ToPurifySimulate,
			typeof(ToPurifySimulateFlow)
		},
		{
			EFlowType.MultiPlayerCityChange,
			typeof(MultiPlayerCityChangeFlow)
		}
	};

	public static Dictionary<EFlowTaskType, Type> taskTypeDict = new Dictionary<EFlowTaskType, Type>
	{
		{
			EFlowTaskType.ClearPlayer,
			typeof(ClearPlayerTask)
		},
		{
			EFlowTaskType.TryCreatePlayer,
			typeof(TryCreatePlayerTask)
		},
		{
			EFlowTaskType.ClearScene,
			typeof(ClearSceneTask)
		},
		{
			EFlowTaskType.LoadScene,
			typeof(LoadSceneTask)
		},
		{
			EFlowTaskType.WaitEnemyGroupData,
			typeof(WaitEnemyGroupDataTask)
		},
		{
			EFlowTaskType.ReloadScene,
			typeof(ReloadSceneTask)
		},
		{
			EFlowTaskType.LoadPlayer,
			typeof(LoadPlayerTask)
		},
		{
			EFlowTaskType.KiboDuelLoadPlayer,
			typeof(KiboDuelLoadPlayerTask)
		},
		{
			EFlowTaskType.ClientReady,
			typeof(ClientReadyTask)
		},
		{
			EFlowTaskType.LoadHome,
			typeof(LoadHomeTask)
		},
		{
			EFlowTaskType.UnloadPreviousWorldMapTable,
			typeof(UnloadPreviousWorldMapTableTask)
		},
		{
			EFlowTaskType.PrepareProxy,
			typeof(ProxyPrepareTask)
		},
		{
			EFlowTaskType.WorldAOIForce,
			typeof(WorldAOIForceTask)
		},
		{
			EFlowTaskType.WorldAOI,
			typeof(WorldAOITask)
		},
		{
			EFlowTaskType.UnloadAsset,
			typeof(UnloadAssetTask)
		},
		{
			EFlowTaskType.WorldAOIUpdate,
			typeof(WorldAOIUpdateTask)
		},
		{
			EFlowTaskType.TransPlayerStart,
			typeof(TransPlayerStartTask)
		},
		{
			EFlowTaskType.TransPlayerEnd,
			typeof(TransPlayerEndTask)
		},
		{
			EFlowTaskType.TransferScene,
			typeof(TransferSceneTask)
		},
		{
			EFlowTaskType.PlayStoryStart,
			typeof(PlayStoryTask)
		},
		{
			EFlowTaskType.InitGameMgrs,
			typeof(GameMgrsInitTask)
		},
		{
			EFlowTaskType.PurifyLoadPlayer,
			typeof(PurifyLoadPlayerTask)
		},
		{
			EFlowTaskType.AssetCheck,
			typeof(AssetCheckTask)
		},
		{
			EFlowTaskType.ClearOtherPlayer,
			typeof(ClearOtherPlayerTask)
		},
		{
			EFlowTaskType.MultiPlayerCityChangeReady,
			typeof(MultiPlayerCityChangeReadyTask)
		}
	};

	public static List<EFlowType> _flowPriority = new List<EFlowType>
	{
		EFlowType.LogoutGame,
		EFlowType.CutWorld,
		EFlowType.ReloadWorld,
		EFlowType.SameSceneTransfer
	};

	public static bool CanInterrupt(EFlowType curFlow, EFlowType nextFlow)
	{
		int num = _flowPriority.IndexOf(curFlow);
		int num2 = _flowPriority.IndexOf(nextFlow);
		if (num < 0)
		{
			if (num2 >= 0)
			{
				return true;
			}
			return false;
		}
		if (num2 < 0)
		{
			return false;
		}
		return num2 < num;
	}
}
