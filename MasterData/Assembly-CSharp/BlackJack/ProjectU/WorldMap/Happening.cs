using System;
using System.Collections.Generic;
using System.Text;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.UI;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.WorldMap;

public class Happening
{
	public HappeningStep m_step;

	public int m_battleSceneId;

	public BattleType m_battleType;

	public bool m_skipPreCutScene;

	public bool m_skipPostCutScene;

	public int m_levelId;

	public WayPointEventInfo m_eventInfo;

	public WayPointInfo m_wayPointInfo;

	public WayPointInfo m_preWayPointInfo;

	public ConfigDataDialogueInfo m_dialogInfoBefore;

	public ConfigDataDialogueInfo m_dialogInfoAfter;

	public int m_videoBefore;

	public int m_videoAfter;

	public int m_dialogBeforeIndex;

	public ConfigDataRiftSectionInfo m_riftSectionInfo;

	public List<WorldMapStepActionBase> m_actionBase = new List<WorldMapStepActionBase>();

	public Action m_stepEndAction;

	public WorldMapStepActionPlayVideoBefore m_mapStepActionVideoPlayBefore = new WorldMapStepActionPlayVideoBefore();

	public WorldMapStepActionDialogBefore m_mapStepActionDoalogBefore = new WorldMapStepActionDialogBefore();

	public WorldMapStepActionBattle m_mapStepActionBattle = new WorldMapStepActionBattle();

	public WorldMapStepActionDialogAfter m_mapStepActionDoalogAfter = new WorldMapStepActionDialogAfter();

	public WorldMapStepActionMoveToWaypoint m_mapStepActionWayPoint = new WorldMapStepActionMoveToWaypoint();

	public WorldMapStepActionPrevWaypoint m_mapStepActionPreWayPoint = new WorldMapStepActionPrevWaypoint();

	public WorldMapStepActionBattleEnd m_mapStepActionBattleEnd = new WorldMapStepActionBattleEnd();

	public WorldMapStepActionPlayVideo m_mapStepActionVideoPlayBattleEnd = new WorldMapStepActionPlayVideo();

	public List<WorldMapStepActionBase> ActionBase => m_actionBase;

	public Happening()
	{
		Clear();
	}

	public void Clear()
	{
		m_actionBase.Clear();
		m_step = HappeningStep.None;
		m_stepEndAction = null;
		m_wayPointInfo = null;
		m_preWayPointInfo = null;
		m_dialogInfoBefore = null;
		m_dialogInfoAfter = null;
		m_dialogBeforeIndex = 0;
		m_videoBefore = 0;
		m_videoAfter = 0;
		m_eventInfo = null;
		m_riftSectionInfo = null;
		m_battleSceneId = 0;
		m_battleType = BattleType.BattleType_None;
	}

	public void StepEnd()
	{
		if (m_stepEndAction != null)
		{
			m_stepEndAction();
		}
		Clear();
	}

	public void InitWayPointInfo(BattleType _1, WayPointEventInfo _1, WayPointInfo _1, WayPointInfo _1, int _1)
	{
		m_step = HappeningStep.Init;
		m_battleType = _1;
		m_battleSceneId = _1;
		m_eventInfo = _1;
		m_wayPointInfo = _1;
		m_preWayPointInfo = _1;
	}

	public void InitlizeDialogAndBattle(BattleType _1, int _1, ConfigDataDialogueInfo _1 = null, int _1 = 0, bool _1 = false, bool _1 = false)
	{
		m_step = HappeningStep.Init;
		m_battleType = _1;
		m_battleSceneId = _1;
		m_dialogInfoBefore = _1;
		m_videoBefore = _1;
		m_skipPreCutScene = _1;
		m_skipPostCutScene = _1;
		m_dialogBeforeIndex = 0;
		InitBeforeStep();
	}

	public void RecordBattleEndStep(BattleType _1, Dictionary<string, object> _1, bool _1)
	{
		m_step = HappeningStep.BattleEnd;
		m_battleType = _1;
		if (_1)
		{
			SetBattleWin(_1, _1);
		}
		else
		{
			SetBattleLose(_1, _1);
		}
	}

	private void SetBattleWin(BattleType _1, Dictionary<string, object> _1)
	{
		switch (_1)
		{
		case BattleType.BattleType_WayPointEvent:
		case BattleType.BattleType_WayPointRandomEvent:
		{
			object value5 = 0;
			if (_1.TryGetValue("WayPointEventId", out value5))
			{
				int num3 = (int)value5;
				ConfigDataWayPointEventInfo configDataWayPointEventInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(num3);
				if (configDataWayPointEventInfo != null)
				{
					AddVideoAction(configDataWayPointEventInfo.CutInVideoId);
					AddDialogAftAction(configDataWayPointEventInfo.DialogAfterId);
				}
			}
			break;
		}
		case BattleType.BattleType_Rift:
		{
			if (_1.TryGetValue("ConfigDataRiftSectionInfo", out var value2) && (ConfigDataRiftSectionInfo)value2 != null)
			{
				ConfigDataRiftSectionInfo configDataRiftSectionInfo = (ConfigDataRiftSectionInfo)value2;
				AddVideoAction(configDataRiftSectionInfo.CutInVideoId);
				AddDialogAftAction(configDataRiftSectionInfo.DialogAfterId);
			}
			break;
		}
		case BattleType.BattleType_UnrealSea:
		{
			if (_1.TryGetValue("UnRealSeaLevelId", out var value6))
			{
				int num4 = (int)value6;
				ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(num4);
				if (configDataUnrealSeaLevelInfo.UI == UnrealSeaUI.UnrealSeaUI_GreenSnake)
				{
					AddBattleEndAction(_1, _1, _1: true);
				}
				AddDialogAftAction(configDataUnrealSeaLevelInfo.DialogAfterId);
				AddVideoAction(configDataUnrealSeaLevelInfo.CutInVideoId);
			}
			break;
		}
		case BattleType.BattleType_MoziScenario:
		{
			if (_1.TryGetValue("sectionId", out var value8))
			{
				ConfigDataMoziBattleSectionInfo configDataMoziBattleSectionInfo = ConfigDataLoader.Instance.GetConfigDataMoziBattleSectionInfo((int)value8);
				if (configDataMoziBattleSectionInfo != null)
				{
					AddDialogAftAction(configDataMoziBattleSectionInfo.DialogAfterId);
				}
			}
			break;
		}
		case BattleType.BattleType_YunShan:
		case BattleType.BattleType_YunShanReview:
		{
			if (_1.TryGetValue("eventId", out var value3))
			{
				ConfigDataYunShanEventInfo configDataYunShanEventInfo = ConfigDataLoader.Instance.GetConfigDataYunShanEventInfo((int)value3);
				if (configDataYunShanEventInfo != null)
				{
					AddDialogAftAction(configDataYunShanEventInfo.DialogAfterId);
				}
			}
			break;
		}
		case BattleType.BattleType_BaoQingTian:
		{
			if (_1.TryGetValue("caseId", out var value7))
			{
				int num5 = (int)value7;
				ConfigDataBaoQingTianCaseInfo configDataBaoQingTianCaseInfo = ConfigDataLoader.Instance.GetConfigDataBaoQingTianCaseInfo(num5);
				if (configDataBaoQingTianCaseInfo != null)
				{
					AddDialogAftAction(configDataBaoQingTianCaseInfo.DialogAfterBattleId);
					AddVideoAction(configDataBaoQingTianCaseInfo.CutInVideoID);
				}
			}
			break;
		}
		case BattleType.BattleType_CliqueChallengeNormal:
		case BattleType.BattleType_CliqueChallengeChallenge:
		{
			if (_1.TryGetValue("LevelId", out var value4))
			{
				int num2 = (int)value4;
				ConfigDataCliqueChallengeLevelInfo configDataCliqueChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeLevelInfo(num2);
				if (configDataCliqueChallengeLevelInfo != null)
				{
					AddDialogAftAction(configDataCliqueChallengeLevelInfo.DialogAfterBattleId);
				}
			}
			break;
		}
		case BattleType.BattleType_YiJianLu:
		{
			if (_1.TryGetValue("LevelId", out var value))
			{
				int num = (int)value;
				ConfigDataSwordCompetitionPointInfo configDataSwordCompetitionPointInfo = ConfigDataLoader.Instance.GetConfigDataSwordCompetitionPointInfo(num);
				if (configDataSwordCompetitionPointInfo != null)
				{
					AddDialogAftAction(configDataSwordCompetitionPointInfo.DialogAfterId);
					AddVideoAction(configDataSwordCompetitionPointInfo.LoadOutVideoId);
				}
			}
			break;
		}
		case BattleType.BattleType_TearlessGate:
			OnTearlessGateEndAction(_1);
			break;
		case BattleType.BattleType_SouShenMonsterRefiner:
		case BattleType.BattleType_SouShenNormal:
		case BattleType.BattleType_SouShenBoss:
			OnSouShenEndAction(_1, _1);
			break;
		case BattleType.BattleType_RiftReview:
			OnRiftReviewEndAction(_1);
			break;
		case BattleType.BattleType_GDTribulation:
			OnGDTribulationEndAction(_1);
			break;
		}
		AddBattleEndAction(_1, _1, _1: true);
	}

	private void OnTearlessGateEndAction(Dictionary<string, object> _1)
	{
		if (_1.TryGetValue("LevelId", out var value))
		{
			int num = (int)value;
			ConfigDataTearlessGateEventInfo configDataTearlessGateEventInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateEventInfo(num);
			if (configDataTearlessGateEventInfo != null && configDataTearlessGateEventInfo.PostDialogId != 0 && !LocalUserConfig.Instance.Data.m_flopSkipDialgue)
			{
				AddDialogAftAction(configDataTearlessGateEventInfo.PostDialogId);
			}
		}
	}

	private void OnSouShenEndAction(BattleType _1, Dictionary<string, object> _1)
	{
		if (_1.TryGetValue("BattleParam", out var value) && value is SouShenBattleParam)
		{
			AddBattleEndAction(_1, _1, _1: true);
		}
	}

	private void OnRiftReviewEndAction(Dictionary<string, object> _1)
	{
		if (_1.TryGetValue("ConfigDataRiftReviewSectionInfo", out var value) && (ConfigDataRiftReviewSectionInfo)value != null)
		{
			ConfigDataRiftReviewSectionInfo configDataRiftReviewSectionInfo = (ConfigDataRiftReviewSectionInfo)value;
			AddVideoAction(configDataRiftReviewSectionInfo.CutInVideoId);
			ConfigDataRiftReviewLevelInfo configDataRiftReviewLevelInfo = ConfigDataLoader.Instance.GetConfigDataRiftReviewLevelInfo(configDataRiftReviewSectionInfo.RiftLevelId);
			ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(configDataRiftReviewLevelInfo.BattleSceneId);
			int completeBattleShowAchNum = RiftUtils.GetCompleteBattleShowAchNum(configDataBattleSceneInfo.BattleAchievementIds);
			if (configDataRiftReviewSectionInfo.AchievementCompleteDialogAfterId != 0 && completeBattleShowAchNum == configDataBattleSceneInfo.BattleAchievementIds.Count)
			{
				AddDialogAftAction(configDataRiftReviewSectionInfo.AchievementCompleteDialogAfterId);
			}
			else if (configDataRiftReviewSectionInfo.DialogAfterId != 0)
			{
				AddDialogAftAction(configDataRiftReviewSectionInfo.DialogAfterId);
			}
		}
	}

	private void OnGDTribulationEndAction(Dictionary<string, object> _1)
	{
		if (!_1.TryGetValue("LevelId", out var value))
		{
			return;
		}
		ConfigDataGDTribulationLevelInfo configDataGDTribulationLevelInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationLevelInfo((int)value);
		if (configDataGDTribulationLevelInfo != null)
		{
			int num = 0;
			switch (configDataGDTribulationLevelInfo.LevelType)
			{
			case GDTribulationLevelType.GDTribulationLevelType_NormalBattle:
				num = configDataGDTribulationLevelInfo.NormalBattleInfo.AfterDialogueId;
				break;
			case GDTribulationLevelType.GDTribulationLevelType_ChallengeBattle:
				num = configDataGDTribulationLevelInfo.ChallengeBattleInfo.AfterDialogueId;
				break;
			case GDTribulationLevelType.GDTribulationLevelType_BossBattle:
				num = configDataGDTribulationLevelInfo.BossBattleInfo.AfterDialogueId;
				break;
			}
			AddDialogAftAction(num);
		}
	}

	private void SetBattleLose(BattleType _1, Dictionary<string, object> _1)
	{
		m_actionBase.Clear();
		if (m_preWayPointInfo != null)
		{
			AddStepAction(m_mapStepActionPreWayPoint);
		}
		AddBattleEndAction(_1, _1, _1: false);
	}

	private void AddDialogAftAction(int _1)
	{
		bool flag = HappeningManager.IsOncePerformanceEnable();
		bool flag2 = HappeningManager.IsDialogOrScenePlayed(_1, BossPerformanceEnum.After_Dialog);
		ConfigDataDialogueInfo configDataDialogueInfo = ConfigDataLoader.Instance.GetConfigDataDialogueInfo(_1);
		if (configDataDialogueInfo != null && (!flag || !flag2))
		{
			AddStepAction(m_mapStepActionDoalogAfter);
			m_mapStepActionDoalogAfter.SetParam("DialogInfo", configDataDialogueInfo);
		}
	}

	private void AddVideoAction(int _1)
	{
		if (_1 != 0)
		{
			m_mapStepActionVideoPlayBattleEnd.VideoPath = _1;
			AddStepAction(m_mapStepActionVideoPlayBattleEnd);
		}
	}

	private void AddVideoActionBefore(int _1)
	{
		if (_1 != 0)
		{
			AddStepAction(m_mapStepActionVideoPlayBefore);
			m_mapStepActionVideoPlayBefore.SetParam("VideoPath", _1);
		}
	}

	private void AddBattleEndAction(BattleType _1, Dictionary<string, object> _1, bool _1)
	{
		m_mapStepActionBattleEnd.BattleType = _1;
		m_mapStepActionBattleEnd.IsWin = _1;
		m_mapStepActionBattleEnd.ClearParam();
		if (_1 != null && _1.Count > 0)
		{
			foreach (KeyValuePair<string, object> item in _1)
			{
				m_mapStepActionBattleEnd.SetParam(item.Key, item.Value);
			}
		}
		AddStepAction(m_mapStepActionBattleEnd);
	}

	public void SetBattleAfter(BattleType _1, int _1, ConfigDataDialogueInfo _1 = null, int _1 = -1)
	{
		m_step = HappeningStep.Battle;
		m_battleSceneId = _1;
		m_dialogInfoAfter = _1;
		m_videoAfter = _1;
		if (m_videoAfter > 0)
		{
			m_mapStepActionVideoPlayBattleEnd.VideoPath = m_videoAfter;
			m_actionBase.Add(m_mapStepActionVideoPlayBattleEnd);
		}
		if (m_dialogInfoAfter != null)
		{
			AddStepAction(m_mapStepActionDoalogAfter);
			m_mapStepActionDoalogAfter.SetParam("DialogInfo", m_dialogInfoAfter);
		}
		if (m_wayPointInfo != null && !m_actionBase.Contains(m_mapStepActionWayPoint))
		{
			AddStepAction(m_mapStepActionWayPoint);
			m_mapStepActionWayPoint.SetParam("WayPointEvent", m_eventInfo);
			m_mapStepActionWayPoint.SetParam("WayPointInfo", m_wayPointInfo);
		}
		if (m_battleSceneId != 0)
		{
			AddStepAction(m_mapStepActionBattleEnd);
			m_mapStepActionBattleEnd.BattleType = m_battleType;
		}
	}

	private bool AddStepAction(WorldMapStepActionBase _1)
	{
		if (!m_actionBase.Contains(_1))
		{
			m_actionBase.Add(_1);
			return true;
		}
		return false;
	}

	private void InitBeforeStep()
	{
		m_actionBase.Clear();
		if (m_wayPointInfo != null && m_eventInfo != null && m_eventInfo.m_eventConfInfo.CutInVideoIdBefore != 0)
		{
			m_videoBefore = m_eventInfo.m_eventConfInfo.CutInVideoIdBefore;
		}
		if (m_videoBefore != 0)
		{
			AddVideoActionBefore(m_videoBefore);
		}
		if (m_dialogInfoBefore != null)
		{
			AddStepAction(m_mapStepActionDoalogBefore);
			m_mapStepActionDoalogBefore.SetParam("DialogInfo", m_dialogInfoBefore);
			m_mapStepActionDoalogBefore.SetParam("WayPointEvent", m_eventInfo);
		}
		if (m_battleSceneId != 0)
		{
			m_mapStepActionBattle.SetParam("skipPreCutScene", m_skipPreCutScene);
			AddStepAction(m_mapStepActionBattle);
		}
		if (m_wayPointInfo != null)
		{
			AddStepAction(m_mapStepActionWayPoint);
			m_mapStepActionWayPoint.SetParam("WayPointEvent", m_eventInfo);
			m_mapStepActionWayPoint.SetParam("WayPointInfo", m_wayPointInfo);
		}
	}

	private void PrintSteps()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("[Happening] Steps:");
		for (int i = 0; i < m_actionBase.Count; i++)
		{
			WorldMapStepActionBase worldMapStepActionBase = m_actionBase.get_Item(i);
			stringBuilder.Append(i);
			stringBuilder.Append(" : ");
			stringBuilder.AppendLine(worldMapStepActionBase.Step.ToString());
		}
		Debug.Log(stringBuilder.ToString());
	}
}
