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
		m_missionPrefabObj.SetActiveSafely(_1: false);
		m_actorWrap.Init(m_imageActor);
		m_scoreItemList.Clear();
		InitScoreItem(0, m_scoreText1, m_scoreItem1);
		InitScoreItem(1, m_scoreText2, m_scoreItem2);
		InitScoreItem(2, m_scoreText3, m_scoreItem3);
	}

	public UIProcess GetUIProcess(bool _1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_rootStateCtrl, _1 ? "Show" : "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public bool IsInShowState()
	{
		return m_rootStateCtrl.CheckCurrentUIState("Show");
	}

	public void InitMissionTab(bool _1, bool _1)
	{
		m_hasWeeklyMission = _1;
		m_hasChallengeMission = _1;
	}

	public void SetMissionType(MoziRoadMissionUITask.MoziMissionType _1)
	{
		if (m_currMissionType != _1)
		{
			m_currMissionType = _1;
			m_titleText.text = ((_1 == MoziRoadMissionUITask.MoziMissionType.Weekily) ? ConfigDataUtils._0024nGb(StringTableId.StringTableId_MoziWeeklyMission) : ConfigDataUtils._0024nGb(StringTableId.StringTableId_MoziChallengeMission));
			m_limitedTimeTips.SetActive(_1 == MoziRoadMissionUITask.MoziMissionType.Weekily);
			m_scrollView.RefillCells();
		}
	}

	public void UpdateView(bool _1, MoziRoadMissionUITask.MoziMissionType _1)
	{
		SetMissionType(_1);
		UpdateMissionData();
		UpdateTimeText();
		UpdateRedPoint();
		UpdateButtonState(_1);
		UpdateScoreRewardDate();
		UpdateScrollView(_1);
		UpdateScoreRewardView();
	}

	private void UpdateTimeText()
	{
		if (m_currMissionType == MoziRoadMissionUITask.MoziMissionType.Weekily)
		{
			ProjectUPlayerContext obj = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
			DateTime dateTime = obj.GamePlayer._0024byd();
			DateTime currServerTime = obj.GetCurrServerTime();
			string arg = dateTime.ToString(ConfigDataUtils._0024nGb(StringTableId.StringTableId_UnchartedActivityDateTimeFormat));
			FinishedTimeText.text = string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_MoziWeeklyMissionUpdateTime), arg);
			RestTimeText.text = UIUtility.TimeSpanToString2(dateTime - currServerTime);
		}
	}

	private void UpdateButtonState(MoziRoadMissionUITask.MoziMissionType _1)
	{
		m_mission0GreyBtn.SetActiveSafely(m_hasWeeklyMission);
		m_mission1GreyBtn.SetActiveSafely(m_hasChallengeMission);
		switch (_1)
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

	private void UpdateScrollView(bool _1 = true)
	{
		m_scrollView.totalCount = m_currentCompletedMissions.Count + m_currentProcessingMissions.Count + m_doneMissions.Count;
		int num = ((!_1) ? Mathf.Min(m_scrollView.totalCount, m_scrollView.StartItemIndex) : 0);
		m_scrollView.RefillCells(num, _1);
	}

	private void UpdateScoreRewardView()
	{
		int num = playerContext.GamePlayer._0024EZD(MoziRoadUITask.s_moziContentId);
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
				moziRoadMissionScoreItemUIController.SetShow(_1: true);
				moziRoadMissionScoreItemUIController.Refresh(m_scoreDataList.get_Item(i));
			}
			else
			{
				moziRoadMissionScoreItemUIController.SetShow(_1: false);
			}
		}
		string[] array = ConfigDataUtils._0024MGb(configDataMoziContent.MissionRewardTipStrKey).Split(new char[1] { '/' }, 2);
		if (array.Length != 0)
		{
			m_rewardTipRoot.SetActiveSafely(_1: true);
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
			m_rewardTipRoot.SetActiveSafely(_1: false);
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
		foreach (ILBGamePlayerProcessingMissionBase item in playerContext.GamePlayer._0024KxD())
		{
			ConfigDataMissionInfo configDataMissionInfo = item._0024RHe();
			if (configDataMissionInfo == null || (configDataMissionInfo.MissionType != MissionType.MissionType_Mozi && configDataMissionInfo.MissionType != MissionType.MissionType_MoziDaily) || configDataMissionInfo.RelatedActivityId != MoziRoadUITask.s_moziActivityId || (m_currMissionType == MoziRoadMissionUITask.MoziMissionType.Weekily && !configDataMissionInfo.IsWeekly) || (m_currMissionType == MoziRoadMissionUITask.MoziMissionType.Challenge && configDataMissionInfo.IsWeekly) || (!item._0024tHe() && configDataMissionInfo.IsClientHide))
			{
				continue;
			}
			if (item._0024tHe())
			{
				int groupId = configDataMissionInfo.GroupId;
				if (groupId != 0)
				{
					if (m_completeMissionsGroupDic.TryGetValue(groupId, out var value))
					{
						if (value._0024SHe() > configDataMissionInfo.ID)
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
					if (value2._0024SHe() > configDataMissionInfo.ID)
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
		foreach (int item2 in playerContext.GamePlayer._0024LxD())
		{
			ConfigDataMissionInfo configDataMissionInfo2 = ConfigDataLoader.Instance.GetConfigDataMissionInfo(item2);
			if (configDataMissionInfo2 != null && (configDataMissionInfo2.MissionType == MissionType.MissionType_Mozi || configDataMissionInfo2.MissionType == MissionType.MissionType_MoziDaily) && (m_currMissionType != MoziRoadMissionUITask.MoziMissionType.Weekily || configDataMissionInfo2.IsWeekly) && (m_currMissionType != MoziRoadMissionUITask.MoziMissionType.Challenge || !configDataMissionInfo2.IsWeekly) && configDataMissionInfo2.RelatedActivityId == MoziRoadUITask.s_moziActivityId)
			{
				m_doneMissions.Add(configDataMissionInfo2);
			}
		}
	}

	private int Compare(ILBGamePlayerProcessingMissionBase _1, ILBGamePlayerProcessingMissionBase _1)
	{
		int num = _1._0024RHe().MissionType - _1._0024RHe().MissionType;
		if (num != 0)
		{
			return num;
		}
		return _1._0024RHe().SortId - _1._0024RHe().SortId;
	}

	private void InitScoreItem(int _1, Text _1, GameObject _1)
	{
		MoziRoadMissionScoreItemUIController moziRoadMissionScoreItemUIController = GameObjectUtility.AddControllerToGameObject<MoziRoadMissionScoreItemUIController>(_1);
		moziRoadMissionScoreItemUIController.Init(_1, _1);
		moziRoadMissionScoreItemUIController.ActionOnGetReward = OnMissionScoreRewardGetBtnClick;
		m_scoreItemList.Add(moziRoadMissionScoreItemUIController);
	}

	private void OnMissionItemCreate(string _1, GameObject _1)
	{
		MoziRoadMissionItemUIController moziRoadMissionItemUIController = GameObjectUtility.AddControllerToGameObject<MoziRoadMissionItemUIController>(_1);
		moziRoadMissionItemUIController.EventOnUIItemUpdate = OnItemUpdate;
		moziRoadMissionItemUIController.EventOnGetBtnClick = OnRewardGetBtnClick;
		moziRoadMissionItemUIController.EventOnGoBtnClick = OnGotoBtnClick;
	}

	private void OnItemUpdate(MoziRoadMissionItemUIController _1, int _1)
	{
		if (!(_1 == null))
		{
			if (_1 < m_currentCompletedMissions.Count)
			{
				_1.UpdateView(m_currentCompletedMissions.get_Item(_1));
			}
			else if (_1 < m_currentCompletedMissions.Count + m_currentProcessingMissions.Count)
			{
				_1.UpdateView(m_currentProcessingMissions.get_Item(_1 - m_currentCompletedMissions.Count));
			}
			else if (_1 < m_currentCompletedMissions.Count + m_currentProcessingMissions.Count + m_doneMissions.Count)
			{
				_1.UpdateView(m_doneMissions.get_Item(_1 - m_currentCompletedMissions.Count - m_currentProcessingMissions.Count));
			}
		}
	}

	private void OnRewardGetBtnClick(int _1)
	{
		if (EventOnRewardGetBtnClick != null)
		{
			EventOnRewardGetBtnClick(_1);
		}
	}

	private void OnGotoBtnClick(int _1)
	{
		if (EventOnGotoBtnClick != null)
		{
			EventOnGotoBtnClick(_1);
		}
	}

	private void OnMissionScoreRewardGetBtnClick(int _1)
	{
		if (EventOnMissionScoreRewardGetBtnClick != null)
		{
			EventOnMissionScoreRewardGetBtnClick(_1);
		}
	}
}
