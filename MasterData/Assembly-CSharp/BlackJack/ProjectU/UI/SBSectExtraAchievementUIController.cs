using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class SBSectExtraAchievementUIController : UIControllerBase
{
	private GameObjectPool<AttackAchieveItemUIController> m_attackAchieveItemPool = new GameObjectPool<AttackAchieveItemUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_achievementRoot;

	[AutoBind("./TextGroup1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_achievementProto;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		if ((bool)m_achievementRoot && (bool)m_achievementProto)
		{
			m_attackAchieveItemPool.Setup(m_achievementProto, m_achievementRoot);
			m_achievementProto.SetActiveSafely(_1: false);
		}
	}

	public void UpdateExtraAchievement(SBSectCityDefenceInfo _1)
	{
		m_attackAchieveItemPool.Deactive();
		ConfigDataSelfBuildSectCityInfo configDataSelfBuildSectCityInfo = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectCityInfo(_1.Id);
		if (configDataSelfBuildSectCityInfo == null)
		{
			Debug.LogError("cityCfg == null:" + _1.Id);
			return;
		}
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(configDataSelfBuildSectCityInfo.BattleSceneId);
		if (configDataBattleSceneInfo == null)
		{
			Debug.LogError("battleSceneCfg == null:" + configDataSelfBuildSectCityInfo.BattleSceneId);
			return;
		}
		SBSectChallengeInfo sBSectChallengeInfo = GameStaticVar.gamePlayer._0024BYD();
		foreach (int battleAchievementId in configDataBattleSceneInfo.BattleAchievementIds)
		{
			ConfigDataBattleAchievementInfo configDataBattleAchievementInfo = ConfigDataLoader.Instance.GetConfigDataBattleAchievementInfo(battleAchievementId);
			if (configDataBattleAchievementInfo == null)
			{
				Debug.LogError("achieveCfg == null:" + battleAchievementId);
				continue;
			}
			bool flag = false;
			if (sBSectChallengeInfo != null && sBSectChallengeInfo.CityChallengeInfos.TryGetValue(_1.Id, out var value))
			{
				flag = value.GainAchievements.Contains(battleAchievementId);
			}
			m_attackAchieveItemPool.Allocate().SetInfo(configDataBattleAchievementInfo.Desc, flag);
		}
	}
}
