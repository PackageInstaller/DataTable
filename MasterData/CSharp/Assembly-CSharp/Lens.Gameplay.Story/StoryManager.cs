using System;
using System.Collections.Generic;
using System.Linq;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Flows;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.InsertionDialogue;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Managers.I18NManager;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;
using Protocal.ProtoID;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.Story;

public class StoryManager : BasePlay
{
	[BlackList]
	public const string kStoryRootName = "[StoryRoot]";

	[BlackList]
	public const string kStoryAudioTriggerName = "[AudioTrigger]";

	[BlackList]
	public const string kStoryCameraActorPrefix = "cam_";

	[BlackList]
	public const string kStoryCharacterActorPrefix = "chara_";

	[BlackList]
	public const string kStoryDummyActorPrefix = "dummy_";

	[BlackList]
	public const string kStoryEffectActorPrefix = "effect_";

	[BlackList]
	public const string kStoryUINodeName = "[StoryUIRoot]";

	[BlackList]
	public const string kStoryCameraNodeName = "[StoryCameraRoot]";

	[BlackList]
	public const string kStoryIDString = "[StoryID]";

	public static bool IsEditingMode;

	private static bool s_IsDebugForceCanSkip;

	private GameObject _storyRoot;

	private GameObject _storyCameraRoot;

	private GameObject _storyTempRoot;

	public Camera StoryCamera;

	private Action<EStoryState> m_StateChangedCb;

	protected List<StoryBaseHandler> m_Handlers = new List<StoryBaseHandler>();

	private StoryController m_LastController;

	private float m_StoredPlaySpeed;

	private int m_SwitchAudioLanguageState = -1;

	private Action<bool> m_PreloadCallback;

	private List<AssetOperation> m_StoryPreloadList = new List<AssetOperation>();

	private int m_LoadCount;

	private StoryPlayerUnitAdapter m_UnitAdapter;

	private StoryManagerPageCommon m_PageCommon;

	[BlackList]
	public List<StoryLogBlock> playedFragments = new List<StoryLogBlock>();

	public static bool IsDebugForceCanSkip
	{
		get
		{
			return false;
		}
		set
		{
			s_IsDebugForceCanSkip = value;
		}
	}

	public GameObject StoryRoot
	{
		get
		{
			InitNode();
			return _storyRoot;
		}
	}

	public GameObject StoryCameraRoot => _storyCameraRoot;

	public StorySection Section
	{
		get
		{
			if (controller == null || !(controller.section != null))
			{
				return null;
			}
			return controller.section;
		}
	}

	public bool IsNpcDialog
	{
		get
		{
			if (controller != null)
			{
				return controller.storyType == StoryType.NpcDialog;
			}
			return false;
		}
	}

	public int storyId
	{
		get
		{
			if (controller == null)
			{
				return 0;
			}
			return controller.storyId;
		}
	}

	public StoryType storyType
	{
		get
		{
			if (controller == null)
			{
				return StoryType.NormalStory;
			}
			return controller.storyType;
		}
	}

	public StoryController controller { get; private set; }

	public string PlayerName => AzurWorld.playerMgr.myPlayerData.baseInfoData.playerName;

	public bool IsMale => AzurWorld.playerMgr.myPlayerData.baseInfoData.sex == EPlayerSexType.Male;

	public EStoryState CurrentState
	{
		get
		{
			if (controller == null)
			{
				return EStoryState.None;
			}
			return controller.storyState;
		}
	}

	public bool IsPlaying
	{
		get
		{
			if (controller == null)
			{
				if (AzurWorld.NpcDialogMgr != null)
				{
					return AzurWorld.NpcDialogMgr.IsPlaying();
				}
				return false;
			}
			return true;
		}
	}

	public StoryPlayerUnitAdapter unitAdapter => m_UnitAdapter;

	public StoryManagerPageCommon pageCommon
	{
		get
		{
			if (m_PageCommon == null)
			{
				m_PageCommon = new StoryManagerPageCommon();
				m_PageCommon.OnCreate();
			}
			return m_PageCommon;
		}
	}

	protected override void OnCreate()
	{
		if (!IsEditingMode)
		{
			ListenNetMsg(CSProtoIDType.CSProtoStorySync, OnCSProtoStorySync);
			NetManager.RegisterGameConnectEvent(EGameConnectStatus.FullReconnected, OnGameReconnected);
			AddHandler<WaitFlowPlayStoryHandler>();
			AddHandler<QTEBattleFailureHandler>();
		}
		InitNode();
	}

	protected override void OnInit()
	{
		if (!IsEditingMode)
		{
			AzurWorld.InsertionDialogueCoordinator.RegisterEvent(EInsertionDialogueEvent.TryPlay, OnEInsertionDialogueEventTryPlay);
			AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.TaskServerDataSync, OnEventTaskDataSync);
			EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnCutSceneProxy, OnCutSceneProxy);
		}
	}

	protected override void OnDispose()
	{
		CancelNetMsg(CSProtoIDType.CSProtoStorySync, OnCSProtoStorySync);
		NetManager.UnregisterGameConnectEvent(EGameConnectStatus.FullReconnected, OnGameReconnected);
		AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.TaskServerDataSync, OnEventTaskDataSync);
		AzurWorld.InsertionDialogueCoordinator.UnregisterEvent(EInsertionDialogueEvent.TryPlay, OnEInsertionDialogueEventTryPlay);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnCutSceneProxy, OnCutSceneProxy);
		for (int num = m_Handlers.Count - 1; num >= 0; num--)
		{
			m_Handlers.get_Item(num).Dispose();
			m_Handlers.RemoveAt(num);
		}
		m_Handlers.Clear();
		if (m_LastController != null)
		{
			if (m_LastController.playParam != null)
			{
				ClassManager.Free(m_LastController);
			}
			m_LastController = null;
		}
		if (controller != null)
		{
			controller.ForceDispose();
			if (controller?.playParam != null)
			{
				ClassManager.Free(controller);
			}
			controller = null;
		}
		if (m_LastController != null)
		{
			if (m_LastController.playParam != null)
			{
				ClassManager.Free(m_LastController);
			}
			m_LastController = null;
		}
		if (_storyRoot != null)
		{
			UnityEngine.Object.Destroy(_storyRoot);
			_storyRoot = null;
		}
		m_StateChangedCb = null;
		DisposePlayerUnitAdapter();
		if (m_PageCommon != null)
		{
			m_PageCommon.OnDispose();
			m_PageCommon = null;
		}
	}

	protected override void OnUpdate(float deltaTime)
	{
		if (m_LastController != null)
		{
			m_LastController.OnUpdate(deltaTime);
			TryFreeLastControllerIfComplete();
		}
		if (controller != null)
		{
			controller.OnUpdate(deltaTime);
			TryFreeLastControllerIfComplete();
		}
	}

	private void TryFreeLastControllerIfComplete()
	{
		if (m_LastController != null && m_LastController.IsAllProcessComplete())
		{
			FreeStoryController(ref m_LastController);
		}
	}

	private void OnCSProtoStorySync(int errorCode, object obj)
	{
		if (obj is SCStorySync msg)
		{
			StoreManager.GetStore<StoryStore>().SyncStory(msg);
		}
	}

	private void OnGameReconnected(EGameConnectStatus id, VarList args)
	{
		try
		{
			AzurWorld.InsertionDialogueCoordinator.StopAllDialogues(isImmediately: true, removePending: true);
		}
		finally
		{
			try
			{
				AzurWorld.FreedomDialogMgr.OnGameReconnected();
			}
			finally
			{
				ForceCleanupQTE();
			}
		}
	}

	private void OnEInsertionDialogueEventTryPlay(EInsertionDialogueEvent evt, VarList args)
	{
	}

	private void OnCutSceneProxy(EWorldEvent id, VarList args)
	{
		if (controller != null)
		{
			controller.Stop(EStoryStopReason.Abnormal);
		}
	}

	public void OptionControlEntityState()
	{
		AliveEntity entity = EntityManager.ControllingEntity.GetEntity<AliveEntity>();
		if (entity.data.entityType == EEntityType.Hero && entity.state.ChangeState(EFsmStateType.Idle))
		{
			entity.data.animator.Play("Idle");
		}
	}

	public void AddStoryStateChangedCb(Action<EStoryState> callback)
	{
		m_StateChangedCb = (Action<EStoryState>)Delegate.Remove(m_StateChangedCb, callback);
		m_StateChangedCb = (Action<EStoryState>)Delegate.Combine(m_StateChangedCb, callback);
	}

	public void RemoveStoryStateChangedCb(Action<EStoryState> callback)
	{
		m_StateChangedCb = (Action<EStoryState>)Delegate.Remove(m_StateChangedCb, callback);
	}

	public void DoStoryStateChanged(EStoryState state)
	{
		m_StateChangedCb?.Invoke(state);
	}

	private void InitNode()
	{
		if (!_storyRoot)
		{
			_storyRoot = GameObject.Find("[StoryRoot]");
			if (!_storyRoot)
			{
				_storyRoot = new GameObject("[StoryRoot]");
			}
			_storyCameraRoot = GameObject.Find("[StoryCameraRoot]");
			if (!_storyCameraRoot)
			{
				_storyCameraRoot = new GameObject("[StoryCameraRoot]");
				_storyCameraRoot.transform.SetParent(_storyRoot.transform);
				StoryCamera = Camera.main;
			}
			if (Application.isPlaying)
			{
				UnityEngine.Object.DontDestroyOnLoad(_storyRoot);
			}
		}
	}

	private void FreeStoryController(ref StoryController controller)
	{
		if (controller != null)
		{
			if (controller.playParam != null)
			{
				ClassManager.Free(controller);
			}
			controller = null;
			if (Application.isPlaying)
			{
				EventAdapter<EStoryEvent>.instance.DispatchEvent(EStoryEvent.StoryFree);
			}
		}
	}

	public void OnStoryRealEnd(StoryController controller)
	{
		if (controller == null)
		{
			return;
		}
		FreeStoryController(ref m_LastController);
		if (this.controller != controller)
		{
			FreeStoryController(ref controller);
			return;
		}
		m_LastController = controller;
		this.controller = null;
		StoryStore store = StoreManager.GetStore<StoryStore>();
		if (m_LastController.isForceDispose)
		{
			store.Clear();
		}
		CheckPlayCacheStory();
	}

	public void CheckPlayCacheStory()
	{
		StoryStore store = StoreManager.GetStore<StoryStore>();
		if (store == null)
		{
			return;
		}
		while (store.HasCachedPlayParam())
		{
			StoryPlayParam nextCachedPlayParam = store.GetNextCachedPlayParam();
			if (nextCachedPlayParam != null)
			{
				if (nextCachedPlayParam.CanStart())
				{
					PlayStoryWithParam(nextCachedPlayParam);
					break;
				}
				nextCachedPlayParam.NotifyStoryStart(started: false);
				ClassManager.Free(nextCachedPlayParam);
			}
		}
	}

	public void PlayStory(int storyId, Action<bool, StoryRealEndCallbackParam> storyRealEndCallback = null, bool isContinuous = false, Action<StoryReturnParam> loadCompleteCb = null, Action<StoryReturnParam> sectionBeginCb = null, Action<StoryReturnParam> sectionEndCb = null, StoryCallPlayParam param = null, bool ignoreCheckRepeat = false, Action<bool> storyStartCallback = null, Func<bool> canStartCallback = null)
	{
		if (canStartCallback != null && !canStartCallback())
		{
			storyStartCallback?.Invoke(obj: false);
			return;
		}
		StoryStore store = StoreManager.GetStore<StoryStore>();
		if (store != null)
		{
			store.StoryUIClickCount = 0;
		}
		TDStory data = TDBaseTable<TDStoryTable, TDStory, int>.GetData(storyId);
		if (data.rowOffset <= 0)
		{
			StoryLog.LogError("未找到剧情配置 storyId = " + storyId);
			storyStartCallback?.Invoke(obj: false);
			storyRealEndCallback?.Invoke(arg1: false, new StoryRealEndCallbackParam());
		}
		else
		{
			if (AzurWorld.FreedomDialogMgr.TryPlayFreedomDialogStory(storyId, data.storyType, storyRealEndCallback, sectionBeginCb, sectionEndCb))
			{
				return;
			}
			if (!ignoreCheckRepeat && !store.IsStoryCanPlay(storyId))
			{
				StoryLog.LogError("剧情不能重复播放，请检查story配置表 storyId = " + storyId);
				storyStartCallback?.Invoke(obj: false);
				storyRealEndCallback?.Invoke(arg1: false, new StoryRealEndCallbackParam());
				return;
			}
			StoryPlayParam storyPlayParam = ClassManager.Get<StoryPlayParam>();
			storyPlayParam.storyId = storyId;
			storyPlayParam.storyCfg = data;
			storyPlayParam.isContinuous = isContinuous;
			storyPlayParam.ignoreCheckRepeat = ignoreCheckRepeat;
			storyPlayParam.param = param;
			storyPlayParam.loadCompleteCb = loadCompleteCb;
			storyPlayParam.sectionBeginCb = sectionBeginCb;
			storyPlayParam.sectionEndCb = sectionEndCb;
			storyPlayParam.SetStoryStartCallback(storyStartCallback);
			storyPlayParam.SetCanStartCallback(canStartCallback);
			storyPlayParam.storyRealEndCallback = storyRealEndCallback;
			if (CheckCanPlayStory(storyPlayParam))
			{
				PlayStoryWithParam(storyPlayParam);
			}
		}
	}

	private bool CheckCanPlayStory(StoryPlayParam playParam)
	{
		if (IsPlaying)
		{
			if (controller != null && controller.storyId == playParam.storyId)
			{
				playParam.NotifyStoryStart(started: false);
				ClassManager.Free(playParam);
				return false;
			}
			if (AzurWorld.NpcDialogMgr != null && AzurWorld.NpcDialogMgr.IsPlaying() && AzurWorld.NpcDialogMgr.storyId == playParam.storyId)
			{
				playParam.NotifyStoryStart(started: false);
				ClassManager.Free(playParam);
				return false;
			}
			StoryStore store = StoreManager.GetStore<StoryStore>();
			if (store.GetCachedPlayParam(playParam.storyId) != null)
			{
				playParam.NotifyStoryStart(started: false);
				ClassManager.Free(playParam);
				return false;
			}
			store.CachePlayParam(playParam);
			return false;
		}
		return true;
	}

	private void PlayStoryWithParam(StoryPlayParam playParam)
	{
		if (!playParam.CanStart())
		{
			playParam.NotifyStoryStart(started: false);
			ClassManager.Free(playParam);
		}
		else if (controller != null)
		{
			playParam.NotifyStoryStart(started: false);
			ClassManager.Free(playParam);
		}
		else if (AzurWorld.NpcDialogMgr != null && AzurWorld.NpcDialogMgr.IsPlaying())
		{
			playParam.NotifyStoryStart(started: false);
			ClassManager.Free(playParam);
		}
		else if (AzurWorld.NpcDialogMgr != null && AzurWorld.NpcDialogMgr.TryPlayNpcDialog(playParam.storyId, (StoryType)playParam.storyCfg.storyType, playParam.storyRealEndCallback, playParam.sectionBeginCb, playParam.sectionEndCb, playParam.param, playParam.isContinuous))
		{
			ClassManager.Free(playParam);
		}
		else
		{
			controller = ClassManager.Get<StoryController>();
			controller.SetPlayParam(playParam);
			controller.Play();
		}
	}

	public void ShowSubtitle(int id)
	{
		TDStoryText text = StoryRuntimeHelper.GetText(id);
		if (text == null)
		{
			MJLog.LogError("[StoryManager]字幕文本不存在，id:{0}", id);
		}
		else
		{
			StoryDialogWindowUpdateInfo("", StoryRuntimeHelper.GetRealHeroDialogContent(text), canSkip: true, DialogUIStyle.timeLineText);
		}
	}

	public void HideSubtitle()
	{
		StoryDialogWindowHide();
	}

	public void SetSkipTag()
	{
		if (controller?.section != null)
		{
			controller.section.isSkip = true;
		}
	}

	public void ForceCleanupQTE()
	{
		QTEBattleFailureHandler.ForceCleanupSettlement();
		controller?.Stop(EStoryStopReason.Abnormal);
	}

	public bool Stop()
	{
		AzurWorld.NpcDialogMgr?.StopNpcDialog();
		if (controller != null)
		{
			controller.Stop();
			return true;
		}
		return false;
	}

	[BlackList]
	public void SetBlockAutoNext(EStoryAutoNextBlockReason reason, bool isBlock)
	{
		if (!(Section == null))
		{
			Section.SetBlockAutoNext(reason, isBlock);
		}
	}

	[BlackList]
	public void PauseOnReview(bool isPause)
	{
		if (!(Section == null))
		{
			Section.PauseOnReview(isPause);
		}
	}

	public bool CanSkipStory()
	{
		if (controller != null && controller.sectionPlayTime > 2f)
		{
			return true;
		}
		return false;
	}

	public bool SkipStory()
	{
		bool flag = SkipToStop();
		if (flag)
		{
			SetSkipTag();
		}
		return flag;
	}

	private bool SkipToStop()
	{
		if (controller != null)
		{
			if (controller.section != null && controller.section.SkipToNextSkipBreak())
			{
				return false;
			}
			return Stop();
		}
		return false;
	}

	public void PlayNextDialog()
	{
		Section?.PlayNextDialog();
	}

	public bool IsWaitToNextFragment()
	{
		if (Section == null)
		{
			return false;
		}
		return Section.IsWaitToNextFragment();
	}

	public int GetPlayFragCnt()
	{
		StorySection storySection = controller?.section;
		if (storySection != null)
		{
			return storySection.playFragCount;
		}
		return 0;
	}

	public bool IsStoryCanPlay(int storyId)
	{
		return StoreManager.GetStore<StoryStore>().IsStoryCanPlay(storyId);
	}

	public bool IsAutoPlay()
	{
		return StoreManager.GetStore<StoryStore>().IsAutoPlay();
	}

	public void SetAutoPlay(bool autoPlay)
	{
		StoreManager.GetStore<StoryStore>().SetAutoPlay(autoPlay);
	}

	public void SetBoradClickEnabled(bool enabled)
	{
		StoreManager.GetStore<StoryStore>().BoradClickEnabled = enabled;
	}

	public bool GetBoradClickEnabled()
	{
		return StoreManager.GetStore<StoryStore>().BoradClickEnabled;
	}

	[BlackList]
	public int GetPlaySpeedId()
	{
		return StoreManager.GetStore<StoryStore>().GetPlaySpeedId();
	}

	[BlackList]
	public void SetPlaySpeedId(int playSpeedId)
	{
		StoryStore store = StoreManager.GetStore<StoryStore>();
		store.SetPlaySpeed(playSpeedId);
		float playSpeed = store.GetPlaySpeed();
		Section?.SetPlaySpeed(playSpeed);
	}

	public float GetCurrentStoryPlaySpeed()
	{
		if (IsEditingMode || !Application.isPlaying)
		{
			return 1f;
		}
		TDStory data = TDBaseTable<TDStoryTable, TDStory, int>.GetData(controller?.storyId ?? 0);
		if (data != null && data.isSpeed == 0)
		{
			return 1f;
		}
		return StoreManager.GetStore<StoryStore>()?.GetPlaySpeed() ?? 1f;
	}

	public bool TryRedirectSkipAction()
	{
		if (controller != null && controller.playParam != null && controller.playParam.param != null && controller.playParam.param.redirectActionOnClickSkipBtn != null)
		{
			controller.playParam.param.redirectActionOnClickSkipBtn();
			return true;
		}
		return false;
	}

	protected void AddHandler<T>() where T : StoryBaseHandler
	{
		if (GetHandler<T>() != null)
		{
			MJLog.LogError("重复添加的Handler{0}", typeof(T), ELogModule.Story);
			return;
		}
		T val = Activator.CreateInstance<T>();
		val.Create();
		m_Handlers.Add(val);
	}

	public T GetHandler<T>() where T : StoryBaseHandler
	{
		if (IsEditingMode)
		{
			MJLog.LogError("[StoryManager] 剧情编辑器开启状态下获取数据存在问题! 请关闭剧情编辑器再进入游戏!");
		}
		foreach (StoryBaseHandler handler in m_Handlers)
		{
			if (handler is T result)
			{
				return result;
			}
		}
		return null;
	}

	public static bool GetIsPlaying()
	{
		return AzurWorld.StoryMgr?.IsPlaying ?? false;
	}

	public void PreloadStory(List<int> storyList, Action<bool> callback)
	{
		m_LoadCount = 0;
		m_PreloadCallback = callback;
		for (int i = 0; i < storyList.Count; i++)
		{
			PreloadStory(storyList.get_Item(i));
		}
	}

	private void PreloadStory(int Id)
	{
		m_LoadCount++;
		string address = $"Config/StoryProgram/pre_story_program_{Id}.prefab";
		AssetOperation item = AssetManager.Instance.LoadAssetAsync<GameObject>(address, EAssetOperationModule.Story, StoryHandleOnCompleted);
		m_StoryPreloadList.Add(item);
		TDStory data = TDBaseTable<TDStoryTable, TDStory, int>.GetData(Id);
		if (data != null && data.storyType == 3)
		{
			m_LoadCount++;
			string address2 = $"Config/StoryTimelineConfig/pre_timeline_{Id}.prefab";
			AssetOperation item2 = AssetManager.Instance.LoadAssetAsync<GameObject>(address2, EAssetOperationModule.Story, StoryHandleOnCompleted);
			m_StoryPreloadList.Add(item2);
		}
	}

	public void ClearPreloadStory()
	{
		for (int i = 0; i < m_StoryPreloadList.Count; i++)
		{
			if (m_StoryPreloadList.get_Item(i).IsValid)
			{
				m_StoryPreloadList.get_Item(i).Dispose();
			}
		}
		m_StoryPreloadList.Clear();
	}

	private void StoryHandleOnCompleted(AssetOperation handle)
	{
		if (!handle.Success)
		{
			m_PreloadCallback?.Invoke(obj: false);
			m_PreloadCallback = null;
		}
		m_LoadCount--;
		if (m_LoadCount == 0)
		{
			m_PreloadCallback?.Invoke(obj: true);
			m_PreloadCallback = null;
		}
	}

	public void CreatePlayerUnitAdapter()
	{
		if (m_UnitAdapter == null)
		{
			m_UnitAdapter = new StoryPlayerUnitAdapter();
			m_UnitAdapter.Create(AzurWorld.playerMgr.myPlayerUnitAdapter.playerId);
			AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.EFormationAllDead, OnFormationAllDead);
		}
	}

	public void DisposePlayerUnitAdapter()
	{
		if (m_UnitAdapter != null)
		{
			AzurWorld.playerMgr?.UnregisterEvent(EPlayerEvent.EFormationAllDead, OnFormationAllDead);
			m_UnitAdapter.Dispose();
			m_UnitAdapter = null;
		}
	}

	private void OnFormationAllDead(EPlayerEvent id, VarList args)
	{
		DisposePlayerUnitAdapter();
		if (AzurWorld.playerMgr != null && AzurWorld.playerMgr.myPlayerUnitAdapter != null)
		{
			AzurWorld.playerMgr.myPlayerUnitAdapter.pause = false;
		}
	}

	private void OnEventTaskDataSync(ETaskEvent id, VarList args)
	{
		CheckShowSwitchAudioLanguageTips();
	}

	private void CheckShowSwitchAudioLanguageTips()
	{
		if (m_SwitchAudioLanguageState < 0)
		{
			m_SwitchAudioLanguageState = (CheckSwitchAudioLanguageTask() ? 1 : 0);
		}
		if (m_SwitchAudioLanguageState == 0 && !GameFlow.inLoading && AzurWorld.proxyCenter.curWorldId > 0 && !LuaShitManager.GuideManager.DoFunc<bool>("isGuideOnRunning") && I18NManager.CurAudioLanguage == I18NConst.ELanguage.Jp && CheckSwitchAudioLanguageTask())
		{
			PageCommonTipParams pageCommonTipParams = ClassManager.Get<PageCommonTipParams>();
			pageCommonTipParams.txtTitle = TDWordsTable.GetValue("tips_jpcv_exhaust_title");
			pageCommonTipParams.txtContent = TDWordsTable.GetValue("tips_jpcv_exhaust_details");
			pageCommonTipParams.hideCancel = true;
			GameUtil.ShowCommonTip(pageCommonTipParams);
			m_SwitchAudioLanguageState = 1;
		}
	}

	private bool CheckSwitchAudioLanguageTask()
	{
		IReadOnlyList<int> readOnlyList = TDGameExtend.listVal(TDGameTable.GetData("TIPS_JPCV_EXHAUST_TIME"));
		if (readOnlyList == null)
		{
			return false;
		}
		return AzurWorld.ConditionMgr.SafeQuickCheck(readOnlyList.ToList());
	}

	public static PageStory GetPageStory()
	{
		if (!Application.isPlaying)
		{
			return null;
		}
		return (UIManager.GetPage("dialogWindow_NewStory") as PageStory) ?? (UIManager.GetPage("dialogNpcWindow_NewStory") as PageStory) ?? (UIManager.GetPage("dialogFreedomWindow_NewStory") as PageStory);
	}

	[BlackList]
	public static void StoryDialogWindowHide()
	{
		GetPageStory()?.HideDialogWindow();
	}

	[BlackList]
	public static void StoryOpenBranchWindow(string speakerName, string content, bool canSkip, DialogUIStyle textShowType, int heroId, int dialogID, List<StoryBranchOption> branchOptions)
	{
		PageStory pageStory = GetPageStory();
		pageStory?.OpenBranchModule(new PageStoryBranchParams
		{
			id = AzurWorld.StoryMgr.controller.storyId,
			dialogID = dialogID,
			textList = branchOptions,
			callback = (int optionIndex, int nextId) =>
			{
				BranchFragment branchFragment = AzurWorld.StoryMgr.Section?.CurrentFragment as BranchFragment;
				if ((bool)branchFragment)
				{
					if (branchOptions != null && optionIndex < branchOptions.Count)
					{
						AzurWorld.StoryMgr.CollectPlayedDialog(dialogID, null, branchOptions.get_Item(optionIndex).content, null, isBranch: true);
					}
					branchFragment.RecordSelectedOption(dialogID, optionIndex);
					branchFragment.SetRuntimeEndNumWithDialogOption(optionIndex, nextId);
				}
				AzurWorld.StoryMgr.Section?.PlayWithFragmentID(nextId);
			},
			pageName = pageStory.name
		});
	}

	[BlackList]
	public static void StoryCloseBranchWindow()
	{
		GetPageStory()?.CloseBranchModule();
	}

	public static void StoryCloseUIWindow()
	{
		GetPageStory()?.ClearText();
	}

	[BlackList]
	public static void StoryOnPlayFragment()
	{
		GetPageStory()?.OnPlayFragment();
	}

	[BlackList]
	public static void StoryDialogWindowUpdateInfo(string speakerName, string content, bool canSkip, DialogUIStyle showType, int heroId = 0, Action writerEndCb = null, DialogUpdateExtParams extParams = default(DialogUpdateExtParams))
	{
		PageStory pageStory = GetPageStory();
		if (pageStory != null)
		{
			if (showType == DialogUIStyle.textAvatar)
			{
				EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnStoryAvatarDialogStart, VarList.Get() < speakerName);
			}
			pageStory.UpdateText(speakerName, content, canSkip, showType, heroId, writerEndCb, "", extParams);
		}
	}

	[BlackList]
	public static void StoryOnSkipChanged(bool canSkip)
	{
		GetPageStory()?.OnSkipChanged(canSkip);
	}

	[BlackList]
	public static void StoryCheckAuto()
	{
		GetPageStory()?.CheckAuto();
	}

	[BlackList]
	public static void StorySetMovieObjParent(Transform movie)
	{
		GetPageStory()?.SetMovieObj(movie);
	}

	[BlackList]
	public static void SetStory2DParent(Transform obj, Story2DRenderOrder order)
	{
		PageStory pageStory = GetPageStory();
		if (pageStory != null)
		{
			switch (order)
			{
			case Story2DRenderOrder.kBackground:
				pageStory.SetObjToNode(obj, "node_bg");
				break;
			case Story2DRenderOrder.k2DAnimator:
				pageStory.SetObjToNode(obj, "node_live2d");
				break;
			case Story2DRenderOrder.kFullPic:
				pageStory.SetObjToNode(obj, "node_fullImg");
				break;
			case Story2DRenderOrder.kSmallPic:
				pageStory.SetObjToNode(obj, "node_picImg");
				break;
			case Story2DRenderOrder.kIcon:
				pageStory.SetObjToNode(obj, "node_IconImg");
				break;
			case Story2DRenderOrder.kGif:
				pageStory.SetObjToNode(obj, "node_gif");
				break;
			case Story2DRenderOrder.kQTE:
				pageStory.SetObjToNode(obj, "Board");
				break;
			case Story2DRenderOrder.k3D:
				break;
			}
		}
	}

	[BlackList]
	public static void StoryScreenMaskOn()
	{
		GetPageStory()?.StoryScreenMaskOn();
	}

	[BlackList]
	public static void StoryScreenNewMaskOff()
	{
		GetPageStory()?.StoryScreenNewMaskOff();
	}

	[BlackList]
	public static void StoryScreenNewMaskOn()
	{
		GetPageStory()?.StoryScreenNewMaskOn();
	}

	[BlackList]
	public static void SetStoryScreenNewMaskColorAlpha(float a)
	{
		GetPageStory()?.SetStoryScreenNewMaskColorAlpha(a);
	}

	[BlackList]
	public static void SetStoryScreenNewMaskColor(Color c)
	{
		GetPageStory()?.SetStoryScreenNewMaskColor(c);
	}

	[BlackList]
	public static void StoryScreenMaskOff()
	{
		GetPageStory()?.StoryScreenMaskOff();
	}

	[BlackList]
	public void ClearPlayedFrag()
	{
		if (playedFragments == null)
		{
			playedFragments = new List<StoryLogBlock>();
		}
		playedFragments.Clear();
	}

	[BlackList]
	public void CollectPlayedDialog(int dialogId, string speaker, string content, string voiceEventId, bool isBranch = false)
	{
		if (playedFragments == null)
		{
			playedFragments = new List<StoryLogBlock>();
		}
		if ((!isBranch && content == null) || (dialogId <= 0 && !isBranch))
		{
			return;
		}
		StoryLogBlock storyLogBlock = playedFragments.Find((StoryLogBlock x) => x.dialogId == dialogId && !x.isOption);
		if ((storyLogBlock == null) | isBranch)
		{
			storyLogBlock = new StoryLogBlock();
			playedFragments.Add(storyLogBlock);
			if (!isBranch)
			{
				string voiceEventIdBySex = StoryRuntimeHelper.GetVoiceEventIdBySex(AzurWorld.StoryMgr.IsMale, voiceEventId);
				storyLogBlock.voiceEvent = voiceEventIdBySex;
			}
		}
		storyLogBlock.speaker = (isBranch ? TDWordsTable.Get("story_option") : speaker);
		storyLogBlock.isOption = isBranch;
		storyLogBlock.dialogId = dialogId;
		storyLogBlock.content = content;
	}

	public void SwitchCamera()
	{
		StoryCameraTacticsManager storyCameraTacticsManager = CameraManager.GetTactics(ECameraType.Story) as StoryCameraTacticsManager;
		RiderCameraTacticsManager riderCameraTacticsManager = CameraManager.GetTactics(ECameraType.Rider) as RiderCameraTacticsManager;
		int num;
		if (riderCameraTacticsManager != null && riderCameraTacticsManager.rideStateCameraConfig != null)
		{
			MyPlayerData myPlayerData = AzurWorld.playerMgr.myPlayerData;
			num = ((myPlayerData != null && myPlayerData.mainControlType == EPlayerMainControlType.Mount) ? 1 : 0);
		}
		else
		{
			num = 0;
		}
		bool flag = (byte)num != 0;
		NewCameraTacticsBase newCameraTacticsBase = (flag ? riderCameraTacticsManager : CameraManager.GetTactics(ECameraType.NewWorld));
		if (newCameraTacticsBase == null)
		{
			return;
		}
		storyCameraTacticsManager.SetFreeRotationCamera(1f, 3f, 90f, -50f);
		Vector3? vector = null;
		if (newCameraTacticsBase.cineMachineCamera != null)
		{
			if (newCameraTacticsBase.cineMachineCamera.LookAt != null)
			{
				if (flag)
				{
					HeroEntity entity = EntityManager.ControllingHeroEntity.GetEntity<HeroEntity>();
					vector = entity.transform.position;
				}
				else
				{
					vector = newCameraTacticsBase.cineMachineCamera.LookAt.position;
				}
			}
			storyCameraTacticsManager.cineMachineCamera.m_Lens = newCameraTacticsBase.cineMachineCamera.m_Lens;
			storyCameraTacticsManager.SetCameraFov(Mathf.Max(storyCameraTacticsManager.cineMachineCamera.m_Lens.FieldOfView - 15f, 45f));
		}
		if (vector.HasValue)
		{
			storyCameraTacticsManager.SetLookAtPosition(vector.Value);
		}
		if (newCameraTacticsBase.transposer != null)
		{
			if (flag)
			{
				storyCameraTacticsManager.SetCameraTrackedObjectOffset(Vector3.zero);
			}
			else
			{
				storyCameraTacticsManager.SetCameraTrackedObjectOffset(newCameraTacticsBase.transposer.m_TrackedObjectOffset);
			}
			storyCameraTacticsManager.SetCameraDis(newCameraTacticsBase.transposer.m_CameraDistance);
		}
		storyCameraTacticsManager.SetCameraDragActive(isActive: true);
		float cameraPovH = newCameraTacticsBase.GetCameraPovH();
		float cameraPovV = newCameraTacticsBase.GetCameraPovV();
		storyCameraTacticsManager.SetCameraPOVHV(cameraPovH, cameraPovV);
		storyCameraTacticsManager.SetCameraActive(isActive: true);
	}
}
