using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Guide;

public static class GuideConditionUtility
{
	private static Dictionary<int, GuideCondition> m_GuideConditionMap;

	static GuideConditionUtility()
	{
		m_GuideConditionMap = new Dictionary<int, GuideCondition>();
		InitGuideConditionMap();
	}

	private static void InitGuideConditionMap()
	{
		m_GuideConditionMap.Add(17, new GuideConditionAppraiseNotOver());
		m_GuideConditionMap.Add(18, new GuideConditionArenaFirstRobotCompleted());
		m_GuideConditionMap.Add(8, new GuideConditionBattleSceneStarted());
		m_GuideConditionMap.Add(10, new GuideConditionCampEventFinished());
		m_GuideConditionMap.Add(12, new GuideConditionCanSignIn());
		m_GuideConditionMap.Add(20, new GuideConditionCanStartArena());
		m_GuideConditionMap.Add(24, new GuideConditionChasmNodeCompleted());
		m_GuideConditionMap.Add(2, new GuideConditionGuideGroupFinished());
		m_GuideConditionMap.Add(3, new GuideConditionGuideGroupNotFinished());
		m_GuideConditionMap.Add(19, new GuideConditionHasEntrustMission());
		m_GuideConditionMap.Add(15, new GuideConditionHaveActor());
		m_GuideConditionMap.Add(25, new GuideConditionIsActivityOpened());
		m_GuideConditionMap.Add(26, new GuideConditionIsActivityShow());
		m_GuideConditionMap.Add(28, new GuideConditionIsHomeBuildingLevelGreaterThan());
		m_GuideConditionMap.Add(27, new GuideConditionIsHomeBuildingLevelLessThan());
		m_GuideConditionMap.Add(22, new GuideConditionIsOldRegionOpened());
		m_GuideConditionMap.Add(21, new GuideConditionMoziLevelFinished());
		m_GuideConditionMap.Add(14, new GuideConditionNotHaveActor());
		m_GuideConditionMap.Add(16, new GuideConditionNoviceOpen());
		m_GuideConditionMap.Add(6, new GuideConditionPlayerLevel());
		m_GuideConditionMap.Add(4, new GuideConditionRiftLevelFinished());
		m_GuideConditionMap.Add(5, new GuideConditionRiftLevelNotFinished());
		m_GuideConditionMap.Add(1, new GuideConditionScenarioFinished());
		m_GuideConditionMap.Add(13, new GuideConditionScenarioNotFinished());
		m_GuideConditionMap.Add(7, new GuideConditionWayPointArrived());
		m_GuideConditionMap.Add(9, new GuideConditionWayPointEventFinished());
		m_GuideConditionMap.Add(11, new GuideConditionXianJianCampEventFinished());
		m_GuideConditionMap.Add(23, new GuideCondtionIsChasmOpened());
		m_GuideConditionMap.Add(29, new GuideConditionIsYunShanEventPass());
		m_GuideConditionMap.Add(30, new GuideConditionMainTaskBlock());
		m_GuideConditionMap.Add(31, new GuideConditionIsSouShenEventPass());
		m_GuideConditionMap.Add(32, new GuideConditionHasSouShenHallNpc());
		m_GuideConditionMap.Add(33, new GuideConditionBattleNotInProcess());
		m_GuideConditionMap.Add(34, new GuideConditionXiYouRogueGameLevel());
		m_GuideConditionMap.Add(35, new GuideConditionCanShowDianCangBox());
	}

	public static bool CheckCondition(UserGuideTriggerConditionType p1, string p2, string p3)
	{
		if (m_GuideConditionMap.TryGetValue((int)p1, out var value))
		{
			return value.Check(p2, p3);
		}
		return false;
	}
}
