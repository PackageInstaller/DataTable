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

public class MoziRoadMissionUIController : UIControllerBase
{
	public Action<int> EventOnRewardGetBtnClick;

	public Action<int> EventOnGotoBtnClick;

	public Action<int> EventOnMissionScoreRewardGetBtnClick;

	private List<ILBGamePlayerProcessingMissionBase> m_currentProcessingMissions = new List<ILBGamePlayerProcessingMissionBase>();

	private List<ILBGamePlayerProcessingMissionBase> m_currentCompletedMissions = new List<ILBGamePlayerProcessingMissionBase>();

	private List<ConfigDataMissionInfo> m_doneMissions = new List<ConfigDataMissionInfo>();

	private Dictionary<int, ILBGamePlayerProcessingMissionBase> m_completeMissionsGroupDic = new Dictionary<int, ILBGamePlayerProcessingMissionBase>();

	private Dictionary<int, ILBGamePlayerProcessingMissionBase> m_processingMissionsGroupDic = new Dictionary<int, ILBGamePlayerProcessingMissionBase>();

	private List<MoziRoadMissionScoreItemData> m_scoreDataList = new List<MoziRoadMissionScoreItemData>();

	private List<MoziRoadMissionScoreItemUIController> m_scoreItemList = new List<MoziRoadMissionScoreItemUIController>();

	private MoziRoadMissionUITask.MoziMissionType m_currMissionType;

	private bool m_hasWeeklyMission;

	private bool m_hasChallengeMission;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rootStateCtrl;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_blackBGBtn;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeBtn;

	[AutoBind("./Detail/ListScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public LoopVerticalScrollRect m_scrollView;

	[AutoBind("./Detail/ListScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_objectPool;

	[AutoBind("./Detail/ListScrollView/Viewport/MissionItemPrefab", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_missionPrefabObj;

	[AutoBind("./Detail/RightButtonGrey/MissionGrey0", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_mission0Grey;

	[AutoBind("./Detail/RightButtonGrey/MissionGrey1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_mission1Grey;

	[AutoBind("./Detail/RightButtonGrey/MissionGrey0", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_mission0GreyBtn;

	[AutoBind("./Detail/RightButtonGrey/MissionGrey1", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_mission1GreyBtn;

	[AutoBind("./Detail/RightButton/Mission0", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_weeklyMissionTabStateCtrl;

	[AutoBind("./Detail/RightButton/Mission1", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_challengeMissionTabStateCtrl;

	[AutoBind("./Detail/RightButton/Mission0", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_missionBtn0;

	[AutoBind("./Detail/RightButton/Mission1", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_missionBtn1;

	[AutoBind("./Detail/LimitedTimeTips", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_limitedTimeTips;

	[AutoBind("./Detail/LimitedTimeTips/TipsText", AutoBindAttribute.InitState.NotInit, false)]
	public Text FinishedTimeText;

	[AutoBind("./Detail/LimitedTimeTips/TimeGorup/TimeText", AutoBindAttribute.InitState.NotInit, false)]
	public Text RestTimeText;

	[AutoBind("./Detail/TitleText1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleText;

	[AutoBind("./Detail/RightButton/Mission0/RedMark00", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_redPoint1;

	[AutoBind("./Detail/RightButton/Mission1/RedMark01", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_redPoint2;

	[AutoBind("./Char", AutoBindAttribute.InitState.NotInit, false)]
	private FlatActorWrap m_actorWrap;

	[AutoBind("./Char/CharImg", AutoBindAttribute.InitState.NotInit, false)]
	private ImageActor m_imageActor;

	[AutoBind("./UnderPanel/NowPoint/ValuText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_currentScoreText;

	[AutoBind("./UnderPanel/Text1/ValuText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_scoreText1;

	[AutoBind("./UnderPanel/Text2/ValuText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_scoreText2;

	[AutoBind("./UnderPanel/Text3/ValuText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_scoreText3;

	[AutoBind("./UnderPanel/ItemGroup/Item1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_scoreItem1;

	[AutoBind("./UnderPanel/ItemGroup/Item2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_scoreItem2;

	[AutoBind("./UnderPanel/ItemGroup/Item3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_scoreItem3;

	[AutoBind("./DescGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_rewardTipText1;

	[AutoBind("./DescGroup/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_rewardTipText2;

	[AutoBind("./DescGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rewardTipRoot;

	private ProjectUPlayerContext playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_objectPool.EventOnPoolObjectCreated += OnMissionItemCreate;
		m_objectPool.CreatePools();
		m_missionPrefabObj.SetActiveSafely(p2: false);
		m_actorWrap.Init(m_imageActor);
		m_scoreItemList.Clear();
		InitScoreItem(0, m_scoreText1, m_scoreItem1);
		InitScoreItem(1, m_scoreText2, m_scoreItem2);
		InitScoreItem(2, m_scoreText3, m_scoreItem3);
	}

	public UIProcess GetUIProcess(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_rootStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public bool IsInShowState()
	{
		return m_rootStateCtrl.CheckCurrentUIState("Show");
	}

	public void InitMissionTab(bool p1, bool p2)
	{
		m_hasWeeklyMission = p1;
		m_hasChallengeMission = p2;
	}

	public void SetMissionType(MoziRoadMissionUITask.MoziMissionType p1)
	{
		if (m_currMissionType != p1)
		{
			m_currMissionType = p1;
			m_titleText.text = ((p1 == MoziRoadMissionUITask.MoziMissionType.Weekily) ? ConfigDataUtils._0024thb(StringTableId.StringTableId_MoziWeeklyMission) : ConfigDataUtils._0024thb(StringTableId.StringTableId_MoziChallengeMission));
			m_limitedTimeTips.SetActive(p1 == MoziRoadMissionUITask.MoziMissionType.Weekily);
			m_scrollView.RefillCells();
		}
	}

	public void UpdateView(bool p1, MoziRoadMissionUITask.MoziMissionType p2)
	{
		SetMissionType(p2);
		UpdateMissionData();
		UpdateTimeText();
		UpdateRedPoint();
		UpdateButtonState(p2);
		UpdateScoreRewardDate();
		UpdateScrollView(p1);
		UpdateScoreRewardView();
	}

	private void UpdateTimeText()
	{
		if (m_currMissionType == MoziRoadMissionUITask.MoziMissionType.Weekily)
		{
			ProjectUPlayerContext obj = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
			DateTime dateTime = obj.GamePlayer._0024dzd();
			DateTime currServerTime = obj.GetCurrServerTime();
			string arg = dateTime.ToString(ConfigDataUtils._0024thb(StringTableId.StringTableId_UnchartedActivityDateTimeFormat));
			FinishedTimeText.text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_MoziWeeklyMissionUpdateTime), arg);
			RestTimeText.text = UIUtility.TimeSpanToString2(dateTime - currServerTime);
		}
	}

	private void UpdateButtonState(MoziRoadMissionUITask.MoziMissionType p1)
	{
		m_mission0GreyBtn.SetActiveSafely(m_hasWeeklyMission);
		m_mission1GreyBtn.SetActiveSafely(m_hasChallengeMission);
		switch (p1)
		{
		case MoziRoadMissionUITask.MoziMissionType.Weekily:
			m_weeklyMissionTabStateCtrl.SetToUIStateExtra("Select");
			m_challengeMissionTabStateCtrl.SetToUIStateExtra(m_hasChallengeMission ? "UnSelect" : "Hide");
			break;
		case MoziRoadMissionUITask.MoziMissionType.Challenge:
			m_weeklyMissionTabStateCtrl.SetToUIStateExtra(m_hasWeeklyMission ? "UnSelect" : "Hide");
			m_challengeMissionTabStateCtrl.SetToUIStateExtra("Select");
			break;
		}
	}

	private void UpdateRedPoint()
	{
		if (m_redPoint1 != null)
		{
			m_redPoint1.SetActive(MoziRoadUtils.IsWeeklyMissionShowRedPoint(MoziRoadUITask.s_moziContentId));
		}
		if (m_redPoint2 != null)
		{
			m_redPoint2.SetActive(MoziRoadUtils.IsChallengeMissionShowRedPoint(MoziRoadUITask.s_moziContentId));
		}
	}

	private void UpdateScrollView(bool p1 = true)
	{
		m_scrollView.totalCount = m_currentCompletedMissions.Count + m_currentProcessingMissions.Count + m_doneMissions.Count;
		int p2 = ((!p1) ? Mathf.Min(m_scrollView.totalCount, m_scrollView.StartItemIndex) : 0);
		m_scrollView.RefillCells(p2, p1);
	}

	private void UpdateScoreRewardView()
	{
		int num = playerContext.GamePlayer._0024GAe(MoziRoadUITask.s_moziContentId);
		m_currentScoreText.text = num.ToString();
		ConfigDataMoziContent configDataMoziContent = ConfigDataLoader.Instance.GetConfigDataMoziContent(MoziRoadUITask.s_moziContentId);
		if (configDataMoziContent != null)
		{
			m_actorWrap.SetActor(configDataMoziContent.Spine, EFlatActorRootType.MoziRoad, EFlatActorResourceType.Picture);
		}
		for (int i = 0; i < m_scoreItemList.Count; i++)
		{
			MoziRoadMissionScoreItemUIController moziRoadMissionScoreItemUIController = m_scoreItemList.get_Item(i);
			if (i < m_scoreDataList.Count)
			{
				moziRoadMissionScoreItemUIController.SetShow(p1: true);
				moziRoadMissionScoreItemUIController.Refresh(m_scoreDataList.get_Item(i));
			}
			else
			{
				moziRoadMissionScoreItemUIController.SetShow(p1: false);
			}
		}
		string[] array = ConfigDataUtils._0024Shb(configDataMoziContent.MissionRewardTipStrKey).Split(new char[1] { '/' }, 2);
		if (array.Length != 0)
		{
			m_rewardTipRoot.SetActiveSafely(p2: true);
			if (m_rewardTipText1 != null)
			{
				m_rewardTipText1.SetTextSafely(array[0]);
			}
			if (m_rewardTipText2 != null)
			{
				m_rewardTipText2.SetTextSafely((array.Length > 1) ? array[1] : string.Empty);
			}
		}
		else
		{
			m_rewardTipRoot.SetActiveSafely(p2: false);
		}
	}

	private void UpdateScoreRewardDate()
	{
		m_scoreDataList.Clear();
		if (m_scoreDataList.Count < 1)
		{
			foreach (ConfigDataMoziTaskRewardInfo value in ConfigDataLoader.Instance.GetAllConfigDataMoziTaskRewardInfo().Values)
			{
				if (value.ContentId == MoziRoadUITask.s_moziContentId)
				{
					MoziRoadMissionScoreItemData moziRoadMissionScoreItemData = new MoziRoadMissionScoreItemData();
					moziRoadMissionScoreItemData.scoreConfig = value;
					m_scoreDataList.Add(moziRoadMissionScoreItemData);
				}
			}
		}
		for (int i = 0; i < m_scoreDataList.Count; i++)
		{
			m_scoreDataList.get_Item(i).rewardState = MoziRoadUtils.GetMissionScoreRewardState(MoziRoadUITask.s_moziContentId, m_scoreDataList.get_Item(i).scoreConfig.ID);
		}
	}

	private void UpdateMissionData()
	{
		m_currentProcessingMissions.Clear();
		m_currentCompletedMissions.Clear();
		m_doneMissions.Clear();
		m_completeMissionsGroupDic.Clear();
		m_processingMissionsGroupDic.Clear();
		foreach (ILBGamePlayerProcessingMissionBase item in playerContext.GamePlayer._0024MyD())
		{
			ConfigDataMissionInfo configDataMissionInfo = item._0024Gje();
			if (configDataMissionInfo == null || (configDataMissionInfo.MissionType != MissionType.MissionType_Mozi && configDataMissionInfo.MissionType != MissionType.MissionType_MoziDaily) || configDataMissionInfo.RelatedActivityId != MoziRoadUITask.s_moziActivityId || (m_currMissionType == MoziRoadMissionUITask.MoziMissionType.Weekily && !configDataMissionInfo.IsWeekly) || (m_currMissionType == MoziRoadMissionUITask.MoziMissionType.Challenge && configDataMissionInfo.IsWeekly) || (!item._0024ije() && configDataMissionInfo.IsClientHide))
			{
				continue;
			}
			if (item._0024ije())
			{
				int groupId = configDataMissionInfo.GroupId;
				if (groupId != 0)
				{
					if (m_completeMissionsGroupDic.TryGetValue(groupId, out var value))
					{
						if (value._0024Hje() > configDataMissionInfo.ID)
						{
							m_completeMissionsGroupDic.set_Item(groupId, item);
						}
					}
					else
					{
						m_completeMissionsGroupDic.Add(groupId, item);
					}
				}
				else
				{
					m_currentCompletedMissions.Add(item);
				}
				continue;
			}
			int groupId2 = configDataMissionInfo.GroupId;
			if (groupId2 != 0)
			{
				if (m_processingMissionsGroupDic.TryGetValue(groupId2, out var value2))
				{
					if (value2._0024Hje() > configDataMissionInfo.ID)
					{
						m_processingMissionsGroupDic.Add(groupId2, item);
					}
				}
				else
				{
					m_processingMissionsGroupDic.Add(groupId2, item);
				}
			}
			else
			{
				m_currentProcessingMissions.Add(item);
			}
		}
		m_currentCompletedMissions.AddRange(m_completeMissionsGroupDic.Values);
		m_currentCompletedMissions.Sort(Compare);
		m_currentProcessingMissions.AddRange(m_processingMissionsGroupDic.Values);
		m_currentProcessingMissions.Sort(Compare);
		foreach (int item2 in playerContext.GamePlayer._0024NyD())
		{
			ConfigDataMissionInfo configDataMissionInfo2 = ConfigDataLoader.Instance.GetConfigDataMissionInfo(item2);
			if (configDataMissionInfo2 != null && (configDataMissionInfo2.MissionType == MissionType.MissionType_Mozi || configDataMissionInfo2.MissionType == MissionType.MissionType_MoziDaily) && (m_currMissionType != MoziRoadMissionUITask.MoziMissionType.Weekily || configDataMissionInfo2.IsWeekly) && (m_currMissionType != MoziRoadMissionUITask.MoziMissionType.Challenge || !configDataMissionInfo2.IsWeekly) && configDataMissionInfo2.RelatedActivityId == MoziRoadUITask.s_moziActivityId)
			{
				m_doneMissions.Add(configDataMissionInfo2);
			}
		}
	}

	private int Compare(ILBGamePlayerProcessingMissionBase p1, ILBGamePlayerProcessingMissionBase p2)
	{
		int num = p2._0024Gje().MissionType - p1._0024Gje().MissionType;
		if (num != 0)
		{
			return num;
		}
		return p1._0024Gje().SortId - p2._0024Gje().SortId;
	}

	private void InitScoreItem(int p1, Text p2, GameObject p3)
	{
		MoziRoadMissionScoreItemUIController moziRoadMissionScoreItemUIController = GameObjectUtility.AddControllerToGameObject<MoziRoadMissionScoreItemUIController>(p3);
		moziRoadMissionScoreItemUIController.Init(p1, p2);
		moziRoadMissionScoreItemUIController.ActionOnGetReward = OnMissionScoreRewardGetBtnClick;
		m_scoreItemList.Add(moziRoadMissionScoreItemUIController);
	}

	private void OnMissionItemCreate(string p1, GameObject p2)
	{
		MoziRoadMissionItemUIController moziRoadMissionItemUIController = GameObjectUtility.AddControllerToGameObject<MoziRoadMissionItemUIController>(p2);
		moziRoadMissionItemUIController.EventOnUIItemUpdate = OnItemUpdate;
		moziRoadMissionItemUIController.EventOnGetBtnClick = OnRewardGetBtnClick;
		moziRoadMissionItemUIController.EventOnGoBtnClick = OnGotoBtnClick;
	}

	private void OnItemUpdate(MoziRoadMissionItemUIController p1, int p2)
	{
		if (!(p1 == null))
		{
			if (p2 < m_currentCompletedMissions.Count)
			{
				p1.UpdateView(m_currentCompletedMissions.get_Item(p2));
			}
			else if (p2 < m_currentCompletedMissions.Count + m_currentProcessingMissions.Count)
			{
				p1.UpdateView(m_currentProcessingMissions.get_Item(p2 - m_currentCompletedMissions.Count));
			}
			else if (p2 < m_currentCompletedMissions.Count + m_currentProcessingMissions.Count + m_doneMissions.Count)
			{
				p1.UpdateView(m_doneMissions.get_Item(p2 - m_currentCompletedMissions.Count - m_currentProcessingMissions.Count));
			}
		}
	}

	private void OnRewardGetBtnClick(int p1)
	{
		if (EventOnRewardGetBtnClick != null)
		{
			EventOnRewardGetBtnClick(p1);
		}
	}

	private void OnGotoBtnClick(int p1)
	{
		if (EventOnGotoBtnClick != null)
		{
			EventOnGotoBtnClick(p1);
		}
	}

	private void OnMissionScoreRewardGetBtnClick(int p1)
	{
		if (EventOnMissionScoreRewardGetBtnClick != null)
		{
			EventOnMissionScoreRewardGetBtnClick(p1);
		}
	}
}
