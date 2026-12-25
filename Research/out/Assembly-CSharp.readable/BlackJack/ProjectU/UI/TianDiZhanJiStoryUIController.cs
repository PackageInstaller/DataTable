using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class TianDiZhanJiStoryUIController : UIControllerBase
{
	public TianDiZhanJiStoryGameViewController m_gameCtrl;

	public TianDiZhanJiMissionCompleteUIController m_missionCompleteCtrl;

	public TianDiZhanJiStoryReviewUIController m_storyReviewCtrl;

	private int m_currScene;

	private int m_currWaypointIndex;

	private int m_endWaypoint;

	private string m_currPlayerName;

	private bool m_isPlayerReady;

	private List<ILBGamePlayerProcessingMissionBase> m_missionDatas = new List<ILBGamePlayerProcessingMissionBase>();

	private List<TianDiZhanJiStoryMissionItemUIController> m_missionItemCtrls = new List<TianDiZhanJiStoryMissionItemUIController>();

	private List<TianDiZhanJiWaypointData> m_waypointDatas = new List<TianDiZhanJiWaypointData>();

	public CanvasGroup m_topCanvasGroup;

	[AutoBind("./FrameBG", AutoBindAttribute.InitState.NotInit, false)]
	public CanvasGroup m_BgCanvasGroup;

	[AutoBind("./BottomCenterPanel", AutoBindAttribute.InitState.NotInit, false)]
	public CanvasGroup m_bottomCanvasGroup;

	[AutoBind("./CenterGroup/GameingPanel", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_gamePanel;

	[AutoBind("./CenterGroup/GameingPanel/MissionCompletePanel", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_missionCompletePanel;

	[AutoBind("./CenterGroup/GameingPanel/ReviewPanel", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_storyReviewPanel;

	[AutoBind("./CenterGroup/GameingPanel/RightTopGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rightTopStateCtrl;

	[AutoBind("./CenterGroup/GameingPanel/RightTopGroup/ReviewButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_reviewBtn;

	[AutoBind("./FrameBG/LeftButtonGroup/PlayButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_playBtn;

	[AutoBind("./FrameBG/RightBottomButtonGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_attackBtnStateCtrl;

	[AutoBind("./FrameBG/RightBottomButtonGroup/AttackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_attackBtn;

	[AutoBind("./FrameBG/RightBottomButtonGroup/PickUpButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_pickUpBtn;

	[AutoBind("./FrameBG/RightBottomButtonGroup/ConversationButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_talkBtn;

	[AutoBind("./FrameBG/RightBottomButtonGroup/EnergyGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_btnEnergyGroup;

	[AutoBind("./FrameBG/RightBottomButtonGroup/EnergyGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_energyTxt;

	[AutoBind("./BottomCenterPanel/GamingPanel", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_bottomCenterStateCtrl;

	[AutoBind("./BottomCenterPanel/GamingPanel/TopGroup/MissionGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_missionTabStateCtrl;

	[AutoBind("./BottomCenterPanel/GamingPanel/TopGroup/MissionGroup", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_missionTab;

	[AutoBind("./BottomCenterPanel/GamingPanel/MissionScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_missionScrollView;

	[AutoBind("./BottomCenterPanel/GamingPanel/MissionScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_missionRoot;

	[AutoBind("./BottomCenterPanel/GamingPanel/MissionScrollView/Viewport/Content/MissionItemPrefab", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_missionPrefabObj;

	[AutoBind("./BottomCenterPanel/GamingPanel/CompleteGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_missionCompleteGroup;

	public ProjectUPlayerContext playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public int currWaypoint
	{
		get
		{
			if (m_currWaypointIndex < 0 || m_currWaypointIndex >= m_waypointDatas.Count)
			{
				return 1;
			}
			return m_waypointDatas.get_Item(m_currWaypointIndex).ID;
		}
	}

	public int nextWaypoint
	{
		get
		{
			int num = m_currWaypointIndex + 1;
			if (num < 0 || num >= m_waypointDatas.Count)
			{
				return 1;
			}
			return m_waypointDatas.get_Item(num).ID;
		}
	}

	public int prevWaypoint
	{
		get
		{
			int num = m_currWaypointIndex - 1;
			if (num < 0 || num >= m_waypointDatas.Count)
			{
				return 1;
			}
			return m_waypointDatas.get_Item(num).ID;
		}
	}

	public event Action<ILBGamePlayerProcessingMissionBase> EventOnGetMissionReward;

	public event Action<int> EventOnReview;

	public event Action<int> EventOnNpcInteractive;

	public event Action<int> EventOnTransfer;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_playBtn", OnPlayBtnClick);
		SetButtonClickListener("m_attackBtn", OnAttackBtnClick);
		SetButtonClickListener("m_pickUpBtn", OnAttackBtnClick);
		SetButtonClickListener("m_talkBtn", OnAttackBtnClick);
		SetButtonClickListener("m_reviewBtn", OnReviewBtnClick);
		SetButtonLongPressingListener("leftArrow", (UIControllerBase p1) =>
		{
			MovePlayerLeft();
		});
		SetButtonLongPressingListener("rightArrow", (UIControllerBase p1) =>
		{
			MovePlayerRight();
		});
		m_missionCompleteCtrl = GameObjectUtility.AddControllerToGameObject<TianDiZhanJiMissionCompleteUIController>(m_missionCompletePanel);
		m_missionCompleteCtrl.EventOnCloseBtnClick += OnMissionCompleteCloseBtnClick;
		m_storyReviewCtrl = GameObjectUtility.AddControllerToGameObject<TianDiZhanJiStoryReviewUIController>(m_storyReviewPanel);
		m_storyReviewCtrl.SetButtonClickListener("m_blackBgBtn", OnStoryReviewCloseBtnClick);
		m_storyReviewCtrl.SetButtonClickListener("m_closeBtn", OnStoryReviewCloseBtnClick);
		m_storyReviewCtrl.EventOnReview += OnReviewStory;
		m_gameCtrl = GameObjectUtility.AddControllerToGameObject<TianDiZhanJiStoryGameViewController>(m_gamePanel);
		TianDiZhanJiStoryGameViewController gameCtrl = m_gameCtrl;
		gameCtrl.EventOnClickNpcBubble = (Action<int>)Delegate.Combine(gameCtrl.EventOnClickNpcBubble, new Action<int>(OnNpcInteractive));
	}

	public override void Clear()
	{
		base.Clear();
		m_missionCompleteCtrl.Clear();
		m_storyReviewCtrl.Clear();
		m_gameCtrl.Clear();
		m_missionCompleteCtrl.EventOnCloseBtnClick -= OnMissionCompleteCloseBtnClick;
		m_storyReviewCtrl.EventOnReview -= OnReviewStory;
		TianDiZhanJiStoryGameViewController gameCtrl = m_gameCtrl;
		gameCtrl.EventOnClickNpcBubble = (Action<int>)Delegate.Remove(gameCtrl.EventOnClickNpcBubble, new Action<int>(OnNpcInteractive));
	}

	public void InitView()
	{
		m_topCanvasGroup.blocksRaycasts = true;
		m_BgCanvasGroup.blocksRaycasts = true;
		m_bottomCanvasGroup.blocksRaycasts = true;
		m_missionCompleteCtrl.SetActiveSafely(p2: false);
		m_storyReviewCtrl.SetActiveSafely(p2: false);
		m_rightTopStateCtrl.SetToUIStateExtra("ReviewButton", p2: true);
	}

	public void RefreshView(bool p1 = true)
	{
		UpdateMissions();
		UpdateWaypoints();
		RefreshMissionUI();
		RefreshPlayBtn();
		RefreshAttackBtn();
		RefreshGameView();
	}

	public void RefreshMission()
	{
		UpdateMissions();
		RefreshMissionUI();
	}

	public void ShowMissionComplete(ILBGamePlayerProcessingMissionBase p1, bool p2)
	{
		m_topCanvasGroup.blocksRaycasts = false;
		m_BgCanvasGroup.blocksRaycasts = false;
		m_bottomCanvasGroup.blocksRaycasts = false;
		m_missionCompleteCtrl.m_rootStateCtrl.SetToUIStateExtra("ShowCompleted", !p2, p2);
		m_missionCompleteCtrl.RefreshView(p1);
	}

	public void CloseMissionComplete(bool p1)
	{
		m_topCanvasGroup.blocksRaycasts = true;
		m_BgCanvasGroup.blocksRaycasts = true;
		m_bottomCanvasGroup.blocksRaycasts = true;
		m_missionCompleteCtrl.SetActiveSafely(p2: false);
	}

	public void ShowStoryReview(bool p1)
	{
		m_topCanvasGroup.blocksRaycasts = false;
		m_BgCanvasGroup.blocksRaycasts = false;
		m_bottomCanvasGroup.blocksRaycasts = false;
		m_storyReviewCtrl.m_rootStateCtrl.SetToUIStateExtra("Show", !p1, p1);
		m_storyReviewCtrl.RefreshView();
	}

	public void CloseStoryReview(bool p1)
	{
		m_topCanvasGroup.blocksRaycasts = true;
		m_BgCanvasGroup.blocksRaycasts = true;
		m_bottomCanvasGroup.blocksRaycasts = true;
		m_storyReviewCtrl.m_rootStateCtrl.SetToUIStateExtra("Close", !p1, p1);
	}

	public void MovePlayerLeft()
	{
		m_gameCtrl.MovePlayer(-1);
	}

	public void MovePlayerRight()
	{
		m_gameCtrl.MovePlayer(1);
	}

	public bool HasNextWaypoint()
	{
		return m_currWaypointIndex < m_waypointDatas.Count - 1;
	}

	public TianDiZhanJiWaypointData GetWaypointData(int p1)
	{
		for (int i = 0; i < m_waypointDatas.Count; i++)
		{
			if (m_waypointDatas.get_Item(i).ID == p1)
			{
				return m_waypointDatas.get_Item(i);
			}
		}
		return null;
	}

	public TianDiZhanJiWaypointData GetCurrentWaypointData()
	{
		if (m_currWaypointIndex < 0 || m_currWaypointIndex >= m_waypointDatas.Count)
		{
			return null;
		}
		return m_waypointDatas.get_Item(m_currWaypointIndex);
	}

	public TianDiZhanJiWaypointData GetNextWaypointData()
	{
		int num = m_currWaypointIndex + 1;
		if (num < 0 || num >= m_waypointDatas.Count)
		{
			return null;
		}
		return m_waypointDatas.get_Item(num);
	}

	public void CompleteWaypointEvent(int p1)
	{
		OnCompleteWaypoint(p1);
	}

	public void DoTransfer(int p1)
	{
		UpdateWaypoints();
		RefreshPlayBtn();
		RefreshAttackBtn();
		RefreshGameView();
	}

	public void HandleMissionUpdate(ILBGamePlayerProcessingMissionBase p1)
	{
		Debug.Log($"[TianDiZhanJi]TianDiZhanJiStoryUIController.HandleMissionUpdate  Start.");
		if (!m_missionCompleteCtrl.m_blackBgBtn.gameObject.activeInHierarchy && p1 != null)
		{
			ConfigDataMissionInfo configDataMissionInfo = p1._0024Gje();
			if (configDataMissionInfo != null && configDataMissionInfo.MissionType == MissionType.MissionType_TianDiZhanJi && configDataMissionInfo.RelatedActivityId == TianDiZhanJiUtils.GetActivityId())
			{
				RefreshMission();
				Debug.Log($"[TianDiZhanJi]TianDiZhanJiStoryUIController.HandleMissionUpdate  Ok");
			}
		}
	}

	private void OnPlayBtnClick(UIControllerBase p1)
	{
		TianDiZhanJiUtils.TryRemoveStoryRedPoint();
		if (m_gameCtrl.isPlaying)
		{
			return;
		}
		if (m_isPlayerReady)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_TianDiZhanJiNeedCompleteEvent);
			m_gameCtrl.FocusPlayer(p1: false, 0.2f);
			return;
		}
		TianDiZhanJiWaypointData nextWaypointData = GetNextWaypointData();
		if (nextWaypointData == null)
		{
			return;
		}
		bool canInteractive = nextWaypointData.waypointType == TianDiZhanJiWaypointType.Dialog || nextWaypointData.waypointType == TianDiZhanJiWaypointType.Battle || nextWaypointData.waypointType == TianDiZhanJiWaypointType.TreasureBox;
		bool isServerEvent = canInteractive || nextWaypointData.waypointType == TianDiZhanJiWaypointType.EmptyEvent;
		if (isServerEvent && !TianDiZhanJiUtils.CanStartStoryWaypointEvent(nextWaypointData.ID))
		{
			return;
		}
		int p2 = (canInteractive ? 1 : 0);
		m_gameCtrl.PlayPlayerMove(currWaypoint, nextWaypoint, p2, () =>
		{
			m_isPlayerReady = true;
			if (canInteractive)
			{
				m_gameCtrl.ShowNpcBubble(nextWaypoint);
			}
			else if (isServerEvent)
			{
				OnNpcInteractive(nextWaypoint);
			}
			else
			{
				OnCompleteWaypoint(nextWaypoint);
			}
			RefreshPlayBtn();
			RefreshAttackBtn();
		});
	}

	private void OnAttackBtnClick(UIControllerBase p1)
	{
		OnNpcInteractive(nextWaypoint);
	}

	private void OnNpcInteractive(int p1)
	{
		if (p1 == nextWaypoint && m_isPlayerReady && EventOnNpcInteractive != null)
		{
			EventOnNpcInteractive(nextWaypoint);
		}
	}

	private void OnCompleteWaypoint(int p1)
	{
		if (p1 != nextWaypoint)
		{
			return;
		}
		if (m_isPlayerReady)
		{
			m_isPlayerReady = false;
			m_gameCtrl.HideNpcBubble(nextWaypoint);
			m_gameCtrl.ReclaimNpc(nextWaypoint);
			int num = m_currWaypointIndex + 1;
			if (num >= 0 && num < m_waypointDatas.Count)
			{
				m_waypointDatas.get_Item(num).state = TianDiZhanJiWaypointState.Completed;
			}
			if (m_endWaypoint == p1)
			{
				UpdateWaypoints();
				m_gameCtrl.LoadPlayer(m_currPlayerName, currWaypoint);
				m_gameCtrl.PlayPlayerMove(prevWaypoint, currWaypoint, 2, null);
			}
			else if (m_currWaypointIndex >= m_waypointDatas.Count - 2)
			{
				if (EventOnTransfer != null)
				{
					EventOnTransfer(currWaypoint);
				}
			}
			else
			{
				m_gameCtrl.PlayPlayerMove(currWaypoint, nextWaypoint, 2, null);
				m_currWaypointIndex = Mathf.Clamp(m_currWaypointIndex + 1, 0, m_waypointDatas.Count - 1);
			}
		}
		RefreshPlayBtn();
		RefreshAttackBtn();
	}

	private void OnReviewBtnClick(UIControllerBase p1)
	{
		ShowStoryReview(p1: true);
	}

	private void OnReviewStory(int p1)
	{
		CloseStoryReview(p1: true);
		if (EventOnReview != null)
		{
			EventOnReview(p1);
		}
	}

	private void OnMissionCompleteCloseBtnClick(ILBGamePlayerProcessingMissionBase p1)
	{
		CloseMissionComplete(p1: true);
		RefreshMission();
	}

	private void OnStoryReviewCloseBtnClick(UIControllerBase p1)
	{
		CloseStoryReview(p1: true);
	}

	private void RefreshPlayBtn()
	{
		m_playBtn.SetActiveSafely(currWaypoint != m_endWaypoint);
		if (currWaypoint == m_endWaypoint)
		{
			TianDiZhanJiUtils.TryRemoveStoryRedPoint();
		}
	}

	private void RefreshAttackBtn()
	{
		m_attackBtnStateCtrl.SetActiveSafely(m_isPlayerReady);
		if (!m_isPlayerReady)
		{
			return;
		}
		TianDiZhanJiWaypointData nextWaypointData = GetNextWaypointData();
		if (nextWaypointData != null)
		{
			if (nextWaypointData.waypointType == TianDiZhanJiWaypointType.Battle)
			{
				m_attackBtnStateCtrl.SetToUIStateExtra("AttackButton", p2: false, p3: false);
				m_btnEnergyGroup.SetActiveSafely(p2: true);
				m_energyTxt.text = GetEnergyCost(nextWaypointData.ID).ToString();
			}
			else if (nextWaypointData.waypointType == TianDiZhanJiWaypointType.Dialog)
			{
				m_attackBtnStateCtrl.SetToUIStateExtra("ConversationButton", p2: false, p3: false);
				m_btnEnergyGroup.SetActiveSafely(p2: false);
			}
			else if (nextWaypointData.waypointType == TianDiZhanJiWaypointType.TreasureBox)
			{
				m_attackBtnStateCtrl.SetToUIStateExtra("PickupButton", p2: false, p3: false);
				m_btnEnergyGroup.SetActiveSafely(p2: false);
			}
			else if (nextWaypointData.waypointType == TianDiZhanJiWaypointType.None || nextWaypointData.waypointType == TianDiZhanJiWaypointType.Transfer)
			{
				m_attackBtnStateCtrl.SetActiveSafely(p2: false);
			}
			else
			{
				m_attackBtnStateCtrl.SetToUIStateExtra("ConversationButton", p2: false, p3: false);
				m_btnEnergyGroup.SetActiveSafely(p2: false);
			}
		}
		else
		{
			m_attackBtnStateCtrl.SetToUIStateExtra("ConversationButton", p2: false, p3: false);
			m_btnEnergyGroup.SetActiveSafely(p2: false);
		}
	}

	private void RefreshMissionUI(bool p1 = true)
	{
		m_bottomCenterStateCtrl.SetToUIStateExtra("Show", p2: false, p3: false);
		m_missionTabStateCtrl.SetToUIStateExtra("Selected", p2: true, p3: false);
		m_missionPrefabObj.SetActiveSafely(p2: false);
		if (m_missionItemCtrls.Count < m_missionDatas.Count)
		{
			int num = m_missionDatas.Count - m_missionRoot.childCount;
			for (int i = 0; i < num; i++)
			{
				GameObjectInstanteUtil.Instantiate(m_missionPrefabObj, m_missionRoot);
			}
			m_missionItemCtrls.Clear();
			for (int j = 0; j < m_missionRoot.childCount; j++)
			{
				Transform child = m_missionRoot.GetChild(j);
				TianDiZhanJiStoryMissionItemUIController tianDiZhanJiStoryMissionItemUIController = child.GetComponent<TianDiZhanJiStoryMissionItemUIController>();
				if (tianDiZhanJiStoryMissionItemUIController == null)
				{
					tianDiZhanJiStoryMissionItemUIController = GameObjectUtility.AddControllerToGameObject<TianDiZhanJiStoryMissionItemUIController>(child.gameObject);
				}
				m_missionItemCtrls.Add(tianDiZhanJiStoryMissionItemUIController);
			}
		}
		for (int k = 0; k < m_missionItemCtrls.Count; k++)
		{
			m_missionItemCtrls.get_Item(k).SetActiveSafely(k < m_missionDatas.Count);
			if (k < m_missionDatas.Count)
			{
				m_missionItemCtrls.get_Item(k).RefreshView(m_missionDatas.get_Item(k));
			}
		}
		if (p1)
		{
			m_missionScrollView.verticalNormalizedPosition = 1f;
		}
		bool p2 = m_missionDatas.Count < 1;
		m_missionCompleteGroup.SetActiveSafely(p2);
		if (m_missionDatas.Count > 0 && m_missionDatas.get_Item(0)._0024ije() && EventOnGetMissionReward != null)
		{
			EventOnGetMissionReward(m_missionDatas.get_Item(0));
		}
	}

	private void RefreshGameView()
	{
		m_isPlayerReady = false;
		m_gameCtrl.ChangeScene(GetSceneName(m_currScene));
		m_gameCtrl.LoadPlayer(m_currPlayerName, currWaypoint);
		m_gameCtrl.LoadAllNpc(m_waypointDatas);
		m_gameCtrl.FocusPlayer(p1: false, 0.4f);
	}

	private void UpdateMissions()
	{
		int activityId = TianDiZhanJiUtils.GetActivityId();
		m_missionDatas.Clear();
		foreach (ILBGamePlayerProcessingMissionBase item in playerContext.GamePlayer._0024MyD())
		{
			ConfigDataMissionInfo configDataMissionInfo = item._0024Gje();
			if (configDataMissionInfo != null && configDataMissionInfo.MissionType == MissionType.MissionType_TianDiZhanJi && configDataMissionInfo.RelatedActivityId == activityId && (item._0024ije() || !configDataMissionInfo.IsClientHide))
			{
				if (item._0024ije())
				{
					m_missionDatas.Clear();
					m_missionDatas.Add(item);
					break;
				}
				m_missionDatas.Add(item);
			}
		}
		m_missionDatas.Sort(MissionCompare);
	}

	private int MissionCompare(ILBGamePlayerProcessingMissionBase p1, ILBGamePlayerProcessingMissionBase p2)
	{
		return p1._0024Gje().SortId - p2._0024Gje().SortId;
	}

	private void UpdateWaypoints()
	{
		m_currScene = 0;
		m_currWaypointIndex = 0;
		m_endWaypoint = -1;
		m_currPlayerName = TianDiZhanJiDefine.ActorRes_YinQianYang;
		m_isPlayerReady = false;
		ConfigDataTianDiZhanJiEntryInfo entryConf = TianDiZhanJiUtils.GetEntryConf();
		if (entryConf == null)
		{
			m_waypointDatas.Clear();
			return;
		}
		ConfigDataUnrealSeaSetting configDataUnrealSeaSetting = ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(entryConf.UnrealSeaId);
		if (configDataUnrealSeaSetting == null)
		{
			m_waypointDatas.Clear();
			return;
		}
		m_endWaypoint = configDataUnrealSeaSetting.EndID;
		int num = -1;
		int num2 = -1;
		for (int i = configDataUnrealSeaSetting.StartID; i <= configDataUnrealSeaSetting.EndID && playerContext.GamePlayer._0024Qae(i); i++)
		{
			num = i;
		}
		if (num == configDataUnrealSeaSetting.EndID)
		{
			m_currPlayerName = TianDiZhanJiDefine.ActorRes_JianXie;
		}
		else
		{
			m_currPlayerName = TianDiZhanJiDefine.ActorRes_YinQianYang;
		}
		if (num == -1)
		{
			num2 = configDataUnrealSeaSetting.StartID;
		}
		else
		{
			num2 = ((num != configDataUnrealSeaSetting.EndID) ? (num + 1) : configDataUnrealSeaSetting.EndID);
		}
		ConfigDataTianDiZhanJiWaypoint configDataTianDiZhanJiWaypoint = ConfigDataLoader.Instance.GetConfigDataTianDiZhanJiWaypoint(num2);
		if (configDataTianDiZhanJiWaypoint == null)
		{
			m_waypointDatas.Clear();
			return;
		}
		m_currScene = configDataTianDiZhanJiWaypoint.SceneID;
		ConfigDataTianDiZhanJiScene configDataTianDiZhanJiScene = ConfigDataLoader.Instance.GetConfigDataTianDiZhanJiScene(m_currScene);
		if (configDataTianDiZhanJiScene == null)
		{
			m_waypointDatas.Clear();
			return;
		}
		int p = 0;
		int num3 = num2;
		int num4 = num2;
		for (int num5 = num; num5 >= configDataUnrealSeaSetting.StartID; num5--)
		{
			configDataTianDiZhanJiWaypoint = ConfigDataLoader.Instance.GetConfigDataTianDiZhanJiWaypoint(num5);
			if (configDataTianDiZhanJiWaypoint == null || configDataTianDiZhanJiWaypoint.SceneID != m_currScene)
			{
				break;
			}
			num3 = num5;
		}
		for (int j = num2; j <= configDataUnrealSeaSetting.EndID; j++)
		{
			configDataTianDiZhanJiWaypoint = ConfigDataLoader.Instance.GetConfigDataTianDiZhanJiWaypoint(j);
			if (configDataTianDiZhanJiWaypoint == null || configDataTianDiZhanJiWaypoint.SceneID != m_currScene)
			{
				break;
			}
			num4 = j;
		}
		AddWaypointData(configDataTianDiZhanJiScene.EntryPointID, 0, ref p);
		for (int k = num3; k <= num4; k++)
		{
			AddWaypointData(k, 1, ref p);
		}
		if (configDataTianDiZhanJiScene.EndPointID > 0 && num4 != configDataUnrealSeaSetting.EndID)
		{
			AddWaypointData(configDataTianDiZhanJiScene.EndPointID, 2, ref p);
		}
		if (m_waypointDatas.Count > p)
		{
			m_waypointDatas.RemoveRange(p, m_waypointDatas.Count - p);
		}
		if (num == -1)
		{
			return;
		}
		for (int l = 0; l < m_waypointDatas.Count; l++)
		{
			if (m_waypointDatas.get_Item(l).ID == num)
			{
				m_currWaypointIndex = l;
				break;
			}
		}
	}

	private void AddWaypointData(int p1, int p2, ref int p3)
	{
		if (p3 >= m_waypointDatas.Count)
		{
			m_waypointDatas.Add(new TianDiZhanJiWaypointData());
		}
		ConfigDataTianDiZhanJiWaypoint configDataTianDiZhanJiWaypoint = ConfigDataLoader.Instance.GetConfigDataTianDiZhanJiWaypoint(p1);
		ConfigDataUnrealSeaInfo configDataUnrealSeaInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(p1);
		TianDiZhanJiWaypointData tianDiZhanJiWaypointData = m_waypointDatas.get_Item(p3);
		tianDiZhanJiWaypointData.ID = p1;
		tianDiZhanJiWaypointData.waypointType = GetWaypointType(p2, configDataTianDiZhanJiWaypoint, configDataUnrealSeaInfo);
		tianDiZhanJiWaypointData.npcName = ((configDataTianDiZhanJiWaypoint != null) ? configDataTianDiZhanJiWaypoint.Npc : string.Empty);
		if (tianDiZhanJiWaypointData.waypointType == TianDiZhanJiWaypointType.None || tianDiZhanJiWaypointData.waypointType == TianDiZhanJiWaypointType.Transfer)
		{
			tianDiZhanJiWaypointData.state = TianDiZhanJiWaypointState.Completed;
		}
		else
		{
			tianDiZhanJiWaypointData.state = (playerContext.GamePlayer._0024Qae(tianDiZhanJiWaypointData.ID) ? TianDiZhanJiWaypointState.Completed : TianDiZhanJiWaypointState.Incomplete);
		}
		p3++;
	}

	private TianDiZhanJiWaypointType GetWaypointType(int p1, ConfigDataTianDiZhanJiWaypoint p2, ConfigDataUnrealSeaInfo p3)
	{
		return p1 switch
		{
			0 => TianDiZhanJiWaypointType.None, 
			2 => TianDiZhanJiWaypointType.Transfer, 
			_ => TianDiZhanJiUtils.GetStoryWaypointType4UI(p3), 
		};
	}

	private string GetSceneName(int p1)
	{
		ConfigDataTianDiZhanJiScene configDataTianDiZhanJiScene = ConfigDataLoader.Instance.GetConfigDataTianDiZhanJiScene(p1);
		if (configDataTianDiZhanJiScene != null)
		{
			return configDataTianDiZhanJiScene.Prefab;
		}
		return string.Empty;
	}

	private int GetEnergyCost(int p1)
	{
		ConfigDataUnrealSeaInfo configDataUnrealSeaInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(p1);
		if (configDataUnrealSeaInfo == null)
		{
			return 0;
		}
		ConfigDataUnrealSeaBattleSectionInfo configDataUnrealSeaBattleSectionInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaBattleSectionInfo(configDataUnrealSeaInfo.BattleSectionId);
		if (configDataUnrealSeaBattleSectionInfo == null)
		{
			return 0;
		}
		ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(configDataUnrealSeaBattleSectionInfo.CompleteLevel);
		if (configDataUnrealSeaLevelInfo == null)
		{
			return 0;
		}
		if (!playerContext.GamePlayer._0024qae(configDataUnrealSeaLevelInfo.ID))
		{
			return configDataUnrealSeaLevelInfo.FirstEnergySuccess;
		}
		return configDataUnrealSeaLevelInfo.EnergySuccess;
	}

	private int GetEndWaypoint()
	{
		ConfigDataTianDiZhanJiEntryInfo entryConf = TianDiZhanJiUtils.GetEntryConf();
		if (entryConf == null)
		{
			return -1;
		}
		return ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(entryConf.UnrealSeaId)?.EndID ?? (-1);
	}
}
