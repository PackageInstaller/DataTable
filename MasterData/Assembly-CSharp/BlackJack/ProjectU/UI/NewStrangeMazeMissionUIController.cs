using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class NewStrangeMazeMissionUIController : UIControllerBase
{
	private bool m_isShow;

	private List<int> m_allCompletedMissions = new List<int>();

	private readonly Dictionary<int, ILBGamePlayerProcessingMissionBase> m_completeMissionsDic = new Dictionary<int, ILBGamePlayerProcessingMissionBase>();

	private readonly Dictionary<int, ILBGamePlayerProcessingMissionBase> m_processeMissionsDic = new Dictionary<int, ILBGamePlayerProcessingMissionBase>();

	public GameObjectPool<StrangeMazeMissonItemController> m_missionPool = new GameObjectPool<StrangeMazeMissonItemController>();

	private MissionType m_missionType = MissionType.MissionType_DailyMission;

	private List<ILBGamePlayerProcessingMissionBase> m_allProcessingMissions = new List<ILBGamePlayerProcessingMissionBase>();

	private readonly List<ILBGamePlayerProcessingMissionBase> m_completedMissions = new List<ILBGamePlayerProcessingMissionBase>();

	private readonly List<ILBGamePlayerProcessingMissionBase> m_processingMissions = new List<ILBGamePlayerProcessingMissionBase>();

	private readonly List<ConfigDataMissionInfo> m_completedMissionInfos = new List<ConfigDataMissionInfo>();

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_panelState;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_blackBGButton;

	[AutoBind("./Detail/TabGroup/DaliyButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_daliyButton;

	[AutoBind("./Detail/TabGroup/ChallengeButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_challengeButton;

	[AutoBind("./Detail/ListScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_content;

	[AutoBind("./Detail/ListScrollView/Viewport/Content/MissionItemPrefab", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_missionItemPrefab;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_closeButton;

	[AutoBind("./Detail/ListScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_listScrollView;

	[AutoBind("./Detail/BGImages/ToggleBGGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_toggleBGGroup;

	private ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public void UpdateView()
	{
		m_missionType = MissionType.MissionType_StrangeMazeChallenge;
		if (!m_isShow)
		{
			m_panelState.SetToUIStateExtra("Show");
		}
		gameObject.SetActiveSafely(_1: true);
		m_isShow = true;
		ResetToTop();
		UpdateInfo();
	}

	public void UpdateInfo()
	{
		UpdateToggleGroup();
		UpdateList();
		StrangeMazeUtil.UpdateStrangeMazeMission();
	}

	public void ChangeTogglePanel(MissionType _1)
	{
		if (m_missionType == _1)
		{
			Debug.Log("ChangeTogglePanel, type is same");
			return;
		}
		m_missionType = _1;
		UpdateInfo();
	}

	private void CheckMissionType()
	{
		m_missionType = MissionType.MissionType_StrangeMazeChallenge;
		List<ILBGamePlayerProcessingMissionBase> list = m_playerContext.GamePlayer._0024TRD(MissionType.MissionType_StrangeMazeChallenge).ToList();
		if (list.Count == 0)
		{
			m_missionType = MissionType.MissionType_StrangeMazeDaily;
		}
		Debug.LogError("allProcessingMissions.Count  is" + list.Count);
	}

	public void Hide()
	{
		m_isShow = false;
		gameObject.SetActiveSafely(_1: false);
	}

	private void UpdateToggleGroup()
	{
	}

	private void SetBtnSel(Button _1, bool _1)
	{
		CommonUIStateController component = _1.GetComponent<CommonUIStateController>();
		if ((bool)component)
		{
			component.SetToUIStateExtra(_1 ? "Select" : "Unselect");
		}
	}

	private void ResetToTop()
	{
		m_listScrollView.normalizedPosition = Vector2.one;
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_missionPool.Setup(m_missionItemPrefab, m_content);
		m_closeButton.onClick.AddListener(OnBackCb);
		m_daliyButton.onClick.AddListener(OnDailyCb);
		m_challengeButton.onClick.AddListener(OnChallengeCb);
		m_missionItemPrefab.SetActiveSafely(_1: false);
	}

	private void UpdateListInfo()
	{
		int num = GameStaticVar.gamePlayer._0024FTD(OperationalActivityType.OperationalActivityType_StrangeMaze)?._0024dCe() ?? 0;
		m_allProcessingMissions = m_playerContext.GamePlayer._0024TRD(m_missionType).ToList();
		m_allCompletedMissions = m_playerContext.GamePlayer._0024uRD().ToList();
		m_completedMissions.Clear();
		m_processingMissions.Clear();
		m_completedMissionInfos.Clear();
		m_completeMissionsDic.Clear();
		m_processeMissionsDic.Clear();
		foreach (ILBGamePlayerProcessingMissionBase allProcessingMission in m_allProcessingMissions)
		{
			ConfigDataMissionInfo configDataMissionInfo = allProcessingMission._0024FBe();
			if (configDataMissionInfo == null || (!allProcessingMission._0024hBe() && configDataMissionInfo.IsClientHide) || configDataMissionInfo.RelatedActivityId != num)
			{
				continue;
			}
			if (allProcessingMission._0024hBe())
			{
				int groupId = configDataMissionInfo.GroupId;
				if (groupId != 0)
				{
					if (m_completeMissionsDic.ContainsKey(groupId))
					{
						if (m_completeMissionsDic.TryGetValue(groupId, out var value) && value._0024GBe() > configDataMissionInfo.ID)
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
					if (m_processeMissionsDic.TryGetValue(groupId2, out var value2) && value2._0024GBe() > configDataMissionInfo.ID)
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
			if (configDataMissionInfo2 != null && configDataMissionInfo2.MissionType == m_missionType && configDataMissionInfo2.RelatedActivityId == num)
			{
				m_completedMissionInfos.Add(configDataMissionInfo2);
			}
		}
	}

	private void UpdateList()
	{
		m_missionPool.Deactive();
		UpdateListInfo();
		List<ILBGamePlayerProcessingMissionBase> list = new List<ILBGamePlayerProcessingMissionBase>();
		list.AddRange(m_completedMissions);
		list.AddRange(m_processingMissions);
		foreach (ILBGamePlayerProcessingMissionBase item in list)
		{
			StrangeMazeMissonItemController strangeMazeMissonItemController = m_missionPool.Allocate();
			strangeMazeMissonItemController.RegisterItemGetRewardEvent(OnMissionCompleteButtonClick);
			strangeMazeMissonItemController.UpdateView(item);
		}
		foreach (ConfigDataMissionInfo completedMissionInfo in m_completedMissionInfos)
		{
			StrangeMazeMissonItemController strangeMazeMissonItemController2 = m_missionPool.Allocate();
			strangeMazeMissonItemController2.RegisterItemGetRewardEvent(OnMissionCompleteButtonClick);
			strangeMazeMissonItemController2.UpdateView(completedMissionInfo);
		}
	}

	private int Compare(ILBGamePlayerProcessingMissionBase _1, ILBGamePlayerProcessingMissionBase _1)
	{
		return _1._0024FBe().SortId - _1._0024FBe().SortId;
	}

	private void OnMissionCompleteButtonClick(int _1)
	{
		ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase = m_playerContext.GamePlayer._0024URD(_1);
		if (m_playerContext.GamePlayer._0024VsD(iLBGamePlayerProcessingMissionBase))
		{
			MessageBox.Show(ConfigDataUtils._0024KGb(StringTableId.StringTableId_DailyMissionGetReward_ArrestWarrantTicketFullTip), () =>
			{
				MissionCompletedConfirmReqNetTask missionCompletedConfirmReqNetTask2 = new MissionCompletedConfirmReqNetTask(_1);
				missionCompletedConfirmReqNetTask2.EventOnStop += OnMissionCompletedConfirmAck;
				missionCompletedConfirmReqNetTask2.Start();
			}, null);
		}
		else
		{
			MissionCompletedConfirmReqNetTask missionCompletedConfirmReqNetTask = new MissionCompletedConfirmReqNetTask(_1);
			missionCompletedConfirmReqNetTask.EventOnStop += OnMissionCompletedConfirmAck;
			missionCompletedConfirmReqNetTask.Start();
		}
	}

	private void OnMissionCompletedConfirmAck(Task _1)
	{
		if (!(_1 is MissionCompletedConfirmReqNetTask missionCompletedConfirmReqNetTask))
		{
			Debug.LogError("MissionCompletedConfirmReqNetTask == null");
		}
		else if (missionCompletedConfirmReqNetTask.IsNetworkError)
		{
			Debug.LogError("MissionCompletedConfirmReqNetTask.IsNetworkError");
		}
		else if (missionCompletedConfirmReqNetTask.Result == 0)
		{
			UpdateInfo();
			if (missionCompletedConfirmReqNetTask.Rewards.Count > 0)
			{
				ShowRewardUITask.StartUITask(missionCompletedConfirmReqNetTask.Rewards);
			}
			else if (GameStaticVar.gamePlayer._0024VsD(missionCompletedConfirmReqNetTask.MissionInfo))
			{
				CommonLogicUtil.ConvertDropIdToBagItemBase(m_playerContext.GamePlayer._0024bSD(missionCompletedConfirmReqNetTask.MissionInfo._0024GBe()), out var _2);
				ShowRewardUITask.StartUITask(_2);
			}
		}
		else
		{
			CommonUtility.ShowErrorCodeStringInfo(missionCompletedConfirmReqNetTask.Result);
		}
	}

	private void OnBackCb()
	{
		m_isShow = false;
		gameObject.SetActiveSafely(_1: false);
	}

	private void OnDailyCb()
	{
		ChangeTogglePanel(MissionType.MissionType_StrangeMazeDaily);
	}

	private void OnChallengeCb()
	{
		ChangeTogglePanel(MissionType.MissionType_StrangeMazeChallenge);
	}
}
