using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Camp;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Guide;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.Tick;
using BlackJack.ProjectU.UI;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace BlackJack.ProjectU.ActivityCamp;

public class ActivityCampMapTask(string p1) : MapSceneTaskBase(p1)
{
	private static int s_iCurrentActivityID = 0;

	private bool m_bEnterFadingFinish;

	private bool mbRetCampOrWorld;

	private static bool testb = false;

	private LayerDesc[] m_layerDes = new LayerDesc[0];

	public string msScenePrefab;

	public ActivityCampCamera mCameraCtrl;

	public ConfigDataCampInfo mCampConfig;

	public ActivityCampTimeLinePlayer mTimelinePlayer = new ActivityCampTimeLinePlayer();

	public bool mSceneChanged;

	public GameObject mCameraCtrlObj;

	private BattleSceneOverlay m_sceneOverlay;

	public ActivityCharacterSlotSetting[] mSlotSettings;

	public Transform[] mCameraPosTrans;

	public ConfigDataActivityCampTimeLine mStartTimeline;

	public ConfigDataActivityOperationInCamp mStartOperation;

	public ActivityCharacterSlotSetting mStartTimelineSlot;

	public ActivityCharacterSlotSetting mTriggerTimelineSlot;

	public List<int> mLocalTriggerTimeLineRecords = new List<int>();

	public int mStartOperationChrRefreshID;

	public bool mbLockInteraction;

	public ActivityCampUITask m_mapUITask;

	public ActivityCampCharacterUITask m_mapHudTask;

	public CampDialogueListTask m_dlgListTask;

	public float mUIShowDelayTime;

	public bool mUIShowOrHide;

	public bool mUIShowComplete;

	public bool RefreshCharacter;

	public int miRefreshingViewStep;

	public bool mbEnter;

	public bool mbRefreshQuest;

	public int mOperationId;

	public int mCharRefreshId;

	public int mSelectIndex;

	public int miReadyStep;

	public List<int> mRandomCharacters = new List<int>();

	public Dictionary<int, bool> usedCharacter = new Dictionary<int, bool>();

	public Dictionary<int, bool> usedGroup = new Dictionary<int, bool>();

	public static Dictionary<int, ActivityCampSlotType> showCharacterLst = new Dictionary<int, ActivityCampSlotType>();

	public List<string> dynamicResPrefab = new List<string>(16);

	public List<ActivityCharacterSlotSetting> usedSlottings = new List<ActivityCharacterSlotSetting>(8);

	public List<int> usedCheckGroup = new List<int>(8);

	public List<ActivityCharacterSlotSetting> trysetSlottings = new List<ActivityCharacterSlotSetting>(8);

	public List<ConfigDataActivityCharacterInCamp> tempvalidCfg = new List<ConfigDataActivityCharacterInCamp>(16);

	public Dictionary<ConfigDataActivityCharacterInCamp, bool> mRemainRefreshCamp = new Dictionary<ConfigDataActivityCharacterInCamp, bool>();

	private const int CampExpID = 402011300;

	private Func<bool> OnEnterEnd;

	public ActivityCampNetTask m_netTask = new ActivityCampNetTask();

	private static ActivityCampMapTask mInstance;

	public static bool IsActive
	{
		get
		{
			if (mInstance == null)
			{
				return false;
			}
			return mInstance.State == TaskState.Running;
		}
	}

	public ActivityCampCharacterUITask HudUITask => m_mapHudTask;

	public static ActivityCampMapTask Instance => mInstance;

	public bool HasReady => miReadyStep >= 2;

	public bool IsLockInteraction => mbLockInteraction;

	private bool IsUpdatePipeLineEnd
	{
		get
		{
			if (m_runingPipeLineCtxList.Count == 0)
			{
				return m_pipeLineWait2Start.Count == 0;
			}
			return false;
		}
	}

	public static bool HasFoodToEat
	{
		get
		{
			if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_DailyMission, p2: false))
			{
				return false;
			}
			foreach (ILBGamePlayerProcessingMissionBase item in GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>().GamePlayer._0024MyD())
			{
				if (item != null && (item._0024Hje() == 1002 || item._0024Hje() == 1003 || item._0024Hje() == 1004) && item._0024ije())
				{
					return true;
				}
			}
			return false;
		}
	}

	public bool HasDelegateTask => true;

	public bool TriggerReShuffle { get; set; }

	public int MainTaskCharID
	{
		get
		{
			if (mSlotSettings == null)
			{
				return 0;
			}
			ActivityCharacterSlotSetting[] array = mSlotSettings;
			foreach (ActivityCharacterSlotSetting activityCharacterSlotSetting in array)
			{
				if (activityCharacterSlotSetting.Character.HasMainTaskDlg)
				{
					return activityCharacterSlotSetting.Character.CharacterID;
				}
			}
			return 0;
		}
	}

	public bool TriggerReRandomChr { get; set; }

	public static Dictionary<int, ActivityCampSlotType> ShowCharacters => showCharacterLst;

	private ProjectUPlayerContext PlayerContext => GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();

	protected override LayerDesc[] LayerDescArray => m_layerDes;

	public Camera CampCamera { get; private set; }

	public static int CurrentActivityID()
	{
		return s_iCurrentActivityID;
	}

	public static ActivityCampMapTask StartTask(int p1, int p2, Func<bool> p3 = null)
	{
		s_iCurrentActivityID = ((p1 != 0) ? p1 : 210501);
		ConfigDataCampInfo configDataCampInfo = ConfigDataLoader.Instance.GetConfigDataCampInfo(p2);
		if (mInstance == null)
		{
			if (configDataCampInfo == null)
			{
				configDataCampInfo = ConfigDataLoader.Instance.GetConfigDataCampInfo(1);
			}
			mInstance = new ActivityCampMapTask("ActivityCampMapTask");
			mInstance.SetScene(configDataCampInfo);
			mInstance.Start();
		}
		else
		{
			if (configDataCampInfo == null)
			{
				mInstance.mSceneChanged = false;
			}
			else
			{
				mInstance.SetScene(configDataCampInfo);
			}
			mInstance.Resume();
		}
		mInstance.OnEnterEnd = p3;
		return mInstance;
	}

	public static ActivityCampMapTask ResumeMapTask(int p1, Func<bool> p2 = null)
	{
		ConfigDataCampInfo configDataCampInfo = ConfigDataLoader.Instance.GetConfigDataCampInfo(p1);
		if (mInstance != null)
		{
			if (configDataCampInfo == null)
			{
				mInstance.mSceneChanged = false;
			}
			else
			{
				mInstance.SetScene(configDataCampInfo);
			}
			mInstance.Resume();
			mInstance.OnEnterEnd = p2;
		}
		return mInstance;
	}

	public static void StopTask()
	{
		if (mInstance != null)
		{
			mInstance.Stop();
			mInstance = null;
		}
	}

	public static void PauseTask()
	{
		if (mInstance != null)
		{
			mInstance.Pause();
		}
	}

	public static int FuncDialogPriority(ConfigDataActivityCharacterInCamp p1)
	{
		ProjectUPlayerContext playerContext = GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();
		int num = 0;
		if (p1 != null && p1.OperationIDs.Count > 0)
		{
			for (int i = 0; i < p1.OperationIDs.Count; i++)
			{
				if (!playerContext.GamePlayer._0024PhD(p1.ID, p1.OperationIDs.get_Item(i), out var _))
				{
					continue;
				}
				ConfigDataActivityOperationInCamp configDataActivityOperationInCamp = ConfigDataLoader.Instance.GetConfigDataActivityOperationInCamp(p1.OperationIDs.get_Item(i));
				if (configDataActivityOperationInCamp == null)
				{
					continue;
				}
				if (configDataActivityOperationInCamp.ShowType == ActivityDialogueShowTypeEnum.ActivityDialogueShowTypeEnum_Master)
				{
					return 10000;
				}
				if (configDataActivityOperationInCamp.ShowType == ActivityDialogueShowTypeEnum.ActivityDialogueShowTypeEnum_Branch)
				{
					if (num < 5000)
					{
						num = 5000;
					}
				}
				else if (configDataActivityOperationInCamp.ShowType == ActivityDialogueShowTypeEnum.ActivityDialogueShowTypeEnum_Ask || configDataActivityOperationInCamp.ShowType == ActivityDialogueShowTypeEnum.ActivityDialogueShowTypeEnum_Think)
				{
					if (num < 1000)
					{
						num = 1000;
					}
				}
				else if (configDataActivityOperationInCamp.ShowType == ActivityDialogueShowTypeEnum.ActivityDialogueShowTypeEnum_Chat)
				{
					if (num < 500)
					{
						num = 500;
					}
				}
				else if (num < 100)
				{
					num = 100;
				}
			}
		}
		return num;
	}

	public static DialogueShowTypeEnum GetTipType()
	{
		ProjectUPlayerContext playerContext = GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();
		DialogueShowTypeEnum dialogueShowTypeEnum = DialogueShowTypeEnum.DialogueShowTypeEnum_LocalTimeLine;
		foreach (KeyValuePair<int, ConfigDataActivityCharacterInCamp> item in ConfigDataLoader.Instance.GetAllConfigDataActivityCharacterInCamp())
		{
			if (!playerContext.GamePlayer._0024qhD(item.Key, out var p) || ConfigDataLoader.Instance.GetConfigDataCharacterInfo(item.Value.CharacterID) == null)
			{
				continue;
			}
			ConfigDataActivityCharacterInCamp value = item.Value;
			if (value == null || value.OperationIDs.Count <= 0)
			{
				continue;
			}
			for (int i = 0; i < value.OperationIDs.Count; i++)
			{
				if (!playerContext.GamePlayer._0024PhD(value.ID, value.OperationIDs.get_Item(i), out p))
				{
					continue;
				}
				ConfigDataActivityOperationInCamp configDataActivityOperationInCamp = ConfigDataLoader.Instance.GetConfigDataActivityOperationInCamp(value.OperationIDs.get_Item(i));
				if (configDataActivityOperationInCamp == null)
				{
					continue;
				}
				switch (configDataActivityOperationInCamp.ShowType)
				{
				case ActivityDialogueShowTypeEnum.ActivityDialogueShowTypeEnum_Master:
					return DialogueShowTypeEnum.DialogueShowTypeEnum_Master;
				case ActivityDialogueShowTypeEnum.ActivityDialogueShowTypeEnum_Branch:
					if (dialogueShowTypeEnum == DialogueShowTypeEnum.DialogueShowTypeEnum_LocalTimeLine || dialogueShowTypeEnum == DialogueShowTypeEnum.DialogueShowTypeEnum_Chat || dialogueShowTypeEnum == DialogueShowTypeEnum.DialogueShowTypeEnum_Think || dialogueShowTypeEnum == DialogueShowTypeEnum.DialogueShowTypeEnum_Ask)
					{
						dialogueShowTypeEnum = DialogueShowTypeEnum.DialogueShowTypeEnum_Branch;
					}
					break;
				case ActivityDialogueShowTypeEnum.ActivityDialogueShowTypeEnum_Think:
					if (dialogueShowTypeEnum == DialogueShowTypeEnum.DialogueShowTypeEnum_LocalTimeLine || dialogueShowTypeEnum == DialogueShowTypeEnum.DialogueShowTypeEnum_Chat || dialogueShowTypeEnum == DialogueShowTypeEnum.DialogueShowTypeEnum_Ask)
					{
						dialogueShowTypeEnum = DialogueShowTypeEnum.DialogueShowTypeEnum_Think;
					}
					break;
				case ActivityDialogueShowTypeEnum.ActivityDialogueShowTypeEnum_Ask:
					if (dialogueShowTypeEnum == DialogueShowTypeEnum.DialogueShowTypeEnum_LocalTimeLine || dialogueShowTypeEnum == DialogueShowTypeEnum.DialogueShowTypeEnum_Chat)
					{
						dialogueShowTypeEnum = DialogueShowTypeEnum.DialogueShowTypeEnum_Ask;
					}
					break;
				case ActivityDialogueShowTypeEnum.ActivityDialogueShowTypeEnum_Chat:
					if (dialogueShowTypeEnum == DialogueShowTypeEnum.DialogueShowTypeEnum_LocalTimeLine)
					{
						dialogueShowTypeEnum = DialogueShowTypeEnum.DialogueShowTypeEnum_Chat;
					}
					break;
				}
			}
		}
		return dialogueShowTypeEnum;
	}

	public ActivityCampCharacterUITask StartHudUITask()
	{
		m_mapHudTask = ActivityCampCharacterUITask.Start();
		return m_mapHudTask;
	}

	public static bool IsFirstEnter(int p1, bool p2 = false)
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		if (!projectUPlayerContext.GamePlayer._0024xaD(GameFunctionType.GameFunctionType_UnrealSea, p1))
		{
			if (p2)
			{
				projectUPlayerContext.GamePlayer._0024ZaD(GameFunctionType.GameFunctionType_UnrealSea, p1);
			}
			return true;
		}
		return false;
	}

	public void EnterWorldAftLoading()
	{
		Singleton<FunctionAchTipManager>.Instance.ShowTip();
		m_bEnterFadingFinish = true;
		TryEnterEnd();
	}

	private void TryEnterEnd()
	{
		if (m_bEnterFadingFinish && OnEnterEnd != null && miRefreshingViewStep == 2)
		{
			Func<bool> onEnterEnd = OnEnterEnd;
			OnEnterEnd = null;
			onEnterEnd();
		}
	}

	public static bool CanEnterMapAfterBattleFailed(ConfigDataUnrealSeaSetting p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (OperateActivityUIUtil.GetActivityInfo(p1.ActivityID) == null)
		{
			return false;
		}
		ProjectUPlayerContext playerContext = GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();
		ConfigDataUnrealSeaInfo configDataUnrealSeaInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(p1.StartID);
		if (configDataUnrealSeaInfo == null)
		{
			return true;
		}
		ConfigDataUnrealSeaBattleSectionInfo configDataUnrealSeaBattleSectionInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaBattleSectionInfo(configDataUnrealSeaInfo.BattleSectionId);
		if (configDataUnrealSeaBattleSectionInfo == null)
		{
			return true;
		}
		ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(configDataUnrealSeaBattleSectionInfo.StartLevel);
		if (configDataUnrealSeaLevelInfo == null)
		{
			return true;
		}
		if (playerContext.GamePlayer._0024qae(configDataUnrealSeaLevelInfo.ID))
		{
			return true;
		}
		return false;
	}

	public ActivityCampUITask StartCampUITask(UIIntent p1 = null)
	{
		m_mapUITask = ActivityCampUITask.StartTask(p1);
		if (CampMapTask.IsActive)
		{
			CampMapTask.Instance.Pause();
			mbRetCampOrWorld = true;
		}
		else
		{
			WorldMapTask.PauseTask();
			mbRetCampOrWorld = true;
		}
		m_mapUITask.MapTask = this;
		return m_mapUITask;
	}

	public void Initial()
	{
		miReadyStep = 3;
		InitializeView(p1: true);
	}

	public void HideUI()
	{
		mUIShowOrHide = false;
		m_mapHudTask.ShowOrHideLayer(p1: false);
		m_mapUITask.ShowOrHideLayer(p1: false);
		mUIShowComplete = false;
		mUIShowDelayTime = 0f;
	}

	public void ShowUI(float p1 = 0f, Action<UIProcess, bool> p2 = null)
	{
		mUIShowOrHide = true;
		if (p1 <= 0f)
		{
			ShowUIImm(p2);
		}
		else
		{
			mUIShowDelayTime = p1;
		}
	}

	private void ShowUIImm(Action<UIProcess, bool> p1 = null)
	{
		m_mapHudTask.ShowOrHideLayer(p1: true);
		if (!mUIShowComplete)
		{
			if (miRefreshingViewStep == 1)
			{
				StartShowHud(mbEnter);
			}
			else
			{
				StartShowHud(p1: false);
			}
			mUIShowComplete = true;
		}
		m_mapUITask.ShowOrHideLayer(p1: true);
		m_mapUITask.ShowUIState((UIProcess arg, bool arg2) =>
		{
			if (p1 != null)
			{
				OnEnterEnd = null;
				p1(arg, arg2);
			}
			TryEnterEnd();
		});
		if (miRefreshingViewStep == 1)
		{
			if (mbEnter)
			{
				Debug.Log("[Guide] Broadcast Enter Camp");
				Singleton<GuideManager>.Instance.LogRegisteredGuideId();
				Singleton<EventManager>.Instance._0024bOb(EventID.WorldMap_OnEnterCompleted);
			}
			miRefreshingViewStep = 2;
		}
	}

	private void StartShowHud(bool p1)
	{
		for (int i = 0; i < mSlotSettings.Length; i++)
		{
			if (mSlotSettings[i].Character.Hud != null)
			{
				mSlotSettings[i].Character.Hud.StartShow(p1);
			}
		}
	}

	protected override void OnPause()
	{
		if (CommonUITask.Instance != null)
		{
			CommonUITask.Instance.UnLockTeamInvite(ETeamInviteLockType.ActivityCamp);
		}
		m_netTask.ClearResultProc();
		m_mapUITask.Pause();
		m_mapHudTask.Pause();
		StopDlgListTask();
		base.OnPause();
	}

	protected override void PostUpdateView(MapSceneUpdatePipeLineCtxBase p1)
	{
		base.PostUpdateView(p1);
		if (m_mainLayer.State != SceneLayerBase.LayerState.InStack)
		{
			BlackJack.BJFramework.Runtime.Scene.SceneManager.Instance.PushLayer(m_mainLayer);
		}
	}

	public void LockInteraction(bool p1)
	{
		mbLockInteraction = p1;
	}

	public bool CanInteractionWithScene(bool p1 = false)
	{
		if (IsLockInteraction)
		{
			if (p1)
			{
				Debug.Log("CanInteractionWithScene:IsLockInteraction");
			}
			return false;
		}
		if (m_netTask.IsBlocking)
		{
			if (p1)
			{
				Debug.Log("CanInteractionWithScene:IsBlocking");
			}
			return false;
		}
		if (!Instance.IsTimelineEnd())
		{
			if (p1)
			{
				Debug.Log("CanInteractionWithScene:IsTimelineEnd");
			}
			return false;
		}
		if (mbRefreshQuest)
		{
			if (p1)
			{
				Debug.Log("CanInteractionWithScene:mbRefreshQuest");
			}
			return false;
		}
		if (miRefreshingViewStep < 1)
		{
			if (p1)
			{
				Debug.Log("CanInteractionWithScene:miRefreshingViewStep");
			}
			return false;
		}
		if (miReadyStep < 3)
		{
			if (p1)
			{
				Debug.Log("CanInteractionWithScene:miReadyStep");
			}
			return false;
		}
		if (!IsUpdatePipeLineEnd)
		{
			if (p1)
			{
				Debug.Log("CanInteractionWithScene:IsUpdatePipeLineEnd");
			}
			return false;
		}
		if (!mUIShowComplete)
		{
			if (p1)
			{
				Debug.Log("CanInteractionWithScene:mUIShowComplete");
			}
			return false;
		}
		if (OnEnterEnd != null)
		{
			if (p1)
			{
				Debug.Log("CanInteractionWithScene:OnEnterEnd");
			}
			return false;
		}
		return true;
	}

	public void Show(bool p1)
	{
		UnitySceneLayer unitySceneLayer = m_layerArray[0] as UnitySceneLayer;
		if (unitySceneLayer != null)
		{
			foreach (GameObject unitySceneRootObj in unitySceneLayer.UnitySceneRootObjs)
			{
				unitySceneRootObj.SetActiveSafely(p1);
			}
		}
		if (p1)
		{
			UnityEngine.SceneManagement.SceneManager.SetActiveScene(unitySceneLayer.Scene);
		}
	}

	public void OnReturn()
	{
		PlayCampMusic();
		if (m_mapHudTask != null && m_mapHudTask.State != TaskState.Running)
		{
			m_mapHudTask.Resume();
			miReadyStep = 3;
			mUIShowComplete = true;
		}
	}

	public void PlayCampMusic()
	{
		int num = GameStaticVar.gamePlayer._0024cMD();
		if (num > 0)
		{
			ConfigDataCampMusicInfo configDataCampMusicInfo = ConfigDataLoader.Instance.GetConfigDataCampMusicInfo(num);
			if (configDataCampMusicInfo != null && !string.IsNullOrEmpty(configDataCampMusicInfo.MusicAssetPath))
			{
				AudioPlayUtility.PlayBackGroundMusic(configDataCampMusicInfo.MusicAssetPath);
				return;
			}
		}
		if (mCampConfig == null)
		{
			return;
		}
		if (mCampConfig.WPBGMSetting.Count > 0)
		{
			for (int num2 = mCampConfig.WPBGMSetting.Count - 1; num2 >= 0; num2--)
			{
				if (PlayerContext.GamePlayer._0024fXD(mCampConfig.WPBGMSetting.get_Item(num2).WPID) && !string.IsNullOrEmpty(mCampConfig.WPBGMSetting.get_Item(num2).BGM))
				{
					AudioPlayUtility.PlayBackGroundMusic(mCampConfig.WPBGMSetting.get_Item(num2).BGM);
					return;
				}
			}
		}
		if (!string.IsNullOrEmpty(mCampConfig.Bgm))
		{
			AudioPlayUtility.PlayBackGroundMusic(mCampConfig.Bgm);
		}
	}

	public static bool IsActivityShowRedPoint()
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(OperationalActivityType.OperationalActivityType_XianJian);
		if (activityInfo == null || !activityInfo._0024kke(projectUPlayerContext.GetCurrServerTime()))
		{
			return false;
		}
		int dayOfYear = GameStaticVar.playerContext.GetCurrServerTime().DayOfYear;
		int p = 0;
		int p2 = 0;
		if (XianJianCollectionUITask.HasNewCollection(OperationalActivityType.OperationalActivityType_XianJian))
		{
			return true;
		}
		if (MiniGameShiLiPoHelper.IsNeedShowRedPointShiLipoChallenge())
		{
			return true;
		}
		if (GameStaticVar.gamePlayer._0024BAD(GameFunctionType.GameFunctionType_XianJian, p, out p2))
		{
			if (p2 == 0)
			{
				return true;
			}
			if (p2 != dayOfYear)
			{
				return !OperateActivityUIUtil.IsPastActivity(activityInfo._0024eke());
			}
			return false;
		}
		return true;
	}

	public static bool IsActivityQiannvShowRedPoint()
	{
		_ = GameManager.Instance.PlayerContext;
		ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(OperationalActivityType.OperationalActivityType_QianNv);
		if (!OperateActivityUIUtil.IsActivityOpen(activityInfo))
		{
			return false;
		}
		return UnRealSeaManualUITask.HasCanStartLevel(activityInfo._0024eke());
	}

	public static void AddActivityShowRedPoint()
	{
		int dayOfYear = GameStaticVar.playerContext.GetCurrServerTime().DayOfYear;
		int p = 0;
		int p2 = 0;
		if (GameStaticVar.gamePlayer._0024BAD(GameFunctionType.GameFunctionType_XianJian, p, out p2))
		{
			GameStaticVar.gamePlayer._0024bAD(GameFunctionType.GameFunctionType_XianJian, p);
			GameStaticVar.gamePlayer._0024AAD(GameFunctionType.GameFunctionType_XianJian, p, dayOfYear);
		}
		else
		{
			GameStaticVar.gamePlayer._0024AAD(GameFunctionType.GameFunctionType_XianJian, p, dayOfYear);
		}
	}

	protected override bool IsNeedLoadStaticRes()
	{
		return mSceneChanged;
	}

	protected override void StartLoadStaticRes(MapSceneUpdatePipeLineCtxBase p1)
	{
		m_layerDes = new LayerDesc[1];
		m_layerDes[0].m_isUILayer = false;
		m_layerDes[0].m_layerName = Path.GetFileName(msScenePrefab) + "_Activity";
		m_layerDes[0].m_layerResPath = msScenePrefab;
		base.StartLoadStaticRes(p1);
	}

	protected override bool OnStart(object p1, Action<bool> p2)
	{
		if (CommonUITask.Instance != null)
		{
			CommonUITask.Instance.LockTeamInvite(ETeamInviteLockType.ActivityCamp);
		}
		miReadyStep = 0;
		mbRefreshQuest = false;
		RefreshCharacter = false;
		mbLockInteraction = false;
		mOperationId = 0;
		TriggerReShuffle = true;
		TriggerReRandomChr = true;
		m_bEnterFadingFinish = false;
		InitialUIState();
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(object p1 = null, Action<bool> p2 = null)
	{
		if (CommonUITask.Instance != null)
		{
			CommonUITask.Instance.LockTeamInvite(ETeamInviteLockType.ActivityCamp);
		}
		m_netTask.SetOpeSendResult(OnCampsiteDialogRes);
		m_netTask.SetStageSendResult(OnCampTimelineRes);
		miReadyStep = 0;
		mbRefreshQuest = false;
		RefreshCharacter = false;
		mbLockInteraction = false;
		mOperationId = 0;
		TriggerReShuffle = false;
		TriggerReRandomChr = false;
		m_bEnterFadingFinish = false;
		InitialUIState();
		StartUpdatePipeLine();
		return base.OnResume(p1, p2);
	}

	private void InitialUIState()
	{
		mUIShowOrHide = true;
		mUIShowComplete = false;
		mUIShowDelayTime = 0f;
	}

	protected override void OnUpdate()
	{
		if (mCameraCtrl != null)
		{
			mCameraCtrl.Tick(Time.deltaTime);
		}
		mTimelinePlayer.Update(mTriggerTimelineSlot);
		if (mUIShowDelayTime > 0f)
		{
			mUIShowDelayTime -= Time.deltaTime;
			if (mUIShowDelayTime <= 0f && mUIShowOrHide)
			{
				ShowUIImm();
			}
		}
		base.OnUpdate();
	}

	public void Close(Func<bool> p1 = null)
	{
		Stop();
		ReturnToPrevMapTask(p1);
	}

	public void ReturnToPrevMapTask(Func<bool> p1 = null)
	{
		if (mbRetCampOrWorld)
		{
			CommonUITask.Instance.EnterCamp(p1);
			return;
		}
		CommonUITask.Instance.EnterWorldMap(0, 0, p3: true, () =>
		{
			UnchartedUITask.StartTask(WorldMapUITask.Instance.CurrentIntent, SecretsTopType.SecretsTopType_DailyLimit, () =>
			{
				WorldMapUITask.Instance.Pause();
				UIManager.Instance.FindUITaskWithName(typeof(UnchartedUITask).Name)?.ReturnFromRedirectPipLineOnLoadAllResCompleted();
			});
		});
	}

	protected override void OnStop()
	{
		if (CommonUITask.Instance != null)
		{
			CommonUITask.Instance.UnLockTeamInvite(ETeamInviteLockType.ActivityCamp);
		}
		m_netTask.ClearResultProc();
		if (m_mapUITask != null)
		{
			m_mapUITask.Stop();
		}
		if (m_mapHudTask != null)
		{
			m_mapHudTask.Stop();
		}
		UnRegisterEvent();
		if (mCameraCtrl != null)
		{
			mCameraCtrl.UnInitialize();
		}
		ClearActors();
		mInstance = null;
		base.OnStop();
	}

	private void ClearActors()
	{
		if (mSlotSettings != null)
		{
			for (int i = 0; i < mSlotSettings.Length; i++)
			{
				mSlotSettings[i].Clear();
			}
		}
	}

	protected override bool IsNeedCollectAllDynamicResForLoad(MapSceneUpdatePipeLineCtxBase p1)
	{
		return mSlotSettings != null;
	}

	public static void CollectRefreshCampCfgChr(ConfigDataActivityCharacterInCamp p1, Dictionary<int, bool> p2, Dictionary<int, ActivityCampSlotType> p3)
	{
		if (!p2.ContainsKey(p1.CharacterID))
		{
			p2.Add(p1.CharacterID, value: true);
			if (ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(p1.CharacterID) != null && !p3.ContainsKey(p1.CharacterID))
			{
				p3.Add(p1.CharacterID, p1.ValidCampSlotType);
			}
		}
	}

	public static bool RefreshCampCfgHasDuplicateChr(ConfigDataActivityCharacterInCamp p1, Dictionary<int, bool> p2)
	{
		if (p2.ContainsKey(p1.CharacterID))
		{
			return true;
		}
		return false;
	}

	private bool TrySetSlotSetting(ConfigDataActivityCharacterInCamp p1, int p2, int p3, List<ActivityCharacterSlotSetting> p4, List<int> p5, int p6 = 0)
	{
		p4.Clear();
		for (int i = p2; i < mSlotSettings.Length; i++)
		{
			if (mSlotSettings[i].RefreshChrConf == null && CheckGroup(mSlotSettings[i].OccupyGroup) && (mSlotSettings[i].OccupyGroup <= 0 || !p5.Contains(mSlotSettings[i].OccupyGroup)) && mSlotSettings[i].TrySetRefreshCfg(p1, null, null, p6))
			{
				p4.Add(mSlotSettings[i]);
				p5.Add(mSlotSettings[i].OccupyGroup);
				if (p4.Count >= p3)
				{
					return true;
				}
			}
		}
		return false;
	}

	private void RefreshAllSlot(IEnumerable<ConfigDataActivityCharacterInCamp> p1, int p2 = 0)
	{
		ConfigDataActivityCharacterInCamp configDataActivityCharacterInCamp = null;
		for (int i = 0; i < mSlotSettings.Length; i++)
		{
			if (mSlotSettings[i].RefreshChrConf != null || !CheckGroup(mSlotSettings[i].OccupyGroup))
			{
				continue;
			}
			configDataActivityCharacterInCamp = null;
			trysetSlottings.Clear();
			tempvalidCfg.Clear();
			List<ConfigDataActivityCharacterInCamp> list = (TriggerReShuffle ? tempvalidCfg : null);
			foreach (ConfigDataActivityCharacterInCamp item in p1)
			{
				if (mSlotSettings[i].TrySetRefreshCfg(item, configDataActivityCharacterInCamp, list, p2))
				{
					configDataActivityCharacterInCamp = item;
					list?.Add(configDataActivityCharacterInCamp);
					trysetSlottings.Clear();
				}
			}
			if (list != null && list.Count > 0)
			{
				configDataActivityCharacterInCamp = list.get_Item(ThreadSafeRandom.ThisThreadsRandom.Next(list.Count));
			}
			if (configDataActivityCharacterInCamp == null)
			{
				continue;
			}
			mSlotSettings[i].SetRefreshCfg(configDataActivityCharacterInCamp);
			OccupyGroup(mSlotSettings[i].OccupyGroup);
			mRemainRefreshCamp.Remove(configDataActivityCharacterInCamp);
			CollectRefreshCampCfgChr(configDataActivityCharacterInCamp, usedCharacter, showCharacterLst);
			foreach (ConfigDataActivityCharacterInCamp item2 in mRemainRefreshCamp.Keys.ToList())
			{
				if (RefreshCampCfgHasDuplicateChr(item2, usedCharacter))
				{
					mRemainRefreshCamp.Remove(item2);
				}
			}
		}
	}

	private void CollectCanAppearRefreshConfig()
	{
		Dictionary<int, ConfigDataActivityCharacterInCamp> allConfigDataActivityCharacterInCamp = ConfigDataLoader.Instance.GetAllConfigDataActivityCharacterInCamp();
		if (allConfigDataActivityCharacterInCamp == null)
		{
			return;
		}
		foreach (KeyValuePair<int, ConfigDataActivityCharacterInCamp> item in allConfigDataActivityCharacterInCamp)
		{
			if (item.Value.CharacterID != 0 && item.Value.ActivityId == CurrentActivityID() && (item.Value.ValidCampSlotType == ActivityCampSlotType.ActivityCampSlotType_NpcChest || PlayerContext.GamePlayer._0024qhD(item.Key, out var _)) && ConfigDataLoader.Instance.GetConfigDataCharacterInfo(item.Value.CharacterID) != null)
			{
				mRemainRefreshCamp.Add(item.Value, item.Value.ValidCampSlotType == ActivityCampSlotType.ActivityCampSlotType_HasTask);
			}
		}
	}

	public void FixRefreshConfigStep()
	{
		for (int i = 0; i < mSlotSettings.Length; i++)
		{
			if (mSlotSettings[i].FixRefreshID <= 0)
			{
				continue;
			}
			ConfigDataActivityCharacterInCamp configDataActivityCharacterInCamp = ConfigDataLoader.Instance.GetConfigDataActivityCharacterInCamp(mSlotSettings[i].FixRefreshID);
			if (configDataActivityCharacterInCamp == null || !mRemainRefreshCamp.ContainsKey(configDataActivityCharacterInCamp) || !CheckGroup(mSlotSettings[i].OccupyGroup))
			{
				continue;
			}
			mSlotSettings[i].SetRefreshCfg(configDataActivityCharacterInCamp);
			mRemainRefreshCamp.Remove(configDataActivityCharacterInCamp);
			OccupyGroup(mSlotSettings[i].OccupyGroup);
			CollectRefreshCampCfgChr(configDataActivityCharacterInCamp, usedCharacter, showCharacterLst);
			foreach (ConfigDataActivityCharacterInCamp item in mRemainRefreshCamp.Keys.ToList())
			{
				if (RefreshCampCfgHasDuplicateChr(item, usedCharacter))
				{
					mRemainRefreshCamp.Remove(item);
				}
			}
		}
	}

	private void HasTaskStep()
	{
		IEnumerable<ConfigDataActivityCharacterInCamp> p = from keyValuePair in mRemainRefreshCamp
			where keyValuePair.Key.ValidCampSlotType == ActivityCampSlotType.ActivityCampSlotType_HasTask
			select keyValuePair.Key;
		RefreshAllSlot(p);
		p = from keyValuePair in mRemainRefreshCamp
			where keyValuePair.Key.ValidCampSlotType == ActivityCampSlotType.ActivityCampSlotType_HasTask
			select keyValuePair.Key;
		if (p.Count() > 0)
		{
			RefreshAllSlot(p, 2);
		}
	}

	public static List<int> GetCustomCharIds()
	{
		return GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>()?.GamePlayer._0024HzD().CardInfo.DisplayCharacterDic?.Select((KeyValuePair<BusinessCardDisPlayCharacterSite, CharSimplestInfo> p1) => p1.Value.CharId).ToList();
	}

	public void FillUseRandomStep()
	{
		if (!TriggerReRandomChr)
		{
			for (int i = 0; i < mRandomCharacters.Count; i++)
			{
				if (usedCharacter.ContainsKey(mRandomCharacters.get_Item(i)))
				{
					TriggerReRandomChr = true;
					break;
				}
			}
		}
		if (TriggerReRandomChr)
		{
			mRandomCharacters.Clear();
			List<int> customCharIds = GetCustomCharIds();
			if (customCharIds != null)
			{
				customCharIds.Shuffle();
				for (int j = 0; j < customCharIds.Count; j++)
				{
					if (customCharIds.get_Item(j) > 0 && !usedCharacter.ContainsKey(customCharIds.get_Item(j)))
					{
						mRandomCharacters.Add(customCharIds.get_Item(j));
						if (mRandomCharacters.Count >= 3)
						{
							break;
						}
					}
				}
			}
			if (mRandomCharacters.Count < 3)
			{
				List<IStaticActor> list = PlayerContext.GamePlayer._0024SnD().ToList();
				list.Shuffle();
				foreach (IStaticActor item in list)
				{
					if ((customCharIds == null || !customCharIds.Contains(item._0024IJC())) && !usedCharacter.ContainsKey(item._0024IJC()))
					{
						mRandomCharacters.Add(item._0024IJC());
						if (mRandomCharacters.Count >= 3)
						{
							break;
						}
					}
				}
			}
		}
		int num = 0;
		for (int k = 0; k < mSlotSettings.Length; k++)
		{
			if (CheckGroup(mSlotSettings[k].OccupyGroup) && mSlotSettings[k].RefreshChrConf == null && mSlotSettings[k].IsValid(1))
			{
				if (mRandomCharacters.Count <= num)
				{
					break;
				}
				mSlotSettings[k].SetCharacterID(mRandomCharacters.get_Item(num));
				OccupyGroup(mSlotSettings[k].OccupyGroup);
				usedCharacter.Add(mRandomCharacters.get_Item(num), value: true);
				showCharacterLst.Add(mRandomCharacters.get_Item(num), ActivityCampSlotType.ActivityCampSlotType_Common);
				num++;
			}
		}
	}

	private IEnumerator AfterBattleStep()
	{
		Singleton<HappeningManager>.Instance.NextHappeningStep();
		if (Singleton<HappeningManager>.Instance.Happening != null)
		{
			while (Singleton<HappeningManager>.Instance.Happening.m_step == HappeningStep.DialogAfter || Singleton<HappeningManager>.Instance.Happening.m_step == HappeningStep.DialogBefore || Singleton<HappeningManager>.Instance.Happening.m_step == HappeningStep.BattleEnd)
			{
				yield return 0;
			}
		}
	}

	private void StartTimeLineEndAction(int p1)
	{
		Debug.Log("StartTimeLineEndAction " + p1);
		m_netTask.SendStage(p1);
		mStartTimeline = null;
	}

	private void StartOperationTimeLineEndAction(int p1, ConfigDataActivityOperationInCamp p2)
	{
		Debug.Log("StartOperationTimeLineEndAction");
		mStartTimelineSlot = null;
		if (p2.ShowType != ActivityDialogueShowTypeEnum.ActivityDialogueShowTypeEnum_LocalTimeLine)
		{
			Debug.Log("Send Index 0");
			Instance.LockInteraction(p1: true);
			mTimelinePlayer.ServerReturn = false;
			m_netTask.SendOpe(p1, p2.ID, Math.Min(p2.FuncInfos.Count - 1, 0));
		}
		else
		{
			mTimelinePlayer.ServerReturn = true;
		}
		EndRefreshView();
	}

	private void StartOperationDlgEndAction(int p1, int p2, ConfigDataActivityOperationInCamp p3)
	{
		Debug.Log("StartOperationDlgEndAction:" + p1);
		m_netTask.SendOpe(p2, p3.ID, Math.Min(p3.FuncInfos.Count - 1, p1));
		EndRefreshView();
		ShowUI(0.5f);
	}

	protected override List<string> CollectAllDynamicResForLoad(MapSceneUpdatePipeLineCtxBase p1)
	{
		dynamicResPrefab.Clear();
		usedCharacter.Clear();
		usedGroup.Clear();
		mRemainRefreshCamp.Clear();
		showCharacterLst.Clear();
		mStartOperation = null;
		mStartTimelineSlot = null;
		mStartTimeline = null;
		for (int i = 0; i < mSlotSettings.Length; i++)
		{
			mSlotSettings[i].InitialRefreshCfg(TriggerReShuffle);
		}
		if (TriggerReShuffle)
		{
			mSlotSettings.Shuffle();
		}
		CollectCanAppearRefreshConfig();
		FixRefreshConfigStep();
		HasTaskStep();
		RefreshAllSlot(mRemainRefreshCamp.Select((KeyValuePair<ConfigDataActivityCharacterInCamp, bool> keyValuePair) => keyValuePair.Key));
		FillUseRandomStep();
		if (mCampConfig.StartTimeLine > 0 && !PlayerContext.GamePlayer._0024dMD(mCampConfig.StartTimeLine))
		{
			mStartTimeline = ConfigDataLoader.Instance.GetConfigDataActivityCampTimeLine(mCampConfig.StartTimeLine);
			mStartOperationChrRefreshID = 0;
		}
		for (int num = 0; num < mSlotSettings.Length; num++)
		{
			if (mStartTimeline != null || mStartOperation != null || mSlotSettings[num].RefreshChrConf == null || mSlotSettings[num].RefreshChrConf.TriggerOperation <= 0)
			{
				continue;
			}
			ConfigDataActivityOperationInCamp configDataActivityOperationInCamp = ConfigDataLoader.Instance.GetConfigDataActivityOperationInCamp(mSlotSettings[num].RefreshChrConf.TriggerOperation);
			if (configDataActivityOperationInCamp == null || (configDataActivityOperationInCamp.ShowType == ActivityDialogueShowTypeEnum.ActivityDialogueShowTypeEnum_LocalTimeLine && mLocalTriggerTimeLineRecords.Contains(configDataActivityOperationInCamp.ID)))
			{
				continue;
			}
			mStartOperation = configDataActivityOperationInCamp;
			mStartOperationChrRefreshID = mSlotSettings[num].RefreshChrConf.ID;
			if (mStartOperation.TriggerTimeLine > 0)
			{
				mStartTimelineSlot = mSlotSettings[num];
				if (mStartOperation.ShowType == ActivityDialogueShowTypeEnum.ActivityDialogueShowTypeEnum_LocalTimeLine)
				{
					mLocalTriggerTimeLineRecords.Add(mStartOperation.ID);
				}
			}
			break;
		}
		if (mStartTimeline != null)
		{
			dynamicResPrefab.Add(mStartTimeline.Prefab);
		}
		if (mStartOperation != null && mStartOperation.TriggerTimeLine > 0)
		{
			ConfigDataActivityCampTimeLine configDataActivityCampTimeLine = ConfigDataLoader.Instance.GetConfigDataActivityCampTimeLine(mStartOperation.TriggerTimeLine);
			if (configDataActivityCampTimeLine != null)
			{
				dynamicResPrefab.Add(configDataActivityCampTimeLine.Prefab);
				if (configDataActivityCampTimeLine.EffectTip > 0)
				{
					ConfigDataCharacterEffectInfo configDataCharacterEffectInfo = ConfigDataLoader.Instance.GetConfigDataCharacterEffectInfo(configDataActivityCampTimeLine.EffectTip);
					if (configDataCharacterEffectInfo != null)
					{
						dynamicResPrefab.Add(configDataCharacterEffectInfo.ResPath);
					}
				}
			}
		}
		if (miReadyStep < 1)
		{
			miReadyStep = 1;
		}
		RefreshCharacter = true;
		return dynamicResPrefab;
	}

	protected override void StartLoadDynamicRes(List<string> p1, MapSceneUpdatePipeLineCtxBase p2)
	{
		if (usedCharacter != null && usedCharacter.Count != 0)
		{
			p2.m_loadingDynamicResCorutineCount++;
			foreach (KeyValuePair<int, bool> item in usedCharacter)
			{
				int key = item.Key;
				int weaponGrade = PlayerContext.GetWeaponGrade(item.Key);
				int num = PlayerContext.GetSkinId(item.Key);
				if (num == 0)
				{
					ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(key);
					if (configDataCharacterInfo != null)
					{
						num = configDataCharacterInfo.CharacterShowId;
					}
				}
				Singleton<LoaderManager>.Instance.AddLoader(new LoaderCharacterBase(key, weaponGrade, num));
			}
			Singleton<LoaderManager>.Instance.StartLoad(() =>
			{
				p2.m_loadingDynamicResCorutineCount--;
				if (IsLoadAllResCompleted(p2))
				{
					OnLoadAllResCompleted(p2);
				}
			});
		}
		base.StartLoadDynamicRes(p1, p2);
	}

	private bool CheckGroup(int p1)
	{
		if (p1 <= 0)
		{
			return true;
		}
		return !usedGroup.ContainsKey(p1);
	}

	private void OccupyGroup(int p1)
	{
		if (p1 > 0)
		{
			usedGroup.Add(p1, value: true);
		}
	}

	protected override void OnLoadStaticResCompleted(MapSceneUpdatePipeLineCtxBase p1)
	{
		mSlotSettings = null;
		UnitySceneLayer unitySceneLayer = m_layerArray[0] as UnitySceneLayer;
		if (unitySceneLayer != null)
		{
			foreach (GameObject unitySceneRootObj in unitySceneLayer.UnitySceneRootObjs)
			{
				if (unitySceneRootObj.name.Equals("CampMapCinemachineCamera"))
				{
					mCameraCtrlObj = unitySceneRootObj;
				}
				else if (unitySceneRootObj.name == "CampConfig")
				{
					mSlotSettings = unitySceneRootObj.GetComponentsInChildren<ActivityCharacterSlotSetting>();
					GameObject gameObject = unitySceneRootObj.FindChild("CameraBindPos");
					if (gameObject != null)
					{
						mCameraPosTrans = gameObject.GetComponentsInChildren<Transform>();
					}
				}
				else if (!(unitySceneRootObj.name == "MapScope") && unitySceneRootObj.name == "MainCamera")
				{
					CampCamera = unitySceneRootObj.GetComponent<Camera>();
					m_sceneOverlay = unitySceneRootObj.GetComponent<BattleSceneOverlay>();
					SceneUtility.IgnoreCameraCullMask(CampCamera);
				}
			}
		}
		if (mCameraCtrlObj != null)
		{
			mCameraCtrl = new ActivityCampCamera(mCameraCtrlObj);
			mCameraCtrl.Init();
			mCameraCtrl.m_MainCamera = CampCamera;
			UnRegisterEvent();
			RegisterEvent();
		}
		if (mSlotSettings != null)
		{
			StartUpdatePipeLine(new MapSceneUpdatePipeLineCtxBase());
		}
		m_newCharacterManager = new NewCharacterManager();
		m_newCharacterManager.Init(null, CampCamera);
		base.OnLoadStaticResCompleted(p1);
	}

	protected override void UpdateView(MapSceneUpdatePipeLineCtxBase p1)
	{
		Show(p1: true);
		Debug.LogWarning("CampMapTaskUpdat:" + miReadyStep + " " + RefreshCharacter);
		CreateCharacters();
		if (RefreshCharacter && miReadyStep == 3)
		{
			InitializeView(p1: false);
		}
		base.UpdateView(p1);
	}

	private void InitializeView(bool p1)
	{
		RefreshHud();
		StartRefreshView();
		StartCoroutine(StartViewCoroutine(p1));
	}

	protected void OnCampTimelineRes(int p1, int p2)
	{
		mTimelinePlayer.ServerReturn = true;
		if (p1 != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(p1);
		}
	}

	public void OnPlayerInfoInitEnd()
	{
		if (State == TaskState.Running)
		{
			QuestRefreshCamp();
		}
	}

	protected void OnCampsiteDialogRes(int p1, int p2, int p3, sbyte p4, List<BagItem> p5)
	{
		Instance.LockInteraction(p1: false);
		if (p1 != 0)
		{
			mTimelinePlayer.ServerReturn = true;
			CommonUtility.ShowErrorCodeStringInfo(p1);
			Debug.Log("[Guide] res != ErrorCode.Ok");
			return;
		}
		ConfigDataActivityOperationInCamp configDataActivityOperationInCamp = ConfigDataLoader.Instance.GetConfigDataActivityOperationInCamp(p3);
		if (configDataActivityOperationInCamp == null)
		{
			mTimelinePlayer.ServerReturn = true;
			Debug.Log("[Guide] opeCfg == null");
			return;
		}
		bool flag = false;
		if (configDataActivityOperationInCamp.FuncInfos.Count > p4 && p4 > -1)
		{
			ActivityCampOperationFuncInfo activityCampOperationFuncInfo = configDataActivityOperationInCamp.FuncInfos.get_Item((int)p4);
			switch (activityCampOperationFuncInfo.Func)
			{
			case ActivityDialogueFuncEnum.ActivityDialogueFuncEnum_StartBattle:
			{
				int p8 = activityCampOperationFuncInfo.P1;
				int wayPointId2 = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(p8).GetWayPointId();
				WayPointInfo wayPointInfo = PlayerContext.GamePlayer._0024eXD(wayPointId2);
				WayPointEventInfo wayPointEventInfo = new WayPointEventInfo(p8, wayPointInfo);
				Singleton<HappeningManager>.Instance.Happening.InitWayPointInfo(BattleType.BattleType_WayPointEvent, wayPointEventInfo, wayPointInfo, null, wayPointEventInfo.m_battleSceneId);
				Singleton<HappeningManager>.Instance.StartHappening(BattleType.BattleType_WayPointEvent, wayPointEventInfo.m_battleSceneId, wayPointEventInfo.m_dialogInfoBefore);
				Debug.Log("[Guide] DialogueFuncEnum_StartBattle");
				return;
			}
			case ActivityDialogueFuncEnum.ActivityDialogueFuncEnum_StartBattleChoice:
			{
				int p6 = activityCampOperationFuncInfo.P1;
				ConfigDataWayPointEventInfo configDataWayPointEventInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(p6);
				if (configDataWayPointEventInfo != null)
				{
					int wayPointId = configDataWayPointEventInfo.GetWayPointId();
					WayPointInfo p7 = PlayerContext.GamePlayer._0024eXD(wayPointId);
					Singleton<HappeningManager>.Instance.StartWaypointEvent(configDataWayPointEventInfo.ID, p7, null);
				}
				break;
			}
			case ActivityDialogueFuncEnum.ActivityDialogueFuncEnum_OpenUI:
				_ = activityCampOperationFuncInfo.P1;
				break;
			case ActivityDialogueFuncEnum.ActivityDialogueFuncEnum_ReName:
				HideUI();
				Singleton<SDKProxy>.Instance.Event(60);
				flag = true;
				Debug.Log("[Guide] Broadcast Camp Event End : ReName Start");
				ChangePlayerNameTask.StartTask(() =>
				{
					Debug.Log("[Guide] Broadcast Camp Event End : ReName End");
					Singleton<EventManager>.Instance._0024BOb(EventID.Camp_XianJianEventEnd, p3);
				});
				break;
			case ActivityDialogueFuncEnum.ActivityDialogueFuncEnum_PlayAction:
				mOperationId = p3;
				mCharRefreshId = p2;
				mSelectIndex = p4;
				break;
			}
		}
		if (p5 != null && p5.Count > 0)
		{
			IEnumerable<BagItem> source = p5.Where((BagItem bagItem) => bagItem.m_itemId != 402011300);
			if (source.Count() > 0)
			{
				flag = true;
				ShowRewardUITask.StartUITask(source.ToList(), p2: false, () =>
				{
					Debug.Log("[Guide] Broadcast Camp Event End");
					Singleton<GuideManager>.Instance.LogRegisteredGuideId();
					Singleton<EventManager>.Instance._0024BOb(EventID.Camp_XianJianEventEnd, p3);
				});
			}
			IEnumerable<BagItem> source2 = p5.Where((BagItem bagItem) => bagItem.m_itemId == 402011300);
			if (source2.Count() > 0)
			{
				CommonUITask.Instance.ShowCampExpGet(source2.FirstOrDefault().m_count);
			}
		}
		mTimelinePlayer.ServerReturn = true;
		if (IsActive)
		{
			if (!configDataActivityOperationInCamp.NotRequiredRefresh)
			{
				QuestRefreshCamp();
			}
			else
			{
				RefreshOpe();
			}
		}
		if (!flag && PlayerContext.GamePlayer._0024QhD(p3))
		{
			flag = true;
			Debug.Log("[Guide] Broadcast Camp Event End");
			Singleton<GuideManager>.Instance.LogRegisteredGuideId();
			Singleton<EventManager>.Instance._0024BOb(EventID.Camp_XianJianEventEnd, p3);
		}
		Debug.Log("[Guide] OnCampsiteDialogRes End");
	}

	public void QuestRefreshCamp(bool p1 = false)
	{
		if (miRefreshingViewStep >= 1)
		{
			RefreshCamp(p1);
			return;
		}
		mbRefreshQuest = true;
		TriggerReRandomChr = p1;
	}

	public void RefreshCamp(bool p1 = false)
	{
		mSceneChanged = false;
		RefreshCharacter = false;
		TriggerReShuffle = false;
		TriggerReRandomChr = p1;
		StartUpdatePipeLine();
	}

	public void RefreshOpe()
	{
		for (int i = 0; i < mSlotSettings.Length; i++)
		{
			if (mSlotSettings[i].Character != null)
			{
				mSlotSettings[i].Character.RefreshDialogue();
				if (mSlotSettings[i].Character.Hud != null)
				{
					mSlotSettings[i].Character.Hud.UpdateDialogHud();
				}
			}
		}
		m_mapHudTask.UpdatePopMsgList();
		StartShowHud(p1: false);
	}

	protected void Clear()
	{
		if (m_mapHudTask != null)
		{
			m_mapHudTask.Clear();
		}
		ClearActors();
	}

	protected void RefreshHud()
	{
		if (m_mapHudTask == null)
		{
			return;
		}
		m_mapHudTask.Clear();
		if (mSlotSettings != null)
		{
			for (int i = 0; i < mSlotSettings.Length; i++)
			{
				m_mapHudTask.ShowCharacterHud(mSlotSettings[i].Character);
			}
		}
	}

	protected void CreateCharacters()
	{
		if (RefreshCharacter)
		{
			for (int i = 0; i < mSlotSettings.Length; i++)
			{
				mSlotSettings[i].CreateChr();
			}
			if (mStartTimelineSlot != null)
			{
				mStartTimelineSlot.Character.Show(p1: false);
			}
		}
		if (miReadyStep == 1)
		{
			miReadyStep = 2;
		}
	}

	public void TestStartTimeLineCouroutine(int p1)
	{
		TimeLineCoroutine(null, p1, null);
	}

	public void TestOperation(int p1)
	{
		ConfigDataActivityOperationInCamp configDataActivityOperationInCamp = ConfigDataLoader.Instance.GetConfigDataActivityOperationInCamp(p1);
		if (configDataActivityOperationInCamp == null)
		{
			return;
		}
		if (configDataActivityOperationInCamp.TriggerTimeLine > 0)
		{
			PlayTimeLine(null, configDataActivityOperationInCamp.TriggerTimeLine, () =>
			{
				ShowUI(0.5f);
				m_mainLayer.StartCoroutine(SimulateServerReturn(0.1f, p1));
			});
		}
		else if (configDataActivityOperationInCamp.DialogueID > 0)
		{
			Instance.HideUI();
			DialogUITask.StartDialogUITask(configDataActivityOperationInCamp.DialogueID, DialogCallType.Normal, (int num) =>
			{
				ShowUI(0.5f);
				m_mainLayer.StartCoroutine(SimulateServerReturn(0.1f, p1));
			});
		}
	}

	public bool CheckCanLeaveCamp(bool p1 = true)
	{
		int mainTaskCharID = MainTaskCharID;
		if (mainTaskCharID > 0)
		{
			if (p1)
			{
				string text = ConfigDataUtils._0024thb(StringTableId.StringTableId_CampToWorldBlock);
				if (text != null)
				{
					ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(mainTaskCharID);
					if (configDataCharacterInfo != null)
					{
						TipWindowUITask.ShowTipWindow(string.Format(text, ConfigDataUtils._0024Shb(configDataCharacterInfo.NameStrKey)));
					}
					else
					{
						TipWindowUITask.ShowTipWindow(string.Format(text, mainTaskCharID));
					}
				}
				FocusToCharacter(mainTaskCharID);
			}
			return false;
		}
		return true;
	}

	private void StartRefreshView()
	{
		miRefreshingViewStep = 0;
	}

	private void EndRefreshView()
	{
		miRefreshingViewStep = 1;
	}

	private IEnumerator SimulateServerReturn(float p1, int p2)
	{
		yield return new WaitForSeconds(p1);
		OnCampsiteDialogRes(0, p2, 0, 0, null);
	}

	private bool TimeLineCoroutine(ActivityCharacterSlotSetting p1, int p2, Action p3)
	{
		float p4 = 1.5f;
		float p5 = 1.3f;
		bool flag = false;
		ConfigDataActivityCampTimeLine configDataActivityCampTimeLine = ConfigDataLoader.Instance.GetConfigDataActivityCampTimeLine(p2);
		if (configDataActivityCampTimeLine != null)
		{
			if (configDataActivityCampTimeLine.EffectTip > 0)
			{
				ConfigDataCharacterEffectInfo configDataCharacterEffectInfo = ConfigDataLoader.Instance.GetConfigDataCharacterEffectInfo(configDataActivityCampTimeLine.EffectTip);
				if (configDataCharacterEffectInfo != null)
				{
					for (int i = 0; i < mSlotSettings.Length; i++)
					{
						if (mSlotSettings[i].IsValid(5) && mSlotSettings[i].Character.ChrObj != null)
						{
							mSlotSettings[i].Character.PlayEffect(configDataCharacterEffectInfo, p4);
							flag = true;
							break;
						}
					}
				}
			}
			if (flag)
			{
				HideUI();
				mCameraCtrl.ProcessLock4TouchClick(TouchLockType.CutScene, p2: true);
				mCameraCtrl.ProcessLock4TouchMove(TouchLockType.CutScene, p2: true);
				Singleton<TimerManager>.Instance.Start(p5, () =>
				{
					PlayTimeLine(p1, p2, p3);
					mCameraCtrl.ProcessLock4TouchMove(TouchLockType.CutScene, p2: false);
					mCameraCtrl.ProcessLock4TouchClick(TouchLockType.CutScene, p2: false);
				});
			}
			else
			{
				PlayTimeLine(p1, p2, p3);
			}
			return true;
		}
		return false;
	}

	protected IEnumerator StartViewCoroutine(bool p1 = true)
	{
		yield return AfterBattleStep();
		if (p1)
		{
			mCameraCtrl.SetCampCameraDefaultZoomPosition(p1: true);
		}
		if (mStartTimeline != null)
		{
			OnEnterEnd = null;
			int id = mStartTimeline.ID;
			PlayTimeLine(null, mStartTimeline.ID, () =>
			{
				StartTimeLineEndAction(id);
			});
			yield return 0;
		}
		while (mStartTimeline != null)
		{
			yield return 0;
		}
		if (mStartOperation != null)
		{
			OnEnterEnd = null;
			int chrCampID = mStartOperationChrRefreshID;
			ConfigDataActivityOperationInCamp opeCfg = mStartOperation;
			if (mStartOperation.TriggerTimeLine > 0)
			{
				if (!TimeLineCoroutine(mStartTimelineSlot, mStartOperation.TriggerTimeLine, () =>
				{
					StartOperationTimeLineEndAction(chrCampID, opeCfg);
				}))
				{
					EndRefreshView();
				}
			}
			else if (mStartOperation.DialogueID > 0)
			{
				HideUI();
				DialogUITask.StartDialogUITask(mStartOperation.DialogueID, DialogCallType.Normal, (int p2) =>
				{
					StartOperationDlgEndAction(p2, chrCampID, opeCfg);
				});
			}
			else
			{
				EndRefreshView();
			}
		}
		else
		{
			EndRefreshView();
		}
		while (miRefreshingViewStep == 0)
		{
			yield return 0;
		}
		mbEnter = p1;
		if (mUIShowComplete)
		{
			if (mUIShowOrHide)
			{
				StartShowHud(mbEnter);
			}
			if (mbEnter)
			{
				Debug.Log("[Guide] Broadcast Enter Camp");
				Singleton<GuideManager>.Instance.LogRegisteredGuideId();
				Singleton<EventManager>.Instance._0024bOb(EventID.WorldMap_OnEnterCompleted);
			}
		}
		else if (mUIShowOrHide && mUIShowDelayTime <= 0f)
		{
			ShowUIImm();
		}
		mStartOperation = null;
		if (mbRefreshQuest)
		{
			mbRefreshQuest = false;
			RefreshCamp(TriggerReRandomChr);
		}
		else
		{
			OnRreshEndDelayOperationPass();
		}
	}

	private void OnRreshEndDelayOperationPass()
	{
		int num = mOperationId;
		mOperationId = 0;
		if (num <= 0)
		{
			return;
		}
		ConfigDataActivityOperationInCamp configDataActivityOperationInCamp = ConfigDataLoader.Instance.GetConfigDataActivityOperationInCamp(num);
		if (configDataActivityOperationInCamp != null && configDataActivityOperationInCamp.FuncInfos.Count > mSelectIndex && mSelectIndex > -1)
		{
			ActivityCampOperationFuncInfo activityCampOperationFuncInfo = configDataActivityOperationInCamp.FuncInfos.get_Item(mSelectIndex);
			if (activityCampOperationFuncInfo.Func == ActivityDialogueFuncEnum.ActivityDialogueFuncEnum_PlayAction)
			{
				FindCharacterByRefreshConfig(mCharRefreshId)?.TriggerInteractAction(activityCampOperationFuncInfo.P1);
			}
		}
	}

	public bool PlayTimeLine(ActivityCharacterSlotSetting p1, int p2, Action p3)
	{
		Debug.Log("CampMapTask PlayTimeline:" + p2);
		mTriggerTimelineSlot = p1;
		ConfigDataActivityCampTimeLine configDataActivityCampTimeLine = ConfigDataLoader.Instance.GetConfigDataActivityCampTimeLine(p2);
		if (configDataActivityCampTimeLine != null)
		{
			GameObject gameObject = ResourceManager.Instance.LoadAssetSync<GameObject>(configDataActivityCampTimeLine.Prefab);
			if (gameObject != null)
			{
				GameObject p4 = GameObjectInstanteUtil.Instantiate(gameObject);
				if (configDataActivityCampTimeLine.HideCharacter)
				{
					ShowCharacter(p1: false);
				}
				mTimelinePlayer.PlayTimeLine(p4, configDataActivityCampTimeLine.CameraBlend, this, () =>
				{
					if (p3 != null)
					{
						p3();
					}
				}, () =>
				{
					ShowCharacter(p1: true);
					ShowUI(0.5f);
				});
				HideUI();
				return true;
			}
		}
		return false;
	}

	public void SetScene(ConfigDataCampInfo p1)
	{
		string text = "Assets/GameProject/RuntimeAssets/Scenes/" + p1.Scene;
		mCampConfig = p1;
		mSceneChanged = false;
		if (msScenePrefab != text)
		{
			mSceneChanged = true;
			msScenePrefab = text;
			ClearAllContextAndRes();
		}
	}

	public ActivityCampCharacter FindCharacter(int p1)
	{
		if (mSlotSettings == null)
		{
			return null;
		}
		for (int i = 0; i < mSlotSettings.Length; i++)
		{
			if (mSlotSettings[i].Character.CharacterID == p1)
			{
				return mSlotSettings[i].Character;
			}
		}
		return null;
	}

	public ActivityCharacterSlotSetting FindCharacterSlotSetting(int p1)
	{
		if (mSlotSettings == null)
		{
			return null;
		}
		for (int i = 0; i < mSlotSettings.Length; i++)
		{
			if (mSlotSettings[i].Character.CharacterID == p1)
			{
				return mSlotSettings[i];
			}
		}
		return null;
	}

	public ActivityCharacterSlotSetting FindCharacterSlotSettingBySlotType(CampSlotType p1)
	{
		if (mSlotSettings == null)
		{
			return null;
		}
		for (int i = 0; i < mSlotSettings.Length; i++)
		{
			if (mSlotSettings[i].IsValid((int)p1))
			{
				return mSlotSettings[i];
			}
		}
		return null;
	}

	public ActivityCampCharacter FindCharacterByRefreshConfig(int p1)
	{
		if (mSlotSettings == null)
		{
			return null;
		}
		for (int i = 0; i < mSlotSettings.Length; i++)
		{
			if (mSlotSettings[i].RefreshChrConf != null && mSlotSettings[i].RefreshChrConf.ID == p1)
			{
				return mSlotSettings[i].Character;
			}
		}
		return null;
	}

	public void StartCoroutine(IEnumerator p1)
	{
		m_corutineHelper.StartCorutine(p1);
	}

	protected override void ClearAllContextAndRes()
	{
		Clear();
		mSlotSettings = null;
		base.ClearAllContextAndRes();
	}

	public bool IsTimelineEnd()
	{
		return !mTimelinePlayer.IsStarted;
	}

	private void OnClick(Transform p1)
	{
		for (int i = 0; i < mSlotSettings.Length; i++)
		{
			ActivityCampCharacter clickChr = mSlotSettings[i].GetClickChr(p1);
			if (clickChr != null)
			{
				clickChr.OnInteraction();
				break;
			}
		}
	}

	public void SetCameraEnable(bool p1)
	{
		if (CampCamera != null)
		{
			CampCamera.enabled = p1;
		}
		if ((m_sceneOverlay != null) & p1)
		{
			m_sceneOverlay.UpdateSceneGlobalParam();
		}
	}

	public void StartDlgListTask(ActivityCampCharacter p1)
	{
		m_dlgListTask = CampDialogueListTask.Start(p1);
	}

	public void StopDlgListTask()
	{
		if (m_dlgListTask != null)
		{
			m_dlgListTask.Stop();
			m_dlgListTask = null;
		}
	}

	public void ShowCharacter(bool p1)
	{
		ActivityCharacterSlotSetting[] array = mSlotSettings;
		foreach (ActivityCharacterSlotSetting activityCharacterSlotSetting in array)
		{
			activityCharacterSlotSetting.Character.Show(p1 && activityCharacterSlotSetting != mStartTimelineSlot);
		}
	}

	public Transform FindCameraBindPos(string p1)
	{
		if (mCameraPosTrans == null)
		{
			return null;
		}
		for (int i = 0; i < mCameraPosTrans.Length; i++)
		{
			if (mCameraPosTrans[i].name == p1)
			{
				return mCameraPosTrans[i];
			}
		}
		return null;
	}

	public void FocusToCharacter(int p1)
	{
		ActivityCharacterSlotSetting[] array = mSlotSettings;
		foreach (ActivityCharacterSlotSetting activityCharacterSlotSetting in array)
		{
			if (activityCharacterSlotSetting.Character.CharacterID == p1)
			{
				activityCharacterSlotSetting.Character.Hud.ShowFocusState(p1: true);
				mCameraCtrl.FocusTo(activityCharacterSlotSetting.Character.ChrObj.gameObject);
			}
		}
	}

	public void HideFocusUI()
	{
		ActivityCharacterSlotSetting[] array = mSlotSettings;
		foreach (ActivityCharacterSlotSetting activityCharacterSlotSetting in array)
		{
			if (activityCharacterSlotSetting.Character.Hud != null)
			{
				activityCharacterSlotSetting.Character.Hud.ShowFocusState(p1: false);
			}
		}
	}

	private void RegisterEvent()
	{
		PlayerContext.EventOnActivityCampOperate += OnCampsiteDialogRes;
		PlayerContext.EventOnPlayCampStage += OnCampTimelineRes;
		PlayerContext.EventOnPlayerInfoInitEnd += OnPlayerInfoInitEnd;
		Singleton<EventManager>.Instance._0024xob<int, string>(EventID.PlayAnimation, PlayActorAnimation);
		Singleton<EventManager>.Instance._0024Wob<int>(EventID.RestoreAnimation, RestoreActorAnimation);
		Singleton<EventManager>.Instance._0024xob<int, int>(EventID.CampInteraction, PlayInteraction);
		Singleton<EventManager>.Instance._0024wob(EventID.SelectCard_Close, OnSelectCardClose);
		Singleton<EventManager>.Instance._0024Wob<Transform>(EventID.CampCameraClick, OnClick);
		mCameraCtrl.RegisterEvent();
	}

	private void UnRegisterEvent()
	{
		PlayerContext.EventOnActivityCampOperate -= OnCampsiteDialogRes;
		PlayerContext.EventOnPlayCampStage -= OnCampTimelineRes;
		PlayerContext.EventOnPlayerInfoInitEnd -= OnPlayerInfoInitEnd;
		Singleton<EventManager>.Instance._0024Zob<int, string>(EventID.PlayAnimation, PlayActorAnimation);
		Singleton<EventManager>.Instance._0024zob<int>(EventID.RestoreAnimation, RestoreActorAnimation);
		Singleton<EventManager>.Instance._0024Zob<int, int>(EventID.CampInteraction, PlayInteraction);
		Singleton<EventManager>.Instance._0024Yob(EventID.SelectCard_Close, OnSelectCardClose);
		Singleton<EventManager>.Instance._0024zob<Transform>(EventID.CampCameraClick, OnClick);
		if (mCameraCtrl != null)
		{
			mCameraCtrl.UnRegisterEvent();
		}
	}

	private void PlayActorAnimation(int p1, string p2)
	{
		FindCharacter(p1)?.PlayerTimelineAnimation(p2);
	}

	private void RestoreActorAnimation(int p1)
	{
		FindCharacter(p1)?.RestoreTimelineAnimation();
	}

	private void PlayInteraction(int p1, int p2)
	{
		if (p1 > 0)
		{
			ActivityCampCharacter activityCampCharacter = FindCharacter(p1);
			if (activityCampCharacter != null)
			{
				activityCampCharacter.Show(p1: true);
				activityCampCharacter.TriggerInteractAction(p2);
			}
		}
		else if (!(mTriggerTimelineSlot == null))
		{
			mTriggerTimelineSlot.Character.Show(p1: true);
			mTriggerTimelineSlot.Character.TriggerInteractAction(p2);
		}
	}

	private void OnSelectCardClose()
	{
		if (IsActive)
		{
			QuestRefreshCamp(p1: true);
		}
	}
}
