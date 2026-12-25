using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class MissionUIController : UIControllerBase
{
	private readonly List<int> m_missions = new List<int>();

	private bool m_isUpdatePanelInfo = true;

	private MissionType m_missionType = MissionType.MissionType_DailyMission;

	private List<ILBGamePlayerProcessingMissionBase> m_allProcessingMissions = new List<ILBGamePlayerProcessingMissionBase>();

	private List<int> m_allCompletedMissions = new List<int>();

	private readonly List<ILBGamePlayerProcessingMissionBase> m_completedMissions = new List<ILBGamePlayerProcessingMissionBase>();

	private readonly List<ILBGamePlayerProcessingMissionBase> m_processingMissions = new List<ILBGamePlayerProcessingMissionBase>();

	private readonly List<ConfigDataMissionInfo> m_completedMissionInfos = new List<ConfigDataMissionInfo>();

	private readonly Dictionary<int, ILBGamePlayerProcessingMissionBase> m_completeMissionsDic = new Dictionary<int, ILBGamePlayerProcessingMissionBase>();

	private readonly Dictionary<int, ILBGamePlayerProcessingMissionBase> m_processeMissionsDic = new Dictionary<int, ILBGamePlayerProcessingMissionBase>();

	private MissionDailyScoreUIController m_dailyScoreCtrl;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_commonUIState;

	[AutoBind("./PanelList", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_panelUIState;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_closeButton;

	[AutoBind("./PanelList/LeftGroup", AutoBindAttribute.InitState.NotInit, false)]
	protected Transform m_dailyScorePanel;

	[AutoBind("./Margin/ToggleGroup/DailyToggle", AutoBindAttribute.InitState.NotInit, false)]
	protected ToggleEx m_dailyToggle;

	[AutoBind("./Margin/ToggleGroup/DailyToggle", AutoBindAttribute.InitState.NotInit, false)]
	protected RedPointComponent m_dailyRedPoint;

	[AutoBind("./Margin/ToggleGroup/ChallengeToggle", AutoBindAttribute.InitState.NotInit, false)]
	protected ToggleEx m_challengeToggle;

	[AutoBind("./Margin/ToggleGroup/ChallengeToggle", AutoBindAttribute.InitState.NotInit, false)]
	protected RedPointComponent m_challengeRedPoint;

	[AutoBind("./Margin/ToggleGroup/AchievementToggle", AutoBindAttribute.InitState.NotInit, false)]
	protected ToggleEx m_achievementToggle;

	[AutoBind("./Margin/ToggleGroup/AchievementToggle", AutoBindAttribute.InitState.NotInit, false)]
	protected RedPointComponent m_achievementRedPoint;

	[AutoBind("./GetAllRewardButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_getAllRewardButton;

	[AutoBind("./PanelList/ListScrollView/MissionItemPrefab", AutoBindAttribute.InitState.Inactive, false)]
	protected GameObject m_missionItem;

	[AutoBind("./PanelList/ListScrollView", AutoBindAttribute.InitState.NotInit, false)]
	protected LoopVerticalScrollRect m_verticalScrollRect;

	[AutoBind("./PanelList/ListScrollView", AutoBindAttribute.InitState.NotInit, false)]
	protected EasyObjectPool m_objectPool;

	[AutoBind("./PanelList/DailyListScrollView/MissionItemPrefab", AutoBindAttribute.InitState.Inactive, false)]
	protected GameObject m_dailyMissionItem;

	[AutoBind("./PanelList/DailyListScrollView", AutoBindAttribute.InitState.NotInit, false)]
	protected LoopVerticalScrollRect m_dailyVerticalScrollRect;

	[AutoBind("./PanelList/DailyListScrollView", AutoBindAttribute.InitState.NotInit, false)]
	protected EasyObjectPool m_dailyObjectPool;

	[AutoBind("./PlayerCurrency/Gold/Text", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_gold;

	[AutoBind("./PlayerCurrency/Crystal/Text", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_coin;

	[AutoBind("./PlayerCurrency/Energy/Text", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_physicalPower;

	public event Action<int> EventOnGetMissionReward;

	public event Action<int> EventOnGetDailyScoreMissionReward;

	public event Action<int> EventOnGoToButtonClick;

	public event Action<MissionType> EventOnToggleClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetToggleValueChangedListener("m_dailyToggle", OnDailyToggleClick);
		SetToggleValueChangedListener("m_challengeToggle", OnChallengeToggleClick);
		SetToggleValueChangedListener("m_achievementToggle", OnAchievementToggleClick);
		GameObjectUtility.AddControllerToGameObject<ScrollItemBaseUIController>(m_missionItem);
		GameObjectUtility.AddControllerToGameObject<MissionItemUIController>(m_missionItem);
		GameObjectUtility.AddControllerToGameObject<ScrollItemBaseUIController>(m_dailyMissionItem);
		GameObjectUtility.AddControllerToGameObject<DailyMissionItemUIController>(m_dailyMissionItem);
		m_objectPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
		m_objectPool.CreatePools();
		m_dailyObjectPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
		m_dailyObjectPool.CreatePools();
		m_dailyScoreCtrl = GameObjectUtility.AddControllerToGameObject<MissionDailyScoreUIController>(m_dailyScorePanel.gameObject);
		m_dailyScoreCtrl.EventOnGetDailyScoreMissionReward += OnDailyScoreMissionCompleteButtonClick;
	}

	public void SetToggleState(MissionType p1)
	{
		m_missionType = p1;
		m_isUpdatePanelInfo = false;
		m_dailyToggle.isOn = p1 == MissionType.MissionType_DailyMission;
		m_challengeToggle.isOn = p1 == MissionType.MissionType_Challenge;
		m_achievementToggle.isOn = p1 == MissionType.MissionType_Achievements;
		m_isUpdatePanelInfo = true;
	}

	public void UpdateView(List<ILBGamePlayerProcessingMissionBase> p1, List<int> p2, bool p3 = false)
	{
		m_missions.Clear();
		foreach (ILBGamePlayerProcessingMissionBase item2 in p1)
		{
			int item = item2._0024Hje();
			if (m_missions.Contains(item))
			{
				Debug.LogError("[DailyMisisonError] 任务列表中任务重复, MissionID: " + item);
				break;
			}
			if (p2.Contains(item))
			{
				Debug.LogError("[DailyMisisonError] 已完成和进行中的任务重复, MissionID: " + item);
				break;
			}
			m_missions.Add(item);
		}
		m_allProcessingMissions = p1;
		m_allCompletedMissions = p2;
		UpdateInfo(m_missionType, 0, p3: true, p3);
		int dailyMissionCanGetRewardCount = MissionUITask.GetDailyMissionCanGetRewardCount();
		int count = m_allProcessingMissions.FindAll((ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase) => iLBGamePlayerProcessingMissionBase._0024Gje().MissionType == MissionType.MissionType_Achievements && iLBGamePlayerProcessingMissionBase._0024ije()).Count;
		int count2 = m_allProcessingMissions.FindAll((ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase) => iLBGamePlayerProcessingMissionBase._0024Gje().MissionType == MissionType.MissionType_Challenge && iLBGamePlayerProcessingMissionBase._0024ije()).Count;
		int scoreMissionCanGetRewardCount = GetScoreMissionCanGetRewardCount();
		dailyMissionCanGetRewardCount += scoreMissionCanGetRewardCount;
		Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_MISSION_DAILY, dailyMissionCanGetRewardCount);
		Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_MISSION_ACHIEVEMENT, count);
		Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_MISSION_CHALLENGE, count2);
	}

	public UIProcess CreateShowUIProcess()
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_commonUIState, "Show", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateInfo(MissionType p1, int p2 = 0, bool p3 = true, bool p4 = false)
	{
		if (!m_isUpdatePanelInfo)
		{
			return;
		}
		m_missionType = p1;
		m_panelUIState.SetToUIStateExtra(p1 switch
		{
			MissionType.MissionType_Achievements => "Achievement", 
			MissionType.MissionType_DailyMission => "Daily", 
			_ => "Challenge", 
		});
		m_completedMissions.Clear();
		m_processingMissions.Clear();
		m_completedMissionInfos.Clear();
		m_completeMissionsDic.Clear();
		m_processeMissionsDic.Clear();
		foreach (ILBGamePlayerProcessingMissionBase allProcessingMission in m_allProcessingMissions)
		{
			ConfigDataMissionInfo configDataMissionInfo = allProcessingMission._0024Gje();
			if (configDataMissionInfo == null || configDataMissionInfo.MissionType != p1 || (!allProcessingMission._0024ije() && configDataMissionInfo.IsClientHide))
			{
				continue;
			}
			if (allProcessingMission._0024ije())
			{
				int groupId = configDataMissionInfo.GroupId;
				if (groupId != 0)
				{
					if (m_completeMissionsDic.ContainsKey(groupId))
					{
						if (m_completeMissionsDic.TryGetValue(groupId, out var value) && value._0024Hje() > configDataMissionInfo.ID)
						{
							m_completeMissionsDic.set_Item(groupId, allProcessingMission);
						}
					}
					else
					{
						m_completeMissionsDic.Add(groupId, allProcessingMission);
					}
				}
				else
				{
					m_completedMissions.Add(allProcessingMission);
				}
				continue;
			}
			int groupId2 = configDataMissionInfo.GroupId;
			if (groupId2 != 0)
			{
				if (m_processeMissionsDic.ContainsKey(groupId2))
				{
					if (m_processeMissionsDic.TryGetValue(groupId2, out var value2) && value2._0024Hje() > configDataMissionInfo.ID)
					{
						m_processeMissionsDic.set_Item(groupId2, allProcessingMission);
					}
				}
				else
				{
					m_processeMissionsDic.Add(groupId2, allProcessingMission);
				}
			}
			else
			{
				m_processingMissions.Add(allProcessingMission);
			}
		}
		foreach (KeyValuePair<int, ILBGamePlayerProcessingMissionBase> item in m_completeMissionsDic)
		{
			m_completedMissions.Add(item.Value);
		}
		foreach (KeyValuePair<int, ILBGamePlayerProcessingMissionBase> item2 in m_processeMissionsDic)
		{
			m_processingMissions.Add(item2.Value);
		}
		m_completedMissions.Sort(Compare);
		m_processingMissions.Sort(Compare);
		foreach (int allCompletedMission in m_allCompletedMissions)
		{
			ConfigDataMissionInfo configDataMissionInfo2 = ConfigDataLoader.Instance.GetConfigDataMissionInfo(allCompletedMission);
			if (configDataMissionInfo2 != null && configDataMissionInfo2.MissionType == m_missionType)
			{
				m_completedMissionInfos.Add(configDataMissionInfo2);
			}
		}
		int totalCount = m_completedMissions.Count + m_processingMissions.Count + m_completedMissionInfos.Count;
		if (m_missionType != MissionType.MissionType_DailyMission)
		{
			m_verticalScrollRect.totalCount = totalCount;
			m_verticalScrollRect.RefillCells(p2, p3);
		}
		else
		{
			m_dailyVerticalScrollRect.totalCount = totalCount;
			m_dailyVerticalScrollRect.RefillCells(p2, p3);
		}
		int num = GetScoreMissionCanGetRewardCount() + m_completedMissions.Count;
		m_getAllRewardButton.SetActiveSafely(m_missionType == MissionType.MissionType_DailyMission && num > 0);
		if (m_missionType == MissionType.MissionType_DailyMission)
		{
			m_dailyScoreCtrl.UpdateView(p4);
		}
	}

	private int GetScoreMissionCanGetRewardCount()
	{
		ConfigDataDailyMissionScoreRewardInfo dailyMissionScoreCnf = GetDailyMissionScoreCnf();
		int num = dailyMissionScoreCnf?.ScoreList.Count ?? 0;
		int num2 = 0;
		for (int i = 0; i < num; i++)
		{
			num2 += (CangetDailyMissionScore(dailyMissionScoreCnf.ScoreList.get_Item(i)) ? 1 : 0);
		}
		return num2;
	}

	public static bool CangetDailyMissionScore(int p1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return false;
		}
		bool flag = projectUPlayerContext.GamePlayer._0024Izd(p1);
		bool flag2 = projectUPlayerContext.GamePlayer._0024izd() >= p1;
		return !flag & flag2;
	}

	public static ConfigDataDailyMissionScoreRewardInfo GetDailyMissionScoreCnf()
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return null;
		}
		return ConfigDataDailyMissionScoreRewardInfo.GetRewardInfo(projectUPlayerContext.GamePlayer._0024uYD());
	}

	private int Compare(ILBGamePlayerProcessingMissionBase p1, ILBGamePlayerProcessingMissionBase p2)
	{
		return p1._0024Gje().SortId - p2._0024Gje().SortId;
	}

	private void OnPoolObjectCreated(string p1, GameObject p2)
	{
		MissionItemUIController component = p2.gameObject.GetComponent<MissionItemUIController>();
		component.Init();
		component.RegisterItemGetRewardEvent(OnMissionCompleteButtonClick);
		component.RegisterItemGoToButtonClickEvent(OnMissionItemGoToButtonClick);
		component.RegisterItemNeedFillEvent(OnMissionItemNeedFill);
	}

	private void OnMissionItemNeedFill(UIControllerBase p1)
	{
		MissionItemUIController missionItemUIController = p1 as MissionItemUIController;
		if (missionItemUIController == null)
		{
			return;
		}
		int itemIndex = missionItemUIController.ScrollItemCtrl.ItemIndex;
		if (itemIndex < m_completedMissions.Count)
		{
			ILBGamePlayerProcessingMissionBase p2 = m_completedMissions.get_Item(itemIndex);
			missionItemUIController.UpdateView(p2);
			return;
		}
		if (itemIndex < m_completedMissions.Count + m_processingMissions.Count)
		{
			ILBGamePlayerProcessingMissionBase p3 = m_processingMissions.get_Item(itemIndex - m_completedMissions.Count);
			missionItemUIController.UpdateView(p3);
			return;
		}
		if (itemIndex < m_completedMissions.Count + m_processingMissions.Count + m_completedMissionInfos.Count)
		{
			int index = itemIndex - m_completedMissions.Count - m_processingMissions.Count;
			missionItemUIController.UpdateView(m_completedMissionInfos.get_Item(index));
			return;
		}
		throw new IndexOutOfRangeException("任务列表下标溢出！");
	}

	private void OnMissionCompleteButtonClick(int p1)
	{
		if (EventOnGetMissionReward != null)
		{
			EventOnGetMissionReward(p1);
		}
	}

	private void OnDailyScoreMissionCompleteButtonClick(int p1)
	{
		if (EventOnGetDailyScoreMissionReward != null)
		{
			EventOnGetDailyScoreMissionReward(p1);
		}
	}

	private void OnMissionItemGoToButtonClick(int p1)
	{
		if (EventOnGoToButtonClick != null)
		{
			EventOnGoToButtonClick(p1);
		}
	}

	private void OnDailyToggleClick(UIControllerBase p1, bool p2)
	{
		if (p2)
		{
			UpdateInfo(MissionType.MissionType_DailyMission);
			if (EventOnToggleClick != null)
			{
				EventOnToggleClick(MissionType.MissionType_DailyMission);
			}
		}
	}

	private void OnChallengeToggleClick(UIControllerBase p1, bool p2)
	{
		if (p2)
		{
			UpdateInfo(MissionType.MissionType_Challenge);
			if (EventOnToggleClick != null)
			{
				EventOnToggleClick(MissionType.MissionType_Challenge);
			}
		}
	}

	private void OnAchievementToggleClick(UIControllerBase p1, bool p2)
	{
		if (p2)
		{
			UpdateInfo(MissionType.MissionType_Achievements);
			if (EventOnToggleClick != null)
			{
				EventOnToggleClick(MissionType.MissionType_Achievements);
			}
		}
	}
}
