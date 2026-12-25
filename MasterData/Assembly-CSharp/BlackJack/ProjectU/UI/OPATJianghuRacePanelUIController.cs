using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class OPATJianghuRacePanelUIController : UIControllerBase
{
	private List<int> m_rankTabList = new List<int>();

	private int m_curRankTabIndex;

	private ConfigDataCliqueChallengeSMatchInfo m_matchInfo;

	private ILBOperationalActivityBase m_activityInfo;

	private RankingListType m_rankType;

	private OPATJiangHuRaceTopPanelUIController m_topPanelCtrl;

	private OPATJiangHuFastRankPanelUIController m_curFastPanel;

	private OPATJiangHuFastRankPanelUIController m_fastRankPanel1;

	private OPATJiangHuFastRankPanelUIController m_fastRankPanel2;

	private List<OPATJiangHuRaceMissionItemUIController> m_missionRewardList = new List<OPATJiangHuRaceMissionItemUIController>();

	private GameObjectPool<OPATJianghuRankRaceRewardItemUIController> m_rankRaceRewardPool = new GameObjectPool<OPATJianghuRankRaceRewardItemUIController>();

	private List<OPATJianghuRankRaceRewardItemUIController> m_rankRaceRewardList = new List<OPATJianghuRankRaceRewardItemUIController>();

	private float m_timeTicker;

	[AutoBind("./Button", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_leftChangeButton;

	[AutoBind("./Button01", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_rightChangeButton;

	[AutoBind("./FlagGroup/Button", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_gotoJianghuButton;

	[AutoBind("./TimeText/Time", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_timeText;

	[AutoBind("./TimeText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_timeRoot;

	[AutoBind("./ProgressBarGroup/Group/Text02", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_clearCountText;

	[AutoBind("./ProgressBarGroup/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_clearRewardScrollRect;

	[AutoBind("./ProgressBarGroup/ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_clearRewardRoot;

	[AutoBind("./ProgressBarGroup/ScrollView/Viewport/Content/BarRoot/ProgressBar", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_clearProcessImage;

	[AutoBind("./ProgressBarGroup/ScrollView/Viewport/Content/Item", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_clearRewardItem;

	[AutoBind("./FlagGroup/Head", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_missionRewardRoot;

	[AutoBind("./FlagGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_missionRewardTipText;

	[AutoBind("./ContentPrefabRoot/Content01", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_topRankPanelRoot;

	[AutoBind("./ContentPrefabRoot/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_faskRankPanelRoot;

	[AutoBind("./ContentPrefabRoot", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_panelPrefabRoot;

	[AutoBind("./ContentRoot/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_panelShowRoot;

	public ConfigDataCliqueChallengeSMatchInfo MatchInfo => m_matchInfo;

	public event Action<UserSummary> EventOnStrongCharBtnClick;

	public event Action EventOnGotoButtonClick;

	public event Action EventOnRefreshRedPoint;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_gotoJianghuButton", OnGotoButtonClick);
		SetButtonClickListener("m_leftChangeButton", OnLeftSwitchButtonClick);
		SetButtonClickListener("m_rightChangeButton", OnRightSwitchButtonClick);
		m_missionRewardList.Clear();
		foreach (GameObject child in m_missionRewardRoot.GetChildren())
		{
			if (child.name.Contains("Reward"))
			{
				OPATJiangHuRaceMissionItemUIController oPATJiangHuRaceMissionItemUIController = GameObjectUtility.AddControllerToGameObject<OPATJiangHuRaceMissionItemUIController>(child);
				oPATJiangHuRaceMissionItemUIController.Init();
				oPATJiangHuRaceMissionItemUIController.EventOnGetButtonClick += OnMissionRewardItemClick;
				m_missionRewardList.Add(oPATJiangHuRaceMissionItemUIController);
			}
		}
		GameObjectUtility.AddControllerToGameObject<OPATJianghuRankRaceRewardItemUIController>(m_clearRewardItem);
		m_rankRaceRewardPool.Setup(m_clearRewardItem, m_clearRewardRoot);
		m_clearRewardItem.SetActiveSafely(p2: false);
		m_topPanelCtrl = GameObjectUtility.AddControllerToGameObject<OPATJiangHuRaceTopPanelUIController>(m_topRankPanelRoot);
		m_topPanelCtrl.EventOnStrongCharBtnClick += OnPlayerStrongCharClickCb;
		m_topPanelCtrl.EventOnTopRankItemUpdate += OnTopRankItemUpdate;
		m_curFastPanel = null;
		GameObject p = GameObjectInstanteUtil.Instantiate(m_faskRankPanelRoot, m_panelPrefabRoot.transform);
		m_fastRankPanel1 = GameObjectUtility.AddControllerToGameObject<OPATJiangHuFastRankPanelUIController>(m_faskRankPanelRoot);
		m_fastRankPanel2 = GameObjectUtility.AddControllerToGameObject<OPATJiangHuFastRankPanelUIController>(p);
		m_fastRankPanel1.EventOnStrongCharBtnClick += OnPlayerStrongCharClickCb;
		m_fastRankPanel2.EventOnStrongCharBtnClick += OnPlayerStrongCharClickCb;
		m_panelPrefabRoot.SetActiveSafely(p2: false);
	}

	public void Init(ConfigDataCliqueChallengeSMatchInfo p1, ILBOperationalActivityBase p2)
	{
		m_matchInfo = p1;
		m_activityInfo = p2;
		m_topPanelCtrl.InitPanel(p1);
		m_rankType = JianghuPracticeUtil.GetFastRankType(p1.RacingCliqueType);
		m_rankTabList.Clear();
		m_rankTabList.Add(0);
		if (p1 != null)
		{
			List<int> levelListByStoryId = JianghuPracticeUtil.GetLevelListByStoryId((int)p1.RacingCliqueType, CliqueChallengeMode.CliqueChallengeMode_Challenge);
			m_rankTabList.AddRange(levelListByStoryId);
		}
		ConfigDataCliqueChallengeCliqueInfo configDataCliqueChallengeCliqueInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeCliqueInfo((int)p1.RacingCliqueType);
		m_missionRewardTipText.SetTextSafely(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_OPATJianghuRaceRankDescTip2), configDataCliqueChallengeCliqueInfo.Name));
	}

	public void UpdatePanel()
	{
		StopAllCoroutines();
		m_topPanelCtrl.transform.SetParent(m_panelShowRoot.transform);
		m_fastRankPanel1.transform.SetParent(m_panelPrefabRoot.transform);
		m_fastRankPanel2.transform.SetParent(m_panelPrefabRoot.transform);
		m_leftChangeButton.SetActiveSafely(p2: false);
		m_rightChangeButton.SetActiveSafely(p2: false);
		m_curRankTabIndex = 0;
		ResetShowContentPos();
		UpdateClearReward();
		CommonActivityRankUITask.SendRankingListReq(RankingListType.RankingListType_CliqueChallengeSMatchDaXia, (int)m_matchInfo.RacingCliqueType, (bool p1) =>
		{
			if (p1)
			{
				RefreshClearReward();
			}
		});
		m_topPanelCtrl.UpdatePanel();
		UpdateMissionRewardList();
		UpdateTime();
	}

	private void UpdateMissionRewardList()
	{
		RepeatedField<int> racingTaskIds = m_matchInfo.RacingTaskIds;
		for (int i = 0; i < m_missionRewardList.Count; i++)
		{
			if (i < racingTaskIds.Count)
			{
				m_missionRewardList.get_Item(i).SetActiveSafely(p2: true);
				m_missionRewardList.get_Item(i).UpdateItem(racingTaskIds.get_Item(i));
			}
			else
			{
				m_missionRewardList.get_Item(i).SetActiveSafely(p2: false);
			}
		}
	}

	private void UpdateClearReward()
	{
		RankingListInfo rankingListInfo = null;
		string p = RankingListHelper._0024Elb(RankingListType.RankingListType_CliqueChallengeSMatchDaXia, (int)m_matchInfo.RacingCliqueType);
		rankingListInfo = GameStaticVar.gamePlayer._0024NaD(p);
		m_rankRaceRewardList.Clear();
		m_rankRaceRewardPool.Deactive();
		int num = 0;
		foreach (RacingRewardItem racingReward in m_matchInfo.RacingRewards)
		{
			bool p2 = false;
			OPATJianghuRankRaceRewardItemUIController oPATJianghuRankRaceRewardItemUIController = m_rankRaceRewardPool.Allocate(out p2);
			if (p2)
			{
				oPATJianghuRankRaceRewardItemUIController.Init();
				oPATJianghuRankRaceRewardItemUIController.EventOnButtonClick += OnClearRewardItemClick;
			}
			m_rankRaceRewardList.Add(oPATJianghuRankRaceRewardItemUIController);
			oPATJianghuRankRaceRewardItemUIController.UpdateInfo(rankingListInfo?.RankCount ?? 0);
			oPATJianghuRankRaceRewardItemUIController.UpdateItem((int)m_matchInfo.RacingCliqueType, num, racingReward.UserNum, racingReward.DropId);
			num++;
		}
		RectTransform component = m_clearRewardRoot.GetComponent<RectTransform>();
		Vector2 anchoredPosition = component.anchoredPosition;
		anchoredPosition.x = 0f;
		component.anchoredPosition = anchoredPosition;
		m_clearProcessImage.fillAmount = 0f;
		m_clearCountText.SetTextSafely(rankingListInfo?.RankCount ?? 0);
		LayoutRebuilder.ForceRebuildLayoutImmediate(component);
		bool horizontal = component.rect.width > (component.parent as RectTransform).rect.width;
		m_clearRewardScrollRect.horizontal = horizontal;
	}

	private void UpdateTime()
	{
		m_timeTicker = 1f;
		if (m_activityInfo == null || m_matchInfo == null)
		{
			m_timeRoot.SetActiveSafely(p2: false);
			return;
		}
		m_timeRoot.SetActiveSafely(p2: true);
		m_timeText.SetTextSafely(UIUtility.TimeSpanToString(m_activityInfo._0024hke() - GameStaticVar.playerContext.GetCurrServerTime()));
	}

	private void RefreshClearReward(bool p1 = true)
	{
		RankingListInfo rankingListInfo = null;
		string p2 = RankingListHelper._0024Elb(RankingListType.RankingListType_CliqueChallengeSMatchDaXia, (int)m_matchInfo.RacingCliqueType);
		rankingListInfo = GameStaticVar.gamePlayer._0024NaD(p2);
		int num = -1;
		OPATJianghuRankRaceRewardItemUIController oPATJianghuRankRaceRewardItemUIController = null;
		foreach (OPATJianghuRankRaceRewardItemUIController rankRaceReward in m_rankRaceRewardList)
		{
			rankRaceReward.UpdateInfo(rankingListInfo?.RankCount ?? 0);
			rankRaceReward.RefreshItem();
			if (rankRaceReward.CanGetOrGot && num < rankRaceReward.Index)
			{
				num = rankRaceReward.Index;
				oPATJianghuRankRaceRewardItemUIController = rankRaceReward;
			}
		}
		if (rankingListInfo != null)
		{
			m_clearProcessImage.fillAmount = (float)(((oPATJianghuRankRaceRewardItemUIController != null) ? oPATJianghuRankRaceRewardItemUIController.Index : (-1)) + 1) * 1f / (float)m_matchInfo.RacingRewards.Count;
		}
		if (!p1)
		{
			return;
		}
		RectTransform component = m_clearRewardRoot.GetComponent<RectTransform>();
		RectTransform component2 = m_clearRewardRoot.transform.parent.GetComponent<RectTransform>();
		if (oPATJianghuRankRaceRewardItemUIController != null)
		{
			RectTransform component3 = oPATJianghuRankRaceRewardItemUIController.GetComponent<RectTransform>();
			_ = component3.anchoredPosition.x - component2.rect.width / 2f;
			_ = 0f;
			if (component3.anchoredPosition.x + component2.rect.width / 2f > component.rect.width)
			{
				_ = component.rect.width;
				_ = component2.rect.width;
			}
			Vector2 anchoredPosition = component.anchoredPosition;
			anchoredPosition.x = 0f;
			component.anchoredPosition = anchoredPosition;
		}
		m_clearCountText.SetTextSafely(rankingListInfo?.RankCount ?? 0);
	}

	private void OnTopRankItemUpdate(RankingListPlayerInfo p1)
	{
		m_leftChangeButton.SetActiveSafely(p1 != null);
		m_rightChangeButton.SetActiveSafely(p1 != null);
	}

	private void OnLeftSwitchButtonClick(UIControllerBase p1)
	{
		if (!m_topPanelCtrl.IsRankEmpty)
		{
			SwitchPanel(p1: true);
		}
	}

	private void OnRightSwitchButtonClick(UIControllerBase p1)
	{
		if (!m_topPanelCtrl.IsRankEmpty)
		{
			SwitchPanel(p1: false);
		}
	}

	private void OnMissionRewardItemClick(int p1)
	{
		MissionCompletedAllConfirmReqNetTask missionCompletedAllConfirmReqNetTask = new MissionCompletedAllConfirmReqNetTask(ConfigDataLoader.Instance.GetConfigDataMissionInfo(p1).MissionType);
		missionCompletedAllConfirmReqNetTask.EventOnStop += (Task task) =>
		{
			if (!(task is MissionCompletedAllConfirmReqNetTask missionCompletedAllConfirmReqNetTask2))
			{
				Debug.LogError($"JianghuSMatchGetRewardTask networkError {task.GetType().Name}");
			}
			else if (missionCompletedAllConfirmReqNetTask2.Result == 0)
			{
				ShowRewardUITask.StartUITask(missionCompletedAllConfirmReqNetTask2.Rewards);
				UpdateMissionRewardList();
				if (EventOnRefreshRedPoint != null)
				{
					EventOnRefreshRedPoint();
				}
			}
		};
		missionCompletedAllConfirmReqNetTask.Start();
	}

	private void SwitchPanel(bool p1)
	{
		if (m_panelShowRoot.GetChildren().Count() <= 1)
		{
			int nextTabIndex = GetNextTabIndex(!p1);
			UIControllerBase panelCtrlByIndex = GetPanelCtrlByIndex(m_curRankTabIndex);
			UIControllerBase panelCtrlByIndex2 = GetPanelCtrlByIndex(nextTabIndex);
			panelCtrlByIndex.transform.SetParent(m_panelShowRoot.transform);
			panelCtrlByIndex2.transform.SetParent(m_panelShowRoot.transform);
			if (p1)
			{
				panelCtrlByIndex2.transform.SetAsFirstSibling();
			}
			else
			{
				panelCtrlByIndex2.transform.SetAsLastSibling();
			}
			UpdateRankPanel(panelCtrlByIndex2, m_rankTabList.get_Item(nextTabIndex));
			RectTransform component = m_panelShowRoot.GetComponent<RectTransform>();
			Vector2 anchoredPosition = component.anchoredPosition;
			anchoredPosition.x = -1f * (p1 ? panelCtrlByIndex2.GetComponent<RectTransform>().rect.width : 0f);
			component.anchoredPosition = anchoredPosition;
			Vector2 anchoredPosition2 = component.anchoredPosition;
			anchoredPosition2.x = -1f * ((!p1) ? panelCtrlByIndex.GetComponent<RectTransform>().rect.width : 0f);
			StopAllCoroutines();
			StartCoroutine(DoSwitchPanel(p1, component.anchoredPosition, anchoredPosition2));
		}
	}

	private IEnumerator DoSwitchPanel(bool p1, Vector2 p2, Vector3 p3)
	{
		float totalTime = 0.8f;
		float time = 0f;
		RectTransform rootRect = m_panelShowRoot.GetComponent<RectTransform>();
		_ = rootRect.anchoredPosition;
		while (time <= totalTime)
		{
			time += Time.deltaTime;
			float num = Mathf.Clamp01(time / totalTime);
			int num2 = (int)Mathf.Lerp(p2.x, p3.x, num);
			Vector2 anchoredPosition = rootRect.anchoredPosition;
			anchoredPosition.x = num2;
			rootRect.anchoredPosition = anchoredPosition;
			yield return null;
		}
		int nextTabIndex = GetNextTabIndex(!p1);
		UIControllerBase panelCtrlByIndex = GetPanelCtrlByIndex(m_curRankTabIndex);
		UIControllerBase panelCtrlByIndex2 = GetPanelCtrlByIndex(nextTabIndex);
		panelCtrlByIndex.transform.SetParent(m_panelPrefabRoot.transform);
		if (panelCtrlByIndex2 is OPATJiangHuFastRankPanelUIController)
		{
			m_curFastPanel = panelCtrlByIndex2 as OPATJiangHuFastRankPanelUIController;
		}
		else
		{
			m_curFastPanel = null;
		}
		ResetShowContentPos();
		m_curRankTabIndex = GetNextTabIndex(!p1);
	}

	private void ResetShowContentPos()
	{
		RectTransform component = m_panelShowRoot.GetComponent<RectTransform>();
		Vector2 anchoredPosition = component.anchoredPosition;
		anchoredPosition.x = 0f;
		component.anchoredPosition = anchoredPosition;
	}

	private void UpdateRankPanel(UIControllerBase p1, int p2)
	{
		if (p1 is OPATJiangHuRaceTopPanelUIController)
		{
			(p1 as OPATJiangHuRaceTopPanelUIController).UpdatePanel();
		}
		else if (p1 is OPATJiangHuFastRankPanelUIController)
		{
			(p1 as OPATJiangHuFastRankPanelUIController).UpdatePanel(m_matchInfo, m_rankType, p2);
		}
	}

	private UIControllerBase GetPanelCtrlByIndex(int p1)
	{
		if (p1 == 0)
		{
			return m_topPanelCtrl;
		}
		if (p1 == m_curRankTabIndex)
		{
			if (m_curFastPanel != null)
			{
				return m_curFastPanel;
			}
			return m_fastRankPanel1;
		}
		if ((object)m_curFastPanel != m_fastRankPanel1)
		{
			return m_fastRankPanel1;
		}
		return m_fastRankPanel2;
	}

	private int GetNextTabIndex(bool p1)
	{
		int curRankTabIndex = m_curRankTabIndex;
		curRankTabIndex = ((!p1) ? (curRankTabIndex - 1) : (curRankTabIndex + 1));
		if (curRankTabIndex < 0)
		{
			curRankTabIndex = m_rankTabList.Count - 1;
		}
		else if (curRankTabIndex >= m_rankTabList.Count)
		{
			curRankTabIndex = 0;
		}
		return curRankTabIndex;
	}

	private void OnClearRewardItemClick(UIControllerBase p1)
	{
		OPATJianghuChallengePanelRewardItemUIController oPATJianghuChallengePanelRewardItemUIController = p1 as OPATJianghuChallengePanelRewardItemUIController;
		if (oPATJianghuChallengePanelRewardItemUIController == null)
		{
			return;
		}
		JianghuSMatchGetRewardTask jianghuSMatchGetRewardTask = new JianghuSMatchGetRewardTask(p1: false, (int)m_matchInfo.RacingCliqueType, oPATJianghuChallengePanelRewardItemUIController.Index);
		jianghuSMatchGetRewardTask.EventOnStop += (Task task) =>
		{
			if (!(task is JianghuSMatchGetRewardTask jianghuSMatchGetRewardTask2))
			{
				Debug.LogError($"JianghuSMatchGetRewardTask networkError {task.GetType().Name}");
			}
			else if (jianghuSMatchGetRewardTask2.Result == 0)
			{
				ShowRewardUITask.StartUITask(jianghuSMatchGetRewardTask2.RewardList);
				RefreshClearReward(p1: false);
				if (EventOnRefreshRedPoint != null)
				{
					EventOnRefreshRedPoint();
				}
			}
		};
		jianghuSMatchGetRewardTask.Start();
	}

	private void OnGotoButtonClick(UIControllerBase p1)
	{
		if (EventOnGotoButtonClick != null)
		{
			EventOnGotoButtonClick();
		}
	}

	private void OnPlayerStrongCharClickCb(UserSummary p1)
	{
		if (EventOnStrongCharBtnClick != null)
		{
			EventOnStrongCharBtnClick(p1);
		}
	}

	private void Update()
	{
		if (m_matchInfo != null && m_activityInfo != null && gameObject.activeSelf)
		{
			m_timeTicker -= Time.deltaTime;
			if (m_timeTicker < 0f)
			{
				UpdateTime();
			}
		}
	}
}
