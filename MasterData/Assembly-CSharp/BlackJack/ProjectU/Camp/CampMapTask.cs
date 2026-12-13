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
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Guide;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.Tick;
using BlackJack.ProjectU.UI;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;
using EZ_Pooling;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.Camp;

public class CampMapTask(string _1) : MapSceneTaskBase(_1)
{
	private bool m_bEnterFadingFinish;

	private static bool testb = false;

	private LayerDesc[] m_layerDes = new LayerDesc[0];

	public string msScenePrefab;

	public CampCamera mCameraCtrl;

	public ConfigDataCampInfo mCampConfig;

	public CampTimeLinePlayer mTimelinePlayer = new CampTimeLinePlayer();

	public bool mSceneChanged;

	public GameObject mCameraCtrlObj;

	private BattleSceneOverlay m_sceneOverlay;

	public CharacterSlotSetting[] mSlotSettings;

	public Transform[] mCameraPosTrans;

	public ConfigDataCampTimeLine mStartTimeline;

	public ConfigDataOperationInCamp mStartOperation;

	public CharacterSlotSetting mStartTimelineSlot;

	public CharacterSlotSetting mTriggerTimelineSlot;

	public List<int> mLocalTriggerTimeLineRecords = new List<int>();

	public int mStartOperationChrRefreshID;

	public bool mbLockInteraction;

	public WorldMapUITask m_mapUITask;

	public CampCharacterUITask m_mapHudTask;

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

	public static Dictionary<int, CampSlotType> showCharacterLst = new Dictionary<int, CampSlotType>();

	public List<string> dynamicResPrefab = new List<string>(16);

	public List<CharacterSlotSetting> usedSlottings = new List<CharacterSlotSetting>(8);

	public List<int> usedCheckGroup = new List<int>(8);

	public List<CharacterSlotSetting> trysetSlottings = new List<CharacterSlotSetting>(8);

	public List<ConfigDataCharacterRefreshInCamp> tempvalidCfg = new List<ConfigDataCharacterRefreshInCamp>(16);

	public Dictionary<ConfigDataCharacterRefreshInCamp, bool> mRemainRefreshCamp = new Dictionary<ConfigDataCharacterRefreshInCamp, bool>();

	public GameObject mGoTipUIObj;

	public float mGoTipCheckTimer;

	public const string s_StrGotipRes = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CommonPrefab_ABS/GuideRemindUIPrefab.prefab";

	private const int CampExpID = 402011300;

	private Func<bool> OnEnterEnd;

	private Action OnUpdateEnd;

	public CampNetTask m_netTask = new CampNetTask();

	private static CampMapTask mInstance;

	private bool m_show;

	private bool m_isChangingScene;

	public bool m_nextHappenStepComplete;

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

	public CampCharacterUITask HudUITask => m_mapHudTask;

	public static CampMapTask Instance => mInstance;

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
			foreach (ILBGamePlayerProcessingMissionBase item in GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>().GamePlayer._0024tRD())
			{
				if (item != null && (item._0024GBe() == 1001 || item._0024GBe() == 1002 || item._0024GBe() == 1003) && item._0024hBe())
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
			CharacterSlotSetting[] array = mSlotSettings;
			foreach (CharacterSlotSetting characterSlotSetting in array)
			{
				if (characterSlotSetting.Character.HasMainTaskDlg)
				{
					return characterSlotSetting.Character.CharacterID;
				}
			}
			return 0;
		}
	}

	public bool TriggerReRandomChr { get; set; }

	public bool IsShow
	{
		get
		{
			if (m_show && null != CampCamera)
			{
				return CampCamera.gameObject.activeInHierarchy;
			}
			return false;
		}
	}

	public static Dictionary<int, CampSlotType> ShowCharacters => showCharacterLst;

	private ProjectUPlayerContext PlayerContext => GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();

	protected override LayerDesc[] LayerDescArray => m_layerDes;

	public Camera CampCamera { get; private set; }

	public static CampMapTask StartTask(int _1, Func<bool> _1 = null)
	{
		ConfigDataCampInfo configDataCampInfo = ConfigDataLoader.Instance.GetConfigDataCampInfo(_1);
		if (mInstance == null)
		{
			if (configDataCampInfo == null)
			{
				configDataCampInfo = ConfigDataLoader.Instance.GetConfigDataCampInfo(1);
			}
			mInstance = new CampMapTask("CampMapTask");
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
		Singleton<ProjectUGameStateMachine>.Instance._0024COb(ProjectUGameStateMachine.E_GAMESTATE.E_CAMP);
		return mInstance;
	}

	public static CampMapTask ResumeMapTask(int _1, Func<bool> _1 = null)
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
			Singleton<ProjectUGameStateMachine>.Instance._0024COb(ProjectUGameStateMachine.E_GAMESTATE.E_CAMP);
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

	public static int FuncDialogPriority(ConfigDataCharacterRefreshInCamp _1)
	{
		ProjectUPlayerContext playerContext = GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();
		int num = 0;
		for (int i = 0; i < _1.CharacterID.Count; i++)
		{
			ConfigDataCharacterInCamp configDataCharacterInCamp = ConfigDataLoader.Instance.GetConfigDataCharacterInCamp(_1.CharacterID.get_Item(i));
			if (configDataCharacterInCamp == null || configDataCharacterInCamp.OperationIDs.Count <= 0)
			{
				continue;
			}
			for (int j = 0; j < configDataCharacterInCamp.OperationIDs.Count; j++)
			{
				if (!playerContext.GamePlayer._0024ygD(configDataCharacterInCamp.ID, configDataCharacterInCamp.OperationIDs.get_Item(j), out var _))
				{
					continue;
				}
				ConfigDataOperationInCamp configDataOperationInCamp = ConfigDataLoader.Instance.GetConfigDataOperationInCamp(configDataCharacterInCamp.OperationIDs.get_Item(j));
				if (configDataOperationInCamp == null)
				{
					continue;
				}
				if (configDataOperationInCamp.ShowType == DialogueShowTypeEnum.DialogueShowTypeEnum_Master)
				{
					return 10000;
				}
				if (configDataOperationInCamp.ShowType == DialogueShowTypeEnum.DialogueShowTypeEnum_Branch)
				{
					if (num < 5000)
					{
						num = 5000;
					}
				}
				else if (configDataOperationInCamp.ShowType == DialogueShowTypeEnum.DialogueShowTypeEnum_Ask || configDataOperationInCamp.ShowType == DialogueShowTypeEnum.DialogueShowTypeEnum_Think)
				{
					if (num < 1000)
					{
						num = 1000;
					}
				}
				else if (configDataOperationInCamp.ShowType == DialogueShowTypeEnum.DialogueShowTypeEnum_Chat)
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

	public static DialogueShowTypeEnum GetTipType(ref bool _1, ref bool _1)
	{
		ProjectUPlayerContext playerContext = GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();
		bool hasFoodToEat = HasFoodToEat;
		DialogueShowTypeEnum dialogueShowTypeEnum = DialogueShowTypeEnum.DialogueShowTypeEnum_LocalTimeLine;
		_1 = false;
		foreach (KeyValuePair<int, ConfigDataCharacterRefreshInCamp> item in ConfigDataLoader.Instance.GetAllConfigDataCharacterRefreshInCamp())
		{
			if (!playerContext.GamePlayer._0024YgD(item.Key, out var _2))
			{
				continue;
			}
			if (item.Value.ValidCampSlotType == CampSlotType.CampSlotType_Food)
			{
				_1 = hasFoodToEat;
				continue;
			}
			if (item.Value.ValidCampSlotType == CampSlotType.CampSlotType_Shrine)
			{
				_1 = CampCharacterShrine.GetCurState() == ShrineState.DailyReward;
			}
			for (int i = 0; i < item.Value.CharacterID.Count; i++)
			{
				ConfigDataCharacterInCamp configDataCharacterInCamp = ConfigDataLoader.Instance.GetConfigDataCharacterInCamp(item.Value.CharacterID.get_Item(i));
				if (configDataCharacterInCamp == null || configDataCharacterInCamp.OperationIDs.Count <= 0)
				{
					continue;
				}
				for (int j = 0; j < configDataCharacterInCamp.OperationIDs.Count; j++)
				{
					if (!playerContext.GamePlayer._0024ygD(configDataCharacterInCamp.ID, configDataCharacterInCamp.OperationIDs.get_Item(j), out _2))
					{
						continue;
					}
					ConfigDataOperationInCamp configDataOperationInCamp = ConfigDataLoader.Instance.GetConfigDataOperationInCamp(configDataCharacterInCamp.OperationIDs.get_Item(j));
					if (configDataOperationInCamp == null)
					{
						continue;
					}
					switch (configDataOperationInCamp.ShowType)
					{
					case DialogueShowTypeEnum.DialogueShowTypeEnum_Master:
						return DialogueShowTypeEnum.DialogueShowTypeEnum_Master;
					case DialogueShowTypeEnum.DialogueShowTypeEnum_Branch:
						if (dialogueShowTypeEnum == DialogueShowTypeEnum.DialogueShowTypeEnum_LocalTimeLine || dialogueShowTypeEnum == DialogueShowTypeEnum.DialogueShowTypeEnum_Chat || dialogueShowTypeEnum == DialogueShowTypeEnum.DialogueShowTypeEnum_Think || dialogueShowTypeEnum == DialogueShowTypeEnum.DialogueShowTypeEnum_Ask)
						{
							dialogueShowTypeEnum = DialogueShowTypeEnum.DialogueShowTypeEnum_Branch;
						}
						break;
					case DialogueShowTypeEnum.DialogueShowTypeEnum_Think:
						if (dialogueShowTypeEnum == DialogueShowTypeEnum.DialogueShowTypeEnum_LocalTimeLine || dialogueShowTypeEnum == DialogueShowTypeEnum.DialogueShowTypeEnum_Chat || dialogueShowTypeEnum == DialogueShowTypeEnum.DialogueShowTypeEnum_Ask)
						{
							dialogueShowTypeEnum = DialogueShowTypeEnum.DialogueShowTypeEnum_Think;
						}
						break;
					case DialogueShowTypeEnum.DialogueShowTypeEnum_Ask:
						if (dialogueShowTypeEnum == DialogueShowTypeEnum.DialogueShowTypeEnum_LocalTimeLine || dialogueShowTypeEnum == DialogueShowTypeEnum.DialogueShowTypeEnum_Chat)
						{
							dialogueShowTypeEnum = DialogueShowTypeEnum.DialogueShowTypeEnum_Ask;
						}
						break;
					case DialogueShowTypeEnum.DialogueShowTypeEnum_Chat:
						if (dialogueShowTypeEnum == DialogueShowTypeEnum.DialogueShowTypeEnum_LocalTimeLine)
						{
							dialogueShowTypeEnum = DialogueShowTypeEnum.DialogueShowTypeEnum_Chat;
						}
						break;
					}
				}
			}
		}
		return dialogueShowTypeEnum;
	}

	public CampCharacterUITask StartHudUITask()
	{
		m_mapHudTask = CampCharacterUITask.Start();
		return m_mapHudTask;
	}

	public static void PauseHudUITask()
	{
		if (mInstance != null && mInstance.State == TaskState.Running)
		{
			mInstance.m_mapHudTask.Pause();
		}
	}

	public static void ResumeHudUITask()
	{
		if (mInstance != null && mInstance.State == TaskState.Running)
		{
			mInstance.m_mapHudTask.Resume();
			mInstance.StartShowHud(_1: false);
			mInstance.mUIShowComplete = true;
			mInstance.miReadyStep = 3;
		}
	}

	public void EnterWorldAftLoading()
	{
		Singleton<FunctionAchTipManager>.Instance.ShowTip();
		if (mUIShowComplete && mUIShowDelayTime <= 0f)
		{
			miRefreshingViewStep = 2;
		}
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

	public WorldMapUITask StartWorldUITask()
	{
		m_mapUITask = WorldMapUITask.StartTask();
		return m_mapUITask;
	}

	public void Initial()
	{
		miReadyStep = 3;
		m_nextHappenStepComplete = false;
		if (mGoTipUIObj == null && m_mapUITask.m_mapCtrl.m_goWorldMapButton != null)
		{
			GameObject asset = AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/CommonPrefab_ABS/GuideRemindUIPrefab.prefab");
			if (asset != null)
			{
				mGoTipUIObj = GameObjectInstanteUtil.Instantiate(asset);
				mGoTipUIObj.SetParent(m_mapUITask.m_mapCtrl.m_goWorldMapButton.gameObject);
				mGoTipUIObj.transform.localPosition = Vector3.zero;
				mGoTipUIObj.transform.localScale = Vector3.one;
			}
		}
		if (mGoTipUIObj != null)
		{
			mGoTipUIObj.SetActiveSafely(_1: false);
		}
		InitialUIState();
		InitializeView(_1: true);
		PlayCampMusic();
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
		ResetTipTimer();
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
		m_mapUITask.ShowUIState(WorldUIShowState.Camp, (UIProcess arg, bool arg2) =>
		{
			if (_1 != null)
			{
				OnEnterEnd = null;
				_1(arg, arg2);
			}
		});
		if (miRefreshingViewStep != 1)
		{
			return;
		}
		miRefreshingViewStep = 2;
		TryEnterEnd();
		if (mbEnter)
		{
			Debug.Log("[Guide] Broadcast Enter Camp");
			Singleton<GuideManager>.Instance.LogRegisteredGuideId();
			if (WorldMapUITask.Instance != null && WorldMapUITask.Instance.State == TaskState.Running && Singleton<GuideManager>.Instance.CheckCanTriggerCampGuideOnEnter())
			{
				Singleton<EventManager>.Instance._0024RNb(EventID.WorldMap_OnEnterCompleted);
			}
		}
	}

	public void StartShowHud(bool _1)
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
		m_netTask.ClearResultProc();
		m_mapUITask.Pause();
		m_mapHudTask.Pause();
		StopDlgListTask();
		SleepActors();
		base.OnPause();
	}

	protected override void HideAllView()
	{
		base.HideAllView();
		Show(_1: false);
	}

	protected override void PostUpdateView(MapSceneUpdatePipeLineCtxBase _1)
	{
		base.PostUpdateView(_1);
		if (m_mainLayer.State != SceneLayerBase.LayerState.InStack)
		{
			SceneManager.Instance.PushLayer(m_mainLayer);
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
		if (!IsShow)
		{
			if (_1)
			{
				Debug.Log("CanInteractionWithScene:m_show : " + m_show + " camera:" + (null != CampCamera && CampCamera.gameObject.activeInHierarchy));
			}
			return false;
		}
		return true;
	}

	public void Show(bool _1)
	{
		m_show = _1;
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
		int num = GameStaticVar.gamePlayer._0024BGD();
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
				if (PlayerContext.GamePlayer._0024LrD(mCampConfig.WPBGMSetting.get_Item(num2).WPID) && !string.IsNullOrEmpty(mCampConfig.WPBGMSetting.get_Item(num2).BGM))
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

	protected override bool IsNeedLoadStaticRes()
	{
		return mSceneChanged;
	}

	protected override void StartLoadStaticRes(MapSceneUpdatePipeLineCtxBase _1)
	{
		m_layerDes = new LayerDesc[1];
		m_layerDes[0].m_isUILayer = false;
		m_layerDes[0].m_layerName = Path.GetFileName(msScenePrefab);
		m_layerDes[0].m_layerResPath = msScenePrefab;
		base.StartLoadStaticRes(_1);
	}

	protected override bool OnStart(object _1, Action<bool> _1)
	{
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
		if (mCameraCtrl != null && State == TaskState.Running && IsShow)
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
		if (miReadyStep == 3)
		{
			if (Input.touchCount > 0 || Input.GetMouseButtonDown(0))
			{
				ResetTipTimer();
			}
			if (!Singleton<GuideManager>.Instance.isGuiding)
			{
				if (mGoTipUIObj != null && !mGoTipUIObj.activeSelf && mGoTipCheckTimer > 0f && CheckCanLeaveCamp(_1: false))
				{
					mGoTipCheckTimer -= Time.deltaTime;
					if (mGoTipCheckTimer <= 0f)
					{
						ShowTipTimer();
					}
				}
			}
			else if (mGoTipUIObj != null && mGoTipUIObj.activeSelf)
			{
				mGoTipUIObj.SetActiveSafely(_1: false);
				ResetTipTimer();
			}
		}
		base.OnUpdate();
	}

	protected override void OnStop()
	{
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
		Singleton<LoaderManager>.Instance.Clear();
		MonoSingleton<CharacterResourceManager>.Instance.RemoveAllCharacter();
		Singleton<EZ_PoolManager>.DestroyInstance();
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

	private void SleepActors()
	{
		if (mSlotSettings != null)
		{
			for (int i = 0; i < mSlotSettings.Length; i++)
			{
				mSlotSettings[i].Sleep();
			}
		}
	}

	protected override bool IsNeedCollectAllDynamicResForLoad(MapSceneUpdatePipeLineCtxBase _1)
	{
		return mSlotSettings != null;
	}

	public static void CollectRefreshCampCfgChr(ConfigDataCharacterRefreshInCamp _1, Dictionary<int, bool> _1, Dictionary<int, CampSlotType> _1)
	{
		for (int i = 0; i < _1.CharacterID.Count; i++)
		{
			ConfigDataCharacterInCamp configDataCharacterInCamp = ConfigDataLoader.Instance.GetConfigDataCharacterInCamp(_1.CharacterID.get_Item(i));
			if (configDataCharacterInCamp != null && !_1.ContainsKey(configDataCharacterInCamp.CharacterID))
			{
				_1.Add(configDataCharacterInCamp.CharacterID, value: true);
				if (ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(configDataCharacterInCamp.CharacterID) != null && !_1.ContainsKey(configDataCharacterInCamp.CharacterID))
				{
					_1.Add(configDataCharacterInCamp.CharacterID, _1.ValidCampSlotType);
				}
			}
		}
	}

	public static bool RefreshCampCfgHasDuplicateChr(ConfigDataCharacterRefreshInCamp _1, Dictionary<int, bool> _1)
	{
		for (int i = 0; i < _1.CharacterID.Count; i++)
		{
			ConfigDataCharacterInCamp configDataCharacterInCamp = ConfigDataLoader.Instance.GetConfigDataCharacterInCamp(_1.CharacterID.get_Item(i));
			if (configDataCharacterInCamp != null && _1.ContainsKey(configDataCharacterInCamp.CharacterID))
			{
				return true;
			}
		}
		return false;
	}

	private bool TrySetSlotSetting(ConfigDataCharacterRefreshInCamp _1, int _1, int _1, List<CharacterSlotSetting> _1, List<int> _1, int _1 = 0)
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

	private void RefreshAllSlot(IEnumerable<ConfigDataCharacterRefreshInCamp> _1, int _1 = 0)
	{
		ConfigDataCharacterRefreshInCamp configDataCharacterRefreshInCamp = null;
		for (int i = 0; i < mSlotSettings.Length; i++)
		{
			if (mSlotSettings[i].RefreshChrConf != null || !CheckGroup(mSlotSettings[i].OccupyGroup))
			{
				continue;
			}
			configDataCharacterRefreshInCamp = null;
			trysetSlottings.Clear();
			tempvalidCfg.Clear();
			List<ConfigDataCharacterRefreshInCamp> list = (TriggerReShuffle ? tempvalidCfg : null);
			foreach (ConfigDataCharacterRefreshInCamp item in _1)
			{
				if (!mSlotSettings[i].TrySetRefreshCfg(item, configDataCharacterRefreshInCamp, list, _1))
				{
					continue;
				}
				if (item.CharacterID.Count == 1)
				{
					configDataCharacterRefreshInCamp = item;
					list?.Add(configDataCharacterRefreshInCamp);
					trysetSlottings.Clear();
					continue;
				}
				usedCheckGroup.Clear();
				usedCheckGroup.Add(mSlotSettings[i].OccupyGroup);
				if (TrySetSlotSetting(item, i + 1, item.CharacterID.Count - 1, usedSlottings, usedCheckGroup))
				{
					configDataCharacterRefreshInCamp = item;
					trysetSlottings.Clear();
					trysetSlottings.AddRange(usedSlottings);
				}
			}
			if (list != null && list.Count > 0)
			{
				configDataCharacterRefreshInCamp = list.get_Item(ThreadSafeRandom.ThisThreadsRandom.Next(list.Count));
			}
			if (configDataCharacterRefreshInCamp == null)
			{
				continue;
			}
			mSlotSettings[i].SetRefreshCfg(configDataCharacterRefreshInCamp, 0);
			OccupyGroup(mSlotSettings[i].OccupyGroup);
			for (int j = 0; j < trysetSlottings.Count; j++)
			{
				trysetSlottings.get_Item(j).SetRefreshCfg(configDataCharacterRefreshInCamp, j + 1);
				OccupyGroup(trysetSlottings.get_Item(i).OccupyGroup);
			}
			mRemainRefreshCamp.Remove(configDataCharacterRefreshInCamp);
			CollectRefreshCampCfgChr(configDataCharacterRefreshInCamp, usedCharacter, showCharacterLst);
			foreach (ConfigDataCharacterRefreshInCamp item2 in mRemainRefreshCamp.Keys.ToList())
			{
				if (RefreshCampCfgHasDuplicateChr(item2, usedCharacter))
				{
					mRemainRefreshCamp.Remove(item2);
				}
			}
		}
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
		RefreshAllSlot(mRemainRefreshCamp.Select((KeyValuePair<ConfigDataCharacterRefreshInCamp, bool> keyValuePair) => keyValuePair.Key));
		FillUseRandomStep();
		if (mCampConfig.StartTimeLine > 0 && !PlayerContext.GamePlayer._0024CGD(mCampConfig.StartTimeLine))
		{
			mStartTimeline = ConfigDataLoader.Instance.GetConfigDataCampTimeLine(mCampConfig.StartTimeLine);
			mStartOperationChrRefreshID = 0;
		}
		for (int num = 0; num < mSlotSettings.Length; num++)
		{
			if (mStartTimeline != null || mStartOperation != null || mSlotSettings[num].RefreshChrConf == null || mSlotSettings[num].RefreshChrConf.TriggerOperation <= 0)
			{
				continue;
			}
			ConfigDataOperationInCamp configDataOperationInCamp = ConfigDataLoader.Instance.GetConfigDataOperationInCamp(mSlotSettings[num].RefreshChrConf.TriggerOperation);
			if (configDataOperationInCamp == null || (configDataOperationInCamp.ShowType == DialogueShowTypeEnum.DialogueShowTypeEnum_LocalTimeLine && mLocalTriggerTimeLineRecords.Contains(configDataOperationInCamp.ID)))
			{
				continue;
			}
			mStartOperation = configDataOperationInCamp;
			mStartOperationChrRefreshID = mSlotSettings[num].RefreshChrConf.ID;
			if (mStartOperation.TriggerTimeLine > 0)
			{
				mStartTimelineSlot = mSlotSettings[num];
				if (mStartOperation.ShowType == DialogueShowTypeEnum.DialogueShowTypeEnum_LocalTimeLine)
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
			ConfigDataCampTimeLine configDataCampTimeLine = ConfigDataLoader.Instance.GetConfigDataCampTimeLine(mStartOperation.TriggerTimeLine);
			if (configDataCampTimeLine != null)
			{
				dynamicResPrefab.Add(configDataCampTimeLine.Prefab);
				if (configDataCampTimeLine.EffectTip > 0)
				{
					ConfigDataCharacterEffectInfo configDataCharacterEffectInfo = ConfigDataLoader.Instance.GetConfigDataCharacterEffectInfo(configDataCampTimeLine.EffectTip);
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
		dynamicResPrefab.Add("Assets/GameProject/RuntimeAssets/UI/UIPrefab/CommonPrefab_ABS/GuideRemindUIPrefab.prefab");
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
					mSlotSettings = unitySceneRootObj.GetComponentsInChildren<CharacterSlotSetting>();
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
			mCameraCtrl = new CampCamera(mCameraCtrlObj);
			mCameraCtrl.Init();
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
		if (State == TaskState.Running && IsShow)
		{
			QuestRefreshCamp();
		}
	}

	protected void OnCampsiteDialogRes(int _1, int _1, int _1, int _1, int _1, List<BagItem> _1)
	{
		Debug.Log($"[Guide] OnCampsiteDialogRes {_1}");
		Debug.Log($"[FuncOpen] GotoWolrd Func CampEvent Is Complete? {PlayerContext.GamePlayer._0024cGD(10020021)}");
		Instance.LockInteraction(_1: false);
		if (_1 != 0)
		{
			mTimelinePlayer.ServerReturn = true;
			CommonUtility.ShowErrorCodeStringInfo(_1);
			Debug.Log("[Guide] res != ErrorCode.Ok");
			return;
		}
		ConfigDataOperationInCamp configDataOperationInCamp = ConfigDataLoader.Instance.GetConfigDataOperationInCamp(_1);
		if (configDataOperationInCamp == null)
		{
			mTimelinePlayer.ServerReturn = true;
			Debug.Log("[Guide] opeCfg == null");
			return;
		}
		bool flag = false;
		if (configDataOperationInCamp.FuncInfos.Count > _1 && _1 > -1)
		{
			CampOperationFuncInfo campOperationFuncInfo = configDataOperationInCamp.FuncInfos.get_Item(_1);
			switch (campOperationFuncInfo.Func)
			{
			case DialogueFuncEnum.DialogueFuncEnum_StartBattle:
			{
				int p2 = campOperationFuncInfo.P1;
				int wayPointId2 = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(p2).GetWayPointId();
				WayPointInfo wayPointInfo2 = PlayerContext.GamePlayer._0024KrD(wayPointId2);
				WayPointEventInfo wayPointEventInfo = new WayPointEventInfo(p2, wayPointInfo2);
				Singleton<HappeningManager>.Instance.Happening.InitWayPointInfo(BattleType.BattleType_WayPointEvent, wayPointEventInfo, wayPointInfo2, null, wayPointEventInfo.m_battleSceneId);
				Singleton<HappeningManager>.Instance.StartHappening(BattleType.BattleType_WayPointEvent, wayPointEventInfo.m_battleSceneId, wayPointEventInfo.m_dialogInfoBefore);
				Debug.Log("[Guide] DialogueFuncEnum_StartBattle");
				return;
			}
			case DialogueFuncEnum.DialogueFuncEnum_StartBattleChoice:
			{
				int p = campOperationFuncInfo.P1;
				ConfigDataWayPointEventInfo configDataWayPointEventInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(p);
				if (configDataWayPointEventInfo != null)
				{
					int wayPointId = configDataWayPointEventInfo.GetWayPointId();
					WayPointInfo wayPointInfo = PlayerContext.GamePlayer._0024KrD(wayPointId);
					Singleton<HappeningManager>.Instance.StartWaypointEvent(configDataWayPointEventInfo.ID, wayPointInfo, null);
				}
				break;
			}
			case DialogueFuncEnum.DialogueFuncEnum_OpenUI:
				switch (campOperationFuncInfo.P1)
				{
				case 0:
					m_mapUITask.StartCharacterUITask();
					break;
				case 2:
					m_mapUITask.SatrtBagUITask();
					break;
				case 1:
					m_mapUITask.StartSelectCardUITask();
					break;
				case 3:
					m_mapUITask.ShowStoreUI();
					break;
				case 4:
					m_mapUITask.ShowDestinyUI();
					break;
				case 5:
					m_mapUITask.StartDelegateUITask();
					break;
				}
				break;
			case DialogueFuncEnum.DialogueFuncEnum_ReName:
				HideUI();
				Singleton<SDKProxy>.Instance.Event(60);
				flag = true;
				Debug.Log("[Guide] Broadcast Camp Event End : ReName Start");
				ChangePlayerNameTask.StartTask(() =>
				{
					Debug.Log("[Guide] Broadcast Camp Event End : ReName End");
					Singleton<EventManager>.Instance._0024sNb(EventID.Camp_EventEnd, _1);
				});
				break;
			case DialogueFuncEnum.DialogueFuncEnum_PlayAction:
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
					Singleton<EventManager>.Instance._0024sNb(EventID.Camp_EventEnd, _1);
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
			if (!configDataOperationInCamp.NotRequiredRefresh)
			{
				QuestRefreshCamp();
			}
			else
			{
				RefreshOpe();
			}
		}
		if (!flag && PlayerContext.GamePlayer._0024cGD(_1))
		{
			flag = true;
			Debug.Log("[Guide] Broadcast Camp Event End");
			Singleton<GuideManager>.Instance.LogRegisteredGuideId();
			Singleton<EventManager>.Instance._0024sNb(EventID.Camp_EventEnd, _1);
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

	public void RefreshCampId(int _1, Action _1 = null)
	{
		ConfigDataCampInfo configDataCampInfo = ConfigDataLoader.Instance.GetConfigDataCampInfo(CommonLogicUtil.GetCurCampId());
		m_isChangingScene = true;
		if (configDataCampInfo != null)
		{
			Instance.SetScene(configDataCampInfo);
		}
		m_isChangingScene = false;
		RefreshCharacter = false;
		TriggerReShuffle = false;
		OnUpdateEnd = _1;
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
		if (!m_isChangingScene && mGoTipUIObj != null)
		{
			UnityEngine.Object.DestroyImmediate(mGoTipUIObj);
			mGoTipUIObj = null;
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
		if (mSlotSettings == null)
		{
			return;
		}
		for (int i = 0; i < mSlotSettings.Length; i++)
		{
			m_mapHudTask.ShowCharacterHud(mSlotSettings[i].Character);
			if (mSlotSettings[i].Character is CampCharacterActivityEntry)
			{
				(mSlotSettings[i].Character as CampCharacterActivityEntry).SetHud(WorldMapUITask.Instance.m_mapCtrl.m_goSprintEntry);
			}
		}
	}

	protected void CreateCharacters()
	{
		if (RefreshCharacter)
		{
			bool isInDoor = mCampConfig.IsInDoor;
			for (int i = 0; i < mSlotSettings.Length; i++)
			{
				mSlotSettings[i].CreateChr(isInDoor);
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
		ConfigDataOperationInCamp configDataOperationInCamp = ConfigDataLoader.Instance.GetConfigDataOperationInCamp(_1);
		if (configDataOperationInCamp == null)
		{
			return;
		}
		if (configDataOperationInCamp.TriggerTimeLine > 0)
		{
			PlayTimeLine(null, configDataOperationInCamp.TriggerTimeLine, () =>
			{
				ShowUI(0.5f);
				m_mainLayer.StartCoroutine(SimulateServerReturn(0.1f, _1));
			});
		}
		else if (configDataOperationInCamp.DialogueID > 0)
		{
			Instance.HideUI();
			DialogUITask.StartDialogUITask(configDataOperationInCamp.DialogueID, DialogCallType.Normal, delegate
			{
				ShowUI(0.5f);
				m_mainLayer.StartCoroutine(SimulateServerReturn(0.1f, _1));
			});
		}
	}

	public bool CheckCanLeaveCamp(bool _1 = true)
	{
		int mainTaskCharID = Instance.MainTaskCharID;
		if (mainTaskCharID > 0)
		{
			if (_1)
			{
				string text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_CampToWorldBlock);
				if (text != null)
				{
					ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(mainTaskCharID);
					if (configDataCharacterInfo != null)
					{
						TipWindowUITask.ShowTipWindow(string.Format(text, ConfigDataUtils._0024kGb(configDataCharacterInfo.NameStrKey)));
					}
					else
					{
						TipWindowUITask.ShowTipWindow(string.Format(text, mainTaskCharID));
					}
				}
				Instance.FocusToCharacter(mainTaskCharID);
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
		OnCampsiteDialogRes(0, _1, 0, 0, 0, null);
	}

	private bool TimeLineCoroutine(CharacterSlotSetting _1, int _1, Action _1)
	{
		float num = 1.5f;
		float num2 = 1.3f;
		bool flag = false;
		ConfigDataCampTimeLine configDataCampTimeLine = ConfigDataLoader.Instance.GetConfigDataCampTimeLine(_1);
		if (configDataCampTimeLine != null)
		{
			if (configDataCampTimeLine.EffectTip > 0)
			{
				ConfigDataCharacterEffectInfo configDataCharacterEffectInfo = ConfigDataLoader.Instance.GetConfigDataCharacterEffectInfo(configDataCampTimeLine.EffectTip);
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
			int opeID = mStartOperation.ID;
			ConfigDataOperationInCamp opeCfg = mStartOperation;
			if (mStartOperation.TriggerTimeLine > 0)
			{
				if (!TimeLineCoroutine(mStartTimelineSlot, mStartOperation.TriggerTimeLine, () =>
				{
					StartOperationTimeLineEndAction(opeCfg);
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
					StartOperationDlgEndAction(num, opeID);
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
				if (Singleton<GuideManager>.Instance.CheckCanTriggerCampGuideOnEnter())
				{
					Singleton<EventManager>.Instance._0024RNb(EventID.WorldMap_OnEnterCompleted);
				}
			}
		}
		else if (mUIShowOrHide && mUIShowDelayTime <= 0f && m_mapUITask != null && m_mapUITask.State == TaskState.Running)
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
		mGoTipCheckTimer = 0f;
		if (mGoTipUIObj != null)
		{
			ResetTipTimer();
		}
		if (OnUpdateEnd != null)
		{
			OnUpdateEnd();
		}
		OnUpdateEnd = null;
	}

	public void OnRefreshUIState()
	{
		ResetTipTimer();
	}

	public void ResetTipTimer(bool _1 = true)
	{
		int value = ConfigDataLoader.Instance.GetConfigDataConfigableConst(269).Value;
		if (!PlayerContext.GamePlayer._0024LrD(value))
		{
			mGoTipCheckTimer = (float)ConfigDataLoader.Instance.GetConfigDataConfigableConst(268).Value / 1000f;
		}
		if (_1)
		{
			mGoTipUIObj.SetActiveSafely(_1: false);
		}
	}

	public void ShowTipTimer()
	{
		if (mGoTipUIObj != null)
		{
			TweenMain[] componentsInChildren = mGoTipUIObj.GetComponentsInChildren<TweenMain>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].Play();
			}
			mGoTipUIObj.SetActiveSafely(_1: true);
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
		ConfigDataOperationInCamp configDataOperationInCamp = ConfigDataLoader.Instance.GetConfigDataOperationInCamp(num);
		if (configDataOperationInCamp != null && configDataOperationInCamp.FuncInfos.Count > mSelectIndex && mSelectIndex > -1)
		{
			CampOperationFuncInfo campOperationFuncInfo = configDataOperationInCamp.FuncInfos.get_Item(mSelectIndex);
			if (campOperationFuncInfo.Func == DialogueFuncEnum.DialogueFuncEnum_PlayAction)
			{
				FindCharacterByRefreshConfig(mCharRefreshId)?.TriggerInteractAction(campOperationFuncInfo.P1);
			}
		}
	}

	public bool PlayTimeLine(CharacterSlotSetting _1, int _1, Action _1)
	{
		Debug.Log("CampMapTask PlayTimeline:" + _1);
		mTriggerTimelineSlot = _1;
		ConfigDataCampTimeLine configDataCampTimeLine = ConfigDataLoader.Instance.GetConfigDataCampTimeLine(_1);
		if (configDataCampTimeLine != null)
		{
			GameObject gameObject = ResourceManager.Instance.LoadAssetSync<GameObject>(configDataCampTimeLine.Prefab);
			if (gameObject != null)
			{
				GameObject gameObject2 = GameObjectInstanteUtil.Instantiate(gameObject);
				if (configDataCampTimeLine.HideCharacter)
				{
					ShowCharacter(_1: false);
				}
				mTimelinePlayer.PlayTimeLine(gameObject2, configDataCampTimeLine.CameraBlend, this, () =>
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

	public CampCharacter FindCharacter(int _1)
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

	public CharacterSlotSetting FindCharacterSlotSetting(int _1)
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

	public CharacterSlotSetting FindCharacterSlotSettingBySlotType(CampSlotType _1)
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

	public CampCharacter FindCharacterByRefreshConfig(int _1)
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
			CampCharacter clickChr = mSlotSettings[i].GetClickChr(_1);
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

	public void StartDlgListTask(CampCharacter _1)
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
		CharacterSlotSetting[] array = mSlotSettings;
		foreach (CharacterSlotSetting characterSlotSetting in array)
		{
			characterSlotSetting.Character.Show(_1 && characterSlotSetting != mStartTimelineSlot);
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
		CharacterSlotSetting[] array = mSlotSettings;
		foreach (CharacterSlotSetting characterSlotSetting in array)
		{
			if (characterSlotSetting.Character.CharacterID == _1)
			{
				characterSlotSetting.Character.Hud.ShowFocusState(_1: true);
				mCameraCtrl.FocusTo(characterSlotSetting.Character.ChrObj.gameObject);
			}
		}
	}

	public void HideFocusUI()
	{
		CharacterSlotSetting[] array = mSlotSettings;
		foreach (CharacterSlotSetting characterSlotSetting in array)
		{
			if (characterSlotSetting.Character.Hud != null)
			{
				characterSlotSetting.Character.Hud.ShowFocusState(_1: false);
			}
		}
	}

	private void RegisterEvent()
	{
		PlayerContext.EventOnCampsiteDialog += OnCampsiteDialogRes;
		PlayerContext.EventOnPlayCampStage += OnCampTimelineRes;
		PlayerContext.EventOnPlayerInfoInitEnd += OnPlayerInfoInitEnd;
		Singleton<EventManager>.Instance._0024NNb<int, string>(EventID.PlayAnimation, PlayActorAnimation);
		Singleton<EventManager>.Instance._0024nNb<int>(EventID.RestoreAnimation, RestoreActorAnimation);
		Singleton<EventManager>.Instance._0024NNb<int, int>(EventID.CampInteraction, PlayInteraction);
		Singleton<EventManager>.Instance._0024NNb<int, int>(EventID.CampMovePath, CampMovePath);
		Singleton<EventManager>.Instance._0024MNb(EventID.SelectCard_Close, OnSelectCardClose);
		Singleton<EventManager>.Instance._0024nNb<Transform>(EventID.CampCameraClick, OnClick);
		mCameraCtrl.RegisterEvent();
	}

	private void UnRegisterEvent()
	{
		PlayerContext.EventOnCampsiteDialog -= OnCampsiteDialogRes;
		PlayerContext.EventOnPlayCampStage -= OnCampTimelineRes;
		PlayerContext.EventOnPlayerInfoInitEnd -= OnPlayerInfoInitEnd;
		Singleton<EventManager>.Instance._0024qNb<int, string>(EventID.PlayAnimation, PlayActorAnimation);
		Singleton<EventManager>.Instance._0024PNb<int>(EventID.RestoreAnimation, RestoreActorAnimation);
		Singleton<EventManager>.Instance._0024qNb<int, int>(EventID.CampInteraction, PlayInteraction);
		Singleton<EventManager>.Instance._0024qNb<int, int>(EventID.CampMovePath, CampMovePath);
		Singleton<EventManager>.Instance._0024pNb(EventID.SelectCard_Close, OnSelectCardClose);
		Singleton<EventManager>.Instance._0024PNb<Transform>(EventID.CampCameraClick, OnClick);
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
			CampCharacter campCharacter = FindCharacter(_1);
			if (campCharacter != null)
			{
				campCharacter.Show(_1: true);
				campCharacter.TriggerInteractAction(_1);
			}
		}
		else if (!(mTriggerTimelineSlot == null))
		{
			mTriggerTimelineSlot.Character.Show(_1: true);
			mTriggerTimelineSlot.Character.TriggerInteractAction(_1);
		}
	}

	private void CampMovePath(int _1, int _1)
	{
		if (_1 > 0)
		{
			CharacterSlotSetting characterSlotSetting = FindCharacterSlotSetting(_1);
			if (!(characterSlotSetting == null))
			{
				characterSlotSetting.Character.Show(_1: true);
				characterSlotSetting.StartPath(_1);
			}
		}
		else if (!(mTriggerTimelineSlot == null))
		{
			mTriggerTimelineSlot.Character.Show(_1: true);
			mTriggerTimelineSlot.StartPath(_1);
		}
	}

	private void OnSelectCardClose()
	{
		if (IsActive)
		{
			QuestRefreshCamp(_1: true);
		}
	}

	private void CollectCanAppearRefreshConfig()
	{
		foreach (KeyValuePair<int, ConfigDataCharacterRefreshInCamp> item in ConfigDataLoader.Instance.GetAllConfigDataCharacterRefreshInCamp())
		{
			if (item.Value.CharacterID.Count == 0 || !PlayerContext.GamePlayer._0024YgD(item.Key, out var _))
			{
				continue;
			}
			bool flag = true;
			for (int i = 0; i < item.Value.CharacterID.Count; i++)
			{
				ConfigDataCharacterInCamp configDataCharacterInCamp = ConfigDataLoader.Instance.GetConfigDataCharacterInCamp(item.Value.CharacterID.get_Item(i));
				if (configDataCharacterInCamp == null)
				{
					flag = false;
					break;
				}
				if (ConfigDataLoader.Instance.GetConfigDataCharacterInfo(configDataCharacterInCamp.CharacterID) == null)
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				mRemainRefreshCamp.Add(item.Value, item.Value.ValidCampSlotType == CampSlotType.CampSlotType_HasTask);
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
			ConfigDataCharacterRefreshInCamp configDataCharacterRefreshInCamp = ConfigDataLoader.Instance.GetConfigDataCharacterRefreshInCamp(mSlotSettings[i].FixRefreshID);
			if (configDataCharacterRefreshInCamp == null || !mRemainRefreshCamp.ContainsKey(configDataCharacterRefreshInCamp) || !CheckGroup(mSlotSettings[i].OccupyGroup))
			{
				continue;
			}
			mSlotSettings[i].SetRefreshCfg(configDataCharacterRefreshInCamp, 0);
			mRemainRefreshCamp.Remove(configDataCharacterRefreshInCamp);
			OccupyGroup(mSlotSettings[i].OccupyGroup);
			CollectRefreshCampCfgChr(configDataCharacterRefreshInCamp, usedCharacter, showCharacterLst);
			foreach (ConfigDataCharacterRefreshInCamp item in mRemainRefreshCamp.Keys.ToList())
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
		IEnumerable<ConfigDataCharacterRefreshInCamp> enumerable = from keyValuePair in mRemainRefreshCamp
			where keyValuePair.Key.ValidCampSlotType == CampSlotType.CampSlotType_HasTask
			select keyValuePair.Key;
		RefreshAllSlot(enumerable);
		enumerable = from keyValuePair in mRemainRefreshCamp
			where keyValuePair.Key.ValidCampSlotType == CampSlotType.CampSlotType_HasTask
			select keyValuePair.Key;
		if (enumerable.Count() > 0)
		{
			RefreshAllSlot(enumerable, 2);
		}
	}

	public static List<int> GetCustomCharIds()
	{
		return GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>()?.GamePlayer._0024oSD().CardInfo.DisplayCharacterDic?.Select((KeyValuePair<BusinessCardDisPlayCharacterSite, CharSimplestInfo> keyValuePair) => keyValuePair.Value.CharId).ToList();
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
				List<IStaticActor> list = PlayerContext.GamePlayer._0024AhD().ToList();
				list.Shuffle();
				foreach (IStaticActor item in list)
				{
					if ((customCharIds == null || !customCharIds.Contains(item._0024QeC())) && !usedCharacter.ContainsKey(item._0024QeC()))
					{
						mRandomCharacters.Add(item._0024QeC());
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
				showCharacterLst.Add(mRandomCharacters.get_Item(num), CampSlotType.CampSlotType_Common);
				num++;
			}
		}
	}

	private IEnumerator AfterBattleStep()
	{
		Singleton<HappeningManager>.Instance.NextHappeningStep();
		m_nextHappenStepComplete = true;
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

	private void StartOperationTimeLineEndAction(ConfigDataOperationInCamp _1)
	{
		Debug.Log("StartOperationTimeLineEndAction");
		mStartTimelineSlot = null;
		if (_1.ShowType != DialogueShowTypeEnum.DialogueShowTypeEnum_LocalTimeLine)
		{
			Debug.Log("Send Index 0");
			Instance.LockInteraction(_1: true);
			mTimelinePlayer.ServerReturn = false;
			ConfigDataCharacterRefreshInCamp configDataCharacterRefreshInCamp = ConfigDataLoader.Instance.GetConfigDataCharacterRefreshInCamp(mStartOperationChrRefreshID);
			m_netTask.SendOpe(mStartOperationChrRefreshID, configDataCharacterRefreshInCamp.CharacterID.get_Item(0), _1.ID, Math.Min(_1.FuncInfos.Count - 1, 0));
		}
		else
		{
			mTimelinePlayer.ServerReturn = true;
		}
		EndRefreshView();
	}

	private void StartOperationDlgEndAction(int _1, int _1)
	{
		Debug.Log("StartOperationDlgEndAction:" + _1);
		ConfigDataCharacterRefreshInCamp configDataCharacterRefreshInCamp = ConfigDataLoader.Instance.GetConfigDataCharacterRefreshInCamp(mStartOperationChrRefreshID);
		m_netTask.SendOpe(mStartOperationChrRefreshID, configDataCharacterRefreshInCamp.CharacterID.get_Item(0), _1, Math.Min(mStartOperation.FuncInfos.Count - 1, _1));
		EndRefreshView();
		ShowUI(0.5f);
	}

	public void GMShowRefreshCharacterInCamp(ConfigDataCharacterRefreshInCamp _1, bool _1 = false)
	{
		if (_1)
		{
			LoadingUITask.StartLoadingUITask(LoadingType.Black, () =>
			{
				StopTask();
				Singleton<TimerManager>.Instance.Start(1f, () =>
				{
					CommonUITask.Instance.EnterCamp();
				});
			});
			return;
		}
		if (_1 == null)
		{
			Debug.LogError("GMShowRefreshCharacterInCamp conf is null ");
			return;
		}
		bool isInDoor = mCampConfig.IsInDoor;
		for (int num = 0; num < mSlotSettings.Length; num++)
		{
			CharacterSlotSetting characterSlotSetting = mSlotSettings[num];
			if (characterSlotSetting.IsValid(_1))
			{
				characterSlotSetting.Clear();
				characterSlotSetting.SetRefreshCfg(_1, 0);
				characterSlotSetting.CreateChr(isInDoor);
			}
		}
	}
}
