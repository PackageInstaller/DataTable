using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Flows;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Cinemachine;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Story.OnLookTimeline;

public class OnLookTimelineManager : BasePlay
{
	private struct PendingBinding
	{
		public OnLookTimelineHandle Handle;

		public OnLookTimelineBindingResolver.DynamicBindingEntry Entry;
	}

	private const string sRootName = "[OnLookTimelineRoot]";

	private GameObject m_OnLookTimelineRoot;

	private Dictionary<long, OnLookTimelineHandle> m_Instances;

	private OnLookTimelineResourceManager m_ResMgr;

	private OnLookTimelineBindingResolver m_Resolver;

	public bool EnableAoiAutoBinding = true;

	private List<PendingBinding> m_PendingBindings;

	public OnLookTimelineBindingResolver Resolver => m_Resolver;

	protected override void OnCreate()
	{
		m_Instances = new Dictionary<long, OnLookTimelineHandle>();
		m_ResMgr = new OnLookTimelineResourceManager();
		m_Resolver = new OnLookTimelineBindingResolver();
		m_PendingBindings = new List<PendingBinding>();
		m_OnLookTimelineRoot = new GameObject("[OnLookTimelineRoot]");
		UnityEngine.Object.DontDestroyOnLoad(m_OnLookTimelineRoot);
		NetManager.RegisterGameConnectEvent(EGameConnectStatus.FullReconnected, OnGameReconnected);
		EventAdapter<EWorldObjectEvent>.instance.Listen(EWorldObjectEvent.WorldUnitGameObjectChange, OnAoiWorldUnitChanged);
		EventAdapter<EWorldObjectEvent>.instance.RegisterEvent(EWorldObjectEvent.WorldPlayableCreate, OnAoiPlayableCreated);
		EventAdapter<EWorldObjectEvent>.instance.RegisterEvent(EWorldObjectEvent.WorldUnitCreate, OnAoiWorldUnitCreated);
		GameFlow.flowEvent.RegisterEvent(EGameFlowEvent.CutWorldStart, OnCutWorldStart);
	}

	private void OnCutWorldStart(EGameFlowEvent id, VarList args)
	{
		if (AzurWorld.Instance.CurWorldId != AzurWorld.Instance.PreWorldId)
		{
			ReleaseAll();
		}
	}

	protected override void OnDispose()
	{
		NetManager.UnregisterGameConnectEvent(EGameConnectStatus.FullReconnected, OnGameReconnected);
		EventAdapter<EWorldObjectEvent>.instance.UnregisterEvent(EWorldObjectEvent.WorldPlayableCreate, OnAoiPlayableCreated);
		EventAdapter<EWorldObjectEvent>.instance.Cancel(EWorldObjectEvent.WorldUnitGameObjectChange, OnAoiWorldUnitChanged);
		EventAdapter<EWorldObjectEvent>.instance.UnregisterEvent(EWorldObjectEvent.WorldUnitCreate, OnAoiWorldUnitCreated);
		ReleaseAll();
		if (m_OnLookTimelineRoot != null)
		{
			UnityEngine.Object.Destroy(m_OnLookTimelineRoot);
			m_OnLookTimelineRoot = null;
		}
		m_Resolver = null;
		m_ResMgr = null;
		m_Instances = null;
		m_PendingBindings = null;
	}

	private void OnGameReconnected(EGameConnectStatus id, VarList args)
	{
		ReleaseAll();
	}

	public OnLookTimelineHandle Play(long id, Action<OnLookTimelineHandle> cuntomDynamicBindingAction = null)
	{
		if (TryGetActive(id, out var handle))
		{
			if (handle.State == EOnLookTimelineState.Loading)
			{
				if (cuntomDynamicBindingAction != null)
				{
					handle.OnReady += cuntomDynamicBindingAction;
				}
				handle.OnReady += StartPlaying;
				return handle;
			}
			cuntomDynamicBindingAction?.Invoke(handle);
			StartPlaying(handle);
			return handle;
		}
		TDOnlookTimeline data = TDBaseTable<TDOnlookTimelineTable, TDOnlookTimeline, long>.GetData(id);
		GameObject gameObject = m_ResMgr.Load(id, m_OnLookTimelineRoot.transform);
		if (gameObject == null)
		{
			return null;
		}
		OnLookTimelineHandle onLookTimelineHandle = new OnLookTimelineHandle
		{
			Id = id,
			State = EOnLookTimelineState.Loading,
			AutoDestroy = data.autoDestroy
		};
		AttachInstance(onLookTimelineHandle, gameObject, data.trackMap, data.dynamicBindings);
		m_Instances.set_Item(id, onLookTimelineHandle);
		cuntomDynamicBindingAction?.Invoke(onLookTimelineHandle);
		StartPlaying(onLookTimelineHandle);
		return onLookTimelineHandle;
	}

	public OnLookTimelineHandle PlayAsync(long id)
	{
		return PlayAsync(id, null);
	}

	public OnLookTimelineHandle PlayAsync(long id, Action<OnLookTimelineHandle> cuntomDynamicBindingAction)
	{
		if (TryGetActive(id, out var handle))
		{
			if (handle.State == EOnLookTimelineState.Loading)
			{
				if (cuntomDynamicBindingAction != null)
				{
					handle.OnReady += cuntomDynamicBindingAction;
				}
				handle.OnReady += StartPlaying;
				return handle;
			}
			cuntomDynamicBindingAction?.Invoke(handle);
			StartPlaying(handle);
			return handle;
		}
		TDOnlookTimeline data = TDBaseTable<TDOnlookTimelineTable, TDOnlookTimeline, long>.GetData(id);
		OnLookTimelineHandle handle2 = new OnLookTimelineHandle
		{
			Id = id,
			State = EOnLookTimelineState.Loading,
			AutoDestroy = data.autoDestroy
		};
		handle2.State = EOnLookTimelineState.Loading;
		m_Instances.set_Item(id, handle2);
		m_ResMgr.LoadAsync(id, m_OnLookTimelineRoot.transform, (GameObject instance) =>
		{
			if (instance == null)
			{
				handle2.State = EOnLookTimelineState.Released;
				m_Instances.Remove(id);
			}
			else
			{
				AttachInstance(handle2, instance, data.trackMap, data.dynamicBindings);
				cuntomDynamicBindingAction?.Invoke(handle2);
				StartPlaying(handle2);
				handle2.RaiseReady();
			}
		});
		return handle2;
	}

	public OnLookTimelineHandle PreLoad(long id)
	{
		if (TryGetActive(id, out var handle))
		{
			return handle;
		}
		TDOnlookTimeline data = TDBaseTable<TDOnlookTimelineTable, TDOnlookTimeline, long>.GetData(id);
		GameObject gameObject = m_ResMgr.Load(id, m_OnLookTimelineRoot.transform);
		if (gameObject == null)
		{
			return null;
		}
		OnLookTimelineHandle onLookTimelineHandle = new OnLookTimelineHandle
		{
			Id = id,
			State = EOnLookTimelineState.Loading,
			AutoDestroy = data.autoDestroy
		};
		AttachInstance(onLookTimelineHandle, gameObject, data.trackMap, data.dynamicBindings);
		onLookTimelineHandle.Instance.SetActive(value: false);
		onLookTimelineHandle.State = EOnLookTimelineState.Ready;
		m_Instances.set_Item(id, onLookTimelineHandle);
		return onLookTimelineHandle;
	}

	public OnLookTimelineHandle PreLoadAsync(long id)
	{
		if (TryGetActive(id, out var handle))
		{
			return handle;
		}
		TDOnlookTimeline data = TDBaseTable<TDOnlookTimelineTable, TDOnlookTimeline, long>.GetData(id);
		OnLookTimelineHandle handle2 = new OnLookTimelineHandle
		{
			Id = id,
			State = EOnLookTimelineState.Loading,
			AutoDestroy = data.autoDestroy
		};
		handle2.State = EOnLookTimelineState.Loading;
		m_Instances.set_Item(id, handle2);
		m_ResMgr.LoadAsync(id, m_OnLookTimelineRoot.transform, (GameObject instance) =>
		{
			if (instance == null)
			{
				handle2.State = EOnLookTimelineState.Released;
				m_Instances.Remove(id);
			}
			else
			{
				AttachInstance(handle2, instance, data.trackMap, data.dynamicBindings);
				handle2.Instance.SetActive(value: false);
				handle2.State = EOnLookTimelineState.Ready;
				handle2.RaiseReady();
			}
		});
		return handle2;
	}

	public void Play(OnLookTimelineHandle handle)
	{
		if (handle != null)
		{
			if (handle.State == EOnLookTimelineState.Loading)
			{
				handle.OnReady += StartPlaying;
			}
			else
			{
				StartPlaying(handle);
			}
		}
	}

	public void Stop(OnLookTimelineHandle handle)
	{
		if (handle != null && !(handle.Director == null) && handle.State != EOnLookTimelineState.Stopped)
		{
			handle.Director.Stop();
			handle.State = EOnLookTimelineState.Stopped;
		}
	}

	public void Hide(OnLookTimelineHandle handle, bool ignoreDynamicBinding = false)
	{
		if (handle == null || handle.Instance == null)
		{
			return;
		}
		if (!ignoreDynamicBinding && handle.DynamicBindingTarget != null)
		{
			foreach (ResolvedTarget item in handle.DynamicBindingTarget)
			{
				if (item.Entity != null && item.Entity.IsValid())
				{
					AzurWorld.visbleMgr.SetEntityVisible(show: false, item.Entity.entity.data.entityId, EEntityHideSource.OnLookTimeline);
				}
			}
		}
		handle.Instance.SetActive(value: false);
	}

	public void Hide(long id)
	{
		if (m_Instances.ContainsKey(id))
		{
			Hide(m_Instances.get_Item(id));
		}
	}

	public void Show(OnLookTimelineHandle handle, bool ignoreDynamicBinding = false)
	{
		if (handle == null || handle.Instance == null)
		{
			return;
		}
		if (!ignoreDynamicBinding && handle.DynamicBindingTarget != null)
		{
			foreach (ResolvedTarget item in handle.DynamicBindingTarget)
			{
				if (item.Entity != null && item.Entity.IsValid())
				{
					AzurWorld.visbleMgr.SetEntityVisible(show: true, item.Entity.entity.data.entityId, EEntityHideSource.OnLookTimeline);
				}
			}
		}
		handle.Instance.SetActive(value: true);
	}

	public void Stop(long id)
	{
		if (m_Instances.ContainsKey(id))
		{
			Stop(m_Instances.get_Item(id));
		}
	}

	public bool SetBinding(OnLookTimelineHandle handle, string trackId, GameObject target, string childPath = null)
	{
		if (handle == null || handle.Director == null)
		{
			return false;
		}
		return m_Resolver.SetTrackBinding(handle.Director, trackId, target, childPath);
	}

	public IReadOnlyList<string> GetTrackIds(OnLookTimelineHandle handle)
	{
		if (handle == null || handle.Director == null)
		{
			return Array.Empty<string>();
		}
		return m_Resolver.GetTrackIds(handle.Director);
	}

	public bool HasTrack(OnLookTimelineHandle handle, string trackId)
	{
		if (handle == null || handle.Director == null)
		{
			return false;
		}
		return m_Resolver.HasTrack(handle.Director, trackId);
	}

	public void ReleaseOnLookTimeline(OnLookTimelineHandle handle)
	{
		if (handle != null)
		{
			PurgePending(handle);
			DetachAndRelease(handle);
			m_Instances.Remove(handle.Id);
		}
	}

	public void ReleaseOnLookTimeline(long id)
	{
		if (m_Instances.TryGetValue(id, out var value))
		{
			ReleaseOnLookTimeline(value);
		}
	}

	public void ReleaseAll()
	{
		if (m_Instances == null)
		{
			return;
		}
		foreach (OnLookTimelineHandle value in m_Instances.Values)
		{
			DetachAndRelease(value);
		}
		m_Instances.Clear();
		m_PendingBindings?.Clear();
		m_Resolver?.ClearAll();
	}

	private bool TryGetActive(long id, out OnLookTimelineHandle handle)
	{
		if (m_Instances.TryGetValue(id, out handle) && handle != null)
		{
			return true;
		}
		handle = null;
		return false;
	}

	private void OnAoiPlayableCreated(EWorldObjectEvent e, VarList args)
	{
		if (!EnableAoiAutoBinding || m_PendingBindings == null || m_PendingBindings.Count == 0)
		{
			return;
		}
		int num = args.GetInt(0);
		for (int num2 = m_PendingBindings.Count - 1; num2 >= 0; num2--)
		{
			PendingBinding pendingBinding = m_PendingBindings.get_Item(num2);
			if (!(pendingBinding.Entry.TypeName != "Playable") && pendingBinding.Entry.Arg0 == num)
			{
				TryBindAndRemove(num2);
			}
		}
	}

	private void OnAoiWorldUnitCreated(EWorldObjectEvent e, VarList args)
	{
		if (!EnableAoiAutoBinding || m_PendingBindings == null || m_PendingBindings.Count == 0)
		{
			return;
		}
		bool flag = args.GetBool(2);
		long num = args.GetLong(1);
		if (!flag)
		{
			return;
		}
		for (int num2 = m_PendingBindings.Count - 1; num2 >= 0; num2--)
		{
			PendingBinding pendingBinding = m_PendingBindings.get_Item(num2);
			if (!(pendingBinding.Entry.TypeName != "WorldMap") && pendingBinding.Entry.Arg1 == num)
			{
				TryBindAndRemove(num2);
			}
		}
	}

	private void OnAoiWorldUnitChanged(EWorldObjectEvent id, VarList args)
	{
		if (!EnableAoiAutoBinding || m_PendingBindings == null || m_PendingBindings.Count == 0)
		{
			return;
		}
		long num = args.GetLong(1);
		for (int num2 = m_PendingBindings.Count - 1; num2 >= 0; num2--)
		{
			PendingBinding pendingBinding = m_PendingBindings.get_Item(num2);
			if (!(pendingBinding.Entry.TypeName != "WorldMap") && pendingBinding.Entry.Arg1 == num)
			{
				TryBindAndRemove(num2);
			}
		}
	}

	private void TryBindAndRemove(int pendingIdx)
	{
		PendingBinding pendingBinding = m_PendingBindings.get_Item(pendingIdx);
		if (pendingBinding.Handle == null || pendingBinding.Handle.Director == null)
		{
			MJLog.LogError("[OnLookTimeline] TryBindAndRemove failed, Handle:{0} ,Director:{1}", pendingBinding.Handle, pendingBinding.Handle?.Director, ELogModule.Story);
			m_PendingBindings.RemoveAt(pendingIdx);
			return;
		}
		ResolvedTarget resolvedTarget = DynamicTargetResolver.ResolveTarget(pendingBinding.Entry.TypeName, pendingBinding.Entry.Arg0, pendingBinding.Entry.Arg1);
		if (resolvedTarget != null)
		{
			resolvedTarget.NeedAutoPauseAI = pendingBinding.Entry.AutoPauseAi;
			int trackMapIndex = -1;
			TrackAsset track = null;
			if (m_Resolver != null)
			{
				m_Resolver.TryGetMappedTrack(pendingBinding.Handle.Director, pendingBinding.Entry.TrackId, out trackMapIndex, out track);
			}
			m_Resolver.SetTrackBinding(pendingBinding.Handle.Director, pendingBinding.Entry.TrackId, resolvedTarget.Go, pendingBinding.Entry.ChildPath);
			pendingBinding.Handle.DynamicBindingTarget.Add(resolvedTarget);
			m_PendingBindings.RemoveAt(pendingIdx);
			if (m_PendingBindings.Count == 0)
			{
				pendingBinding.Handle.Director.RebuildGraph();
			}
		}
	}

	private void PurgePending(OnLookTimelineHandle handle)
	{
		if (m_PendingBindings == null || handle == null)
		{
			return;
		}
		for (int num = m_PendingBindings.Count - 1; num >= 0; num--)
		{
			if (m_PendingBindings.get_Item(num).Handle == handle)
			{
				m_PendingBindings.RemoveAt(num);
			}
		}
	}

	private void AttachInstance(OnLookTimelineHandle handle, GameObject instance, List<string> trackMap, string dynamicBindingsRaw)
	{
		handle.Instance = instance;
		handle.Director = instance.GetComponent<PlayableDirector>();
		if (handle.Director == null)
		{
			MJLog.LogError("[OnLookTimeline] Manager: prefab id={0} has no PlayableDirector on root.", handle.Id, ELogModule.Story);
			return;
		}
		List<OnLookTimelineBindingResolver.DynamicBindingEntry> list = OnLookTimelineBindingResolver.Decode(dynamicBindingsRaw);
		List<TrackAsset> mappableOutputTracks = OnLookTimelineTrackMapUtility.GetMappableOutputTracks(handle.Director.playableAsset as TimelineAsset);
		m_Resolver.SetTrackMap(handle.Director, trackMap, mappableOutputTracks);
		LogDynamicBindingLayout(handle, trackMap, list, mappableOutputTracks);
		foreach (OnLookTimelineBindingResolver.DynamicBindingEntry item in list)
		{
			ResolvedTarget resolvedTarget = DynamicTargetResolver.ResolveTarget(item.TypeName, item.Arg0, item.Arg1);
			if (resolvedTarget == null)
			{
				if (EnableAoiAutoBinding)
				{
					_ = m_PendingBindings != null;
				}
				else
					_ = 0;
				if (EnableAoiAutoBinding && m_PendingBindings != null)
				{
					m_PendingBindings.Add(new PendingBinding
					{
						Handle = handle,
						Entry = item
					});
				}
				continue;
			}
			resolvedTarget.NeedAutoPauseAI = item.AutoPauseAi;
			int trackMapIndex = -1;
			TrackAsset track = null;
			if (m_Resolver != null)
			{
				m_Resolver.TryGetMappedTrack(handle.Director, item.TrackId, out trackMapIndex, out track);
			}
			m_Resolver.SetTrackBinding(handle.Director, item.TrackId, resolvedTarget.Go, item.ChildPath);
			handle.DynamicBindingTarget.Add(resolvedTarget);
		}
		BindMainCameraBrain(handle);
		handle.Director.RebuildGraph();
	}

	private void LogDynamicBindingLayout(OnLookTimelineHandle handle, List<string> trackMap, List<OnLookTimelineBindingResolver.DynamicBindingEntry> entries, List<TrackAsset> outputTracks)
	{
		int num = trackMap?.Count ?? 0;
		int num2 = outputTracks?.Count ?? 0;
		_ = entries?.Count;
		if (num != num2)
		{
			MJLog.LogError("[OnLookTimeline] DynamicBinding LayoutInvalid ID:{0}: TrackMapCount:{1} differs from OutputTrackCount:{2}. Binding by index may be incorrect.", handle.Id, num, num2, ELogModule.Story);
		}
		if (trackMap == null || entries == null)
		{
			return;
		}
		HashSet<string> hashSet = new HashSet<string>();
		for (int i = 0; i < trackMap.Count; i++)
		{
			string text = trackMap.get_Item(i);
			if (string.IsNullOrEmpty(text) || !hashSet.Add(text))
			{
				MJLog.LogError("[OnLookTimeline] DynamicBinding LayoutInvalid ID:{0}, MapIndex:{1}, TrackId:{2}: trackMap ID is empty or duplicated.", handle.Id, i, text, ELogModule.Story);
			}
		}
		HashSet<string> hashSet2 = new HashSet<string>();
		for (int j = 0; j < entries.Count; j++)
		{
			OnLookTimelineBindingResolver.DynamicBindingEntry dynamicBindingEntry = entries.get_Item(j);
			int num3 = trackMap.IndexOf(dynamicBindingEntry.TrackId);
			if (num3 < 0)
			{
				MJLog.LogError("[OnLookTimeline] DynamicBinding LayoutInvalid ID:{0}, EntryIndex:{1}, TrackId:{2}: not found in trackMap.", handle.Id, j, dynamicBindingEntry.TrackId, ELogModule.Story);
				continue;
			}
			if (!hashSet2.Add(dynamicBindingEntry.TrackId))
			{
				MJLog.LogError("[OnLookTimeline] DynamicBinding LayoutInvalid ID:{0}, EntryIndex:{1}, TrackId:{2}: duplicate dynamic binding TrackId.", handle.Id, j, dynamicBindingEntry.TrackId, ELogModule.Story);
			}
			if (num3 >= num2)
			{
				MJLog.LogError("[OnLookTimeline] DynamicBinding LayoutInvalid ID:{0}, EntryIndex:{1}, TrackId:{2}, MapIndex:{3}: output track is missing.", handle.Id, j, dynamicBindingEntry.TrackId, num3, ELogModule.Story);
			}
			else
			{
				outputTracks.get_Item(num3);
			}
		}
	}

	private void StartPlaying(OnLookTimelineHandle handle)
	{
		if (handle == null || handle.Director == null)
		{
			return;
		}
		if (handle.Instance != null && !handle.Instance.activeSelf)
		{
			handle.Instance.SetActive(value: true);
		}
		handle.Director.stopped -= OnDirectorStopped;
		handle.Director.stopped += OnDirectorStopped;
		if (handle.Director.extrapolationMode == DirectorWrapMode.Hold && handle.Director.duration > 0.0 && handle.Director.time >= handle.Director.duration - 0.001)
		{
			handle.Director.Stop();
		}
		foreach (ResolvedTarget item in handle.DynamicBindingTarget)
		{
			TryPauseTargetAi(item);
		}
		handle.Director.Play();
		handle.State = EOnLookTimelineState.Playing;
	}

	private void OnDirectorStopped(PlayableDirector director)
	{
		long key = 0L;
		OnLookTimelineHandle onLookTimelineHandle = null;
		foreach (KeyValuePair<long, OnLookTimelineHandle> instance in m_Instances)
		{
			if (instance.Value != null && instance.Value.Director == director)
			{
				key = instance.Key;
				onLookTimelineHandle = instance.Value;
				break;
			}
		}
		if (onLookTimelineHandle == null)
		{
			return;
		}
		onLookTimelineHandle.Director.stopped -= OnDirectorStopped;
		onLookTimelineHandle.Director.Stop();
		foreach (ResolvedTarget item in onLookTimelineHandle.DynamicBindingTarget)
		{
			TryResumeTargetAI(item);
		}
		if (onLookTimelineHandle.Director.extrapolationMode == DirectorWrapMode.None && onLookTimelineHandle.AutoDestroy)
		{
			DetachAndRelease(onLookTimelineHandle);
			m_Instances.Remove(key);
		}
	}

	private void DetachAndRelease(OnLookTimelineHandle handle)
	{
		if (handle == null)
		{
			return;
		}
		foreach (ResolvedTarget item in handle.DynamicBindingTarget)
		{
			TryResumeTargetAI(item);
		}
		if (handle.Director != null)
		{
			handle.Director.stopped -= OnDirectorStopped;
			handle.Director.Stop();
			m_Resolver?.ClearBindings(handle.Director);
		}
		if (handle.Instance != null)
		{
			m_ResMgr?.Release(handle.Id);
		}
		handle.Instance = null;
		handle.Director = null;
		handle.State = EOnLookTimelineState.Released;
	}

	private void TryPauseTargetAi(ResolvedTarget target)
	{
		if (target.NeedAutoPauseAI)
		{
			target.Entity.entity.state.lockState = true;
			target.Entity.entity.data.animator.lockState = true;
			target.NeedResume = true;
			if (target.Entity.entity is AliveEntity aliveEntity)
			{
				target.RestoreApplyRootMotion = aliveEntity.data.animator.applyRootMotion;
				target.RestoreupdateMode = aliveEntity.data.animator.animator.updateMode;
				aliveEntity.state.SetPause(pause: true, EFsmPauseSourceType.BehaviorTree);
				aliveEntity.data.animator.applyRootMotion = true;
				aliveEntity.data.animator.animator.updateMode = AnimatorUpdateMode.Normal;
				aliveEntity.data.controlProperty.SetBackground(EntityVisibleData.EEntityVisibleSourceType.OnLookTimeline, background: true);
				AzurWorld.visbleMgr.SetEntityVisibleForStoryLogic(show: false, aliveEntity.data.entityId);
				aliveEntity.SetLogicActive(active: false, EntityVisibleData.EEntityVisibleSourceType.SupStoryManager);
				aliveEntity.PauseAI();
			}
		}
	}

	private void TryResumeTargetAI(ResolvedTarget target)
	{
		if (target.NeedResume && target.Entity.IsValid())
		{
			target.Entity.entity.state.lockState = false;
			target.Entity.entity.data.animator.lockState = false;
			if (target.Entity.entity is AliveEntity aliveEntity)
			{
				aliveEntity.data.animator.applyRootMotion = target.RestoreApplyRootMotion;
				aliveEntity.data.animator.animator.updateMode = target.RestoreupdateMode;
				AzurWorld.visbleMgr.SetEntityVisibleForStoryLogic(show: true, aliveEntity.data.entityId);
				aliveEntity.data.controlProperty.SetBackground(EntityVisibleData.EEntityVisibleSourceType.OnLookTimeline, background: false);
				aliveEntity.SetLogicActive(active: true, EntityVisibleData.EEntityVisibleSourceType.SupStoryManager);
				aliveEntity.ResumeAI();
				aliveEntity.state.SetPause(pause: false, EFsmPauseSourceType.BehaviorTree);
			}
		}
	}

	private void BindMainCameraBrain(OnLookTimelineHandle handle)
	{
		if (handle == null || handle.Director == null)
		{
			return;
		}
		TimelineAsset timelineAsset = handle.Director.playableAsset as TimelineAsset;
		if (timelineAsset == null)
		{
			return;
		}
		List<TrackAsset> list = new List<TrackAsset>();
		foreach (TrackAsset outputTrack in timelineAsset.GetOutputTracks())
		{
			if (outputTrack is CinemachineTrack)
			{
				list.Add(outputTrack);
			}
		}
		if (list.Count == 0)
		{
			return;
		}
		CinemachineBrain mainCinemachineBrain = StoryRuntimeHelper.GetMainCinemachineBrain();
		if (mainCinemachineBrain == null)
		{
			return;
		}
		foreach (TrackAsset item in list)
		{
			handle.Director.SetGenericBinding(item, mainCinemachineBrain);
		}
	}
}
