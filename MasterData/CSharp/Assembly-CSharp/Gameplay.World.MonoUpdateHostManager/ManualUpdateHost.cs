using System;
using System.Collections.Generic;
using Cysharp.Text;
using Lens.Framework;
using Lens.Gameplay.Managers.CostumeChangeManager;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Gameplay.World.MonoUpdateHostManager;

public class ManualUpdateHost : IClass
{
	private struct SchedulerNode(int index, int version, int frame = 0)
	{
		public int Index = index;

		public int Version = version;

		public int Frame = frame;
	}

	private struct ManualUpdateSlot
	{
		public IManualUpdate Target;

		public int Version;

		public ManualUpdateTargetFlags Flags;

		public bool ForceFlag;

		public int NextCheckDirtyFrame;

		public int NextUpdateFrame;

		public bool ActiveQueued;

		public bool ForceQueued;

		public int GlobalCheckPosition;

		public void Reset()
		{
			Target = null;
			Version = 0;
			Flags = ManualUpdateTargetFlags.None;
			ForceFlag = false;
			NextCheckDirtyFrame = 0;
			NextUpdateFrame = 0;
			ActiveQueued = false;
			ForceQueued = false;
			GlobalCheckPosition = -1;
		}
	}

	private struct ManualUpdateLodSlot
	{
		public int EffectiveInterval;

		public int Tier;

		public int IntervalMultiplier;

		public float LastMetric;

		public int LastRefreshFrame;

		public IManualUpdateLodTarget Target;

		public ManualUpdateLodProfile Profile;

		public Vector2Int SpatialTile;

		public int SpatialBucketPosition;

		public ManualUpdateLodTier RuntimeTier;

		public bool IsDormant;

		public void Reset()
		{
			EffectiveInterval = 0;
			Tier = -1;
			IntervalMultiplier = 1;
			LastMetric = 0f;
			LastRefreshFrame = -1;
			Target = null;
			Profile = ManualUpdateLodProfile.Disabled;
			SpatialTile = new Vector2Int(int.MaxValue, int.MaxValue);
			SpatialBucketPosition = -1;
			RuntimeTier = ManualUpdateLodTier.Active;
			IsDormant = false;
		}

		public void ClearRuntimeCache(int baseInterval)
		{
			EffectiveInterval = baseInterval;
			Tier = -1;
			IntervalMultiplier = 1;
			LastMetric = 0f;
			LastRefreshFrame = -1;
			RuntimeTier = ManualUpdateLodTier.Active;
			IsDormant = false;
		}
	}

	[Flags]
	private enum ManualUpdateTargetFlags
	{
		None = 0,
		GlobalCheckTarget = 1,
		LodTarget = 2,
		TransformDirty = 4
	}

	private const int FallbackDirtyTypeStatCapacity = 8;

	private const int ProbeBucketCount = 64;

	private const int FallbackFullScanInterval = 30;

	private const float LodTileSize = 80f;

	private const int LodMaxDistanceTileRadius = 15;

	public string Name = "ManualUpdateHostManager";

	private ManualUpdateSlot[] _slots;

	private int _count;

	private int _nextTargetVersion = 1;

	private ManualUpdateLodSlot[] _lodSlots;

	private Camera _lodCamera;

	private int _lodCameraFrame = -1;

	private readonly Dictionary<Vector2Int, List<int>> _lodSpatialBuckets = new Dictionary<Vector2Int, List<int>>();

	private readonly HashSet<Vector2Int> _affectedLodTiles = new HashSet<Vector2Int>();

	private Vector2Int _lastCameraTile = new Vector2Int(int.MaxValue, int.MaxValue);

	private Vector3 _lastLodCameraPosition;

	private int _lastLodRefreshFrame = -1;

	private int _spatialLodTargetCount;

	private List<SchedulerNode>[] _probeBuckets;

	private List<SchedulerNode> _probeProcessingList;

	private int _lastProbeProcessedFrame = -1;

	private List<SchedulerNode> _activeList;

	private List<SchedulerNode> _forceQueue;

	private int[] _globalCheckTargetIndices;

	private int _globalCheckTargetCount;

	private IManualUpdateGlobalCheckHost _globalCheckHost;

	public int Count => _count;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public int LastTargetScanCount => 0;

	public int LastCheckDirtyProbeCount => 0;

	public int LastFallbackCheckDirtyCount => 0;

	public int LastManualUpdateExecuteCount => 0;

	public int LastProbeBucketVisitCount => 0;

	public int LastActiveVisitCount => 0;

	public int LastForceQueueVisitCount => 0;

	public int LastSchedulerStaleNodeCount => 0;

	public int LastFallbackFullScanCount => 0;

	public int LastLodActiveTargetCount => 0;

	public int LastLodReducedTargetCount => 0;

	public int LastLodDormantTargetCount => 0;

	public int LastLodHardSleepTargetCount => 0;

	public int LastLodWakeCount => 0;

	public int LastLodSleepCount => 0;

	public int TotalLodWakeCount => 0;

	public int TotalLodSleepCount => 0;

	public int LastLodRefreshCount => 0;

	public int LastLodSpatialRefreshCount => 0;

	public int LastLodAnchorBucketRefreshCount => 0;

	public float LastLodRefreshCostMs => 0f;

	public string LastFallbackDirtyTopTypes => string.Empty;

	public float AverageMonoManualUpdateDeltaTime => 0f;

	public float UpdateMonoManualUpdateFrequency => 0f;

	public static bool EffectLODToolGlobalDirtyThisFrame => WorldManagerManualUpdateGlobalCheckHost.EffectLODToolGlobalDirtyThisFrame;

	public void RegisterManualUpdate(IManualUpdate item)
	{
		if (_count == _slots.Length)
		{
			int newSize = Math.Max(1, _slots.Length * 2);
			ResizeManagedTargetStore(newSize);
		}
		int num = (item.ManagedIndex = _count);
		_slots[num].Reset();
		_slots[num].Target = item;
		ResetLodCacheAt(num);
		ClassifyTarget(num, item);
		_count++;
		ScheduleCheckDirtyProbe(num, item);
	}

	public void UnregisterManualUpdate(int index)
	{
		if (index < 0 || index >= _count)
		{
			return;
		}
		if (EffectLodDiag.Enabled && _slots[index].Target is EffectLODTool && _lodSlots[index].Target != null)
		{
			TryResolveLodMetric(_lodSlots[index].Target, _lodSlots[index].Profile, out var _);
		}
		ClearTargetClassification(index);
		_count--;
		if (index < _count)
		{
			int count = _count;
			bool activeQueued = _slots[_count].ActiveQueued;
			bool forceQueued = _slots[_count].ForceQueued;
			int nextUpdateFrame = _slots[_count].NextUpdateFrame;
			_slots[index] = _slots[_count];
			CopyLodCache(_count, index);
			ReplaceSpatialBucketIndex(count, index);
			_slots[index].ActiveQueued = false;
			_slots[index].ForceQueued = false;
			_slots[index].NextCheckDirtyFrame = 0;
			_slots[index].NextUpdateFrame = nextUpdateFrame;
			MoveGlobalCheckTargetIndex(_count, index);
			_slots[index].Target.ManagedIndex = index;
			if (activeQueued)
			{
				EnqueueActive(index);
			}
			if (forceQueued)
			{
				EnqueueForce(index);
			}
		}
		_slots[_count].Reset();
		ResetLodCacheAt(_count);
		ResetTargetClassificationAt(_count);
		if (index < _count && !_slots[index].ActiveQueued && !_slots[index].ForceQueued)
		{
			ScheduleCheckDirtyProbe(index, _slots[index].Target);
		}
	}

	public void RequestForceUpdate(int index)
	{
		if (index >= 0 && index < _count)
		{
			_slots[index].ForceFlag = true;
			EnqueueForce(index);
		}
	}

	public void MarkDirty(int index)
	{
		if (index < 0 || index >= _count)
		{
			return;
		}
		IManualUpdate target = _slots[index].Target;
		if (target != null)
		{
			if ((_slots[index].Flags & ManualUpdateTargetFlags.LodTarget) != 0 && _lodSlots[index].Profile.UseSpatialTileRefresh)
			{
				UpdateSpatialBucketIfNeeded(index, _lodSlots[index].Target);
			}
			if (!IsLodTargetSleeping(index))
			{
				target.IsNeedUpdate = true;
				EnqueueActive(index);
			}
		}
	}

	public void MarkAllDirty()
	{
		for (int i = 0; i < _count; i++)
		{
			IManualUpdate target = _slots[i].Target;
			if (target != null && !IsLodTargetSleeping(i))
			{
				target.IsNeedUpdate = true;
				EnqueueActive(i);
			}
		}
	}

	public void RefreshLodProfile(int index)
	{
		if (index < 0 || index >= _count || (_slots[index].Flags & ManualUpdateTargetFlags.LodTarget) == 0)
		{
			return;
		}
		IManualUpdateLodTarget target = _lodSlots[index].Target;
		if (target == null)
		{
			return;
		}
		if (IsLodTargetSleeping(index))
		{
			if (IsHardSleeping(index))
			{
				ExitHardSleep(target, index);
			}
			ExitDormant(index);
		}
		ManualUpdateLodProfile profile = ManualUpdateLodPresets.Resolve(target.LODPreset);
		if (EffectLodDiag.Enabled)
		{
			_ = target is EffectLODTool;
		}
		if (profile.LodMode == ManualUpdateLodMode.Disabled || profile.Bands == null || profile.Bands.Length == 0)
		{
			ClearLodRuntimeCache(index, _slots[index].Target.UpdateInterval);
			_lodSlots[index].Profile = profile;
			return;
		}
		bool useSpatialTileRefresh = _lodSlots[index].Profile.UseSpatialTileRefresh;
		bool useSpatialTileRefresh2 = profile.UseSpatialTileRefresh;
		_lodSlots[index].Profile = profile;
		_lodSlots[index].Tier = -1;
		_lodSlots[index].LastRefreshFrame = -1;
		if (useSpatialTileRefresh != useSpatialTileRefresh2)
		{
			if (useSpatialTileRefresh2)
			{
				if (TryGetLodAnchor(target, out var anchor))
				{
					Vector2Int cameraTile = GetCameraTile(anchor.position);
					AddToSpatialBucket(index, cameraTile);
				}
			}
			else
			{
				RemoveFromSpatialBucket(index);
			}
		}
		RefreshLodState(target, profile, index, _slots[index].Target.UpdateInterval);
	}

	public ManualUpdateLodTier GetLodRuntimeTier(int index)
	{
		if (index < 0 || index >= _count)
		{
			return ManualUpdateLodTier.Active;
		}
		if ((_slots[index].Flags & ManualUpdateTargetFlags.LodTarget) == 0)
		{
			return ManualUpdateLodTier.Active;
		}
		return _lodSlots[index].RuntimeTier;
	}

	public void Initialize(int capacity = 16, IManualUpdateGlobalCheckHost globalCheckHost = null)
	{
		capacity = Math.Max(16, capacity);
		_globalCheckHost = globalCheckHost;
		if (_slots == null)
		{
			_slots = new ManualUpdateSlot[capacity];
			for (int i = 0; i < _slots.Length; i++)
			{
				_slots[i].Reset();
			}
		}
		if (_lodSlots == null)
		{
			_lodSlots = new ManualUpdateLodSlot[capacity];
			for (int j = 0; j < _lodSlots.Length; j++)
			{
				_lodSlots[j].Reset();
			}
		}
		if (_globalCheckTargetIndices == null)
		{
			_globalCheckTargetIndices = new int[capacity];
		}
		if (_probeProcessingList == null)
		{
			_probeProcessingList = new List<SchedulerNode>(Math.Max(4, capacity));
		}
		if (_activeList == null)
		{
			_activeList = new List<SchedulerNode>(Math.Max(4, capacity));
		}
		if (_forceQueue == null)
		{
			_forceQueue = new List<SchedulerNode>(Math.Max(4, capacity / 4));
		}
		InitializeSchedulerBuckets(capacity);
		if (_lastProbeProcessedFrame < 0)
		{
			_lastProbeProcessedFrame = Time.frameCount;
		}
	}

	public void Update()
	{
		if (Macro._OPEN_MANUALUPDATE)
		{
			UpdateMonoManualUpdate();
		}
	}

	public void LateUpdate()
	{
	}

	public void Clear()
	{
		ClearManualUpdateTargets();
	}

	public void Dispose()
	{
		if (_slots != null)
		{
			for (int i = 0; i < _count; i++)
			{
				IManualUpdate target = _slots[i].Target;
				if (target != null)
				{
					if (target is IManualUpdateLodTarget manualUpdateLodTarget && _lodSlots != null && _lodSlots[i].RuntimeTier == ManualUpdateLodTier.HardSleep && manualUpdateLodTarget is EffectLODTool effectLODTool)
					{
						effectLODTool.ExitBatchHardSleep();
					}
					target.ManagedIndex = -1;
				}
			}
		}
		_count = 0;
		_globalCheckTargetCount = 0;
		_globalCheckTargetIndices = null;
		_probeProcessingList = null;
		_activeList = null;
		_forceQueue = null;
		_slots = null;
		_lodSlots = null;
		_globalCheckHost = null;
		_probeBuckets = null;
		_lodSpatialBuckets.Clear();
		_affectedLodTiles.Clear();
		_lastCameraTile = new Vector2Int(int.MaxValue, int.MaxValue);
		_lastLodCameraPosition = Vector3.zero;
		_lastLodRefreshFrame = -1;
		_spatialLodTargetCount = 0;
		_lastProbeProcessedFrame = -1;
	}

	public IManualUpdate GetTarget(int index)
	{
		if (index < 0 || index >= _count)
		{
			return null;
		}
		return _slots[index].Target;
	}

	public void GetSlotDebugInfo(int index, out int effectiveInterval, out int lodTier, out int intervalMultiplier, out float lastMetric, out bool isActiveQueued, out bool isForceQueued, out int nextUpdateFrame, out int nextCheckDirtyFrame)
	{
		effectiveInterval = 0;
		lodTier = -1;
		intervalMultiplier = 1;
		lastMetric = 0f;
		isActiveQueued = false;
		isForceQueued = false;
		nextUpdateFrame = 0;
		nextCheckDirtyFrame = 0;
		if (index >= 0 && index < _count)
		{
			ref ManualUpdateSlot reference = ref _slots[index];
			isActiveQueued = reference.ActiveQueued;
			isForceQueued = reference.ForceQueued;
			nextUpdateFrame = reference.NextUpdateFrame;
			nextCheckDirtyFrame = reference.NextCheckDirtyFrame;
			ref ManualUpdateLodSlot reference2 = ref _lodSlots[index];
			effectiveInterval = reference2.EffectiveInterval;
			lodTier = reference2.Tier;
			intervalMultiplier = reference2.IntervalMultiplier;
			lastMetric = reference2.LastMetric;
		}
	}

	public ManualUpdateLodProfile GetLodProfile(int index)
	{
		if (index < 0 || index >= _count)
		{
			return ManualUpdateLodProfile.Disabled;
		}
		return _lodSlots[index].Profile;
	}

	public void OnReset()
	{
		Clear();
		if (_slots != null && _slots.Length > 64)
		{
			Dispose();
		}
	}

	private void ClearManualUpdateTargets()
	{
		for (int i = 0; i < _count; i++)
		{
			IManualUpdate target = _slots[i].Target;
			if (target != null)
			{
				ResetLodCacheAt(i);
				target.ManagedIndex = -1;
				target.IsNeedUpdate = false;
				_slots[i].Reset();
				ResetTargetClassificationAt(i);
			}
		}
		_lodSpatialBuckets.Clear();
		_affectedLodTiles.Clear();
		_lastCameraTile = new Vector2Int(int.MaxValue, int.MaxValue);
		_lastLodCameraPosition = Vector3.zero;
		ClearSchedulerQueues();
		_count = 0;
		_globalCheckTargetCount = 0;
		ResetManualUpdateLodState();
		_globalCheckHost?.OnReset();
	}

	private void UpdateMonoManualUpdate()
	{
		IManualUpdateGlobalCheckHost globalCheckHost = _globalCheckHost;
		if (globalCheckHost != null && globalCheckHost.CheckDirty())
		{
			MarkGlobalCheckTargetsDirty();
		}
		ProcessForceQueue();
		if (Macro._OPEN_MANUALUPDATE_FullScan)
		{
			RunFallbackFullScanIfNeeded();
		}
		if (Macro._OPEN_MANUALUPDATE_Lod && _spatialLodTargetCount > 0 && _lastLodRefreshFrame != Time.frameCount)
		{
			_lastLodRefreshFrame = Time.frameCount;
			RefreshLodDistancesIfNeeded();
		}
		ProcessProbeBucket();
		ProcessActiveList();
	}

	private bool CheckTargetDirty(IManualUpdate target, int index)
	{
		if (TryCheckTransformDirty(index, target, out var isDirty))
		{
			return isDirty;
		}
		return target.CheckDirty();
	}

	private bool TryCheckTransformDirty(int index, IManualUpdate target, out bool isDirty)
	{
		isDirty = false;
		if ((_slots[index].Flags & ManualUpdateTargetFlags.TransformDirty) == 0)
		{
			return false;
		}
		if (!(target is Component component) || component.transform == null)
		{
			return true;
		}
		isDirty = component.transform.hasChanged;
		if (isDirty && (_slots[index].Flags & ManualUpdateTargetFlags.LodTarget) != 0)
		{
			UpdateSpatialBucketIfNeeded(index, _lodSlots[index].Target);
		}
		return true;
	}

	private int ResolveEffectiveUpdateInterval(IManualUpdate target, int index)
	{
		int updateInterval = target.UpdateInterval;
		if (updateInterval <= 0 || target.ForceUpdateEveryFrame)
		{
			return updateInterval;
		}
		if (!Macro._OPEN_MANUALUPDATE_Lod)
		{
			ClearLodRuntimeCache(index, updateInterval);
			return updateInterval;
		}
		if ((_slots[index].Flags & ManualUpdateTargetFlags.LodTarget) == 0)
		{
			ClearLodRuntimeCache(index, updateInterval);
			return updateInterval;
		}
		IManualUpdateLodTarget target2 = _lodSlots[index].Target;
		if (target2 == null)
		{
			ClearLodRuntimeCache(index, updateInterval);
			return updateInterval;
		}
		ManualUpdateLodProfile profile = _lodSlots[index].Profile;
		if (profile.LodMode == ManualUpdateLodMode.Disabled || profile.Bands == null || profile.Bands.Length == 0)
		{
			ClearLodRuntimeCache(index, updateInterval);
			return updateInterval;
		}
		if (ShouldRefreshLod(profile, index))
		{
			RefreshLodState(target2, profile, index, updateInterval);
		}
		if (_lodSlots[index].EffectiveInterval <= 0)
		{
			_lodSlots[index].EffectiveInterval = updateInterval;
		}
		return _lodSlots[index].EffectiveInterval;
	}

	private int ResolveEffectiveCheckDirtyInterval(IManualUpdate target, int index)
	{
		int num = Mathf.Max(1, target.CheckDirtyInterval);
		if (!Macro._OPEN_MANUALUPDATE_Lod)
		{
			ClearLodRuntimeCache(index, target.UpdateInterval);
			return num;
		}
		if ((_slots[index].Flags & ManualUpdateTargetFlags.LodTarget) == 0)
		{
			ClearLodRuntimeCache(index, target.UpdateInterval);
			return num;
		}
		IManualUpdateLodTarget target2 = _lodSlots[index].Target;
		if (target2 == null)
		{
			ClearLodRuntimeCache(index, target.UpdateInterval);
			return num;
		}
		ManualUpdateLodProfile profile = _lodSlots[index].Profile;
		if (profile.LodMode == ManualUpdateLodMode.Disabled || profile.Bands == null || profile.Bands.Length == 0)
		{
			ClearLodRuntimeCache(index, target.UpdateInterval);
			return num;
		}
		if (ShouldRefreshLod(profile, index))
		{
			RefreshLodState(target2, profile, index, target.UpdateInterval);
		}
		return num * Mathf.Max(1, _lodSlots[index].IntervalMultiplier);
	}

	private bool ShouldRefreshLod(ManualUpdateLodProfile profile, int index)
	{
		if (profile.UseSpatialTileRefresh && profile.DistanceSource == ManualUpdateDistanceSource.CameraDistance && _lodSlots[index].LastRefreshFrame >= 0)
		{
			return false;
		}
		int num = Mathf.Max(1, profile.RefreshDistanceFrameInterval);
		int lastRefreshFrame = _lodSlots[index].LastRefreshFrame;
		if (lastRefreshFrame >= 0)
		{
			return Time.frameCount - lastRefreshFrame >= num;
		}
		return true;
	}

	private bool IsSleepingTier(ManualUpdateLodTier tier)
	{
		if (tier != ManualUpdateLodTier.Dormant)
		{
			return tier == ManualUpdateLodTier.HardSleep;
		}
		return true;
	}

	private bool IsDormant(int index)
	{
		if (index < 0 || index >= _count)
		{
			return false;
		}
		return _lodSlots[index].IsDormant;
	}

	private bool IsHardSleeping(int index)
	{
		if (index < 0 || index >= _count)
		{
			return false;
		}
		return _lodSlots[index].RuntimeTier == ManualUpdateLodTier.HardSleep;
	}

	private bool IsLodTargetSleeping(int index)
	{
		return IsDormant(index);
	}

	private void RefreshLodState(IManualUpdateLodTarget lodTarget, ManualUpdateLodProfile profile, int index, int baseInterval)
	{
		if (!TryResolveLodMetric(lodTarget, profile, out var metric))
		{
			if (!TryGetLodAnchor(lodTarget, out var _))
			{
				ClearLodRuntimeCache(index, baseInterval);
				_lodSlots[index].LastRefreshFrame = Time.frameCount;
			}
			else if (_lodSlots[index].EffectiveInterval <= 0)
			{
				_lodSlots[index].EffectiveInterval = baseInterval;
			}
			return;
		}
		bool flag = _lodSlots[index].LastRefreshFrame < 0;
		_lodSlots[index].LastRefreshFrame = Time.frameCount;
		if (profile.Bands == null || profile.Bands.Length == 0)
		{
			return;
		}
		int tier = _lodSlots[index].Tier;
		int num = ResolveLodTier(profile, metric, lodTarget.LockMinTier);
		int num2 = ResolveIntervalMultiplier(profile, num);
		ManualUpdateLodTier runtimeTier = _lodSlots[index].RuntimeTier;
		ManualUpdateLodTier manualUpdateLodTier = ResolveLodTierEnum(profile, num);
		if (manualUpdateLodTier == ManualUpdateLodTier.HardSleep && lodTarget is EffectLODTool effectLODTool && effectLODTool.IsHardSleepExempt())
		{
			manualUpdateLodTier = ManualUpdateLodTier.Dormant;
		}
		bool flag2 = IsSleepingTier(runtimeTier);
		bool flag3 = IsSleepingTier(manualUpdateLodTier);
		bool flag4 = runtimeTier == ManualUpdateLodTier.HardSleep;
		bool flag5 = manualUpdateLodTier == ManualUpdateLodTier.HardSleep;
		if (!EffectLodDiag.Enabled || lodTarget is EffectLODTool)
		{
		}
		if (flag && EffectLodDiag.Enabled)
		{
			_ = lodTarget is EffectLODTool;
		}
		_lodSlots[index].RuntimeTier = manualUpdateLodTier;
		_lodSlots[index].IsDormant = flag3;
		if (flag4 != flag5)
		{
			if (flag5)
			{
				EnterHardSleep(lodTarget, index);
			}
			else
			{
				ExitHardSleep(lodTarget, index);
			}
		}
		if (flag2 != flag3)
		{
			if (flag3)
			{
				EnterDormant(index);
			}
			else
			{
				ExitDormant(index);
			}
		}
		_lodSlots[index].RuntimeTier = manualUpdateLodTier;
		_lodSlots[index].IsDormant = flag3;
		_lodSlots[index].Tier = num;
		_lodSlots[index].IntervalMultiplier = num2;
		_lodSlots[index].LastMetric = metric;
		_lodSlots[index].EffectiveInterval = Mathf.Max(1, baseInterval) * num2;
		if (profile.ForceUpdateOnTierUpgrade && tier >= 0 && num >= 0 && num < tier)
		{
			RequestForceUpdate(index);
		}
	}

	private ManualUpdateLodTier ResolveLodTierEnum(ManualUpdateLodProfile profile, int tier)
	{
		if (profile.Bands == null || tier < 0 || tier >= profile.Bands.Length)
		{
			return ManualUpdateLodTier.Active;
		}
		return profile.Bands[tier].Tier;
	}

	private void EnterDormant(int index)
	{
		if ((_slots[index].Flags & ManualUpdateTargetFlags.GlobalCheckTarget) != 0)
		{
			RemoveGlobalCheckTargetIndex(index);
			_slots[index].Flags &= ~ManualUpdateTargetFlags.GlobalCheckTarget;
		}
		_slots[index].ActiveQueued = false;
		_slots[index].ForceQueued = false;
		_slots[index].ForceFlag = false;
		IManualUpdate target = _slots[index].Target;
		if (target != null)
		{
			target.IsNeedUpdate = false;
		}
		_slots[index].NextCheckDirtyFrame = int.MaxValue;
	}

	private void ExitDormant(int index)
	{
		IManualUpdate target = _slots[index].Target;
		if (target != null)
		{
			_slots[index].ForceFlag = false;
			_slots[index].ForceQueued = false;
			_slots[index].ActiveQueued = false;
			if (target is IManualUpdateGlobalCheckTarget)
			{
				_slots[index].Flags |= ManualUpdateTargetFlags.GlobalCheckTarget;
				AddGlobalCheckTargetIndex(index);
			}
			target.IsNeedUpdate = true;
			EnqueueActive(index);
		}
	}

	private void EnterHardSleep(IManualUpdateLodTarget lodTarget, int index)
	{
		if (lodTarget is EffectLODTool effectLODTool)
		{
			effectLODTool.EnterBatchHardSleep();
		}
	}

	private void ExitHardSleep(IManualUpdateLodTarget lodTarget, int index)
	{
		if (lodTarget is EffectLODTool effectLODTool)
		{
			effectLODTool.ExitBatchHardSleep();
		}
	}

	private void RefreshLodDistancesIfNeeded()
	{
		if (_lastLodRefreshFrame == Time.frameCount || _spatialLodTargetCount <= 0)
		{
			return;
		}
		_lastLodRefreshFrame = Time.frameCount;
		Camera lodCamera = GetLodCamera();
		if (lodCamera == null)
		{
			return;
		}
		Vector3 position = lodCamera.transform.position;
		Vector2Int cameraTile = GetCameraTile(position);
		bool flag = _lastCameraTile.x != int.MaxValue;
		int num = (flag ? Mathf.Abs(cameraTile.x - _lastCameraTile.x) : 0);
		int num2 = (flag ? Mathf.Abs(cameraTile.y - _lastCameraTile.y) : 0);
		bool flag2 = !flag;
		bool flag3 = num > 2 || num2 > 2;
		if (flag2 | flag3)
		{
			RefreshSpatialLodDistances(position);
			_lastCameraTile = cameraTile;
			_lastLodCameraPosition = position;
			return;
		}
		if (cameraTile == _lastCameraTile)
		{
			RefreshDueSpatialLodTargets(position);
			_lastLodCameraPosition = position;
			return;
		}
		RefreshLodAnchorBuckets();
		foreach (Vector2Int affectedTile in GetAffectedTiles(cameraTile, _lastCameraTile))
		{
			if (!_lodSpatialBuckets.TryGetValue(affectedTile, out var value))
			{
				continue;
			}
			for (int i = 0; i < value.Count; i++)
			{
				int num3 = value.get_Item(i);
				if (num3 >= 0 && num3 < _count && _slots[num3].Target != null)
				{
					IManualUpdateLodTarget target = _lodSlots[num3].Target;
					ManualUpdateLodProfile profile = _lodSlots[num3].Profile;
					if (target != null && profile.LodMode != ManualUpdateLodMode.Disabled && profile.UseSpatialTileRefresh)
					{
						RefreshLodState(target, profile, num3, _slots[num3].Target.UpdateInterval);
					}
				}
			}
		}
		_lastCameraTile = cameraTile;
		_lastLodCameraPosition = position;
	}

	private void RefreshSpatialLodDistances(Vector3 cameraPos)
	{
		for (int i = 0; i < _count; i++)
		{
			if (_slots[i].Target != null)
			{
				IManualUpdateLodTarget target = _lodSlots[i].Target;
				ManualUpdateLodProfile profile = _lodSlots[i].Profile;
				if (target != null && profile.LodMode != ManualUpdateLodMode.Disabled && profile.UseSpatialTileRefresh)
				{
					RefreshLodState(target, profile, i, _slots[i].Target.UpdateInterval);
				}
			}
		}
	}

	private void RefreshDueSpatialLodTargets(Vector3 cameraPos)
	{
		int frameCount = Time.frameCount;
		for (int i = 0; i < _count; i++)
		{
			if (_slots[i].Target == null)
			{
				continue;
			}
			IManualUpdateLodTarget target = _lodSlots[i].Target;
			ManualUpdateLodProfile profile = _lodSlots[i].Profile;
			if (target == null || profile.LodMode == ManualUpdateLodMode.Disabled || !profile.UseSpatialTileRefresh)
			{
				continue;
			}
			int num = Mathf.Max(1, profile.RefreshDistanceFrameInterval);
			if (i % num == frameCount % num)
			{
				int lastRefreshFrame = _lodSlots[i].LastRefreshFrame;
				if (lastRefreshFrame < 0 || frameCount - lastRefreshFrame >= num)
				{
					UpdateSpatialBucketIfNeeded(i, target);
					RefreshLodState(target, profile, i, _slots[i].Target.UpdateInterval);
				}
			}
		}
	}

	private bool TryResolveLodMetric(IManualUpdateLodTarget lodTarget, ManualUpdateLodProfile profile, out float metric)
	{
		switch (profile.DistanceSource)
		{
		case ManualUpdateDistanceSource.EntityAoi2D:
			if (TryGetEntityMetric(lodTarget.LODEntity, use2D: true, out metric))
			{
				return true;
			}
			return TryGetCameraDistanceMetric(lodTarget, out metric);
		case ManualUpdateDistanceSource.EntityAoi3D:
			if (TryGetEntityMetric(lodTarget.LODEntity, use2D: false, out metric))
			{
				return true;
			}
			return TryGetCameraDistanceMetric(lodTarget, out metric);
		case ManualUpdateDistanceSource.CameraDistance:
			return TryGetCameraDistanceMetric(lodTarget, out metric);
		case ManualUpdateDistanceSource.CameraScreenRate:
			return TryGetCameraScreenRateMetric(lodTarget, out metric);
		default:
			metric = 0f;
			return false;
		}
	}

	private static bool TryGetEntityMetric(Entity entity, bool use2D, out float metric)
	{
		metric = ((!use2D) ? (entity?.AOIDist3D ?? (-1f)) : (entity?.AOIDist2D ?? (-1f)));
		return metric >= 0f;
	}

	private static bool TryGetLodAnchor(IManualUpdateLodTarget lodTarget, out Transform anchor)
	{
		anchor = null;
		if (!(lodTarget is Component component) || component == null)
		{
			return false;
		}
		anchor = lodTarget.LODAnchor;
		return anchor != null;
	}

	private bool TryGetCameraDistanceMetric(IManualUpdateLodTarget lodTarget, out float metric)
	{
		metric = 0f;
		if (!TryGetLodAnchor(lodTarget, out var anchor))
		{
			return false;
		}
		Camera lodCamera = GetLodCamera();
		if (lodCamera == null)
		{
			return false;
		}
		metric = Vector3.Distance(lodCamera.transform.position, anchor.position);
		return true;
	}

	private bool TryGetCameraScreenRateMetric(IManualUpdateLodTarget lodTarget, out float metric)
	{
		metric = 0f;
		if (!TryGetLodAnchor(lodTarget, out var anchor))
		{
			return false;
		}
		Camera lodCamera = GetLodCamera();
		if (lodCamera == null)
		{
			return false;
		}
		float lODScreenHalfHeight = lodTarget.LODScreenHalfHeight;
		if (lODScreenHalfHeight <= 0f)
		{
			return false;
		}
		metric = BiologyUtility.GetRateInCamera(lodCamera, anchor, lODScreenHalfHeight, lodTarget.LODScreenLodBias);
		return true;
	}

	private Camera GetLodCamera()
	{
		if (_lodCameraFrame != Time.frameCount)
		{
			_lodCameraFrame = Time.frameCount;
			_lodCamera = Camera.main;
		}
		return _lodCamera;
	}

	private Vector2Int GetCameraTile(Vector3 cameraPos)
	{
		return new Vector2Int(Mathf.FloorToInt(cameraPos.x / 80f), Mathf.FloorToInt(cameraPos.z / 80f));
	}

	private HashSet<Vector2Int> GetAffectedTiles(Vector2Int newTile, Vector2Int oldTile)
	{
		_affectedLodTiles.Clear();
		HashSet<Vector2Int> affectedLodTiles = _affectedLodTiles;
		for (int i = -15; i <= 15; i++)
		{
			for (int j = -15; j <= 15; j++)
			{
				affectedLodTiles.Add(new Vector2Int(newTile.x + i, newTile.y + j));
			}
		}
		if (oldTile.x != int.MaxValue)
		{
			for (int k = -15; k <= 15; k++)
			{
				for (int l = -15; l <= 15; l++)
				{
					affectedLodTiles.Add(new Vector2Int(oldTile.x + k, oldTile.y + l));
				}
			}
		}
		return affectedLodTiles;
	}

	private void AddToSpatialBucket(int index, Vector2Int tileKey)
	{
		if (!_lodSpatialBuckets.TryGetValue(tileKey, out var value))
		{
			value = new List<int>();
			_lodSpatialBuckets.set_Item(tileKey, value);
		}
		value.Add(index);
		_spatialLodTargetCount++;
		_lodSlots[index].SpatialTile = tileKey;
		_lodSlots[index].SpatialBucketPosition = value.Count - 1;
	}

	private void RefreshLodAnchorBuckets()
	{
		for (int i = 0; i < _count; i++)
		{
			if ((_slots[i].Flags & ManualUpdateTargetFlags.LodTarget) != 0 && (_slots[i].Flags & ManualUpdateTargetFlags.TransformDirty) != 0 && _lodSlots[i].Profile.UseSpatialTileRefresh)
			{
				UpdateSpatialBucketIfNeeded(i, _lodSlots[i].Target);
			}
		}
	}

	private void UpdateSpatialBucketIfNeeded(int index, IManualUpdateLodTarget lodTarget)
	{
		if (TryGetLodAnchor(lodTarget, out var anchor))
		{
			Vector2Int cameraTile = GetCameraTile(anchor.position);
			if (!(cameraTile == _lodSlots[index].SpatialTile))
			{
				RemoveFromSpatialBucket(index);
				AddToSpatialBucket(index, cameraTile);
			}
		}
	}

	private void RemoveFromSpatialBucket(int index)
	{
		Vector2Int spatialTile = _lodSlots[index].SpatialTile;
		if (spatialTile.x == int.MaxValue)
		{
			return;
		}
		if (_lodSpatialBuckets.TryGetValue(spatialTile, out var value))
		{
			int num = _lodSlots[index].SpatialBucketPosition;
			if (num < 0 || num >= value.Count || value.get_Item(num) != index)
			{
				num = value.IndexOf(index);
			}
			if (num >= 0)
			{
				int num2 = value.Count - 1;
				int num3 = value.get_Item(num2);
				if (num != num2)
				{
					value.set_Item(num, num3);
					if (num3 >= 0 && num3 < _count)
					{
						_lodSlots[num3].SpatialBucketPosition = num;
					}
				}
				value.RemoveAt(num2);
				_spatialLodTargetCount--;
			}
			if (value.Count == 0)
			{
				_lodSpatialBuckets.Remove(spatialTile);
			}
		}
		_lodSlots[index].SpatialTile = new Vector2Int(int.MaxValue, int.MaxValue);
		_lodSlots[index].SpatialBucketPosition = -1;
	}

	private void ReplaceSpatialBucketIndex(int sourceIndex, int targetIndex)
	{
		Vector2Int spatialTile = _lodSlots[sourceIndex].SpatialTile;
		if (spatialTile.x != int.MaxValue && _lodSpatialBuckets.TryGetValue(spatialTile, out var value))
		{
			int num = _lodSlots[sourceIndex].SpatialBucketPosition;
			if (num < 0 || num >= value.Count || value.get_Item(num) != sourceIndex)
			{
				num = value.IndexOf(sourceIndex);
			}
			if (num >= 0)
			{
				value.set_Item(num, targetIndex);
				_lodSlots[targetIndex].SpatialTile = spatialTile;
				_lodSlots[targetIndex].SpatialBucketPosition = num;
			}
		}
	}

	private static int ResolveLodTier(ManualUpdateLodProfile profile, float metric, int lockMinTier = 0)
	{
		ManualUpdateLodBand[] bands = profile.Bands;
		if (bands == null || bands.Length == 0)
		{
			return -1;
		}
		lockMinTier = Mathf.Min(lockMinTier, bands.Length - 1);
		if (profile.LodMode == ManualUpdateLodMode.ScreenRateBand)
		{
			for (int i = 0; i < bands.Length; i++)
			{
				if (metric >= bands[i].Threshold)
				{
					return Mathf.Max(lockMinTier, i);
				}
			}
			return bands.Length - 1;
		}
		for (int j = 0; j < bands.Length; j++)
		{
			if (metric <= bands[j].Threshold)
			{
				return Mathf.Max(lockMinTier, j);
			}
		}
		return bands.Length - 1;
	}

	private static int ResolveIntervalMultiplier(ManualUpdateLodProfile profile, int tier)
	{
		if (tier < 0 || profile.Bands == null || tier >= profile.Bands.Length)
		{
			return 1;
		}
		return Mathf.Max(1, profile.Bands[tier].IntervalMultiplier);
	}

	private void CopyLodCache(int sourceIndex, int targetIndex)
	{
		_lodSlots[targetIndex] = _lodSlots[sourceIndex];
	}

	private void ResetLodCacheAt(int index)
	{
		if (_lodSlots[index].RuntimeTier == ManualUpdateLodTier.HardSleep && _lodSlots[index].Target is EffectLODTool effectLODTool && effectLODTool.ManagedIndex == index)
		{
			effectLODTool.ExitBatchHardSleep();
		}
		_lodSlots[index].Reset();
	}

	private void ClearLodRuntimeCache(int index, int baseInterval)
	{
		if (_lodSlots[index].RuntimeTier == ManualUpdateLodTier.HardSleep && _lodSlots[index].Target is EffectLODTool effectLODTool)
		{
			effectLODTool.ExitBatchHardSleep();
		}
		_lodSlots[index].ClearRuntimeCache(baseInterval);
	}

	private void ResetManualUpdateLodState()
	{
		_lodCamera = null;
		_lodCameraFrame = -1;
		_lodSpatialBuckets.Clear();
		_affectedLodTiles.Clear();
		_lastCameraTile = new Vector2Int(int.MaxValue, int.MaxValue);
		_lastLodCameraPosition = Vector3.zero;
		_lastLodRefreshFrame = -1;
		_spatialLodTargetCount = 0;
	}

	private void InitializeSchedulerBuckets(int capacity)
	{
		if (_probeBuckets == null)
		{
			int capacity2 = Math.Max(2, capacity / 64);
			_probeBuckets = new List<SchedulerNode>[64];
			for (int i = 0; i < _probeBuckets.Length; i++)
			{
				_probeBuckets[i] = new List<SchedulerNode>(capacity2);
			}
		}
	}

	private void ClearSchedulerQueues()
	{
		if (_probeBuckets != null)
		{
			for (int i = 0; i < _probeBuckets.Length; i++)
			{
				_probeBuckets[i].Clear();
			}
		}
		_activeList?.Clear();
		_forceQueue?.Clear();
		_probeProcessingList?.Clear();
		_lastProbeProcessedFrame = Time.frameCount;
	}

	private bool IsSchedulerNodeValid(SchedulerNode node)
	{
		if (node.Index >= 0 && node.Index < _count && _slots[node.Index].Target != null)
		{
			return _slots[node.Index].Version == node.Version;
		}
		return false;
	}

	private void ScheduleProbe(int index, int delayFrames)
	{
		if (index >= 0 && index < _count && _slots[index].Target != null && !IsLodTargetSleeping(index))
		{
			InitializeSchedulerBuckets(_slots.Length);
			int num = Mathf.Max(1, delayFrames);
			int num2 = Time.frameCount + num;
			_slots[index].NextCheckDirtyFrame = num2;
			int num3 = num2 % 64;
			_probeBuckets[num3].Add(new SchedulerNode(index, _slots[index].Version, num2));
		}
	}

	private void ScheduleCheckDirtyProbe(int index, IManualUpdate target)
	{
		int delayFrames = ResolveEffectiveCheckDirtyInterval(target, index);
		ScheduleProbe(index, delayFrames);
	}

	private void EnqueueActive(int index)
	{
		if (index >= 0 && index < _count && _slots[index].Target != null && !_slots[index].ActiveQueued && !IsLodTargetSleeping(index))
		{
			_slots[index].ActiveQueued = true;
			if (_slots[index].NextUpdateFrame <= 0)
			{
				_slots[index].NextUpdateFrame = Time.frameCount;
			}
			_activeList.Add(new SchedulerNode(index, _slots[index].Version));
		}
	}

	private void EnqueueForce(int index)
	{
		if (index >= 0 && index < _count && _slots[index].Target != null && !_slots[index].ForceQueued && !IsLodTargetSleeping(index))
		{
			_slots[index].ForceQueued = true;
			_forceQueue.Add(new SchedulerNode(index, _slots[index].Version));
		}
	}

	private void ProcessForceQueue()
	{
		if (_forceQueue.Count <= 0)
		{
			return;
		}
		for (int i = 0; i < _forceQueue.Count; i++)
		{
			SchedulerNode node = _forceQueue.get_Item(i);
			if (IsSchedulerNodeValid(node))
			{
				int index = node.Index;
				if (IsLodTargetSleeping(index))
				{
					_slots[index].ForceQueued = false;
					_slots[index].ForceFlag = false;
				}
				else
				{
					_slots[index].ForceQueued = false;
					_slots[index].ForceFlag = true;
					EnqueueActive(index);
				}
			}
		}
		_forceQueue.Clear();
	}

	private void ProcessActiveList()
	{
		if (_activeList.Count <= 0)
		{
			return;
		}
		int num = 0;
		for (int i = 0; i < _activeList.Count; i++)
		{
			SchedulerNode schedulerNode = _activeList.get_Item(i);
			if (!IsSchedulerNodeValid(schedulerNode))
			{
				continue;
			}
			int index = schedulerNode.Index;
			if (IsLodTargetSleeping(index))
			{
				_slots[index].ActiveQueued = false;
				_slots[index].ForceFlag = false;
				continue;
			}
			IManualUpdate target = _slots[index].Target;
			bool forceFlag = _slots[index].ForceFlag;
			if (!(target.IsNeedUpdate | forceFlag) && !target.ForceUpdateEveryFrame)
			{
				_slots[index].ActiveQueued = false;
				ScheduleCheckDirtyProbe(index, target);
				continue;
			}
			if (TryDispatchManualUpdate(index, target, forceFlag))
			{
				_slots[index].ForceFlag = false;
				if (target.IsUpdateOnce)
				{
					target.IsNeedUpdate = false;
				}
			}
			if (!target.IsUpdateOnce && (target.IsNeedUpdate || target.ForceUpdateEveryFrame))
			{
				_activeList.set_Item(num++, schedulerNode);
				continue;
			}
			_slots[index].ActiveQueued = false;
			ScheduleCheckDirtyProbe(index, target);
		}
		if (num < _activeList.Count)
		{
			_activeList.RemoveRange(num, _activeList.Count - num);
		}
	}

	private void ProcessProbeBucket()
	{
		InitializeSchedulerBuckets(_slots.Length);
		int frameCount = Time.frameCount;
		int num = frameCount - _lastProbeProcessedFrame;
		if (num < 0)
		{
			_lastProbeProcessedFrame = frameCount - 1;
			num = 1;
		}
		if (num != 0)
		{
			int num2 = Mathf.Min(num, 64);
			for (int i = frameCount - num2 + 1; i <= frameCount; i++)
			{
				ProcessProbeBucket(i % 64);
			}
			_lastProbeProcessedFrame = frameCount;
		}
	}

	private void ProcessProbeBucket(int bucketIndex)
	{
		List<SchedulerNode> list = _probeBuckets[bucketIndex];
		if (list.Count <= 0)
		{
			return;
		}
		_probeProcessingList.Clear();
		_probeProcessingList.AddRange(list);
		list.Clear();
		for (int i = 0; i < _probeProcessingList.Count; i++)
		{
			SchedulerNode node = _probeProcessingList.get_Item(i);
			if (!IsSchedulerNodeValid(node))
			{
				continue;
			}
			int index = node.Index;
			if (IsLodTargetSleeping(index))
			{
				continue;
			}
			if (!string.IsNullOrEmpty(_slots[index].Target.ClassName))
			{
				_ = _slots[index].Target.ClassName;
			}
			IManualUpdate target = _slots[index].Target;
			if (node.Frame == _slots[index].NextCheckDirtyFrame)
			{
				if (_slots[index].NextCheckDirtyFrame > Time.frameCount)
				{
					ScheduleProbe(index, _slots[index].NextCheckDirtyFrame - Time.frameCount);
				}
				else if (target.IsNeedUpdate || CheckTargetDirty(target, index))
				{
					target.IsNeedUpdate = true;
					EnqueueActive(index);
				}
				else
				{
					ScheduleCheckDirtyProbe(index, target);
				}
			}
		}
		_probeProcessingList.Clear();
	}

	private bool TryDispatchManualUpdate(int index, IManualUpdate target, bool forceUpdate)
	{
		if (IsLodTargetSleeping(index))
		{
			return false;
		}
		int num = ResolveEffectiveUpdateInterval(target, index);
		if (!forceUpdate && !target.ForceUpdateEveryFrame && (num <= 0 || Time.frameCount < _slots[index].NextUpdateFrame))
		{
			return false;
		}
		target.ManualUpdate();
		_slots[index].NextUpdateFrame = Time.frameCount + Mathf.Max(1, num);
		return true;
	}

	private void RunFallbackFullScanIfNeeded()
	{
		if (!Macro._OPEN_MANUALUPDATE_FullScan || Time.frameCount % 30 != 0)
		{
			return;
		}
		for (int i = 0; i < _count; i++)
		{
			IManualUpdate target = _slots[i].Target;
			if (target != null && !_slots[i].ActiveQueued && !_slots[i].ForceQueued && target.IsNeedUpdate)
			{
				EnqueueActive(i);
			}
		}
	}

	private void ResizeManagedTargetStore(int newSize)
	{
		int num = _slots.Length;
		Array.Resize(ref _slots, newSize);
		Array.Resize(ref _lodSlots, newSize);
		Array.Resize(ref _globalCheckTargetIndices, newSize);
		for (int i = num; i < newSize; i++)
		{
			_slots[i].Reset();
			_lodSlots[i].Reset();
		}
	}

	private void ClassifyTarget(int index, IManualUpdate target)
	{
		_slots[index].Version = _nextTargetVersion++;
		if (_nextTargetVersion == int.MaxValue)
		{
			_nextTargetVersion = 1;
		}
		ManualUpdateTargetFlags manualUpdateTargetFlags = ManualUpdateTargetFlags.None;
		if (target is IManualUpdateGlobalCheckTarget)
		{
			manualUpdateTargetFlags |= ManualUpdateTargetFlags.GlobalCheckTarget;
			AddGlobalCheckTargetIndex(index);
		}
		if (target is EffectLODTool)
		{
			manualUpdateTargetFlags |= ManualUpdateTargetFlags.TransformDirty;
		}
		if (target.ClassName == "HangVertexAnimationTag")
		{
			manualUpdateTargetFlags |= ManualUpdateTargetFlags.TransformDirty;
		}
		if (target is IManualUpdateLodTarget manualUpdateLodTarget)
		{
			ManualUpdateLodProfile profile = ManualUpdateLodPresets.Resolve(manualUpdateLodTarget.LODPreset);
			if (profile.LodMode != ManualUpdateLodMode.Disabled && profile.Bands != null && profile.Bands.Length != 0)
			{
				manualUpdateTargetFlags |= ManualUpdateTargetFlags.LodTarget;
				_lodSlots[index].Target = manualUpdateLodTarget;
				_lodSlots[index].Profile = profile;
				if (profile.UseSpatialTileRefresh && TryGetLodAnchor(manualUpdateLodTarget, out var anchor))
				{
					Vector2Int cameraTile = GetCameraTile(anchor.position);
					AddToSpatialBucket(index, cameraTile);
				}
			}
		}
		_slots[index].Flags = manualUpdateTargetFlags;
	}

	private void ClearTargetClassification(int index)
	{
		ManualUpdateTargetFlags flags = _slots[index].Flags;
		if ((flags & ManualUpdateTargetFlags.GlobalCheckTarget) != 0)
		{
			RemoveGlobalCheckTargetIndex(index);
		}
		if ((flags & ManualUpdateTargetFlags.LodTarget) != 0)
		{
			RemoveFromSpatialBucket(index);
		}
		_slots[index].Flags = ManualUpdateTargetFlags.None;
		_lodSlots[index].Target = null;
		_lodSlots[index].Profile = ManualUpdateLodProfile.Disabled;
		_slots[index].Version = 0;
	}

	private void ResetTargetClassificationAt(int index)
	{
		_slots[index].Version = 0;
		_slots[index].Flags = ManualUpdateTargetFlags.None;
		_lodSlots[index].Target = null;
		_lodSlots[index].Profile = ManualUpdateLodProfile.Disabled;
		if (_slots != null && index >= 0 && index < _slots.Length)
		{
			_slots[index].GlobalCheckPosition = -1;
		}
	}

	private void AddGlobalCheckTargetIndex(int index)
	{
		if (_slots[index].GlobalCheckPosition < 0)
		{
			_slots[index].GlobalCheckPosition = _globalCheckTargetCount;
			_globalCheckTargetIndices[_globalCheckTargetCount] = index;
			_globalCheckTargetCount++;
		}
	}

	private void RemoveGlobalCheckTargetIndex(int index)
	{
		int globalCheckPosition = _slots[index].GlobalCheckPosition;
		if (globalCheckPosition >= 0)
		{
			_globalCheckTargetCount--;
			if (globalCheckPosition < _globalCheckTargetCount)
			{
				int num = _globalCheckTargetIndices[_globalCheckTargetCount];
				_globalCheckTargetIndices[globalCheckPosition] = num;
				_slots[num].GlobalCheckPosition = globalCheckPosition;
			}
			_globalCheckTargetIndices[_globalCheckTargetCount] = 0;
			_slots[index].GlobalCheckPosition = -1;
		}
	}

	private void MoveGlobalCheckTargetIndex(int sourceIndex, int targetIndex)
	{
		int globalCheckPosition = _slots[sourceIndex].GlobalCheckPosition;
		if (globalCheckPosition < 0)
		{
			_slots[targetIndex].GlobalCheckPosition = -1;
			return;
		}
		_globalCheckTargetIndices[globalCheckPosition] = targetIndex;
		_slots[targetIndex].GlobalCheckPosition = globalCheckPosition;
		_slots[sourceIndex].GlobalCheckPosition = -1;
	}

	private void MarkGlobalCheckTargetsDirty()
	{
		for (int i = 0; i < _globalCheckTargetCount; i++)
		{
			int num = _globalCheckTargetIndices[i];
			if (num >= 0 && num < _count)
			{
				IManualUpdate target = _slots[num].Target;
				if (target != null && !IsLodTargetSleeping(num))
				{
					target.IsNeedUpdate = true;
					EnqueueActive(num);
				}
			}
		}
	}

	public void AddLastFallbackDirtyTopTypes(ref Utf16ValueStringBuilder sb)
	{
	}
}
