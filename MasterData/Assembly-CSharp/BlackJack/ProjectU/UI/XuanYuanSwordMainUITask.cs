using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.ActivityCamp;
using BlackJack.ProjectU.Camp;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;

namespace BlackJack.ProjectU.UI;

public class XuanYuanSwordMainUITask(string p1) : UITask(p1)
{
	protected enum PipeLineStateMaskType
	{
		CloseUnityScene,
		ChainBreak
	}

	private int m_climbTowerActitvityId;

	private int m_climbTowerGameId;

	private Dictionary<int, bool> m_endingUnlockState = new Dictionary<int, bool>();

	private List<int> m_needUnlockEndingIdList = new List<int>();

	private XuanYuanSwordMainSceneTask m_sceneTask;

	private XuanYuanSwordMainUIController m_mainCtrl;

	private bool m_waitLoadScene;

	private bool m_waitPlayPv;

	private bool m_needReturnCamp;

	private bool m_isNeedPlayShowProcess;

	private bool m_isChainBreakWaitResultTask;

	public static string ParamKey_ClimbTowerGameId = "ClimbTowerGameId";

	public static string ParamKey_ClimbTowerActivityId = "ClimbTowerActivityId";

	public static string ParamKey_IsNeedCloseScene = "IsNeedCloseScene";

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "XuanYuanSwordMainUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/LinkagePrefab/XuanYuanSword_ABS/XuanYuanSwordMainUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "XuanYuanSwordMainUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.XuanYuanSwordMainUIController"),
			m_ctrlName = "XuanYuanSwordMainUIController"
		}
	};

	public static string TaskName = "XuanYuanSwordMainUITask";

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static void StartUITask(UIIntent p1, bool p2 = false)
	{
		if (!XuanYuanSwordMainUtil.IsXuanYuanSwordOpen())
		{
			Debug.LogError("XuanYuanSwordMainUITask.StartUITask XuanYuanSword is not running");
			return;
		}
		ILBOperationalActivityBase activityInfo = XuanYuanSwordMainUtil.GetActivityInfo();
		ConfigDataClimbTowerGameInfo curClimbTowerGameInfo = XuanYuanSwordMainUtil.GetCurClimbTowerGameInfo();
		if (activityInfo == null || curClimbTowerGameInfo == null)
		{
			Debug.LogError("XuanYuanSwordMainUITask.StartUITask not valid ConfigData");
			return;
		}
		ConfigDataClimbTowerActivityInfo configDataClimbTowerActivityInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerActivityInfo(activityInfo._0024Fke().OperationalActivityParms.get_Item(0).P1);
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, TaskName);
		uIIntentReturnable.SetParam(ParamKey_ClimbTowerGameId, curClimbTowerGameInfo.ID);
		uIIntentReturnable.SetParam(ParamKey_ClimbTowerActivityId, configDataClimbTowerActivityInfo.ID);
		uIIntentReturnable.SetParam(ParamKey_IsNeedCloseScene, p2);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, p2: true) is XuanYuanSwordMainUITask))
		{
			Debug.LogError("XuanYuanSwordMainUITask.StartUITask start fail");
		}
	}

	public static bool NeedReturnCamp()
	{
		if (UIManager.Instance.FindUITaskWithName(TaskName) is XuanYuanSwordMainUITask xuanYuanSwordMainUITask)
		{
			return xuanYuanSwordMainUITask.m_needReturnCamp;
		}
		return false;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		HandleUIAudio();
		if (CommonUITask.Instance != null)
		{
			CommonUITask.Instance.LockTeamInvite(ETeamInviteLockType.XuanYuanSword);
		}
		return base.OnStart(p1, p2);
	}

	protected override void OnStop()
	{
		if (CommonUITask.Instance != null)
		{
			CommonUITask.Instance.UnLockTeamInvite(ETeamInviteLockType.XuanYuanSword);
		}
		Singleton<EventManager>.Instance._0024zob<string>(EventID.UITask_OnPause, OnUITaskStopOrPause);
		Singleton<EventManager>.Instance._0024zob<string>(EventID.UITask_OnStop, OnUITaskStopOrPause);
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", null);
			m_mainCtrl.SetButtonClickListener("m_storeButton", null);
			m_mainCtrl.SetButtonClickListener("m_illustratedBookButton", null);
			m_mainCtrl.SetButtonClickListener("m_challengeRewardButton", null);
			m_mainCtrl.SetButtonClickListener("m_descButton", null);
			m_mainCtrl.SetButtonClickListener("m_talentTreeButton", null);
			m_mainCtrl.EventOnMainStoryButtonClick -= OnMainStoryButtonClick;
			m_mainCtrl.EventOnBossChallengeButtonClick -= OnBossChallengeButtonClick;
		}
		if (m_sceneTask != null)
		{
			m_sceneTask.Stop();
		}
		base.OnStop();
	}

	protected override void OnPause()
	{
		if (CommonUITask.Instance != null)
		{
			CommonUITask.Instance.UnLockTeamInvite(ETeamInviteLockType.XuanYuanSword);
		}
		Singleton<EventManager>.Instance._0024zob<string>(EventID.UITask_OnPause, OnUITaskStopOrPause);
		Singleton<EventManager>.Instance._0024zob<string>(EventID.UITask_OnStop, OnUITaskStopOrPause);
		base.OnPause();
		if (m_sceneTask != null)
		{
			m_sceneTask.Stop();
		}
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		HandleUIAudio();
		if (CommonUITask.Instance != null)
		{
			CommonUITask.Instance.LockTeamInvite(ETeamInviteLockType.XuanYuanSword);
		}
		return base.OnResume(p1, p2);
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		HandleUIAudio();
		return base.OnNewIntent(p1, p2);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as XuanYuanSwordMainUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_storeButton", OnStoreButtonClick);
			m_mainCtrl.SetButtonClickListener("m_illustratedBookButton", OnIllustratedBookButtonClick);
			m_mainCtrl.SetButtonClickListener("m_challengeRewardButton", OnChallengeRewardButtonClick);
			m_mainCtrl.SetButtonClickListener("m_descButton", OnDescButtonClick);
			m_mainCtrl.SetButtonClickListener("m_talentTreeButton", OnTalentTreeButtonClick);
			m_mainCtrl.EventOnMainStoryButtonClick += OnMainStoryButtonClick;
			m_mainCtrl.EventOnBossChallengeButtonClick += OnBossChallengeButtonClick;
		}
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		if (!m_currPipeLineCtx.m_isInitPipeLine)
		{
			return m_currPipeLineCtx.m_isTaskResume;
		}
		return true;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		return new List<string>();
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_isChainBreakWaitResultTask = false;
		}
		m_endingUnlockState.Clear();
		foreach (int unlockInterfaceEventId in ConfigDataLoader.Instance.GetConfigDataClimbTowerGameInfo(m_climbTowerGameId).UnlockInterfaceEventIds)
		{
			m_endingUnlockState.set_Item(unlockInterfaceEventId, m_playerContext.GamePlayer._0024opD(m_climbTowerGameId, unlockInterfaceEventId));
		}
		m_needUnlockEndingIdList.Clear();
		foreach (int key in m_endingUnlockState.Keys)
		{
			if (!m_playerContext.GamePlayer._0024xaD(GameFunctionType.GameFunctionType_ClimbTower, key) && m_endingUnlockState.get_Item(key))
			{
				m_needUnlockEndingIdList.Add(key);
				EnablePipelineStateMask(PipeLineStateMaskType.ChainBreak);
			}
		}
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			TryOpenFeding();
			m_isNeedPlayShowProcess = true;
		}
		PlayFirstEnterPv();
		UpdateRedPoint();
		HandleCampOrWorldMapTask();
		OpenBGSceneTask();
		ConfigDataClimbTowerGameInfo configDataClimbTowerGameInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerGameInfo(m_climbTowerGameId);
		m_mainCtrl.UpdateRemainChallengeTime(m_playerContext.GamePlayer._0024PpD(m_climbTowerGameId), configDataClimbTowerGameInfo.DailyChallengeCout);
		m_mainCtrl.UpdateButtonState(m_climbTowerGameId);
		if (m_sceneTask == null || !m_sceneTask.IsLoadComplete || m_waitLoadScene || m_waitPlayPv || !m_isNeedPlayShowProcess)
		{
			return;
		}
		m_isNeedPlayShowProcess = false;
		CommonUITask.Instance.HideFadeOutLoadingFadeIn();
		LoadingUITask.StopLoadingUITask();
		PlayUIProcess(m_mainCtrl.GetShowOrHideUIProcess(p1: true), p2: true, (UIProcess p1, bool p2) =>
		{
			if (p2)
			{
				OnShowProcessEnd();
			}
		});
	}

	protected override void OnTick()
	{
		if (m_sceneTask != null && m_sceneTask.IsLoadComplete && m_waitLoadScene)
		{
			m_sceneTask.SetActive(p1: true);
			m_sceneTask.InitScene(m_climbTowerGameId, m_endingUnlockState);
			m_waitLoadScene = false;
			if (State == TaskState.Running)
			{
				SceneManager.Instance.PopLayer(MainLayer);
				SceneManager.Instance.PushLayer(MainLayer);
			}
			StartUpdatePipeLine();
		}
		base.OnTick();
	}

	private void TryOpenFeding()
	{
		if (!(UIManager.Instance.FindUITaskWithName(typeof(LoadingUITask).Name) is LoadingUITask { State: TaskState.Running }))
		{
			CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(null, FadeStyle.Black, 0f);
		}
	}

	private bool PlayFirstEnterPv()
	{
		if (!m_currPipeLineCtx.m_isInitPipeLine && !m_currPipeLineCtx.m_isTaskResume)
		{
			return false;
		}
		if (!m_playerContext.GamePlayer._0024xaD(GameFunctionType.GameFunctionType_ClimbTower, m_climbTowerActitvityId))
		{
			m_playerContext.GamePlayer._0024ZaD(GameFunctionType.GameFunctionType_ClimbTower, m_climbTowerActitvityId);
			if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
			{
				ConfigDataClimbTowerActivityInfo configDataClimbTowerActivityInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerActivityInfo(m_climbTowerActitvityId);
				if (configDataClimbTowerActivityInfo == null)
				{
					return false;
				}
				ConfigDataCutInVideo configDataCutInVideo = ConfigDataLoader.Instance.GetConfigDataCutInVideo(configDataClimbTowerActivityInfo.CutInVideoID);
				if (configDataCutInVideo != null)
				{
					m_waitPlayPv = true;
					LoadingUITask.StopLoadingUITask();
					CommonUITask.Instance.m_videoCtrl.StartPlayVideo(configDataCutInVideo, () =>
					{
						m_waitPlayPv = false;
						StartUpdatePipeLine();
					});
					return true;
				}
			}
		}
		return false;
	}

	private void UpdateRedPoint()
	{
		int dayOfYear = m_playerContext.GetCurrServerTime().DayOfYear;
		m_playerContext.GamePlayer._0024bAD(GameFunctionType.GameFunctionType_ClimbTower, 0);
		m_playerContext.GamePlayer._0024AAD(GameFunctionType.GameFunctionType_ClimbTower, 0, dayOfYear);
		XuanYuanSwordMainUtil.RefreshRedPoint();
		bool flag = false;
		bool p = false;
		DateTime p2 = DateTime.MaxValue;
		XianJianChallengeUtils.GetBossChallegneOpen(ref p, ref p2);
		int p3 = 0;
		int p4 = 0;
		if (!p)
		{
			flag = false;
		}
		else if (m_playerContext.GamePlayer._0024BAD(GameFunctionType.GameFunctionType_BossChallengeBattle, p3, out p4))
		{
			if (p4 == 0)
			{
				flag = true;
			}
			flag = p4 != dayOfYear;
		}
		else
		{
			flag = true;
		}
		m_mainCtrl.m_bossChallengeRedPoint.SetActiveSafely(flag);
	}

	private void HandleCampOrWorldMapTask()
	{
		if ((!m_currPipeLineCtx.m_isInitPipeLine && !m_currPipeLineCtx.m_isTaskResume) || !IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.CloseUnityScene))
		{
			return;
		}
		if (WorldMapUtil.CurrentStateIsCamp)
		{
			if (CampMapTask.Instance != null)
			{
				m_needReturnCamp = true;
				WorldMapUtil.HideScene();
			}
		}
		else if (WorldMapUtil.CurrentStateIsActivityCamp)
		{
			if (ActivityCampMapTask.Instance != null)
			{
				m_needReturnCamp = true;
				WorldMapUtil.HideScene();
			}
		}
		else
		{
			m_needReturnCamp = false;
			WorldMapUtil.HideScene();
		}
	}

	private void OpenBGSceneTask()
	{
		if (!m_currPipeLineCtx.m_isInitPipeLine && !m_currPipeLineCtx.m_isTaskResume)
		{
			return;
		}
		if (m_sceneTask == null || m_sceneTask.State == TaskState.Stopped)
		{
			m_sceneTask = TaskManager.Instance.FindTaskByName<XuanYuanSwordMainSceneTask>(XuanYuanSwordMainSceneTask.TaskName);
			if (m_sceneTask == null)
			{
				m_sceneTask = new XuanYuanSwordMainSceneTask(XuanYuanSwordMainSceneTask.TaskName);
			}
			m_sceneTask.Start();
		}
		m_waitLoadScene = true;
	}

	private void OnShowProcessEnd()
	{
		if (XuanYuanSwordTowerClimbData.Instance.LastGameInfo != null && !XuanYuanSwordTowerClimbData.Instance.OpenedTowerResultUITask && m_playerContext.GamePlayer._0024xaD(GameFunctionType.GameFunctionType_ClimbTower, m_climbTowerActitvityId))
		{
			XuanYuanSwordTowerResultUITask.StartTask(null);
			if (IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.ChainBreak))
			{
				m_isChainBreakWaitResultTask = true;
			}
		}
		else
		{
			PlayEndUnlockAnim();
		}
	}

	private void OnUITaskStopOrPause(string p1)
	{
		if (p1 == typeof(XuanYuanSwordTowerResultUITask).Name)
		{
			PlayEndUnlockAnim();
		}
	}

	private void PlayEndUnlockAnim()
	{
		if (IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.ChainBreak) || m_isChainBreakWaitResultTask)
		{
			m_isChainBreakWaitResultTask = false;
			m_sceneTask.PlayChainBreak(m_needUnlockEndingIdList, OnChainBreakEnd);
		}
	}

	private void OnChainBreakEnd()
	{
		bool flag = false;
		foreach (int key in m_endingUnlockState.Keys)
		{
			if (!m_endingUnlockState.get_Item(key))
			{
				flag = true;
			}
		}
		if (!flag)
		{
			m_sceneTask.PlayWangZuoTurnBack();
		}
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_climbTowerGameId = uIIntentCustom.GetStructParam<int>(ParamKey_ClimbTowerGameId);
			m_climbTowerActitvityId = uIIntentCustom.GetStructParam<int>(ParamKey_ClimbTowerActivityId);
			if (uIIntentCustom.GetStructParam<bool>(ParamKey_IsNeedCloseScene))
			{
				EnablePipelineStateMask(PipeLineStateMaskType.CloseUnityScene);
			}
			uIIntentCustom.SetParam(ParamKey_IsNeedCloseScene, false);
			XuanYuanSwordTowerClimbData.Instance.TowerId = m_climbTowerGameId;
		}
		Singleton<EventManager>.Instance._0024Wob<string>(EventID.UITask_OnPause, OnUITaskStopOrPause);
		Singleton<EventManager>.Instance._0024Wob<string>(EventID.UITask_OnStop, OnUITaskStopOrPause);
	}

	protected bool IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType p1)
	{
		return m_currPipeLineCtx.IsNeedUpdate((int)p1);
	}

	protected void EnablePipelineStateMask(PipeLineStateMaskType p1)
	{
		GetPipeLineCtx().AddUpdateMask((int)p1);
	}

	private void HandleUIAudio()
	{
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		AudioPlayUtility.PlayBackGroundMusic("BGM_XuanYuanJian_TianZhiHen");
	}

	private void OnTalentTreeButtonClick(UIControllerBase p1)
	{
		Debug.Log("XuanYuanSwordMainUITask.OnTalentTreeButtonClick");
		XuanYuanSwordTalentTreeUITask.StartUITask(m_currIntent, m_climbTowerGameId);
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		Debug.Log("XuanYuanSwordMainUITask.OnBackButtonClick");
		if (!m_needReturnCamp)
		{
			WorldMapUtil.ShowScene();
			m_sceneTask.SetActive(p1: false);
			Pause();
			ReturnPrevUITask();
		}
		else
		{
			WorldMapUtil.ShowScene();
			m_sceneTask.SetActive(p1: false);
			Pause();
			ReturnPrevUITask();
		}
	}

	private void OnMainStoryButtonClick()
	{
		Debug.Log("XuanYuanSwordMainUITask.OnMainStoryButtonClick");
		XuanYuanSwordTowerEvents.CheckTeamAndOpenTower(m_climbTowerGameId, m_currIntent, (bool p1) =>
		{
			if (p1)
			{
				Pause();
			}
		});
	}

	private void OnBossChallengeButtonClick()
	{
		Debug.Log("XuanYuanSwordMainUITask.OnBossChallengeButtonClick");
		if (!XianJianChallengeUtils.CheckXianJianChallenge(p1: true))
		{
			AudioPlayUtility.PlayUISound("UI_General_ButtonClick_6");
			return;
		}
		Pause();
		AudioPlayUtility.PlayUISound("UI_XuanYuanJian_ShouLingZhan");
		XianJianChallengeUITask.StartUITask(m_currIntent);
		Debug.Log("XuanYuanSwordMainUITask.OnBossChallengeButtonClick");
	}

	private void OnStoreButtonClick(UIControllerBase p1)
	{
		Debug.Log("XuanYuanSwordMainUITask.OnStoreButtonClick");
		int? recycleStoreInstanceId = ConfigDataExchangeStoreHelper.GetRecycleStoreInstanceId(XuanYuanSwordMainUtil.GetActivityId());
		if (!recycleStoreInstanceId.HasValue)
		{
			Debug.LogError("ActivityCampUICtrl storeId is null !");
			return;
		}
		ExchangeStore exchangeStore = GameStaticVar.gamePlayer._0024Axd(recycleStoreInstanceId.Value);
		if (exchangeStore == null)
		{
			int? num = recycleStoreInstanceId;
			Debug.LogError("ActivityCampUICtrl storeInfo is null !!!" + num);
		}
		else if (ActivityStoreExchangeUITask.StartTask(exchangeStore, m_currIntent) != null)
		{
			Pause();
		}
	}

	private void OnChallengeRewardButtonClick(UIControllerBase p1)
	{
		Debug.Log("XuanYuanSwordMainUITask.OnChallengeRewardButtonClick");
		CommonActivityAchievementUITask.StartUITask(m_currIntent, MissionType.MissionType_ClimbTower, UpdateRedPoint);
	}

	private void OnIllustratedBookButtonClick(UIControllerBase p1)
	{
		Debug.Log("XuanYuanSwordMainUITask.OnIllustratedBookButtonClick");
		XYSTreasureCardUITask.StartUITask(new UIIntentReturnable(m_currIntent, typeof(XYSTreasureCardUITask).Name));
		Pause();
	}

	private void OnDescButtonClick(UIControllerBase p1)
	{
		Debug.Log("XuanYuanSwordMainUITask.OnDescButtonClick");
	}
}
