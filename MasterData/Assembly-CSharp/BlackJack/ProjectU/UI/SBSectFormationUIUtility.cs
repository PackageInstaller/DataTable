using System;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Camp;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.TeamCamp;
using BlackJack.ProjectU.WorldMap;

namespace BlackJack.ProjectU.UI;

public static class SBSectFormationUIUtility
{
	public static void StartImportDefendFormation(SBSectCityDefenceSimpleInfo _1, UITaskBase _1)
	{
		if (_1 != null)
		{
			StartDefendFormation(_1, _1: true, _1);
		}
	}

	public static void StartDefendFormation(SBSectCityDefenceSimpleInfo _1, UITaskBase _1)
	{
		if (_1 != null)
		{
			StartDefendFormation(_1, _1: false, _1);
		}
	}

	private static void StartDefendFormation(SBSectCityDefenceSimpleInfo _1, bool _1, UITaskBase _1)
	{
		if (_1 == null)
		{
			return;
		}
		WorldMapTask.StopTask();
		CampMapTask.StopTask();
		TeamCampSceneTask.StopTask();
		CaveRaidSceneTask.StopTask();
		XuanYuanSwordMainSceneTask.StopTask();
		ConfigDataSelfBuildSectCityInfo configDataSelfBuildSectCityInfo = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectCityInfo(_1.Id);
		int battleSceneId = configDataSelfBuildSectCityInfo.BattleSceneId;
		Action action = () =>
		{
			_1.Stop();
			BattleActorInfoManager.CreateBattleActorInfoManager();
			Singleton<BattleSceneManager>.Instance.Start(battleSceneId, SceneType.SBSect, () =>
			{
				SBSectFormationUITask.StartUITask(_1, _1, null, () =>
				{
					LoadingUITask.StopLoadingUITask();
				});
			});
		};
		LoadingUITask.StartLoadingUITask(LoadingType.Normal, action);
	}

	public static bool CheckIsLockedFormationCharId(int _1, int _1)
	{
		int num = GameStaticVar.gamePlayer._0024AYD(_1);
		if (num > 0)
		{
			return num != _1;
		}
		return false;
	}
}
