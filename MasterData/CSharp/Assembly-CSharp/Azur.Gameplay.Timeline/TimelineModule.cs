using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using Azur.Core.MMap;
using Azur.Gameplay.Log;
using Azur.Gameplay.UI;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Lens.Framework.Extension;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using UnityEngine.Playables;

namespace Azur.Gameplay.Timeline;

public class TimelineModule : UIEntity
{
	private sealed class TimelinePlaybackState
	{
		public string CurrentState;

		public string PreviousState;

		public string CurrentClip;

		public uint RequestVersion;

		public bool HasPendingPlay;

		public TimelinePlayRequest? NextRequest;
	}

	private enum ETimelineLoadState
	{
		None,
		Loading,
		Ready,
		Failed
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadTimelineResourceAsync_003Ed__68 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<LoadPipelineResult> _003C_003Et__builder;

		public TimelineModule _003C_003E4__this;

		public string timelineAssetKey;

		private TimelineLoadMgr _003Cruntime_003E5__2;

		private uint _003ClifecycleVersion_003E5__3;

		private UniTask<LoadPipelineResult>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			TimelineModule timelineModule = _003C_003E4__this;
			LoadPipelineResult result;
			try
			{
				UniTask<LoadPipelineResult>.Awaiter awaiter;
				if (num == 0)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00dc;
				}
				if (string.IsNullOrEmpty(timelineModule.m_timelineResourcePath))
				{
					result = null;
				}
				else
				{
					AssetLoadDataOption option = new AssetLoadDataOption
					{
						AssetType = EAssetType.TimelineAsset,
						AssetPath = timelineModule.m_timelineResourcePath,
						TimelineLoadChunkKey = timelineAssetKey,
						isAsync = true
					};
					_003Cruntime_003E5__2 = timelineModule.m_runtime;
					if (_003Cruntime_003E5__2 != null)
					{
						_003ClifecycleVersion_003E5__3 = timelineModule.m_lifecycleVersion;
						awaiter = _003Cruntime_003E5__2.RunSingleLoadAsync(option).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_00dc;
					}
					result = null;
				}
				goto end_IL_000e;
				IL_00dc:
				LoadPipelineResult result2 = awaiter.GetResult();
				TimelineAssetLoadPipeline.TimelineAssetResources timelineAssetResources = TimelineAssetLoadPipeline.GetTimelineAssetResources(result2);
				result = ((timelineModule.IsLifecycleValid(_003ClifecycleVersion_003E5__3, _003Cruntime_003E5__2) && result2 != null && result2.Success && !(timelineAssetResources.TimelineAsset == null)) ? LoadPipelineResult.Loaded(timelineAssetResources.TimelineAsset, timelineAssetResources.AddonPrefab, timelineAssetResources.PlatformAddonPrefab) : null);
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cruntime_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cruntime_003E5__2 = null;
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

	public Func<string, string, string> TimelineNextStateResolver;

	private const string NoneState = "None";

	private const string StateConfigPathPrefix = "Assets/ResourcesAssets/Timeline/";

	private const string CharacterLayerName = "Character";

	private static readonly Regex s_WeaponModelNameRegex = new Regex("^fbx_weapon_battle", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

	private TimelineStateMachine m_stateMachine = TimelineStateMachine.Empty;

	private ETimelineMode m_mode;

	protected TimelineLoadMgr m_runtime;

	private readonly Dictionary<(EAssetType, int), AssetHandle> m_assetHandles = new Dictionary<(EAssetType, int), AssetHandle>();

	private string m_stateConfigLoadedPath;

	private string m_timelineResourcePath;

	private string m_scenePath;

	private bool m_isVisible = true;

	private bool m_initializedOnce;

	private ETimelineLoadState m_loadState;

	private uint m_lifecycleVersion;

	private readonly TimelinePlaybackState m_playback = new TimelinePlaybackState();

	private static readonly List<object> s_snapshotScratch = new List<object>();

	public bool IsInitialized => m_loadState == ETimelineLoadState.Ready;

	public string CurClipName => m_playback.CurrentClip;

	public string CurState => m_playback.CurrentState;

	protected AssetHandle TimelineHandle => GetHandle(EAssetType.TimelinePrefab);

	protected AssetHandle SceneHandle => GetHandle(EAssetType.Scene);

	protected AssetHandle ActorHandle => GetHandle(EAssetType.Actor);

	public GameObject TimelineObj => TimelineHandle?.Asset as GameObject;

	public GameObject SceneObj => SceneHandle?.Asset as GameObject;

	public void InitTimeline(InitLoadParams param, Action onAllLoaded)
	{
		if (m_initializedOnce)
		{
			MJLog.LogError("Init rejected: TimelineModule does not support repeated initialization, LoadState={0}", m_loadState, ELogModule.TimeLine);
			return;
		}
		m_initializedOnce = true;
		MJLog.LogImportant("Init TimelinePath={0}, Mode={1}, InitState={2}, InitClip={3}, HeroConfigId={4}, ActorSlot={5}", param.TimelinePath, param.Mode, param.InitState, param.InitClip, param.MainActor.HeroConfigId, param.MainActor.ActorSlot, ELogModule.TimeLine);
		InitTimelineImpl(param, onAllLoaded);
	}

	public void Play(string state)
	{
		if (m_mode != ETimelineMode.StateMachine)
		{
			MJLog.LogError("Play 仅支持状态机模式", ELogModule.TimeLine);
		}
		else
		{
			PlayStateIfChanged(state);
		}
	}

	public void ForcePlay(string state)
	{
		if (m_mode != ETimelineMode.StateMachine)
		{
			MJLog.LogError("ForcePlay 仅支持状态机模式", ELogModule.TimeLine);
		}
		else
		{
			ForcePlayState(state);
		}
	}

	public void RefreshCurrentTimelineBinding()
	{
		m_runtime?.TimelinePrefabPipe?.RootFactory?.InvalidateLastBindCache();
		ReplayCurrentClip();
	}

	public void PlayClip(string clipName)
	{
		if (m_mode != ETimelineMode.Simple)
		{
			MJLog.LogError("PlayClip 仅支持简单模式", ELogModule.TimeLine);
		}
		else
		{
			PlayClipInternal(clipName);
		}
	}

	public void ClearPlayback()
	{
		m_playback.RequestVersion++;
		m_playback.HasPendingPlay = false;
		m_playback.NextRequest = null;
		m_playback.CurrentState = "None";
		m_playback.PreviousState = "None";
		m_playback.CurrentClip = "None";
	}

	public void SetVisible(bool visible, bool replayCurrentClip = false)
	{
		m_isVisible = visible;
		if (!visible)
		{
			PlayableDirector activePlayableDirector = GetActivePlayableDirector();
			if (activePlayableDirector != null)
			{
				FreezeTimelineLastFrame(activePlayableDirector);
			}
		}
		SetAssetActive(EAssetType.Scene, visible);
		SetAssetActive(EAssetType.Actor, visible);
		SetAssetActive(EAssetType.TimelinePrefab, visible);
		m_runtime?.SetTimelineAssetsActive(visible);
		if (visible & replayCurrentClip)
		{
			ReplayCurrentClip();
		}
	}

	public void SwitchScene(string scenePath, Action onComplete = null)
	{
		SwitchSceneImpl(scenePath, onComplete);
	}

	public void SwitchAndReleaseOtherScene(string scenePath, Action onComplete = null)
	{
		SwitchSceneImpl(scenePath, onComplete, releaseOthers: true);
	}

	public void ReleaseAllScenes()
	{
		m_runtime.ScenePipe?.ReleaseAllScenes();
		m_scenePath = null;
		m_assetHandles.Remove((EAssetType.Scene, 0));
	}

	public bool IsCurrentScene(string scenePath)
	{
		if (!string.IsNullOrEmpty(scenePath) && string.Equals(m_scenePath, scenePath, StringComparison.OrdinalIgnoreCase))
		{
			return SceneObj != null;
		}
		return false;
	}

	public void SetRootPosition(Vector3 position)
	{
		m_runtime?.SetRootPosition(position);
	}

	public void SetRootRotation(Quaternion rotation)
	{
		m_runtime?.SetRootRotation(rotation);
	}

	public void SwitchWeapon(int weaponId)
	{
		m_runtime.TimelinePrefabPipe.SetWeaponSkinAndRefreshInstances(weaponId);
	}

	public bool IsLoading()
	{
		return m_runtime.IsLoading();
	}

	public bool IsTransition()
	{
		if (m_mode == ETimelineMode.StateMachine && !string.IsNullOrEmpty(m_playback.CurrentClip))
		{
			return m_stateMachine.GetIsTransition(m_playback.CurrentState, m_playback.CurrentClip);
		}
		return false;
	}

	public override void Destroy()
	{
		m_lifecycleVersion++;
		TimelineNextStateResolver = null;
		ClearCachedOperators();
		TimelineLoadMgr.Dispose(this);
		m_runtime = null;
		m_loadState = ETimelineLoadState.None;
		m_playback.RequestVersion++;
		m_playback.HasPendingPlay = false;
		m_playback.NextRequest = null;
		base.Destroy();
	}

	private bool IsLifecycleValid(uint lifecycleVersion, TimelineLoadMgr runtime)
	{
		if (lifecycleVersion == m_lifecycleVersion)
		{
			return runtime == m_runtime;
		}
		return false;
	}

	public AssetHandle GetHandle(EAssetType type, int actorSlot = 0)
	{
		return m_assetHandles.GetValueOrDefault((type, actorSlot));
	}

	protected void SetAssetActive(EAssetType type, bool active, int actorSlot = 0)
	{
		AssetHandle handle = GetHandle(type, actorSlot);
		GameObject gameObject = handle?.Asset as GameObject;
		if (type == EAssetType.Actor)
		{
			if (gameObject == null)
			{
				if (handle != null)
				{
					MJLog.LogError("Actor visibility failed: Actor is null, Slot={0}, TargetActive={1}", actorSlot, active, ELogModule.TimeLine);
				}
			}
			else
			{
				gameObject.SetActive(active);
			}
		}
		else if (gameObject != null)
		{
			gameObject.SetActive(active);
		}
	}

	private void InitTimelineImpl(InitLoadParams param, Action onAllLoaded)
	{
		uint lifecycleVersion = ++m_lifecycleVersion;
		TimelineLoadMgr runtime = TimelineLoadMgr.GetOrCreate(this);
		m_runtime = runtime;
		m_loadState = ETimelineLoadState.Loading;
		m_playback.RequestVersion++;
		m_playback.HasPendingPlay = false;
		m_playback.NextRequest = null;
		MJLog.LogImportant("[SwitchTrace] Init accepted: Version={0}, Hero={1}, Scene={2}, Timeline={3}, State={4}", lifecycleVersion, param.MainActor.HeroConfigId, param.ScenePath, param.TimelinePath, param.InitState, ELogModule.TimeLine);
		m_playback.CurrentState = "None";
		m_playback.PreviousState = "None";
		m_playback.CurrentClip = "None";
		m_mode = param.Mode;
		InitStateMachine((m_mode == ETimelineMode.StateMachine) ? param.StateConfigPath : null);
		m_timelineResourcePath = param.TimelinePath;
		string timelineLoadChunkKey;
		if (m_mode == ETimelineMode.Simple)
		{
			timelineLoadChunkKey = param.InitClip;
		}
		else
		{
			m_stateMachine.ConfigureForLoading(param.TimelinePath, param.ExcludedStateIds);
			timelineLoadChunkKey = (m_stateMachine.TryResolveRequestedPlay("None", "None", param.InitState, param.isForce, out var request) ? request.Clip : null);
		}
		List<AssetLoadDataOption> loadList = new List<AssetLoadDataOption>();
		if (param.MainActor.AssetType == EAssetType.Actor)
		{
			loadList.Add(new AssetLoadDataOption
			{
				AssetType = param.MainActor.AssetType,
				heroConfigId = param.MainActor.HeroConfigId,
				heroGuid = param.MainActor.HeroGuid,
				clothingId = param.MainActor.ClothingId,
				unitId = param.MainActor.UnitId,
				sex = param.MainActor.Sex,
				bDefaultCostume = param.MainActor.DefaultCostume,
				bindName = param.MainActor.BindName,
				customAvatarData = param.MainActor.CustomAvatarData,
				openMagicaCloth = param.MainActor.OpenMagicaCloth,
				ActorSlot = param.MainActor.ActorSlot,
				isAsync = true
			});
		}
		if (param.OtherActors != null)
		{
			foreach (ActorLoadSpec otherActor in param.OtherActors)
			{
				loadList.Add(new AssetLoadDataOption
				{
					AssetType = otherActor.AssetType,
					heroConfigId = otherActor.HeroConfigId,
					heroGuid = otherActor.HeroGuid,
					clothingId = otherActor.ClothingId,
					unitId = otherActor.UnitId,
					sex = otherActor.Sex,
					bDefaultCostume = otherActor.DefaultCostume,
					bindName = otherActor.BindName,
					customAvatarData = otherActor.CustomAvatarData,
					openMagicaCloth = otherActor.OpenMagicaCloth,
					ActorSlot = otherActor.ActorSlot,
					isAsync = true
				});
			}
		}
		if (!string.IsNullOrEmpty(param.ScenePath))
		{
			loadList.Add(new AssetLoadDataOption
			{
				AssetType = EAssetType.Scene,
				AssetPath = param.ScenePath,
				isAsync = true
			});
		}
		if (param.WeaponId == 0 && param.MainActor.AssetType == EAssetType.Actor)
		{
			param.WeaponId = GameUtil.GetWeaponClothIdByHeroId(param.MainActor.HeroConfigId);
		}
		loadList.Add(new AssetLoadDataOption
		{
			AssetType = EAssetType.TimelinePrefab,
			AssetPath = param.TimelinePath,
			TimelineWeaponSkinId = param.WeaponId,
			isAsync = true
		});
		loadList.Add(new AssetLoadDataOption
		{
			AssetType = EAssetType.TimelineAsset,
			AssetPath = param.TimelinePath,
			TimelineLoadChunkKey = timelineLoadChunkKey,
			TimelineWeaponSkinId = param.WeaponId,
			isAsync = true
		});
		Stopwatch sw = Stopwatch.StartNew();
		MJLog.LogImportant("Timeline 开始加载", ELogModule.TimeLine);
		runtime.AddFlow(loadList, (int errorCode, List<AssetLoadFlowResultItem> results) =>
		{
			if (!IsLifecycleValid(lifecycleVersion, runtime))
			{
				MJLog.LogImportant("[SwitchTrace] Init callback discarded: Version={0}, CurrentVersion={1}", lifecycleVersion, m_lifecycleVersion, ELogModule.TimeLine);
			}
			else
			{
				HandleInitLoadCompleted(errorCode, results, loadList, param, sw, onAllLoaded);
			}
		});
	}

	private void HandleInitLoadCompleted(int errorCode, List<AssetLoadFlowResultItem> results, List<AssetLoadDataOption> loadList, InitLoadParams p, Stopwatch sw, Action onAllLoaded)
	{
		MJLog.LogImportant("[SwitchTrace] Init resources completed: Error={0}, Timeline={1}, State={2}", errorCode, p.TimelinePath, p.InitState, ELogModule.TimeLine);
		if (errorCode != 0)
		{
			MJLog.LogError("Timeline init flow failed: Error={0}", errorCode, ELogModule.TimeLine);
			HandleInitLoadError(onAllLoaded);
			return;
		}
		if (!AreInitResourcesLoaded(results))
		{
			HandleInitLoadError(onAllLoaded);
			return;
		}
		try
		{
			ApplyInitLoadResults(loadList, results, p);
			m_loadState = ETimelineLoadState.Ready;
			if (p.playOnLoaded)
			{
				if (p.Mode == ETimelineMode.Simple)
				{
					PlayClip(p.InitClip);
				}
				else if (p.isForce)
				{
					ForcePlay(p.InitState);
				}
				else
				{
					PlayStateIfChanged(p.InitState);
				}
			}
			if (m_mode == ETimelineMode.StateMachine)
			{
				PreloadTimelineKeysForState(m_playback.CurrentState);
			}
		}
		catch (Exception arg)
		{
			MJLog.LogError("Timeline 初始化应用失败: Timeline={0}, State={1}, Exception={2}", p.TimelinePath, p.InitState, arg, ELogModule.TimeLine);
			HandleInitLoadError(onAllLoaded);
			return;
		}
		FinalizeInitLoad(sw, onAllLoaded);
	}

	private void HandleInitLoadError(Action onAllLoaded)
	{
		m_loadState = ETimelineLoadState.Failed;
		m_playback.RequestVersion++;
		m_playback.HasPendingPlay = false;
		m_playback.NextRequest = null;
		ClearCachedOperators();
		onAllLoaded?.Invoke();
	}

	private bool AreInitResourcesLoaded(List<AssetLoadFlowResultItem> results)
	{
		if (results == null)
		{
			MJLog.LogError("Timeline init flow returned no resource results", ELogModule.TimeLine);
			return false;
		}
		for (int i = 0; i < results.Count; i++)
		{
			AssetLoadFlowResultItem assetLoadFlowResultItem = results.get_Item(i);
			if (assetLoadFlowResultItem == null || !assetLoadFlowResultItem.Success || assetLoadFlowResultItem.PipelineResult == null || !assetLoadFlowResultItem.PipelineResult.Success)
			{
				MJLog.LogError("Timeline init resource load failed: Index={0}, Type={1}", assetLoadFlowResultItem?.DataIndex ?? i, assetLoadFlowResultItem?.AssetType, ELogModule.TimeLine);
				return false;
			}
		}
		return true;
	}

	private void ApplyInitLoadResults(List<AssetLoadDataOption> loadList, List<AssetLoadFlowResultItem> results, InitLoadParams p)
	{
		MJLog.LogImportant("[SwitchTrace] Apply begin: Timeline={0}, State={1}", p.TimelinePath, p.InitState, ELogModule.TimeLine);
		CacheOperatorsFromFlowResults(loadList, results);
		MergeTimelineAddonIfLoaded(loadList, results);
		AssetLoadDataOption loadDataByType = TimelineLoadMgr.GetLoadDataByType(EAssetType.Scene, loadList);
		if (loadDataByType != null)
		{
			string assetPath = loadDataByType.AssetPath;
			m_runtime.ScenePipe?.SwitchLoadedScene(m_scenePath, assetPath);
			m_scenePath = assetPath;
		}
		SetVisible(m_isVisible);
		ApplyHeroAnimAlways();
		OnActorReady();
		MJLog.LogImportant("[SwitchTrace] Apply completed: ActiveScene={0}, Hero={1}, TimelineVisible={2}", m_scenePath, p.MainActor.HeroConfigId, m_isVisible, ELogModule.TimeLine);
	}

	private void InitStateMachine(string stateConfigPath)
	{
		string text = null;
		if (!string.IsNullOrEmpty(stateConfigPath))
		{
			text = "Assets/ResourcesAssets/Timeline/" + stateConfigPath;
		}
		if (text != m_stateConfigLoadedPath)
		{
			DisposeStateConfig();
			if (text != null)
			{
				TimelineStateMachineAssetSOData sOData = SODataManager.GetSOData<TimelineStateMachineAssetSOData>(text);
				m_stateMachine = ((sOData != null) ? new TimelineStateMachine(sOData) : TimelineStateMachine.Empty);
			}
			m_stateConfigLoadedPath = text;
		}
	}

	private void FinalizeInitLoad(Stopwatch sw, Action onAllLoaded)
	{
		sw?.Stop();
		MJLog.LogImportant("加载全部结束，耗时: {0} ms", sw?.ElapsedMilliseconds, ELogModule.TimeLine);
		MJLog.LogImportant("[SwitchTrace] Init callback begin: Timeline={0}, State={1}", m_timelineResourcePath, m_playback.CurrentState, ELogModule.TimeLine);
		onAllLoaded?.Invoke();
		MJLog.LogImportant("[SwitchTrace] Init callback completed: Timeline={0}, State={1}", m_timelineResourcePath, m_playback.CurrentState, ELogModule.TimeLine);
	}

	private void PlayStateIfChanged(string state)
	{
		if (!string.IsNullOrEmpty(state) && IsReadyToPlay() && TryResolveStatePlay(state, out var playRequest) && !ShouldSkipStatePlay(playRequest))
		{
			SubmitStatePlay(playRequest);
		}
	}

	private void ForcePlayState(string state)
	{
		if (!string.IsNullOrEmpty(state) && IsReadyToPlay())
		{
			string stableClipByState = m_stateMachine.GetStableClipByState(state);
			if (string.IsNullOrEmpty(stableClipByState))
			{
				MJLog.LogError("状态未映射到 clip: {0}", state, ELogModule.TimeLine);
			}
			else
			{
				SubmitStatePlay(new TimelinePlayRequest(state, stableClipByState));
			}
		}
	}

	private bool TryResolveStatePlay(string state, out TimelinePlayRequest playRequest)
	{
		if (m_stateMachine.TryResolveRequestedPlay(m_playback.CurrentState, m_playback.CurrentClip, state, forceStableClip: false, out playRequest))
		{
			return true;
		}
		MJLog.LogError("状态未映射到 clip: {0}", state, ELogModule.TimeLine);
		return false;
	}

	private bool IsReadyToPlay()
	{
		if (m_loadState == ETimelineLoadState.Ready)
		{
			return true;
		}
		MJLog.LogError("Timeline is not ready: LoadState={0}", m_loadState, ELogModule.TimeLine);
		return false;
	}

	private bool ShouldSkipStatePlay(TimelinePlayRequest playRequest)
	{
		if (playRequest.Clip == m_playback.CurrentClip)
		{
			return true;
		}
		if (string.IsNullOrEmpty(m_playback.CurrentState) || m_playback.CurrentState == "None")
		{
			return false;
		}
		string nextStateTransitionAssetName = m_stateMachine.GetNextStateTransitionAssetName(m_playback.PreviousState, playRequest.State);
		if (!string.IsNullOrEmpty(nextStateTransitionAssetName))
		{
			return nextStateTransitionAssetName == m_playback.CurrentClip;
		}
		return false;
	}

	private void SubmitStatePlay(TimelinePlayRequest playRequest)
	{
		SubmitPlayRequest(playRequest);
		PreloadTimelineKeysForState(playRequest.State);
	}

	private void PlayClipInternal(string clipName)
	{
		if (!string.IsNullOrEmpty(clipName) && !(clipName == m_playback.CurrentClip))
		{
			SubmitPlayRequest(new TimelinePlayRequest("None", clipName));
		}
	}

	private void ReplayCurrentClip()
	{
		if (!string.IsNullOrEmpty(m_playback.CurrentClip) && !(m_playback.CurrentClip == "None"))
		{
			SubmitPlayRequest(new TimelinePlayRequest(m_playback.CurrentState, m_playback.CurrentClip));
		}
	}

	[AsyncStateMachine(typeof(_003CLoadTimelineResourceAsync_003Ed__68))]
	private UniTask<LoadPipelineResult> LoadTimelineResourceAsync(string timelineAssetKey)
	{
		_003CLoadTimelineResourceAsync_003Ed__68 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<LoadPipelineResult>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.timelineAssetKey = timelineAssetKey;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private void PreloadTimelineKeysForState(string state)
	{
		string stableClipByState = m_stateMachine.GetStableClipByState(state);
		if (!string.IsNullOrEmpty(stableClipByState))
		{
			m_runtime.TimelineAssetPipe?.PreloadKeyByLoader(stableClipByState);
		}
		List<string> outgoingTransitionAssetKeys = m_stateMachine.GetOutgoingTransitionAssetKeys(state);
		if (outgoingTransitionAssetKeys != null && outgoingTransitionAssetKeys.Count > 0)
		{
			m_runtime.TimelineAssetPipe?.PreloadKeysByLoader(outgoingTransitionAssetKeys);
		}
	}

	private void HandleTimelineStoppedByRuntime(string timelineName, PlayableDirector director)
	{
		if (m_playback.HasPendingPlay || !m_playback.NextRequest.HasValue)
		{
			FreezeTimelineLastFrame(director);
		}
		else
		{
			SubmitPlayRequest(m_playback.NextRequest.Value, director);
		}
	}

	private static void FreezeTimelineLastFrame(PlayableDirector director)
	{
		director.Pause();
		director.time = Math.Max(0.0, director.duration - 0.001);
		director.Evaluate();
	}

	private void SubmitPlayRequest(TimelinePlayRequest playRequest, PlayableDirector stoppedDirector = null)
	{
		if (!IsReadyToPlay())
		{
			if (stoppedDirector != null)
			{
				FreezeTimelineLastFrame(stoppedDirector);
			}
			return;
		}
		uint requestVersion = ++m_playback.RequestVersion;
		m_playback.HasPendingPlay = true;
		if (string.IsNullOrEmpty(m_timelineResourcePath))
		{
			MJLog.LogError("Timeline resource path is empty: {0}", playRequest.Clip, ELogModule.TimeLine);
			if (stoppedDirector != null)
			{
				FreezeTimelineLastFrame(stoppedDirector);
			}
			return;
		}
		TimelineAssetLoadPipeline timelineAssetLoadPipeline = m_runtime?.TimelineAssetPipe;
		if (timelineAssetLoadPipeline != null && timelineAssetLoadPipeline.TryGetLoadedResult(playRequest.Clip, out var result))
		{
			PlayTimelineAssetNow(playRequest, requestVersion, result);
			return;
		}
		if (stoppedDirector != null)
		{
			FreezeTimelineLastFrame(stoppedDirector);
		}
		LoadTimelinePlayAsync(playRequest, requestVersion).Forget();
	}

	private async UniTask LoadTimelinePlayAsync(TimelinePlayRequest playRequest, uint requestVersion)
	{
		uint lifecycleVersion = m_lifecycleVersion;
		TimelineLoadMgr runtime = m_runtime;
		LoadPipelineResult loadPipelineResult = await LoadTimelineResourceAsync(playRequest.Clip);
		if (IsLifecycleValid(lifecycleVersion, runtime) && requestVersion == m_playback.RequestVersion)
		{
			if (loadPipelineResult == null || !loadPipelineResult.Success)
			{
				MJLog.LogError("Timeline clip load failed: {0}", playRequest.Clip, ELogModule.TimeLine);
			}
			else
			{
				PlayTimelineAssetNow(playRequest, requestVersion, loadPipelineResult);
			}
		}
	}

	private void PlayTimelineAssetNow(TimelinePlayRequest playRequest, uint requestVersion, LoadPipelineResult loadResult)
	{
		if (requestVersion == m_playback.RequestVersion && m_playback.HasPendingPlay)
		{
			m_playback.PreviousState = ((string.IsNullOrEmpty(m_playback.CurrentClip) || m_playback.CurrentClip == "None") ? "None" : m_playback.CurrentState);
			m_playback.CurrentState = playRequest.State;
			m_playback.CurrentClip = playRequest.Clip;
			m_playback.HasPendingPlay = false;
			TimelinePrefabLoadPipeline timelinePrefabLoadPipeline = m_runtime?.TimelinePrefabPipe;
			if (timelinePrefabLoadPipeline != null)
			{
				timelinePrefabLoadPipeline.RootFactory.m_timelineStopHandle = HandleTimelineStoppedByRuntime;
			}
			TimelineAssetLoadPipeline.TimelineAssetResources timelineAssetResources = TimelineAssetLoadPipeline.GetTimelineAssetResources(loadResult);
			string timelineAssetKey;
			if (string.IsNullOrEmpty(playRequest.Clip))
			{
				timelineAssetKey = ((timelineAssetResources.TimelineAsset != null) ? timelineAssetResources.TimelineAsset.name : null);
			}
			else
			{
				timelineAssetKey = playRequest.Clip;
			}
			m_runtime?.PlayTimelineAssetWithAddon(timelineAssetKey, timelineAssetResources.TimelineAsset, timelineAssetResources.AddonPrefab, timelineAssetResources.PlatformAddonPrefab);
			ApplyCharacterLayerToTimelinePrefab();
			PrepareNextPlayRequest();
		}
	}

	private void PrepareNextPlayRequest()
	{
		string requestedNextState = TimelineNextStateResolver?.Invoke(m_playback.CurrentState, m_playback.CurrentClip);
		if (!m_stateMachine.TryResolveNextPlay(m_playback.CurrentState, m_playback.CurrentClip, requestedNextState, out var request))
		{
			m_playback.NextRequest = null;
			return;
		}
		m_playback.NextRequest = request;
		PreloadTimelineKeysForState(request.State);
		m_runtime.TimelineAssetPipe?.PreloadKeyByLoader(request.Clip);
	}

	private void CacheOperatorsFromFlowResults(List<AssetLoadDataOption> loadList, List<AssetLoadFlowResultItem> results)
	{
		if (loadList == null || results == null)
		{
			return;
		}
		foreach (AssetLoadFlowResultItem result in results)
		{
			if (result == null || result.DataIndex < 0 || result.DataIndex >= loadList.Count)
			{
				continue;
			}
			GameObject gameObject = result.PipelineResult?.GetAsset() as GameObject;
			if (gameObject == null)
			{
				continue;
			}
			AssetLoadDataOption assetLoadDataOption = loadList.get_Item(result.DataIndex);
			if (assetLoadDataOption != null)
			{
				AssetHandle assetHandle = new AssetHandle
				{
					Asset = gameObject
				};
				CacheHandle(assetLoadDataOption.AssetType, assetHandle, assetLoadDataOption.ActorSlot);
				if (assetLoadDataOption.AssetType == EAssetType.TimelinePrefab)
				{
					ApplyTimelineRootName(assetHandle, assetLoadDataOption.AssetPath);
					m_runtime.SetTimelineAssetsActive(isActive: false);
				}
			}
		}
	}

	private static void ApplyCharacterLayerToWeaponNodes(Transform timelinePrefabRoot)
	{
		int layer = LayerMask.NameToLayer("Character");
		Transform[] componentsInChildren = timelinePrefabRoot.GetComponentsInChildren<Transform>(includeInactive: true);
		int num = 0;
		foreach (Transform transform in componentsInChildren)
		{
			if (s_WeaponModelNameRegex.IsMatch(transform.name))
			{
				_ = transform.gameObject.layer;
				transform.gameObject.SetLayerRecursive(layer);
				num++;
			}
		}
	}

	private void ApplyCharacterLayerToTimelinePrefab()
	{
		GameObject timelineObj = TimelineObj;
		if (timelineObj != null)
		{
			ApplyCharacterLayerToWeaponNodes(timelineObj.transform);
		}
	}

	private void CacheHandle(EAssetType assetType, AssetHandle handle, int actorSlot = 0)
	{
		if (handle != null)
		{
			m_assetHandles.set_Item((assetType, actorSlot), handle);
		}
	}

	private void ClearCachedOperators()
	{
		m_assetHandles.Clear();
		DisposeStateConfig();
		m_playback.CurrentState = "None";
		m_playback.PreviousState = "None";
		m_playback.CurrentClip = "None";
		m_timelineResourcePath = null;
		m_scenePath = null;
	}

	private void DisposeStateConfig()
	{
		m_stateMachine = TimelineStateMachine.Empty;
		m_stateConfigLoadedPath = null;
	}

	private void MergeTimelineAddonIfLoaded(List<AssetLoadDataOption> loadList, List<AssetLoadFlowResultItem> results)
	{
		AssetLoadFlowResultItem flowResultByType = TimelineLoadMgr.GetFlowResultByType(EAssetType.TimelineAsset, results);
		bool flag = TimelineLoadMgr.IsResourceLoadSuccessful(flowResultByType);
		LoadPipelineResult result = flowResultByType?.PipelineResult;
		AssetLoadDataOption loadDataByType = TimelineLoadMgr.GetLoadDataByType(EAssetType.TimelineAsset, loadList);
		TimelineAssetLoadPipeline.TimelineAssetResources timelineAssetResources = TimelineAssetLoadPipeline.GetTimelineAssetResources(result);
		string text = ((timelineAssetResources.TimelineAsset != null) ? timelineAssetResources.TimelineAsset.name : ResolveTimelineLoadChunkKeyForMergeFallback(loadDataByType));
		if (flag && !string.IsNullOrEmpty(text))
		{
			m_runtime.MergeTimelineAddon(text, timelineAssetResources.AddonPrefab, timelineAssetResources.PlatformAddonPrefab);
			ApplyCharacterLayerToTimelinePrefab();
		}
	}

	private void RefreshSceneHandleFromCache(string scenePath)
	{
		GameObject gameObject = (m_runtime?.ScenePipe)?.GetLoadedScene(scenePath);
		if (!(gameObject == null))
		{
			CacheHandle(EAssetType.Scene, new AssetHandle
			{
				Asset = gameObject
			});
		}
	}

	private void SwitchSceneImpl(string newScenePath, Action callback = null, bool releaseOthers = false)
	{
		if (string.IsNullOrEmpty(newScenePath))
		{
			callback?.Invoke();
			return;
		}
		if (string.Equals(m_scenePath, newScenePath, StringComparison.OrdinalIgnoreCase) && SceneObj != null)
		{
			if (releaseOthers)
			{
				m_runtime.ScenePipe?.SwitchAndReleaseOtherScene(newScenePath);
			}
			callback?.Invoke();
			return;
		}
		if (TrySwitchLoadedScene(newScenePath, releaseOthers))
		{
			RefreshSceneHandleFromCache(newScenePath);
			m_scenePath = newScenePath;
			callback?.Invoke();
			return;
		}
		List<AssetLoadDataOption> loadList = new List<AssetLoadDataOption>
		{
			new AssetLoadDataOption
			{
				AssetType = EAssetType.Scene,
				AssetPath = newScenePath,
				isAsync = true
			}
		};
		uint lifecycleVersion = m_lifecycleVersion;
		TimelineLoadMgr runtime = m_runtime;
		runtime.AddFlow(loadList, (int errorCode, List<AssetLoadFlowResultItem> results) =>
		{
			if (IsLifecycleValid(lifecycleVersion, runtime))
			{
				if (errorCode != 0)
				{
					MJLog.LogError("TimelineModule SwitchScene load failed, path={0}, error={1}", newScenePath, errorCode, ELogModule.TimeLine);
					callback?.Invoke();
				}
				else
				{
					if (TrySwitchLoadedScene(newScenePath, releaseOthers))
					{
						CacheOperatorsFromFlowResults(loadList, results);
						m_scenePath = newScenePath;
					}
					callback?.Invoke();
				}
			}
		});
	}

	private bool TrySwitchLoadedScene(string newScenePath, bool releaseOthers)
	{
		if (!releaseOthers)
		{
			return m_runtime.ScenePipe.SwitchLoadedScene(m_scenePath, newScenePath);
		}
		return m_runtime.ScenePipe.SwitchAndReleaseOtherScene(newScenePath);
	}

	protected void ReloadActor(ActorLoadSpec actor, Action onCompleted)
	{
		if (!IsReadyToPlay())
		{
			onCompleted?.Invoke();
			return;
		}
		List<AssetLoadDataOption> reloadList = new List<AssetLoadDataOption>
		{
			new AssetLoadDataOption
			{
				AssetType = actor.AssetType,
				heroConfigId = actor.HeroConfigId,
				heroGuid = actor.HeroGuid,
				clothingId = actor.ClothingId,
				unitId = actor.UnitId,
				sex = actor.Sex,
				bDefaultCostume = actor.DefaultCostume,
				bindName = actor.BindName,
				customAvatarData = actor.CustomAvatarData,
				openMagicaCloth = actor.OpenMagicaCloth,
				ActorSlot = actor.ActorSlot,
				isAsync = true
			}
		};
		Stopwatch sw = Stopwatch.StartNew();
		MJLog.LogImportant("Actor 重加载开始", ELogModule.TimeLine);
		uint lifecycleVersion = m_lifecycleVersion;
		TimelineLoadMgr runtime = m_runtime;
		runtime.AddFlow(reloadList, (int errorCode, List<AssetLoadFlowResultItem> results) =>
		{
			if (IsLifecycleValid(lifecycleVersion, runtime))
			{
				runtime.ActorPipe?.FlushDeferredPreviousActor();
				if (errorCode != 0)
				{
					onCompleted?.Invoke();
				}
				else
				{
					CacheOperatorsFromFlowResults(reloadList, results);
					ApplyHeroAnimAlways();
					OnActorReady();
					runtime.TimelinePrefabPipe?.RootFactory?.InvalidateLastBindCache();
					ReplayCurrentClip();
					sw.Stop();
					MJLog.LogImportant("Actor 重加载完成，耗时: {0} ms", sw.ElapsedMilliseconds, ELogModule.TimeLine);
					onCompleted?.Invoke();
				}
			}
		});
	}

	protected void ReloadAllActors(ActorLoadSpec mainActor, List<ActorLoadSpec> otherActors, Action onCompleted)
	{
		if (!IsReadyToPlay())
		{
			onCompleted?.Invoke();
			return;
		}
		List<AssetLoadDataOption> reloadList = new List<AssetLoadDataOption>
		{
			new AssetLoadDataOption
			{
				AssetType = mainActor.AssetType,
				heroConfigId = mainActor.HeroConfigId,
				heroGuid = mainActor.HeroGuid,
				clothingId = mainActor.ClothingId,
				unitId = mainActor.UnitId,
				sex = mainActor.Sex,
				bDefaultCostume = mainActor.DefaultCostume,
				bindName = mainActor.BindName,
				customAvatarData = mainActor.CustomAvatarData,
				openMagicaCloth = mainActor.OpenMagicaCloth,
				ActorSlot = mainActor.ActorSlot,
				isAsync = true
			}
		};
		if (otherActors != null)
		{
			foreach (ActorLoadSpec otherActor in otherActors)
			{
				reloadList.Add(new AssetLoadDataOption
				{
					AssetType = otherActor.AssetType,
					heroConfigId = otherActor.HeroConfigId,
					heroGuid = otherActor.HeroGuid,
					clothingId = otherActor.ClothingId,
					unitId = otherActor.UnitId,
					sex = otherActor.Sex,
					bDefaultCostume = otherActor.DefaultCostume,
					bindName = otherActor.BindName,
					customAvatarData = otherActor.CustomAvatarData,
					openMagicaCloth = otherActor.OpenMagicaCloth,
					ActorSlot = otherActor.ActorSlot,
					isAsync = true
				});
			}
		}
		Stopwatch sw = Stopwatch.StartNew();
		MJLog.LogImportant("Actor 重加载开始", ELogModule.TimeLine);
		uint lifecycleVersion = m_lifecycleVersion;
		TimelineLoadMgr runtime = m_runtime;
		runtime.AddFlow(reloadList, (int errorCode, List<AssetLoadFlowResultItem> results) =>
		{
			if (IsLifecycleValid(lifecycleVersion, runtime))
			{
				runtime.ActorPipe?.FlushDeferredPreviousActor();
				if (errorCode != 0)
				{
					onCompleted?.Invoke();
				}
				else
				{
					CacheOperatorsFromFlowResults(reloadList, results);
					ApplyHeroAnimAlways();
					OnActorReady();
					runtime.TimelinePrefabPipe?.RootFactory?.InvalidateLastBindCache();
					ReplayCurrentClip();
					sw.Stop();
					MJLog.LogImportant("Actor 重加载完成，耗时: {0} ms", sw.ElapsedMilliseconds, ELogModule.TimeLine);
					onCompleted?.Invoke();
				}
			}
		});
	}

	protected virtual void OnActorReady()
	{
	}

	private void ApplyHeroAnimAlways()
	{
		GameObject gameObject = ActorHandle?.Asset as GameObject;
		if (gameObject == null)
		{
			return;
		}
		PlayableAnimator component = ((gameObject.transform.childCount > 0) ? gameObject.transform.GetChild(0) : gameObject.transform).GetComponent<PlayableAnimator>();
		if (component != null)
		{
			component.cullingMode = AnimatorCullingMode.AlwaysAnimate;
			return;
		}
		PlayableAnimator[] componentsInChildren = gameObject.GetComponentsInChildren<PlayableAnimator>(includeInactive: true);
		if (componentsInChildren != null)
		{
			PlayableAnimator[] array = componentsInChildren;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].cullingMode = AnimatorCullingMode.AlwaysAnimate;
			}
		}
	}

	public PlayableDirector GetActivePlayableDirector()
	{
		return m_runtime?.TimelinePrefabPipe?.RootFactory.GetCurrentPlayableDirector();
	}

	private string ResolveTimelineLoadChunkKeyForMergeFallback(AssetLoadDataOption option)
	{
		if (option != null && !string.IsNullOrEmpty(option.TimelineLoadChunkKey))
		{
			return option.TimelineLoadChunkKey;
		}
		return null;
	}

	private void ApplyTimelineRootName(AssetHandle timelineHandle, string timelineName)
	{
		if (timelineHandle == null || string.IsNullOrEmpty(timelineName))
		{
			return;
		}
		GameObject gameObject = timelineHandle.Asset as GameObject;
		if (!(gameObject == null))
		{
			GameObject gameObject2 = ((gameObject.transform.parent != null) ? gameObject.transform.parent.gameObject : null);
			if (gameObject2 != null)
			{
				gameObject2.name = "UI_Timeline_" + timelineName;
			}
		}
	}

	private TimelineDebugSnapshot GetDebugSnapshot()
	{
		TimelineDebugSnapshot result = new TimelineDebugSnapshot
		{
			DisplayName = GetType().Name,
			CurrentStateName = m_playback.CurrentState,
			PreviousStateName = (string.IsNullOrEmpty(m_playback.PreviousState) ? "None" : m_playback.PreviousState),
			CurrentClipName = m_playback.CurrentClip,
			TimelineResourcePath = m_timelineResourcePath,
			IsTransition = (!string.IsNullOrEmpty(m_playback.CurrentClip) && m_stateMachine.GetIsTransition(m_playback.CurrentState, m_playback.CurrentClip))
		};
		PlayableDirector activePlayableDirector = GetActivePlayableDirector();
		if (activePlayableDirector != null)
		{
			result.IsValid = true;
			result.DirectorTime = activePlayableDirector.time;
			result.DirectorDuration = activePlayableDirector.duration;
			result.DirectorPlayState = activePlayableDirector.state;
		}
		return result;
	}

	public static void GetDebugSnapshots(List<TimelineDebugSnapshot> output)
	{
		output.Clear();
		TimelineLoadMgr.GetAllRuntimeOwners(s_snapshotScratch);
		for (int i = 0; i < s_snapshotScratch.Count; i++)
		{
			if (s_snapshotScratch.get_Item(i) is TimelineModule timelineModule)
			{
				output.Add(timelineModule.GetDebugSnapshot());
			}
		}
	}

	public static TimelineModule GetDebugModule(int index)
	{
		TimelineLoadMgr.GetAllRuntimeOwners(s_snapshotScratch);
		int num = 0;
		for (int i = 0; i < s_snapshotScratch.Count; i++)
		{
			if (s_snapshotScratch.get_Item(i) is TimelineModule result)
			{
				if (num == index)
				{
					return result;
				}
				num++;
			}
		}
		return null;
	}
}
