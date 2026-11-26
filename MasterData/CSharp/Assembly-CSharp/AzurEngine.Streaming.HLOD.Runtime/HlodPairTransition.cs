using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;
using Unity.Collections;
using Unity.Mathematics;

namespace AzurEngine.Streaming.HLOD.Runtime;

internal sealed class HlodPairTransition : IDisposable
{
	private readonly HlodPairDescriptor _descriptor;

	private readonly IHlodAssets _assets;

	private NativeHashMap<HlodTileCoord, HlodPairEntry> _states;

	private NativeHashMap<HlodTileCoord, HlodPairEntry> _pendingEvictions;

	private NativeHashMap<HlodTileCoord, byte> _desired;

	private NativeList<HlodTileCoord> _pendingRemove;

	private NativeList<HlodTileCoord> _pendingUpdateKeys;

	private NativeList<HlodPairEntry> _pendingUpdateValues;

	private NativeList<HlodTileCoord> _keyScratch;

	public HlodPairDescriptor Descriptor => _descriptor;

	public int PendingEvictionCount
	{
		get
		{
			if (!_pendingEvictions.IsCreated)
			{
				return 0;
			}
			return _pendingEvictions.Count;
		}
	}

	public HlodPairTransition(HlodPairDescriptor descriptor, IHlodAssets assets)
	{
		_descriptor = descriptor;
		_assets = assets;
		int initialCapacity = ((descriptor.Id == HlodPairId.Hlod0Hlod1) ? 128 : 64);
		int initialCapacity2 = ((descriptor.Id == HlodPairId.Hlod0Hlod1) ? 64 : 32);
		_states = new NativeHashMap<HlodTileCoord, HlodPairEntry>(initialCapacity, Allocator.Persistent);
		_pendingEvictions = new NativeHashMap<HlodTileCoord, HlodPairEntry>(initialCapacity2, Allocator.Persistent);
		_desired = new NativeHashMap<HlodTileCoord, byte>(initialCapacity, Allocator.Persistent);
		_pendingRemove = new NativeList<HlodTileCoord>(initialCapacity2, Allocator.Persistent);
		_pendingUpdateKeys = new NativeList<HlodTileCoord>(initialCapacity2, Allocator.Persistent);
		_pendingUpdateValues = new NativeList<HlodPairEntry>(initialCapacity2, Allocator.Persistent);
		_keyScratch = new NativeList<HlodTileCoord>(initialCapacity, Allocator.Persistent);
	}

	public void ClearDesired()
	{
		_desired.Clear();
	}

	public void SetDesired(HlodTileCoord tile, HlodPairDesired role, bool overwrite)
	{
		if (overwrite || !_desired.ContainsKey(tile))
		{
			_desired.set_Item(tile, (byte)role);
		}
	}

	public bool HasDesired(HlodTileCoord tile)
	{
		return _desired.ContainsKey(tile);
	}

	public bool TryGetDesired(HlodTileCoord tile, out HlodPairDesired role)
	{
		bool result = _desired.TryGetValue(tile, out var item);
		role = (HlodPairDesired)item;
		return result;
	}

	public void FillStateTiles(HlodPairState state, NativeList<HlodTileCoord> output)
	{
		output.Clear();
		foreach (KVPair<HlodTileCoord, HlodPairEntry> state2 in _states)
		{
			if (state2.Value.state == state)
			{
				output.Add(state2.Key);
			}
		}
	}

	public bool IsCoarseOwner(HlodTileCoord tile)
	{
		if (_states.TryGetValue(tile, out var item))
		{
			if (item.state != HlodPairState.CoarseActive)
			{
				return item.state == HlodPairState.CoarseToFineWaiting;
			}
			return true;
		}
		return false;
	}

	public bool TryGetCoarseActiveAsset(HlodTileCoord tile, out int assetId)
	{
		assetId = -1;
		if (!_states.TryGetValue(tile, out var item) || item.state != HlodPairState.CoarseActive)
		{
			return false;
		}
		assetId = item.coarseAssetId;
		return assetId >= 0;
	}

	public void InjectCoarseActive(HlodTileCoord tile, int assetId, bool failed)
	{
		_states.set_Item(tile, new HlodPairEntry
		{
			state = HlodPairState.CoarseActive,
			coarseAssetId = assetId,
			fineAssetIds = new int4(-1),
			coarseFailed = failed
		});
	}

	public void Migrate(HlodHierarchy hierarchy)
	{
		ClearPendingChanges();
		FillKeys(_desired);
		for (int i = 0; i < _keyScratch.Length; i++)
		{
			HlodTileCoord value = _keyScratch.get_Item(i);
			HlodPairDesired hlodPairDesired = (HlodPairDesired)_desired.get_Item(value);
			HlodPairState hlodPairState = HlodPairState.None;
			HlodPairEntry entry = default;
			if (_states.TryGetValue(value, out var item))
			{
				entry = item;
				hlodPairState = item.state;
			}
			switch (hlodPairState)
			{
			case HlodPairState.None:
			{
				if (hlodPairDesired != HlodPairDesired.Coarse)
				{
					break;
				}
				int assetId;
				if (_pendingEvictions.TryGetValue(value, out var item2))
				{
					_pendingEvictions.Remove(value);
					if (item2.state == HlodPairState.CoarseToFineWaiting)
					{
						ReleaseFineRequests(item2);
						item2.state = HlodPairState.CoarseActive;
						item2.fineAssetIds = new int4(-1);
						item2.fineRequiredMask = 0;
						item2.fineFailedMask = 0;
					}
					hierarchy.ReleaseFinerDescendants(_descriptor.Id, value);
					_assets.SetVisible(item2.coarseAssetId, !item2.coarseFailed);
					QueueUpdate(value, item2);
				}
				else if (_assets.TryResolve(value, out assetId) && !hierarchy.IsAncestorOwner(_descriptor.Id, value))
				{
					bool flag = hierarchy.TryGetAllFineActive(_descriptor.Id, value, out var fineAssetIds, out var fineRequiredMask);
					int4 assetIds = new int4(-1);
					assetIds.x = assetId;
					_assets.RequestHidden(assetIds, 1);
					QueueUpdate(value, new HlodPairEntry
					{
						state = ((!flag) ? HlodPairState.CoarseLoading : HlodPairState.FineToCoarseWaiting),
						coarseAssetId = assetId,
						fineAssetIds = (flag ? fineAssetIds : new int4(-1)),
						fineRequiredMask = (byte)(flag ? fineRequiredMask : 0)
					});
				}
				break;
			}
			case HlodPairState.CoarseLoading:
			case HlodPairState.FineToCoarseWaiting:
				if (hlodPairDesired == HlodPairDesired.Fine)
				{
					_assets.Release(entry.coarseAssetId);
					_pendingRemove.Add(in value);
				}
				break;
			case HlodPairState.CoarseActive:
				if (hlodPairDesired == HlodPairDesired.Fine)
				{
					int4 int5 = ResolveFineAssets(value, out var requestedMask);
					_assets.RequestHidden(int5, requestedMask);
					entry.state = HlodPairState.CoarseToFineWaiting;
					entry.fineAssetIds = int5;
					entry.fineRequiredMask = requestedMask;
					entry.fineFailedMask = 0;
					QueueUpdate(value, entry);
				}
				break;
			case HlodPairState.CoarseToFineWaiting:
				if (hlodPairDesired == HlodPairDesired.Coarse)
				{
					ReleaseFineRequests(entry);
					entry.state = HlodPairState.CoarseActive;
					entry.fineAssetIds = new int4(-1);
					entry.fineRequiredMask = 0;
					entry.fineFailedMask = 0;
					QueueUpdate(value, entry);
				}
				break;
			}
		}
		FillKeys(_states);
		for (int j = 0; j < _keyScratch.Length; j++)
		{
			HlodTileCoord value2 = _keyScratch.get_Item(j);
			if (_desired.ContainsKey(value2))
			{
				continue;
			}
			HlodPairEntry value3 = _states.get_Item(value2);
			switch (value3.state)
			{
			case HlodPairState.CoarseLoading:
			case HlodPairState.FineToCoarseWaiting:
				_assets.Release(value3.coarseAssetId);
				break;
			case HlodPairState.CoarseActive:
			case HlodPairState.CoarseToFineWaiting:
			{
				if (hierarchy.HasFinerDesired(_descriptor.Id, value2))
				{
					_assets.SetVisible(value3.coarseAssetId, visible: false);
				}
				if (_pendingEvictions.TryGetValue(value2, out var item3))
				{
					ReleasePendingEntry(item3);
				}
				_pendingEvictions.set_Item(value2, value3);
				break;
			}
			}
			_pendingRemove.Add(in value2);
		}
		ApplyPendingChanges();
	}

	public bool Tick(HlodHierarchy hierarchy, bool waitForLoaded)
	{
		bool result = false;
		ClearPendingChanges();
		FillKeys(_states);
		for (int i = 0; i < _keyScratch.Length; i++)
		{
			HlodTileCoord value = _keyScratch.get_Item(i);
			HlodPairEntry entry = _states.get_Item(value);
			bool flag = MarkCoarseRequestFailed(value, ref entry);
			switch (entry.state)
			{
			case HlodPairState.CoarseLoading:
			case HlodPairState.FineToCoarseWaiting:
			{
				byte b = ((_assets.GetStatus(entry.coarseAssetId) == HlodAssetStatus.Ready) ? ((byte)1) : ((byte)0));
				byte failedMask = (byte)(entry.coarseFailed ? 1 : 0);
				if (HlodTransitionRules.IsTargetGroupTerminal(1, b, failedMask, waitForLoaded))
				{
					byte candidateMask2 = (byte)((!waitForLoaded) ? 1 : b);
					bool visible = HlodTransitionRules.GetVisibleTargetMask(1, candidateMask2, failedMask) != 0;
					hierarchy.ReleaseFinerDescendants(_descriptor.Id, value);
					_assets.SetVisible(entry.coarseAssetId, visible);
					entry.state = HlodPairState.CoarseActive;
					entry.fineAssetIds = new int4(-1);
					entry.fineRequiredMask = 0;
					entry.fineFailedMask = 0;
					QueueUpdate(value, entry);
				}
				else if (flag)
				{
					QueueUpdate(value, entry);
				}
				break;
			}
			case HlodPairState.CoarseActive:
				if (flag)
				{
					QueueUpdate(value, entry);
				}
				break;
			case HlodPairState.CoarseToFineWaiting:
			{
				hierarchy.GetFineTerminalMasks(_descriptor.Id, value, entry, out var readyMask, out var droppedMask);
				if (droppedMask != 0)
				{
					entry.fineFailedMask |= droppedMask;
					flag = true;
					MJLog.LogError("[HlodRuntime] HLOD{0} resource load failed; failed fine targets remain empty after handoff. coarse=({1},{2}) failedMask={3} paths=({4},{5},{6},{7})", (int)_descriptor.FineLevel, value.Xz.x, value.Xz.y, entry.fineFailedMask, entry.fineAssetIds.x, entry.fineAssetIds.y, entry.fineAssetIds.z, entry.fineAssetIds.w);
				}
				if (!HlodTransitionRules.IsTargetGroupTerminal(entry.fineRequiredMask, readyMask, entry.fineFailedMask, waitForLoaded))
				{
					if (flag)
					{
						QueueUpdate(value, entry);
					}
					break;
				}
				byte candidateMask = (waitForLoaded ? readyMask : entry.fineRequiredMask);
				byte visibleTargetMask = HlodTransitionRules.GetVisibleTargetMask(entry.fineRequiredMask, candidateMask, entry.fineFailedMask);
				_assets.SetVisible(entry.coarseAssetId, visible: false);
				_assets.Release(entry.coarseAssetId);
				hierarchy.CommitCoarseToFine(_descriptor.Id, value, entry, visibleTargetMask, waitForLoaded);
				result = true;
				_pendingRemove.Add(in value);
				break;
			}
			}
		}
		ApplyPendingChanges();
		TickPendingEvictions(hierarchy);
		return result;
	}

	public bool ReleaseOwnedTile(HlodTileCoord tile)
	{
		if (_states.TryGetValue(tile, out var item))
		{
			ReleaseActiveEntry(item);
			_states.Remove(tile);
			return true;
		}
		if (_pendingEvictions.TryGetValue(tile, out var item2))
		{
			ReleasePendingEntry(item2);
			_pendingEvictions.Remove(tile);
			return true;
		}
		return false;
	}

	public void FillVisibleAssetIds(List<int> output)
	{
		FillKeys(_states);
		for (int i = 0; i < _keyScratch.Length; i++)
		{
			HlodPairEntry hlodPairEntry = _states.get_Item(_keyScratch.get_Item(i));
			if (hlodPairEntry.state == HlodPairState.CoarseActive || hlodPairEntry.state == HlodPairState.CoarseToFineWaiting)
			{
				output.Add(hlodPairEntry.coarseAssetId);
			}
		}
		FillKeys(_pendingEvictions);
		for (int j = 0; j < _keyScratch.Length; j++)
		{
			output.Add(_pendingEvictions.get_Item(_keyScratch.get_Item(j)).coarseAssetId);
		}
	}

	public void ReleaseAll()
	{
		FillKeys(_states);
		for (int i = 0; i < _keyScratch.Length; i++)
		{
			ReleaseActiveEntry(_states.get_Item(_keyScratch.get_Item(i)));
		}
		_states.Clear();
		FillKeys(_pendingEvictions);
		for (int j = 0; j < _keyScratch.Length; j++)
		{
			ReleasePendingEntry(_pendingEvictions.get_Item(_keyScratch.get_Item(j)));
		}
		_pendingEvictions.Clear();
	}

	private int4 ResolveFineAssets(HlodTileCoord coarseTile, out byte requestedMask)
	{
		int4 result = new int4(-1);
		requestedMask = 0;
		for (int i = 0; i < 4; i++)
		{
			HlodTileCoord fineTile = HlodRuntimeLayout.GetFineTile(coarseTile, i);
			if (_assets.TryResolve(fineTile, out var assetId))
			{
				result.set_Item(i, assetId);
				requestedMask |= (byte)(1 << i);
			}
		}
		return result;
	}

	private bool MarkCoarseRequestFailed(HlodTileCoord tile, ref HlodPairEntry entry)
	{
		if (entry.coarseFailed || _assets.GetStatus(entry.coarseAssetId) != HlodAssetStatus.Failed)
		{
			return false;
		}
		entry.coarseFailed = true;
		MJLog.LogError("[HlodRuntime] HLOD{0} resource load failed; coarse target remains empty. coarse=({1},{2}) path={3}", (int)_descriptor.CoarseLevel, tile.Xz.x, tile.Xz.y, entry.coarseAssetId);
		return true;
	}

	private void TickPendingEvictions(HlodHierarchy hierarchy)
	{
		if (_pendingEvictions.Count == 0)
		{
			return;
		}
		FillKeys(_pendingEvictions);
		for (int i = 0; i < _keyScratch.Length; i++)
		{
			HlodTileCoord hlodTileCoord = _keyScratch.get_Item(i);
			if (hierarchy.IsPairEvictionTargetReady(_descriptor.Id, hlodTileCoord))
			{
				ReleasePendingEntry(_pendingEvictions.get_Item(hlodTileCoord));
				_pendingEvictions.Remove(hlodTileCoord);
			}
		}
	}

	private void ReleaseActiveEntry(HlodPairEntry entry)
	{
		switch (entry.state)
		{
		case HlodPairState.CoarseLoading:
		case HlodPairState.FineToCoarseWaiting:
			_assets.Release(entry.coarseAssetId);
			break;
		case HlodPairState.CoarseActive:
			_assets.SetVisible(entry.coarseAssetId, visible: false);
			_assets.Release(entry.coarseAssetId);
			break;
		case HlodPairState.CoarseToFineWaiting:
			_assets.SetVisible(entry.coarseAssetId, visible: false);
			_assets.Release(entry.coarseAssetId);
			ReleaseFineRequests(entry);
			break;
		}
	}

	private void ReleasePendingEntry(HlodPairEntry entry)
	{
		_assets.SetVisible(entry.coarseAssetId, visible: false);
		_assets.Release(entry.coarseAssetId);
		if (entry.state == HlodPairState.CoarseToFineWaiting)
		{
			ReleaseFineRequests(entry);
		}
	}

	private void ReleaseFineRequests(HlodPairEntry entry)
	{
		for (int i = 0; i < 4; i++)
		{
			byte b = (byte)(1 << i);
			if ((entry.fineRequiredMask & b) != 0)
			{
				int num = entry.fineAssetIds.get_Item(i);
				if (num >= 0)
				{
					_assets.Release(num);
				}
			}
		}
	}

	private void ClearPendingChanges()
	{
		_pendingRemove.Clear();
		_pendingUpdateKeys.Clear();
		_pendingUpdateValues.Clear();
	}

	private void FillKeys<TValue>(NativeHashMap<HlodTileCoord, TValue> source) where TValue : unmanaged
	{
		_keyScratch.Clear();
		foreach (KVPair<HlodTileCoord, TValue> item in source)
		{
			_keyScratch.Add(item.Key);
		}
	}

	private void QueueUpdate(HlodTileCoord tile, HlodPairEntry entry)
	{
		_pendingUpdateKeys.Add(in tile);
		_pendingUpdateValues.Add(in entry);
	}

	private void ApplyPendingChanges()
	{
		for (int i = 0; i < _pendingRemove.Length; i++)
		{
			_states.Remove(_pendingRemove.get_Item(i));
		}
		for (int j = 0; j < _pendingUpdateKeys.Length; j++)
		{
			_states.set_Item(_pendingUpdateKeys.get_Item(j), _pendingUpdateValues.get_Item(j));
		}
		ClearPendingChanges();
	}

	public void Dispose()
	{
		ReleaseAll();
		if (_states.IsCreated)
		{
			_states.Dispose();
		}
		if (_pendingEvictions.IsCreated)
		{
			_pendingEvictions.Dispose();
		}
		if (_desired.IsCreated)
		{
			_desired.Dispose();
		}
		if (_pendingRemove.IsCreated)
		{
			_pendingRemove.Dispose();
		}
		if (_pendingUpdateKeys.IsCreated)
		{
			_pendingUpdateKeys.Dispose();
		}
		if (_pendingUpdateValues.IsCreated)
		{
			_pendingUpdateValues.Dispose();
		}
		if (_keyScratch.IsCreated)
		{
			_keyScratch.Dispose();
		}
	}
}
