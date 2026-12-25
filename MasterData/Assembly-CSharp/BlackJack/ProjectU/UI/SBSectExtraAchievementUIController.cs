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
			m_achievementProto.SetActiveSafely(p2: false);
		}
	}

	public void UpdateExtraAchievement(SBSectCityDefenceInfo p1)
	{
		m_attackAchieveItemPool.Deactive();
		ConfigDataSelfBuildSectCityInfo configDataSelfBuildSectCityInfo = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectCityInfo(p1.Id);
		if (configDataSelfBuildSectCityInfo == null)
		{
			Debug.LogError("cityCfg == null:" + p1.Id);
			return;
		}
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(configDataSelfBuildSectCityInfo.BattleSceneId);
		if (configDataBattleSceneInfo == null)
		{
			Debug.LogError("battleSceneCfg == null:" + configDataSelfBuildSectCityInfo.BattleSceneId);
			return;
		}
		SBSectChallengeInfo sBSectChallengeInfo = GameStaticVar.gamePlayer._0024ife();
		foreach (int battleAchievementId in configDataBattleSceneInfo.BattleAchievementIds)
		{
			ConfigDataBattleAchievementInfo configDataBattleAchievementInfo = ConfigDataLoader.Instance.GetConfigDataBattleAchievementInfo(battleAchievementId);
			if (configDataBattleAchievementInfo == null)
			{
				Debug.LogError("achieveCfg == null:" + battleAchievementId);
				continue;
			}
			bool p2 = false;
			if (sBSectChallengeInfo != null && sBSectChallengeInfo.CityChallengeInfos.TryGetValue(p1.Id, out var value))
			{
				p2 = value.GainAchievements.Contains(battleAchievementId);
			}
			m_attackAchieveItemPool.Allocate().SetInfo(configDataBattleAchievementInfo.Desc, p2);
		}
	}
}
