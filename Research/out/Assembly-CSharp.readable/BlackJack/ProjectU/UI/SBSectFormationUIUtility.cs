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
	public static void StartImportDefendFormation(SBSectCityDefenceSimpleInfo p1, UITaskBase p2)
	{
		if (p1 != null)
		{
			StartDefendFormation(p1, p2: true, p2);
		}
	}

	public static void StartDefendFormation(SBSectCityDefenceSimpleInfo p1, UITaskBase p2)
	{
		if (p1 != null)
		{
			StartDefendFormation(p1, p2: false, p2);
		}
	}

	private static void StartDefendFormation(SBSectCityDefenceSimpleInfo p1, bool p2, UITaskBase p3)
	{
		if (p1 == null)
		{
			return;
		}
		WorldMapTask.StopTask();
		CampMapTask.StopTask();
		TeamCampSceneTask.StopTask();
		CaveRaidSceneTask.StopTask();
		XuanYuanSwordMainSceneTask.StopTask();
		ConfigDataSelfBuildSectCityInfo configDataSelfBuildSectCityInfo = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectCityInfo(p1.Id);
		int battleSceneId = configDataSelfBuildSectCityInfo.BattleSceneId;
		Action p4 = () =>
		{
			p3.Stop();
			BattleActorInfoManager.CreateBattleActorInfoManager();
			Singleton<BattleSceneManager>.Instance.Start(battleSceneId, SceneType.SBSect, () =>
			{
				SBSectFormationUITask.StartUITask(p1, p2, null, () =>
				{
					LoadingUITask.StopLoadingUITask();
				});
			});
		};
		LoadingUITask.StartLoadingUITask(LoadingType.Normal, p4);
	}

	public static bool CheckIsLockedFormationCharId(int p1, int p2)
	{
		int num = GameStaticVar.gamePlayer._0024hfe(p2);
		if (num > 0)
		{
			return num != p1;
		}
		return false;
	}
}
