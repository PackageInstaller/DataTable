using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CfgTable;
using Cinemachine;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GameAOT;
using IQIGame.Rendering;
using UnityEngine;
using UnityEngine.Playables;

namespace IQIGame.Onigao.GamePlay;

public class StoryManager : Singleton<StoryManager>
{
	public class StoryPlayParam : IReusableClass
	{
		public int storyCid;

		public string storyName;

		public int jumpCid;

		public StoryConfig config;

		public UIStory ui;

		public BehaviorFeatureComp behavior;

		public PlayableDirector playable;

		public AutoResetUniTaskCompletionSource waitingTask;

		public TViewEntity conditionEntity;

		public EStoryMode storyMode;

		public float startDelay;

		public uint MaxStore => 5u;

		public void OnReset()
		{
			storyName = null;
			jumpCid = 0;
			playable = null;
			waitingTask = null;
			ui = null;
			config = null;
			conditionEntity = null;
			storyMode = EStoryMode.System;
			storyCid = 0;
			startDelay = 0f;
			behavior = null;
		}

		public void Result()
		{
			if (waitingTask != null)
			{
				AutoResetUniTaskCompletionSource autoResetUniTaskCompletionSource = waitingTask;
				waitingTask = null;
				autoResetUniTaskCompletionSource.TrySetResult();
			}
		}

		public void Cancel()
		{
			if (waitingTask != null)
			{
				AutoResetUniTaskCompletionSource autoResetUniTaskCompletionSource = waitingTask;
				waitingTask = null;
				autoResetUniTaskCompletionSource.TrySetCanceled();
			}
		}

		public static bool Create(int storyCid, string storyName, PlayableDirector playable, BehaviorFeatureComp behavior, CinemachineVirtualCamera timelineCamera, CinemachineVirtualCamera freeCamera, int jumpCid, UIStory ui, TViewEntity conditionEntity, EStoryMode storyMode, float startDelay, out StoryPlayParam param)
		{
			param = ClassPool<StoryPlayParam>.Get();
			param.storyCid = storyCid;
			param.storyName = storyName;
			param.config = param.GetConfig(storyName);
			if (param.config == null)
			{
				ClassPool.Put(param);
				return false;
			}
			param.jumpCid = jumpCid;
			param.playable = playable;
			param.waitingTask = AutoResetUniTaskCompletionSource.Create();
			param.ui = ui;
			param.conditionEntity = conditionEntity;
			param.storyMode = storyMode;
			param.startDelay = startDelay / 1000f;
			param.behavior = behavior;
			return true;
		}

		private StoryConfig GetConfig(string key)
		{
			ResLoader resLoader = ResLoader.Create();
			string text = "Res/12_ModuleCfg/Story/" + LanguageGlobal.GetLanguageStr() + "/" + key.ToLower() + ".bytes";
			TextAsset textAsset = resLoader.LoadABAsset<TextAsset>(text);
			if (textAsset == null)
			{
				LogGame.LogError("未找到剧情配置: " + text);
				resLoader.Put2Pool();
				return null;
			}
			ByteBuf buf = new ByteBuf(textAsset.bytes);
			StoryConfig storyConfig = null;
			try
			{
				storyConfig = buf.DeSerializeObject<StoryConfig>();
			}
			catch (Exception arg)
			{
				LogGame.LogError($"解析剧情配置失败: {text}: {arg}");
				return null;
			}
			resLoader.Put2Pool();
			return storyConfig;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitialize_003Ed__68 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public StoryManager _003C_003E4__this;

		private UniTask.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			StoryManager storyManager = _003C_003E4__this;
			bool result;
			try
			{
				UniTask.Awaiter awaiter;
				if (num == 0)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_007c;
				}
				if (num == 1)
				{
					goto IL_00ef;
				}
				if (storyManager._initializing)
				{
					goto IL_0083;
				}
				if (!storyManager._initialized && !storyManager._aborting && !storyManager._disposing)
				{
					storyManager._initializing = true;
					goto IL_00ef;
				}
				result = storyManager._initialized && !storyManager._aborting && !storyManager._disposing;
				goto end_IL_000e;
				IL_00ef:
				try
				{
					if (num != 1)
					{
						ManagerCenter.Entity.EnableGroup(12);
						ManagerCenter.Entity.EnableGroup(11);
						storyManager._loader = ResLoader.Create();
						if (ManagerCenter.MonoDriver != null)
						{
							ManagerCenter.MonoDriver.updateEvent += storyManager.OnUpdate;
						}
						GameRenderLOD.Instance.SetState(GameRender.FeatureStateType.ToneShape, state: false);
						awaiter = StoryActionGlobal.Load().GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
					}
					else
					{
						awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					awaiter.GetResult();
					storyManager.shutDownSync = false;
					storyManager._initialized = true;
					result = storyManager._initialized && !storyManager._aborting && !storyManager._disposing;
				}
				finally
				{
					if (num < 0)
					{
						storyManager._initializing = false;
					}
				}
				goto end_IL_000e;
				IL_007c:
				awaiter.GetResult();
				goto IL_0083;
				IL_0083:
				if (storyManager._initializing)
				{
					awaiter = UniTask.NextFrame().GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_007c;
				}
				result = storyManager._initialized && !storyManager._aborting && !storyManager._disposing;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private Queue<StoryPlayParam> _waitingStory = new Queue<StoryPlayParam>();

	public BehaviorFeatureComp behaviorFeatureComp;

	public GameObject storyCameraRoot;

	private bool _initialized;

	private bool _initializing;

	private bool _disposing;

	private bool _aborting;

	private bool _isPlaying;

	public readonly List<StoryContext> contextHistory = new List<StoryContext>();

	private int _speedGuid;

	private int _curBGM;

	private Dictionary<int, AudioPlayback> _loopSounds = new Dictionary<int, AudioPlayback>(2);

	public bool ending;

	private uint _waitOutSideTimer;

	private AutoResetUniTaskCompletionSource _waitingOutSideTask;

	private AutoResetUniTaskCompletionSource _waitingStartTask;

	private int _waitForStartVersion;

	public bool shutDownSync;

	public RoleGender playerRoleGender => GameDataCenter.PlayerData?.gender ?? RoleGender.Female;

	public int waitingStoryCount => _waitingStory.Count;

	public PlayableDirector playableDirector { get; private set; }

	public CinemachineVirtualCamera storyVisualCamera { get; private set; }

	public CinemachineVirtualCamera storyFreeVisualCamera { get; private set; }

	private ResLoader _loader { get; set; }

	public StoryPlayController playController { get; private set; }

	public bool isPlaying
	{
		get
		{
			if (context == null && !ending)
			{
				return _isPlaying;
			}
			return true;
		}
	}

	public StoryContext context => playController?.context;

	public bool auto { get; private set; }

	public int speedMultiplier { get; private set; } = 1;

	public RenderTexture blurRt { get; private set; }

	private StoryManager()
	{
	}

	public async UniTask StartPlayStoryById(int dialogID, int jumpCid = 0, TViewEntity interactingEntity = null, EStoryMode storyMode = EStoryMode.Local)
	{
		CfgStoryDialog cfgStoryDialog = TableCenter.storyDialog.Get(dialogID);
		if (cfgStoryDialog != null && CanStartStory(dialogID, cfgStoryDialog.Res, storyMode))
		{
			MsgDispatcher.Broadcast(MsgEventType.StoryStart, dialogID);
			await ShowStory(dialogID, cfgStoryDialog.Res, jumpCid, interactingEntity, storyMode, cfgStoryDialog.StartDelay);
		}
	}

	public UniTask StartStory(string dialogName, int jumpCid, EStoryMode storyMode = EStoryMode.Local)
	{
		if (!CanStartStory(0, dialogName, storyMode))
		{
			return UniTask.CompletedTask;
		}
		return ShowStory(0, dialogName, jumpCid, null, storyMode);
	}

	private async UniTask ShowStory(int storyCid, string dialogName, int jumpCid, TViewEntity conditionEntity = null, EStoryMode storyMode = EStoryMode.Local, float startDelay = 0f)
	{
		if (StoryPlayParam.Create(storyCid, dialogName, playableDirector, behaviorFeatureComp, storyVisualCamera, storyFreeVisualCamera, jumpCid, null, conditionEntity, storyMode, startDelay, out var rParam))
		{
			try
			{
				Singleton<SmallTheatreModule>.Instance.Pause(SmallTheatrePauseReason.Story);
				await StartStory(rParam);
			}
			finally
			{
				Singleton<SmallTheatreModule>.Instance.TryResume(SmallTheatrePauseReason.Story);
				ClassPool.Put(rParam);
			}
		}
		MsgDispatcher.Broadcast(MsgEventType.StoryEnd, storyCid);
	}

	private async UniTask StartStory(StoryPlayParam param)
	{
		UniTask waitingTask = param.waitingTask.Task;
		if (!(await Initialize()))
		{
			param.Result();
			await waitingTask;
			return;
		}
		if (playController == null)
		{
			playController = new StoryPlayController();
			playController.Initialize();
		}
		if (!isPlaying && _waitingStartTask == null)
		{
			PlayAndCheckNext(param).Forget();
		}
		else
		{
			_waitingStory.Enqueue(param);
		}
		await waitingTask;
	}

	private async UniTaskVoid PlayAndCheckNext(StoryPlayParam param)
	{
		try
		{
			await WaitingForStart();
		}
		catch (OperationCanceledException)
		{
			param.Result();
			return;
		}
		try
		{
			_isPlaying = true;
			await playController.ShowStory(param);
		}
		finally
		{
			_isPlaying = false;
			CheckNextWaitingStory();
		}
	}

	private void CheckNextWaitingStory()
	{
		StoryPlayParam param = default;
		if (_waitingStory.TryDequeue(ref param))
		{
			StartStoryForget(param).Forget();
		}
		else if (playController == null && !_disposing)
		{
			ShutDown();
		}
	}

	public void OnUIStoryHide(UIStory uiStory)
	{
		StoryPlayController storyPlayController = playController;
		if (storyPlayController != null && storyPlayController.context != null && !ending && !_disposing && !_aborting && storyPlayController.TryDetachUnexpectedHiddenUI(uiStory))
		{
			StoryContext storyContext = storyPlayController.context;
			string storyName = storyContext.storyName;
			LogGame.LogError($"剧情运行过程中UIStory被非正常关闭，强制结束当前剧情。StoryId={storyContext.storyCid}, StoryName={storyName}");
			AbortStoryAsync().Forget();
		}
	}

	public async UniTask AbortStoryAsync()
	{
		_aborting = true;
		ending = true;
		try
		{
			await UniTask.Yield();
			int nWaitFrames = 0;
			while ((_initializing || _disposing) && nWaitFrames < 100)
			{
				await UniTask.NextFrame();
				nWaitFrames++;
			}
			if (_initializing || _disposing)
			{
				StoryContext storyContext = context;
				LogGame.LogError($"等待剧情初始化或关闭超时未完成。StoryId={storyContext?.storyCid ?? 0}, StoryName={storyContext?.storyName}");
			}
			await ShutDownAsync(byOutside: true, settlement: true);
		}
		finally
		{
			ending = false;
			_aborting = false;
		}
	}

	private async UniTaskVoid StartStoryForget(StoryPlayParam param)
	{
		if (!(await Initialize()))
		{
			param.Result();
			return;
		}
		if (playController == null)
		{
			playController = new StoryPlayController();
			playController.Initialize();
		}
		PlayAndCheckNext(param).Forget();
	}

	[AsyncStateMachine(typeof(_003CInitialize_003Ed__68))]
	private UniTask<bool> Initialize()
	{
		_003CInitialize_003Ed__68 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private void ShutDown()
	{
		ShutDownAsync(byOutside: false, settlement: false).Forget();
	}

	public void ForceShutDownSync()
	{
		shutDownSync = true;
		_initialized = false;
		if (_disposing)
		{
			ShutDownAfterAsync();
			_disposing = false;
			return;
		}
		ShutDownBeforeAsync();
		if (playController != null)
		{
			playController.Dispose();
			playController = null;
		}
		ShutDownAfterAsync();
	}

	private async UniTask ShutDownAsync(bool byOutside, bool settlement)
	{
		if (_disposing)
		{
			if (!byOutside)
			{
				LogGame.LogError("剧情关闭的过程中再次尝试结束剧情");
			}
			return;
		}
		_initialized = false;
		_disposing = true;
		try
		{
			StoryContext storyContext = context;
			if (byOutside && storyContext != null && storyContext.storyMode != EStoryMode.Local)
			{
				LogGame.LogError($"有非本地剧情被外部调用关闭。StoryId={storyContext.storyCid}, StoryName={storyContext.storyName}, StoryMode={storyContext.storyMode}");
			}
			ShutDownBeforeAsync();
			await OnStoryEnd(lastStory: true, settlement);
			if (!shutDownSync)
			{
				ShutDownAfterAsync();
			}
		}
		finally
		{
			_disposing = false;
		}
	}

	private void ShutDownBeforeAsync()
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		StopWaitingForStart();
		if (ManagerCenter.MonoDriver != null)
		{
			ManagerCenter.MonoDriver.updateEvent -= OnUpdate;
		}
		Enumerator<StoryPlayParam> enumerator = _waitingStory.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				enumerator.Current.Cancel();
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
		_waitingStory.Clear();
	}

	private void ShutDownAfterAsync()
	{
		if (_loader != null)
		{
			ResLoader loader = _loader;
			_loader = null;
			loader.Put2Pool();
		}
		contextHistory.Clear();
		if (_speedGuid != 0)
		{
			Singleton<TimeScaleManager>.Instance.RemoveTimeScale(_speedGuid);
			_speedGuid = 0;
		}
		foreach (KeyValuePair<int, AudioPlayback> loopSound in _loopSounds)
		{
			loopSound.Value?.Stop();
		}
		_loopSounds.Clear();
		if (_curBGM != 0)
		{
			ManagerCenter.Audio.RemoveBgm(_curBGM);
			_curBGM = 0;
		}
		if ((bool)storyVisualCamera)
		{
			storyVisualCamera.gameObject.SetActive(value: false);
		}
		ReleaseRT();
		GameRenderLOD.Instance.RestoreLastSceneToneShapeState();
	}

	public async UniTask OnStoryEnd(bool lastStory, bool settlement = true)
	{
		if (playController != null)
		{
			contextHistory.Add(context);
			await playController.DisposeAsync(lastStory, settlement);
			playController = null;
		}
	}

	public void OnUpdate(float deltaTime, float unscaledDeltaTime)
	{
		playController?.Update(deltaTime);
	}

	public async UniTask InitializeStoryGameObject(StoryPlayController controller)
	{
		if (!playableDirector)
		{
			GameObject gameObject = GameObject.Find("story_PlayableDirector");
			if (!gameObject)
			{
				gameObject = new GameObject("story_PlayableDirector");
				UnityEngine.Object.DontDestroyOnLoad(gameObject);
				playableDirector = gameObject.AddComponent<PlayableDirector>();
				behaviorFeatureComp = gameObject.AddComponent<BehaviorFeatureComp>();
			}
			else
			{
				playableDirector = gameObject.GetComponent<PlayableDirector>();
				behaviorFeatureComp = gameObject.GetComponent<BehaviorFeatureComp>();
			}
			gameObject.transform.position = Vector3.zero;
			gameObject.transform.rotation = Quaternion.identity;
		}
		if (!storyCameraRoot)
		{
			storyCameraRoot = GameObject.Find("story_virtualCamera");
			if (!storyCameraRoot)
			{
				ResLoader rResLoader = ResLoader.Create();
				try
				{
					GameObject go = await rResLoader.LoadABAssetAwait<GameObject>("Res/03_Prefabs/Common/Story/story_virtualCamera.prefab");
					if (controller.isStopping)
					{
						return;
					}
					storyCameraRoot = go.Instantiate();
				}
				finally
				{
					rResLoader.Put2Pool();
				}
				UnityEngine.Object.DontDestroyOnLoad(storyCameraRoot);
			}
			storyCameraRoot.transform.position = Vector3.zero;
			storyCameraRoot.transform.rotation = Quaternion.identity;
		}
		storyCameraRoot.SetActive(value: true);
		if (!storyVisualCamera || !storyFreeVisualCamera)
		{
			storyVisualCamera = storyCameraRoot.transform.Find("timeline/timelineCamera").GetComponent<CinemachineVirtualCamera>();
			storyFreeVisualCamera = storyCameraRoot.transform.Find("freeCamera").GetComponent<CinemachineVirtualCamera>();
			storyFreeVisualCamera.gameObject.SetActive(value: false);
		}
		storyVisualCamera.gameObject.SetActive(value: false);
	}

	public void SetCameraInit(Vector3 followPos, Quaternion followRot)
	{
		storyFreeVisualCamera.Follow.position = followPos;
		storyFreeVisualCamera.Follow.rotation = followRot;
	}

	public void SetSpeed(int targetSpeed)
	{
		speedMultiplier = targetSpeed;
		if (_speedGuid != 0)
		{
			Singleton<TimeScaleManager>.Instance.RemoveTimeScale(_speedGuid);
		}
		_speedGuid = Singleton<TimeScaleManager>.Instance.AddTimeScale(speedMultiplier, ETimeScaleType.StoryAcc);
	}

	public bool Auto(bool auto)
	{
		this.auto = auto;
		SetSpeed(1);
		if (this.auto && playController.showTask.Count <= 0)
		{
			playController.Next();
		}
		return this.auto;
	}

	public int CheckMale(int storyNpcID)
	{
		if (playerRoleGender == RoleGender.Male)
		{
			CfgStoryNpc cfgStoryNpc = TableCenter.storyNpc.Get(storyNpcID);
			if (cfgStoryNpc.MaleStoryNpcId > 0)
			{
				return cfgStoryNpc.MaleStoryNpcId;
			}
		}
		return storyNpcID;
	}

	public void PlayBGM(int audioID)
	{
		if (audioID == 0)
		{
			return;
		}
		Singleton<MusicLibraryModule>.Instance?.StopPlaylistMusic();
		if (_curBGM == 0)
		{
			ManagerCenter.Audio.AddBgm(audioID, out var instanceId);
			if (instanceId == 0)
			{
				return;
			}
		}
		else if (!ManagerCenter.Audio.SwitchBgm(audioID))
		{
			return;
		}
		_curBGM = audioID;
	}

	public void StopBGM(int bgmID = 0)
	{
		if (_curBGM != 0 && (bgmID == 0 || bgmID == _curBGM))
		{
			ManagerCenter.Audio.RemoveBgm(_curBGM);
			_curBGM = 0;
		}
	}

	public void PlayAudio(int audioID)
	{
		CfgAudio cfgAudio = TableCenter.audio.Get(audioID);
		if ((cfgAudio.Type == 2 || cfgAudio.Type == 3) && (cfgAudio.Type == 2 || !_loopSounds.ContainsKey(audioID)))
		{
			AudioPlayback value = ManagerCenter.Audio.PlayAudioById(audioID);
			if (cfgAudio.Type == 3 && !_loopSounds.ContainsKey(audioID))
			{
				_loopSounds.Add(audioID, value);
			}
		}
	}

	public void StopAudio(int audioID)
	{
		if (_loopSounds.TryGetValue(audioID, out var value))
		{
			value?.Stop();
			_loopSounds.Remove(audioID);
		}
	}

	private void ReleaseRT()
	{
		if (blurRt != null)
		{
			blurRt = null;
			RenderBlurUtil.ReleaseBlurRT("UIStory");
		}
	}

	private UniTask WaitingForStart()
	{
		_waitForStartVersion++;
		StopWaitingForStart();
		WaitingForStartInner().Forget();
		return _waitingStartTask.Task;
	}

	private async UniTask WaitingForStartInner()
	{
		int nVersion = _waitForStartVersion;
		_waitingStartTask = AutoResetUniTaskCompletionSource.Create();
		try
		{
			_waitingOutSideTask = AutoResetUniTaskCompletionSource.Create();
			_waitOutSideTimer = Singleton<TimerManager>.Instance.StartTimer(CheckOutSideStart, 0.1f, -1);
			await _waitingOutSideTask.Task;
			if (_waitOutSideTimer != 0)
			{
				_waitOutSideTimer.StopTimer();
				_waitOutSideTimer = 0u;
			}
			if (blurRt == null)
			{
				blurRt = await RenderBlurUtil.GetBlurTexAsyncReadBack("UIStory", includeUI: false, 1);
			}
		}
		catch (OperationCanceledException)
		{
			StopWaitingForStart();
		}
		finally
		{
			if (_waitForStartVersion == nVersion && _waitingStartTask != null)
			{
				AutoResetUniTaskCompletionSource waitingStartTask = _waitingStartTask;
				_waitingStartTask = null;
				waitingStartTask.TrySetResult();
			}
			else if (_waitForStartVersion == nVersion && _waitingStartTask == null)
			{
				ReleaseRT();
			}
		}
	}

	private bool CanStartStory(int storyCid, string storyName, EStoryMode storyMode)
	{
		if (!_aborting && !Singleton<BattleManager>.Instance.isEnteringBattle)
		{
			return true;
		}
		if (storyMode != EStoryMode.Local)
		{
			string text = (_aborting ? "剧情中断期间" : "战斗开启期间");
			LogGame.LogError($"{text}拒绝启动非本地剧情。StoryId={storyCid}, StoryName={storyName}, StoryMode={storyMode}");
		}
		return false;
	}

	private void CheckOutSideStart()
	{
		if (_waitingStartTask != null && !Singleton<BattleManager>.Instance.isUnloadingScene && (!Singleton<LevelPlayModule>.Instance.inLevelPlay || !Singleton<LevelPlayModule>.Instance.levelPlay.regionCtrl.isShowingSceneAndUI) && !Singleton<PopUpUIModule>.Instance.hasPopUpUI)
		{
			AutoResetUniTaskCompletionSource waitingOutSideTask = _waitingOutSideTask;
			_waitingOutSideTask = null;
			waitingOutSideTask.TrySetResult();
		}
	}

	private void StopWaitingForStart()
	{
		if (_waitingStartTask != null)
		{
			AutoResetUniTaskCompletionSource waitingStartTask = _waitingStartTask;
			_waitingStartTask = null;
			waitingStartTask.TrySetCanceled();
		}
		if (_waitOutSideTimer != 0)
		{
			uint waitOutSideTimer = _waitOutSideTimer;
			_waitOutSideTimer = 0u;
			waitOutSideTimer.StopTimer();
		}
		if (_waitingOutSideTask != null)
		{
			AutoResetUniTaskCompletionSource waitingOutSideTask = _waitingOutSideTask;
			_waitingOutSideTask = null;
			waitingOutSideTask.TrySetCanceled();
		}
	}
}
