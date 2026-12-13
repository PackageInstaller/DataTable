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

public class ActivityCampMapTask(string _1) : MapSceneTaskBase(_1)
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
			if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_DailyMission, _1: false))
			{
				return false;
			}
			foreach (ILBGamePlayerProcessingMissionBase item in GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>().GamePlayer._0024KxD())
			{
				if (item != null && (item._0024SHe() == 1002 || item._0024SHe() == 1003 || item._0024SHe() == 1004) && item._0024tHe())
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

	public static ActivityCampMapTask StartTask(int _1, int _1, Func<bool> _1 = null)
	{
		s_iCurrentActivityID = ((_1 != 0) ? _1 : 210501);
		ConfigDataCampInfo configDataCampInfo = ConfigDataLoader.Instance.GetConfigDataCampInfo(_1);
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
		mInstance.OnEnterEnd = _1;
		return mInstance;
	}

	public static ActivityCampMapTask ResumeMapTask(int _1, Func<bool> _1 = null)
	{
		ConfigDataCampInfo configDataCampInfo = ConfigDataLoader.Instance.GetConfigDataCampInfo(_1);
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
			mInstance.OnEnterEnd = _1;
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

	public static int FuncDialogPriority(ConfigDataActivityCharacterInCamp _1)
	{
		ProjectUPlayerContext playerContext = GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();
		int num = 0;
		if (_1 != null && _1.OperationIDs.Count > 0)
		{
			for (int i = 0; i < _1.OperationIDs.Count; i++)
			{
				if (!playerContext.GamePlayer._0024NgD(_1.ID, _1.OperationIDs.get_Item(i), out var _))
				{
					continue;
				}
				ConfigDataActivityOperationInCamp configDataActivityOperationInCamp = ConfigDataLoader.Instance.GetConfigDataActivityOperationInCamp(_1.OperationIDs.get_Item(i));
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
			if (!playerContext.GamePlayer._0024ogD(item.Key, out var ) || ConfigDataLoader.Instance.GetConfigDataCharacterInfo(item.Value.CharacterID) == null)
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
				if (!playerContext.GamePlayer._0024NgD(value.ID, value.OperationIDs.get_Item(i), out ))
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

	public static bool IsFirstEnter(int _1, bool _1 = false)
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		if (!projectUPlayerContext.GamePlayer._0024vzd(GameFunctionType.GameFunctionType_UnrealSea, _1))
		{
			if (_1)
			{
				projectUPlayerContext.GamePlayer._0024Xzd(GameFunctionType.GameFunctionType_UnrealSea, _1);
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

	public static bool CanEnterMapAfterBattleFailed(ConfigDataUnrealSeaSetting _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (OperateActivityUIUtil.GetActivityInfo(_1.ActivityID) == null)
		{
			return false;
		}
		ProjectUPlayerContext playerContext = GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();
		ConfigDataUnrealSeaInfo configDataUnrealSeaInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(_1.StartID);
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
		if (playerContext.GamePlayer._0024ozD(configDataUnrealSeaLevelInfo.ID))
		{
			return true;
		}
		return false;
	}

	public ActivityCampUITask StartCampUITask(UIIntent _1 = null)
	{
		m_mapUITask = ActivityCampUITask.StartTask(_1);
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
		InitializeView(_1: true);
	}

	public void HideUI()
	{
		mUIShowOrHide = false;
		m_mapHudTask.ShowOrHideLayer(false);
		m_mapUITask.ShowOrHideLayer(false);
		mUIShowComplete = false;
		mUIShowDelayTime = 0f;
	}

	public void ShowUI(float _1 = 0f, Action<UIProcess, bool> _1 = null)
	{
		mUIShowOrHide = true;
		if (_1 <= 0f)
		{
			ShowUIImm(_1);
		}
		else
		{
			mUIShowDelayTime = _1;
		}
	}

	private void ShowUIImm(Action<UIProcess, bool> _1 = null)
	{
		m_mapHudTask.ShowOrHideLayer(true);
		if (!mUIShowComplete)
		{
			if (miRefreshingViewStep == 1)
			{
				StartShowHud(mbEnter);
			}
			else
			{
				StartShowHud(_1: false);
			}
			mUIShowComplete = true;
		}
		m_mapUITask.ShowOrHideLayer(true);
		m_mapUITask.ShowUIState((UIProcess arg, bool arg2) =>
		{
			if (_1 != null)
			{
				OnEnterEnd = null;
				_1(arg, arg2);
			}
			TryEnterEnd();
		});
		if (miRefreshingViewStep == 1)
		{
			if (mbEnter)
			{
				Debug.Log("[Guide] Broadcast Enter Camp");
				Singleton<GuideManager>.Instance.LogRegisteredGuideId();
				Singleton<EventManager>.Instance._0024vNb(EventID.WorldMap_OnEnterCompleted);
			}
			miRefreshingViewStep = 2;
		}
	}

	private void StartShowHud(bool _1)
	{
		for (int i = 0; i < mSlotSettings.Length; i++)
		{
			if (mSlotSettings[i].Character.Hud != null)
			{
				mSlotSettings[i].Character.Hud.StartShow(_1);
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

	protected override void PostUpdateView(MapSceneUpdatePipeLineCtxBase _1)
	{
		base.PostUpdateView(_1);
		if (m_mainLayer.State != SceneLayerBase.LayerState.InStack)
		{
			BlackJack.BJFramework.Runtime.Scene.SceneManager.Instance.PushLayer(m_mainLayer);
		}
	}

	public void LockInteraction(bool _1)
	{
		mbLockInteraction = _1;
	}

	public bool CanInteractionWithScene(bool _1 = false)
	{
		if (IsLockInteraction)
		{
			if (_1)
			{
				Debug.Log("CanInteractionWithScene:IsLockInteraction");
			}
			return false;
		}
		if (m_netTask.IsBlocking)
		{
			if (_1)
			{
				Debug.Log("CanInteractionWithScene:IsBlocking");
			}
			return false;
		}
		if (!Instance.IsTimelineEnd())
		{
			if (_1)
			{
				Debug.Log("CanInteractionWithScene:IsTimelineEnd");
			}
			return false;
		}
		if (mbRefreshQuest)
		{
			if (_1)
			{
				Debug.Log("CanInteractionWithScene:mbRefreshQuest");
			}
			return false;
		}
		if (miRefreshingViewStep < 1)
		{
			if (_1)
			{
				Debug.Log("CanInteractionWithScene:miRefreshingViewStep");
			}
			return false;
		}
		if (miReadyStep < 3)
		{
			if (_1)
			{
				Debug.Log("CanInteractionWithScene:miReadyStep");
			}
			return false;
		}
		if (!IsUpdatePipeLineEnd)
		{
			if (_1)
			{
				Debug.Log("CanInteractionWithScene:IsUpdatePipeLineEnd");
			}
			return false;
		}
		if (!mUIShowComplete)
		{
			if (_1)
			{
				Debug.Log("CanInteractionWithScene:mUIShowComplete");
			}
			return false;
		}
		if (OnEnterEnd != null)
		{
			if (_1)
			{
				Debug.Log("CanInteractionWithScene:OnEnterEnd");
			}
			return false;
		}
		return true;
	}

	public void Show(bool _1)
	{
		UnitySceneLayer unitySceneLayer = m_layerArray[0] as UnitySceneLayer;
		if (unitySceneLayer != null)
		{
			foreach (GameObject unitySceneRootObj in unitySceneLayer.UnitySceneRootObjs)
			{
				unitySceneRootObj.SetActiveSafely(_1);
			}
		}
		if (_1)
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
		int num = GameStaticVar.gamePlayer._0024aLD();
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
				if (PlayerContext.GamePlayer._0024dWD(mCampConfig.WPBGMSetting.get_Item(num2).WPID) && !string.IsNullOrEmpty(mCampConfig.WPBGMSetting.get_Item(num2).BGM))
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
		if (activityInfo == null || !activityInfo._0024vIe(projectUPlayerContext.GetCurrServerTime()))
		{
			return false;
		}
		int dayOfYear = GameStaticVar.playerContext.GetCurrServerTime().DayOfYear;
		int num = 0;
		int  = 0;
		if (XianJianCollectionUITask.HasNewCollection(OperationalActivityType.OperationalActivityType_XianJian))
		{
			return true;
		}
		if (MiniGameShiLiPoHelper.IsNeedShowRedPointShiLipoChallenge())
		{
			return true;
		}
		if (GameStaticVar.gamePlayer._0024Zzd(GameFunctionType.GameFunctionType_XianJian, num, out ))
		{
			if ( == 0)
			{
				return true;
			}
			if ( != dayOfYear)
			{
				return !OperateActivityUIUtil.IsPastActivity(activityInfo._0024pIe());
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
		return UnRealSeaManualUITask.HasCanStartLevel(activityInfo._0024pIe());
	}

	public static void AddActivityShowRedPoint()
	{
		int dayOfYear = GameStaticVar.playerContext.GetCurrServerTime().DayOfYear;
		int num = 0;
		int  = 0;
		if (GameStaticVar.gamePlayer._0024Zzd(GameFunctionType.GameFunctionType_XianJian, num, out ))
		{
			GameStaticVar.gamePlayer._0024zzd(GameFunctionType.GameFunctionType_XianJian, num);
			GameStaticVar.gamePlayer._0024Yzd(GameFunctionType.GameFunctionType_XianJian, num, dayOfYear);
		}
		else
		{
			GameStaticVar.gamePlayer._0024Yzd(GameFunctionType.GameFunctionType_XianJian, num, dayOfYear);
		}
	}

	protected override bool IsNeedLoadStaticRes()
	{
		return mSceneChanged;
	}

	protected override void StartLoadStaticRes(MapSceneUpdatePipeLineCtxBase _1)
	{
		m_layerDes = new LayerDesc[1];
		m_layerDes[0].m_isUILayer = false;
		m_layerDes[0].m_layerName = Path.GetFileName(msScenePrefab) + "_Activity";
		m_layerDes[0].m_layerResPath = msScenePrefab;
		base.StartLoadStaticRes(_1);
	}

	protected override bool OnStart(object _1, Action<bool> _1)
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
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(object _1 = null, Action<bool> _1 = null)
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
		return base.OnResume(_1, _1);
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

	public void Close(Func<bool> _1 = null)
	{
		Stop();
		ReturnToPrevMapTask(_1);
	}

	public void ReturnToPrevMapTask(Func<bool> _1 = null)
	{
		if (mbRetCampOrWorld)
		{
			CommonUITask.Instance.EnterCamp(_1);
			return;
		}
		CommonUITask.Instance.EnterWorldMap(0, 0, _1: true, () =>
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

	protected override bool IsNeedCollectAllDynamicResForLoad(MapSceneUpdatePipeLineCtxBase _1)
	{
		return mSlotSettings != null;
	}

	public static void CollectRefreshCampCfgChr(ConfigDataActivityCharacterInCamp _1, Dictionary<int, bool> _1, Dictionary<int, ActivityCampSlotType> _1)
	{
		if (!_1.ContainsKey(_1.CharacterID))
		{
			_1.Add(_1.CharacterID, value: true);
			if (ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(_1.CharacterID) != null && !_1.ContainsKey(_1.CharacterID))
			{
				_1.Add(_1.CharacterID, _1.ValidCampSlotType);
			}
		}
	}

	public static bool RefreshCampCfgHasDuplicateChr(ConfigDataActivityCharacterInCamp _1, Dictionary<int, bool> _1)
	{
		if (_1.ContainsKey(_1.CharacterID))
		{
			return true;
		}
		return false;
	}

	private bool TrySetSlotSetting(ConfigDataActivityCharacterInCamp _1, int _1, int _1, List<ActivityCharacterSlotSetting> _1, List<int> _1, int _1 = 0)
	{
		_1.Clear();
		for (int i = _1; i < mSlotSettings.Length; i++)
		{
			if (mSlotSettings[i].RefreshChrConf == null && CheckGroup(mSlotSettings[i].OccupyGroup) && (mSlotSettings[i].OccupyGroup <= 0 || !_1.Contains(mSlotSettings[i].OccupyGroup)) && mSlotSettings[i].TrySetRefreshCfg(_1, null, null, _1))
			{
				_1.Add(mSlotSettings[i]);
				_1.Add(mSlotSettings[i].OccupyGroup);
				if (_1.Count >= _1)
				{
					return true;
				}
			}
		}
		return false;
	}

	private void RefreshAllSlot(IEnumerable<ConfigDataActivityCharacterInCamp> _1, int _1 = 0)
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
			foreach (ConfigDataActivityCharacterInCamp item in _1)
			{
				if (mSlotSettings[i].TrySetRefreshCfg(item, configDataActivityCharacterInCamp, list, _1))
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
			if (item.Value.CharacterID != 0 && item.Value.ActivityId == CurrentActivityID() && (item.Value.ValidCampSlotType == ActivityCampSlotType.ActivityCampSlotType_NpcChest || PlayerContext.GamePlayer._0024ogD(item.Key, out var _)) && ConfigDataLoader.Instance.GetConfigDataCharacterInfo(item.Value.CharacterID) != null)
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
		IEnumerable<ConfigDataActivityCharacterInCamp> enumerable = from keyValuePair in mRemainRefreshCamp
			where keyValuePair.Key.ValidCampSlotType == ActivityCampSlotType.ActivityCampSlotType_HasTask
			select keyValuePair.Key;
		RefreshAllSlot(enumerable);
		enumerable = from keyValuePair in mRemainRefreshCamp
			where keyValuePair.Key.ValidCampSlotType == ActivityCampSlotType.ActivityCampSlotType_HasTask
			select keyValuePair.Key;
		if (enumerable.Count() > 0)
		{
			RefreshAllSlot(enumerable, 2);
		}
	}

	public static List<int> GetCustomCharIds()
	{
		return GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>()?.GamePlayer._0024FyD().CardInfo.DisplayCharacterDic?.Select((KeyValuePair<BusinessCardDisPlayCharacterSite, CharSimplestInfo> keyValuePair) => keyValuePair.Value.CharId).ToList();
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
				List<IStaticActor> list = PlayerContext.GamePlayer._0024QmD().ToList();
				list.Shuffle();
				foreach (IStaticActor item in list)
				{
					if ((customCharIds == null || !customCharIds.Contains(item._0024MIC())) && !usedCharacter.ContainsKey(item._0024MIC()))
					{
						mRandomCharacters.Add(item._0024MIC());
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

	private void StartTimeLineEndAction(int _1)
	{
		Debug.Log("StartTimeLineEndAction " + _1);
		m_netTask.SendStage(_1);
		mStartTimeline = null;
	}

	private void StartOperationTimeLineEndAction(int _1, ConfigDataActivityOperationInCamp _1)
	{
		Debug.Log("StartOperationTimeLineEndAction");
		mStartTimelineSlot = null;
		if (_1.ShowType != ActivityDialogueShowTypeEnum.ActivityDialogueShowTypeEnum_LocalTimeLine)
		{
			Debug.Log("Send Index 0");
			Instance.LockInteraction(_1: true);
			mTimelinePlayer.ServerReturn = false;
			m_netTask.SendOpe(_1, _1.ID, Math.Min(_1.FuncInfos.Count - 1, 0));
		}
		else
		{
			mTimelinePlayer.ServerReturn = true;
		}
		EndRefreshView();
	}

	private void StartOperationDlgEndAction(int _1, int _1, ConfigDataActivityOperationInCamp _1)
	{
		Debug.Log("StartOperationDlgEndAction:" + _1);
		m_netTask.SendOpe(_1, _1.ID, Math.Min(_1.FuncInfos.Count - 1, _1));
		EndRefreshView();
		ShowUI(0.5f);
	}

	protected override List<string> CollectAllDynamicResForLoad(MapSceneUpdatePipeLineCtxBase _1)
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
		if (mCampConfig.StartTimeLine > 0 && !PlayerContext.GamePlayer._0024bLD(mCampConfig.StartTimeLine))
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

	protected override void StartLoadDynamicRes(List<string> _1, MapSceneUpdatePipeLineCtxBase _1)
	{
		if (usedCharacter != null && usedCharacter.Count != 0)
		{
			_1.m_loadingDynamicResCorutineCount++;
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
				_1.m_loadingDynamicResCorutineCount--;
				if (IsLoadAllResCompleted(_1))
				{
					OnLoadAllResCompleted(_1);
				}
			});
		}
		base.StartLoadDynamicRes(_1, _1);
	}

	private bool CheckGroup(int _1)
	{
		if (_1 <= 0)
		{
			return true;
		}
		return !usedGroup.ContainsKey(_1);
	}

	private void OccupyGroup(int _1)
	{
		if (_1 > 0)
		{
			usedGroup.Add(_1, value: true);
		}
	}

	protected override void OnLoadStaticResCompleted(MapSceneUpdatePipeLineCtxBase _1)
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
		base.OnLoadStaticResCompleted(_1);
	}

	protected override void UpdateView(MapSceneUpdatePipeLineCtxBase _1)
	{
		Show(_1: true);
		Debug.LogWarning("CampMapTaskUpdat:" + miReadyStep + " " + RefreshCharacter);
		CreateCharacters();
		if (RefreshCharacter && miReadyStep == 3)
		{
			InitializeView(_1: false);
		}
		base.UpdateView(_1);
	}

	private void InitializeView(bool _1)
	{
		RefreshHud();
		StartRefreshView();
		StartCoroutine(StartViewCoroutine(_1));
	}

	protected void OnCampTimelineRes(int _1, int _1)
	{
		mTimelinePlayer.ServerReturn = true;
		if (_1 != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(_1);
		}
	}

	public void OnPlayerInfoInitEnd()
	{
		if (State == TaskState.Running)
		{
			QuestRefreshCamp();
		}
	}

	protected void OnCampsiteDialogRes(int _1, int _1, int _1, sbyte _1, List<BagItem> _1)
	{
		Instance.LockInteraction(_1: false);
		if (_1 != 0)
		{
			mTimelinePlayer.ServerReturn = true;
			CommonUtility.ShowErrorCodeStringInfo(_1);
			Debug.Log("[Guide] res != ErrorCode.Ok");
			return;
		}
		ConfigDataActivityOperationInCamp configDataActivityOperationInCamp = ConfigDataLoader.Instance.GetConfigDataActivityOperationInCamp(_1);
		if (configDataActivityOperationInCamp == null)
		{
			mTimelinePlayer.ServerReturn = true;
			Debug.Log("[Guide] opeCfg == null");
			return;
		}
		bool flag = false;
		if (configDataActivityOperationInCamp.FuncInfos.Count > _1 && _1 > -1)
		{
			ActivityCampOperationFuncInfo activityCampOperationFuncInfo = configDataActivityOperationInCamp.FuncInfos.get_Item((int)_1);
			switch (activityCampOperationFuncInfo.Func)
			{
			case ActivityDialogueFuncEnum.ActivityDialogueFuncEnum_StartBattle:
			{
				int p2 = activityCampOperationFuncInfo.P1;
				int wayPointId2 = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(p2).GetWayPointId();
				WayPointInfo wayPointInfo2 = PlayerContext.GamePlayer._0024cWD(wayPointId2);
				WayPointEventInfo wayPointEventInfo = new WayPointEventInfo(p2, wayPointInfo2);
				Singleton<HappeningManager>.Instance.Happening.InitWayPointInfo(BattleType.BattleType_WayPointEvent, wayPointEventInfo, wayPointInfo2, null, wayPointEventInfo.m_battleSceneId);
				Singleton<HappeningManager>.Instance.StartHappening(BattleType.BattleType_WayPointEvent, wayPointEventInfo.m_battleSceneId, wayPointEventInfo.m_dialogInfoBefore);
				Debug.Log("[Guide] DialogueFuncEnum_StartBattle");
				return;
			}
			case ActivityDialogueFuncEnum.ActivityDialogueFuncEnum_StartBattleChoice:
			{
				int p = activityCampOperationFuncInfo.P1;
				ConfigDataWayPointEventInfo configDataWayPointEventInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(p);
				if (configDataWayPointEventInfo != null)
				{
					int wayPointId = configDataWayPointEventInfo.GetWayPointId();
					WayPointInfo wayPointInfo = PlayerContext.GamePlayer._0024cWD(wayPointId);
					Singleton<HappeningManager>.Instance.StartWaypointEvent(configDataWayPointEventInfo.ID, wayPointInfo, null);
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
					Singleton<EventManager>.Instance._0024VNb(EventID.Camp_XianJianEventEnd, _1);
				});
				break;
			case ActivityDialogueFuncEnum.ActivityDialogueFuncEnum_PlayAction:
				mOperationId = _1;
				mCharRefreshId = _1;
				mSelectIndex = _1;
				break;
			}
		}
		if (_1 != null && _1.Count > 0)
		{
			IEnumerable<BagItem> source = _1.Where((BagItem bagItem) => bagItem.m_itemId != 402011300);
			if (source.Count() > 0)
			{
				flag = true;
				ShowRewardUITask.StartUITask(source.ToList(), _1: false, () =>
				{
					Debug.Log("[Guide] Broadcast Camp Event End");
					Singleton<GuideManager>.Instance.LogRegisteredGuideId();
					Singleton<EventManager>.Instance._0024VNb(EventID.Camp_XianJianEventEnd, _1);
				});
			}
			IEnumerable<BagItem> source2 = _1.Where((BagItem bagItem) => bagItem.m_itemId == 402011300);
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
		if (!flag && PlayerContext.GamePlayer._0024OgD(_1))
		{
			flag = true;
			Debug.Log("[Guide] Broadcast Camp Event End");
			Singleton<GuideManager>.Instance.LogRegisteredGuideId();
			Singleton<EventManager>.Instance._0024VNb(EventID.Camp_XianJianEventEnd, _1);
		}
		Debug.Log("[Guide] OnCampsiteDialogRes End");
	}

	public void QuestRefreshCamp(bool _1 = false)
	{
		if (miRefreshingViewStep >= 1)
		{
			RefreshCamp(_1);
			return;
		}
		mbRefreshQuest = true;
		TriggerReRandomChr = _1;
	}

	public void RefreshCamp(bool _1 = false)
	{
		mSceneChanged = false;
		RefreshCharacter = false;
		TriggerReShuffle = false;
		TriggerReRandomChr = _1;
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
		StartShowHud(_1: false);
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
				mStartTimelineSlot.Character.Show(_1: false);
			}
		}
		if (miReadyStep == 1)
		{
			miReadyStep = 2;
		}
	}

	public void TestStartTimeLineCouroutine(int _1)
	{
		TimeLineCoroutine(null, _1, null);
	}

	public void TestOperation(int _1)
	{
		ConfigDataActivityOperationInCamp configDataActivityOperationInCamp = ConfigDataLoader.Instance.GetConfigDataActivityOperationInCamp(_1);
		if (configDataActivityOperationInCamp == null)
		{
			return;
		}
		if (configDataActivityOperationInCamp.TriggerTimeLine > 0)
		{
			PlayTimeLine(null, configDataActivityOperationInCamp.TriggerTimeLine, () =>
			{
				ShowUI(0.5f);
				m_mainLayer.StartCoroutine(SimulateServerReturn(0.1f, _1));
			});
		}
		else if (configDataActivityOperationInCamp.DialogueID > 0)
		{
			Instance.HideUI();
			DialogUITask.StartDialogUITask(configDataActivityOperationInCamp.DialogueID, DialogCallType.Normal, delegate
			{
				ShowUI(0.5f);
				m_mainLayer.StartCoroutine(SimulateServerReturn(0.1f, _1));
			});
		}
	}

	public bool CheckCanLeaveCamp(bool _1 = true)
	{
		int mainTaskCharID = MainTaskCharID;
		if (mainTaskCharID > 0)
		{
			if (_1)
			{
				string text = ConfigDataUtils._0024nGb(StringTableId.StringTableId_CampToWorldBlock);
				if (text != null)
				{
					ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(mainTaskCharID);
					if (configDataCharacterInfo != null)
					{
						TipWindowUITask.ShowTipWindow(string.Format(text, ConfigDataUtils._0024MGb(configDataCharacterInfo.NameStrKey)));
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

	private IEnumerator SimulateServerReturn(float _1, int _1)
	{
		yield return new WaitForSeconds(_1);
		OnCampsiteDialogRes(0, _1, 0, 0, null);
	}

	private bool TimeLineCoroutine(ActivityCharacterSlotSetting _1, int _1, Action _1)
	{
		float num = 1.5f;
		float num2 = 1.3f;
		bool flag = false;
		ConfigDataActivityCampTimeLine configDataActivityCampTimeLine = ConfigDataLoader.Instance.GetConfigDataActivityCampTimeLine(_1);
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
							mSlotSettings[i].Character.PlayEffect(configDataCharacterEffectInfo, num);
							flag = true;
							break;
						}
					}
				}
			}
			if (flag)
			{
				HideUI();
				mCameraCtrl.ProcessLock4TouchClick(TouchLockType.CutScene, _1: true);
				mCameraCtrl.ProcessLock4TouchMove(TouchLockType.CutScene, _1: true);
				Singleton<TimerManager>.Instance.Start(num2, () =>
				{
					PlayTimeLine(_1, _1, _1);
					mCameraCtrl.ProcessLock4TouchMove(TouchLockType.CutScene, _1: false);
					mCameraCtrl.ProcessLock4TouchClick(TouchLockType.CutScene, _1: false);
				});
			}
			else
			{
				PlayTimeLine(_1, _1, _1);
			}
			return true;
		}
		return false;
	}

	protected IEnumerator StartViewCoroutine(bool _1 = true)
	{
		yield return AfterBattleStep();
		if (_1)
		{
			mCameraCtrl.SetCampCameraDefaultZoomPosition(true);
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
				DialogUITask.StartDialogUITask(mStartOperation.DialogueID, DialogCallType.Normal, (int num) =>
				{
					StartOperationDlgEndAction(num, chrCampID, opeCfg);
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
		mbEnter = _1;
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
				Singleton<EventManager>.Instance._0024vNb(EventID.WorldMap_OnEnterCompleted);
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

	public bool PlayTimeLine(ActivityCharacterSlotSetting _1, int _1, Action _1)
	{
		Debug.Log("CampMapTask PlayTimeline:" + _1);
		mTriggerTimelineSlot = _1;
		ConfigDataActivityCampTimeLine configDataActivityCampTimeLine = ConfigDataLoader.Instance.GetConfigDataActivityCampTimeLine(_1);
		if (configDataActivityCampTimeLine != null)
		{
			GameObject gameObject = ResourceManager.Instance.LoadAssetSync<GameObject>(configDataActivityCampTimeLine.Prefab);
			if (gameObject != null)
			{
				GameObject gameObject2 = GameObjectInstanteUtil.Instantiate(gameObject);
				if (configDataActivityCampTimeLine.HideCharacter)
				{
					ShowCharacter(_1: false);
				}
				mTimelinePlayer.PlayTimeLine(gameObject2, configDataActivityCampTimeLine.CameraBlend, this, () =>
				{
					if (_1 != null)
					{
						_1();
					}
				}, () =>
				{
					ShowCharacter(_1: true);
					ShowUI(0.5f);
				});
				HideUI();
				return true;
			}
		}
		return false;
	}

	public void SetScene(ConfigDataCampInfo _1)
	{
		string text = "Assets/GameProject/RuntimeAssets/Scenes/" + _1.Scene;
		mCampConfig = _1;
		mSceneChanged = false;
		if (msScenePrefab != text)
		{
			mSceneChanged = true;
			msScenePrefab = text;
			ClearAllContextAndRes();
		}
	}

	public ActivityCampCharacter FindCharacter(int _1)
	{
		if (mSlotSettings == null)
		{
			return null;
		}
		for (int i = 0; i < mSlotSettings.Length; i++)
		{
			if (mSlotSettings[i].Character.CharacterID == _1)
			{
				return mSlotSettings[i].Character;
			}
		}
		return null;
	}

	public ActivityCharacterSlotSetting FindCharacterSlotSetting(int _1)
	{
		if (mSlotSettings == null)
		{
			return null;
		}
		for (int i = 0; i < mSlotSettings.Length; i++)
		{
			if (mSlotSettings[i].Character.CharacterID == _1)
			{
				return mSlotSettings[i];
			}
		}
		return null;
	}

	public ActivityCharacterSlotSetting FindCharacterSlotSettingBySlotType(CampSlotType _1)
	{
		if (mSlotSettings == null)
		{
			return null;
		}
		for (int i = 0; i < mSlotSettings.Length; i++)
		{
			if (mSlotSettings[i].IsValid((int)_1))
			{
				return mSlotSettings[i];
			}
		}
		return null;
	}

	public ActivityCampCharacter FindCharacterByRefreshConfig(int _1)
	{
		if (mSlotSettings == null)
		{
			return null;
		}
		for (int i = 0; i < mSlotSettings.Length; i++)
		{
			if (mSlotSettings[i].RefreshChrConf != null && mSlotSettings[i].RefreshChrConf.ID == _1)
			{
				return mSlotSettings[i].Character;
			}
		}
		return null;
	}

	public void StartCoroutine(IEnumerator _1)
	{
		m_corutineHelper.StartCorutine(_1);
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

	private void OnClick(Transform _1)
	{
		for (int i = 0; i < mSlotSettings.Length; i++)
		{
			ActivityCampCharacter clickChr = mSlotSettings[i].GetClickChr(_1);
			if (clickChr != null)
			{
				clickChr.OnInteraction();
				break;
			}
		}
	}

	public void SetCameraEnable(bool _1)
	{
		if (CampCamera != null)
		{
			CampCamera.enabled = _1;
		}
		if ((m_sceneOverlay != null) & _1)
		{
			m_sceneOverlay.UpdateSceneGlobalParam();
		}
	}

	public void StartDlgListTask(ActivityCampCharacter _1)
	{
		m_dlgListTask = CampDialogueListTask.Start(_1);
	}

	public void StopDlgListTask()
	{
		if (m_dlgListTask != null)
		{
			m_dlgListTask.Stop();
			m_dlgListTask = null;
		}
	}

	public void ShowCharacter(bool _1)
	{
		ActivityCharacterSlotSetting[] array = mSlotSettings;
		foreach (ActivityCharacterSlotSetting activityCharacterSlotSetting in array)
		{
			activityCharacterSlotSetting.Character.Show(_1 && activityCharacterSlotSetting != mStartTimelineSlot);
		}
	}

	public Transform FindCameraBindPos(string _1)
	{
		if (mCameraPosTrans == null)
		{
			return null;
		}
		for (int i = 0; i < mCameraPosTrans.Length; i++)
		{
			if (mCameraPosTrans[i].name == _1)
			{
				return mCameraPosTrans[i];
			}
		}
		return null;
	}

	public void FocusToCharacter(int _1)
	{
		ActivityCharacterSlotSetting[] array = mSlotSettings;
		foreach (ActivityCharacterSlotSetting activityCharacterSlotSetting in array)
		{
			if (activityCharacterSlotSetting.Character.CharacterID == _1)
			{
				activityCharacterSlotSetting.Character.Hud.ShowFocusState(_1: true);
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
				activityCharacterSlotSetting.Character.Hud.ShowFocusState(_1: false);
			}
		}
	}

	private void RegisterEvent()
	{
		PlayerContext.EventOnActivityCampOperate += OnCampsiteDialogRes;
		PlayerContext.EventOnPlayCampStage += OnCampTimelineRes;
		PlayerContext.EventOnPlayerInfoInitEnd += OnPlayerInfoInitEnd;
		Singleton<EventManager>.Instance._0024rNb<int, string>(EventID.PlayAnimation, PlayActorAnimation);
		Singleton<EventManager>.Instance._0024QNb<int>(EventID.RestoreAnimation, RestoreActorAnimation);
		Singleton<EventManager>.Instance._0024rNb<int, int>(EventID.CampInteraction, PlayInteraction);
		Singleton<EventManager>.Instance._0024qNb(EventID.SelectCard_Close, OnSelectCardClose);
		Singleton<EventManager>.Instance._0024QNb<Transform>(EventID.CampCameraClick, OnClick);
		mCameraCtrl.RegisterEvent();
	}

	private void UnRegisterEvent()
	{
		PlayerContext.EventOnActivityCampOperate -= OnCampsiteDialogRes;
		PlayerContext.EventOnPlayCampStage -= OnCampTimelineRes;
		PlayerContext.EventOnPlayerInfoInitEnd -= OnPlayerInfoInitEnd;
		Singleton<EventManager>.Instance._0024TNb<int, string>(EventID.PlayAnimation, PlayActorAnimation);
		Singleton<EventManager>.Instance._0024tNb<int>(EventID.RestoreAnimation, RestoreActorAnimation);
		Singleton<EventManager>.Instance._0024TNb<int, int>(EventID.CampInteraction, PlayInteraction);
		Singleton<EventManager>.Instance._0024SNb(EventID.SelectCard_Close, OnSelectCardClose);
		Singleton<EventManager>.Instance._0024tNb<Transform>(EventID.CampCameraClick, OnClick);
		if (mCameraCtrl != null)
		{
			mCameraCtrl.UnRegisterEvent();
		}
	}

	private void PlayActorAnimation(int _1, string _1)
	{
		FindCharacter(_1)?.PlayerTimelineAnimation(_1);
	}

	private void RestoreActorAnimation(int _1)
	{
		FindCharacter(_1)?.RestoreTimelineAnimation();
	}

	private void PlayInteraction(int _1, int _1)
	{
		if (_1 > 0)
		{
			ActivityCampCharacter activityCampCharacter = FindCharacter(_1);
			if (activityCampCharacter != null)
			{
				activityCampCharacter.Show(_1: true);
				activityCampCharacter.TriggerInteractAction(_1);
			}
		}
		else if (!(mTriggerTimelineSlot == null))
		{
			mTriggerTimelineSlot.Character.Show(_1: true);
			mTriggerTimelineSlot.Character.TriggerInteractAction(_1);
		}
	}

	private void OnSelectCardClose()
	{
		if (IsActive)
		{
			QuestRefreshCamp(_1: true);
		}
	}
}
