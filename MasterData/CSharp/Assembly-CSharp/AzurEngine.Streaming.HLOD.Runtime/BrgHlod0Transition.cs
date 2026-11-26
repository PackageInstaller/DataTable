using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;
using Unity.Collections;
using Unity.Mathematics;

namespace AzurEngine.Streaming.HLOD.Runtime;

internal sealed class BrgHlod0Transition : IDisposable
{
	private readonly HlodRuntimeLayout _layout;

	private readonly IHlodAssets _assets;

	private readonly IBrgTileReadiness _brgReadiness;

	private NativeHashMap<BrgTileCoord, BrgHlod0Entry> _states;

	private NativeHashMap<BrgTileCoord, BrgHlod0Entry> _pendingEvictions;

	private NativeHashMap<BrgTileCoord, byte> _desired;

	private NativeList<BrgTileCoord> _pendingRemove;

	private NativeList<BrgTileCoord> _pendingUpdateKeys;

	private NativeList<BrgHlod0Entry> _pendingUpdateValues;

	private NativeList<BrgTileCoord> _keyScratch;

	private NativeParallelHashSet<int2> _suppressedBrgTiles;

	private NativeParallelHashSet<int2> _forceVisibleBrgTiles;

	public NativeParallelHashSet<int2> SuppressedBrgTiles => _suppressedBrgTiles;

	public NativeParallelHashSet<int2> ForceVisibleBrgTiles => _forceVisibleBrgTiles;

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

	public BrgHlod0Transition(HlodRuntimeLayout layout, IHlodAssets assets, IBrgTileReadiness brgReadiness)
	{
		_layout = layout;
		_assets = assets;
		_brgReadiness = brgReadiness;
		_states = new NativeHashMap<BrgTileCoord, BrgHlod0Entry>(32, Allocator.Persistent);
		_pendingEvictions = new NativeHashMap<BrgTileCoord, BrgHlod0Entry>(64, Allocator.Persistent);
		_desired = new NativeHashMap<BrgTileCoord, byte>(128, Allocator.Persistent);
		_pendingRemove = new NativeList<BrgTileCoord>(64, Allocator.Persistent);
		_pendingUpdateKeys = new NativeList<BrgTileCoord>(64, Allocator.Persistent);
		_pendingUpdateValues = new NativeList<BrgHlod0Entry>(64, Allocator.Persistent);
		_keyScratch = new NativeList<BrgTileCoord>(128, Allocator.Persistent);
		_suppressedBrgTiles = new NativeParallelHashSet<int2>(32, Allocator.Persistent);
		_forceVisibleBrgTiles = new NativeParallelHashSet<int2>(32, Allocator.Persistent);
	}

	public void ClearDesired()
	{
		_desired.Clear();
	}

	public void SetDesired(BrgTileCoord tile, BrgTileDesired role, bool overwrite)
	{
		if (overwrite || !_desired.ContainsKey(tile))
		{
			_desired.set_Item(tile, (byte)role);
		}
	}

	public bool HasDesired(BrgTileCoord tile)
	{
		return _desired.ContainsKey(tile);
	}

	public bool TryGetDesired(BrgTileCoord tile, out BrgTileDesired role)
	{
		bool result = _desired.TryGetValue(tile, out var item);
		role = (BrgTileDesired)item;
		return result;
	}

	public void Migrate(HlodHierarchy hierarchy)
	{
		ClearPendingChanges();
		FillKeys(_desired);
		for (int i = 0; i < _keyScratch.Length; i++)
		{
			BrgTileCoord value = _keyScratch.get_Item(i);
			BrgTileDesired brgTileDesired = (BrgTileDesired)_desired.get_Item(value);
			BrgHlod0State brgHlod0State = BrgHlod0State.None;
			BrgHlod0Entry entry = default;
			if (_states.TryGetValue(value, out var item))
			{
				entry = item;
				brgHlod0State = item.state;
			}
			switch (brgHlod0State)
			{
			case BrgHlod0State.None:
			{
				if (_pendingEvictions.TryGetValue(value, out var item2))
				{
					_pendingEvictions.Remove(value);
					if (hierarchy.IsBrgCoveredByCoarser(value))
					{
						ReleaseGroup(item2, hideFirst: true);
						RemoveJobOverrides(value);
					}
					else
					{
						item2.state = ((brgTileDesired == BrgTileDesired.Brg) ? BrgHlod0State.Hlod0ToBrgWaiting : BrgHlod0State.Hlod0Active);
						QueueUpdate(value, item2);
					}
				}
				else if (brgTileDesired == BrgTileDesired.Hlod0 && !hierarchy.IsBrgCoveredByCoarser(value))
				{
					BrgHlod0Entry entry2 = ResolveAndRequest(value);
					_forceVisibleBrgTiles.Add(value.Xz);
					QueueUpdate(value, entry2);
				}
				break;
			}
			case BrgHlod0State.BrgToHlod0Waiting:
				if (brgTileDesired == BrgTileDesired.Brg)
				{
					ReleaseGroup(entry, hideFirst: false);
					RemoveJobOverrides(value);
					_pendingRemove.Add(in value);
				}
				else if (hierarchy.IsBrgCoveredByCoarser(value))
				{
					RemoveJobOverrides(value);
				}
				else
				{
					_suppressedBrgTiles.Remove(value.Xz);
					_forceVisibleBrgTiles.Add(value.Xz);
				}
				break;
			case BrgHlod0State.Hlod0Active:
				if (brgTileDesired == BrgTileDesired.Brg)
				{
					entry.state = BrgHlod0State.Hlod0ToBrgWaiting;
					QueueUpdate(value, entry);
				}
				break;
			case BrgHlod0State.Hlod0ToBrgWaiting:
				if (brgTileDesired == BrgTileDesired.Hlod0)
				{
					entry.state = BrgHlod0State.Hlod0Active;
					QueueUpdate(value, entry);
				}
				break;
			}
		}
		FillKeys(_states);
		for (int j = 0; j < _keyScratch.Length; j++)
		{
			BrgTileCoord value2 = _keyScratch.get_Item(j);
			if (_desired.ContainsKey(value2))
			{
				continue;
			}
			BrgHlod0Entry brgHlod0Entry = _states.get_Item(value2);
			switch (brgHlod0Entry.state)
			{
			case BrgHlod0State.BrgToHlod0Waiting:
				ReleaseGroup(brgHlod0Entry, hideFirst: false);
				RemoveJobOverrides(value2);
				break;
			case BrgHlod0State.Hlod0Active:
			case BrgHlod0State.Hlod0ToBrgWaiting:
			{
				if (_pendingEvictions.TryGetValue(value2, out var item3))
				{
					ReleaseGroup(item3, hideFirst: true);
					_suppressedBrgTiles.Remove(value2.Xz);
				}
				_pendingEvictions.set_Item(value2, brgHlod0Entry);
				break;
			}
			}
			_pendingRemove.Add(in value2);
		}
		ApplyPendingChanges();
	}

	public void TickTransitions(HlodHierarchy hierarchy, bool waitForLoaded)
	{
		ClearPendingChanges();
		FillKeys(_states);
		for (int i = 0; i < _keyScratch.Length; i++)
		{
			BrgTileCoord value = _keyScratch.get_Item(i);
			BrgHlod0Entry entry = _states.get_Item(value);
			byte droppedMask = GetDroppedMask(entry);
			bool flag = droppedMask != 0;
			if (flag)
			{
				MarkRequestsFailed(value, ref entry, droppedMask);
			}
			switch (entry.state)
			{
			case BrgHlod0State.BrgToHlod0Waiting:
			{
				byte readyMask = GetReadyMask(entry);
				if (HlodTransitionRules.CanSwitchBrgToHlod0(entry.requiredMask, entry.requestedMask, readyMask, entry.failedMask, waitForLoaded))
				{
					if (hierarchy.IsBrgCoveredByCoarser(value))
					{
						_forceVisibleBrgTiles.Remove(value.Xz);
						if (flag)
						{
							QueueUpdate(value, entry);
						}
					}
					else
					{
						byte candidateMask = (waitForLoaded ? readyMask : entry.requestedMask);
						byte visibleTargetMask = HlodTransitionRules.GetVisibleTargetMask(entry.requiredMask, candidateMask, entry.failedMask);
						SetGroupVisible(entry, visibleTargetMask, visible: true);
						_forceVisibleBrgTiles.Remove(value.Xz);
						_suppressedBrgTiles.Add(value.Xz);
						entry.state = BrgHlod0State.Hlod0Active;
						QueueUpdate(value, entry);
					}
				}
				else if (flag)
				{
					QueueUpdate(value, entry);
				}
				break;
			}
			case BrgHlod0State.Hlod0Active:
				if (flag)
				{
					QueueUpdate(value, entry);
				}
				break;
			case BrgHlod0State.Hlod0ToBrgWaiting:
				if (!waitForLoaded || _brgReadiness.GetReadiness(value) == BrgTileReadiness.Ready)
				{
					ReleaseGroup(entry, hideFirst: true);
					RemoveJobOverrides(value);
					_pendingRemove.Add(in value);
				}
				else if (flag)
				{
					QueueUpdate(value, entry);
				}
				break;
			}
		}
		ApplyPendingChanges();
	}

	public void TickPendingEvictions(HlodHierarchy hierarchy)
	{
		if (_pendingEvictions.Count == 0)
		{
			return;
		}
		FillKeys(_pendingEvictions);
		for (int i = 0; i < _keyScratch.Length; i++)
		{
			BrgTileCoord brgTileCoord = _keyScratch.get_Item(i);
			BrgHlod0Entry entry = _pendingEvictions.get_Item(brgTileCoord);
			byte droppedMask = GetDroppedMask(entry);
			if (droppedMask != 0)
			{
				MarkRequestsFailed(brgTileCoord, ref entry, droppedMask);
				_pendingEvictions.set_Item(brgTileCoord, entry);
			}
			if (hierarchy.IsBrgHlod0EvictionTargetReady(brgTileCoord))
			{
				ReleaseGroup(entry, hideFirst: true);
				RemoveJobOverrides(brgTileCoord);
				_pendingEvictions.Remove(brgTileCoord);
			}
		}
	}

	public bool TryGetActiveHlod0(HlodTileCoord hlod0Tile, out int assetId)
	{
		assetId = -1;
		BrgTileCoord key = _layout.Hlod0ToBrg(hlod0Tile);
		if (!_states.TryGetValue(key, out var item) || item.state != BrgHlod0State.Hlod0Active)
		{
			return false;
		}
		int hlod0ChildIndex = _layout.GetHlod0ChildIndex(key.Xz, hlod0Tile.Xz);
		if (hlod0ChildIndex < 0)
		{
			return false;
		}
		byte b = (byte)(1 << hlod0ChildIndex);
		if ((item.requiredMask & b) == 0 || (item.requestedMask & b) == 0)
		{
			return false;
		}
		assetId = item.assetIds.get_Item(hlod0ChildIndex);
		return assetId >= 0;
	}

	public bool IsVisuallyReady(BrgTileCoord tile)
	{
		if (_states.TryGetValue(tile, out var item))
		{
			if (item.state == BrgHlod0State.Hlod0Active || item.state == BrgHlod0State.Hlod0ToBrgWaiting)
			{
				return true;
			}
			if (_forceVisibleBrgTiles.Contains(tile.Xz))
			{
				return _brgReadiness.GetReadiness(tile) == BrgTileReadiness.Ready;
			}
			return false;
		}
		if (_pendingEvictions.ContainsKey(tile))
		{
			return true;
		}
		bool num = _desired.TryGetValue(tile, out var item2) && item2 == 1;
		bool flag = _forceVisibleBrgTiles.Contains(tile.Xz);
		if (num | flag)
		{
			return _brgReadiness.GetReadiness(tile) == BrgTileReadiness.Ready;
		}
		return false;
	}

	public void InjectAfterHlod1Descent(HlodTileCoord hlod1Tile, int4 fineAssetIds, byte fineFailedMask, bool waitForLoaded)
	{
		int footprintCountUnderHlod = GetFootprintCountUnderHlod1();
		for (int i = 0; i < footprintCountUnderHlod; i++)
		{
			BrgTileCoord footprintUnderHlod = GetFootprintUnderHlod1(hlod1Tile, i);
			if (_states.TryGetValue(footprintUnderHlod, out var item))
			{
				ReleaseGroup(item, item.state != BrgHlod0State.BrgToHlod0Waiting);
			}
			BrgHlod0Entry brgHlod0Entry = BuildEntryFromFineAssets(hlod1Tile, footprintUnderHlod, fineAssetIds, fineFailedMask);
			if (brgHlod0Entry.requiredMask == 0)
			{
				_states.Remove(footprintUnderHlod);
				RemoveJobOverrides(footprintUnderHlod);
				continue;
			}
			brgHlod0Entry.state = BrgHlod0State.Hlod0Active;
			byte readyMask = GetReadyMask(brgHlod0Entry);
			byte candidateMask = (waitForLoaded ? readyMask : brgHlod0Entry.requestedMask);
			byte visibleTargetMask = HlodTransitionRules.GetVisibleTargetMask(brgHlod0Entry.requiredMask, candidateMask, brgHlod0Entry.failedMask);
			SetGroupVisible(brgHlod0Entry, visibleTargetMask, visible: true);
			_forceVisibleBrgTiles.Remove(footprintUnderHlod.Xz);
			_suppressedBrgTiles.Add(footprintUnderHlod.Xz);
			_states.set_Item(footprintUnderHlod, brgHlod0Entry);
		}
	}

	public int GetFootprintCountUnderHlod1()
	{
		if (!_layout.isMobile)
		{
			return 1;
		}
		return 4;
	}

	public BrgTileCoord GetFootprintUnderHlod1(HlodTileCoord hlod1Tile, int footprintIndex)
	{
		if (!_layout.isMobile)
		{
			return new BrgTileCoord(hlod1Tile.Xz);
		}
		HlodTileCoord fineTile = HlodRuntimeLayout.GetFineTile(hlod1Tile, footprintIndex);
		return _layout.Hlod0ToBrg(fineTile);
	}

	public void ReleaseDescendant(BrgTileCoord tile)
	{
		BrgHlod0Entry item2;
		if (_states.TryGetValue(tile, out var item))
		{
			ReleaseGroup(item, item.state != BrgHlod0State.BrgToHlod0Waiting);
			_states.Remove(tile);
			RemoveJobOverrides(tile);
		}
		else if (_pendingEvictions.TryGetValue(tile, out item2))
		{
			ReleaseGroup(item2, hideFirst: true);
			_pendingEvictions.Remove(tile);
			RemoveJobOverrides(tile);
		}
	}

	public void FillVisibleAssetIds(List<int> output)
	{
		FillKeys(_states);
		for (int i = 0; i < _keyScratch.Length; i++)
		{
			BrgHlod0Entry entry = _states.get_Item(_keyScratch.get_Item(i));
			if (entry.state == BrgHlod0State.Hlod0Active || entry.state == BrgHlod0State.Hlod0ToBrgWaiting)
			{
				AddGroupAssetIds(entry, output);
			}
		}
		FillKeys(_pendingEvictions);
		for (int j = 0; j < _keyScratch.Length; j++)
		{
			AddGroupAssetIds(_pendingEvictions.get_Item(_keyScratch.get_Item(j)), output);
		}
	}

	public void ReleaseAll()
	{
		FillKeys(_states);
		for (int i = 0; i < _keyScratch.Length; i++)
		{
			BrgTileCoord brgTileCoord = _keyScratch.get_Item(i);
			BrgHlod0Entry entry = _states.get_Item(brgTileCoord);
			ReleaseGroup(entry, entry.state != BrgHlod0State.BrgToHlod0Waiting);
			RemoveJobOverrides(brgTileCoord);
		}
		_states.Clear();
		FillKeys(_pendingEvictions);
		for (int j = 0; j < _keyScratch.Length; j++)
		{
			BrgTileCoord brgTileCoord2 = _keyScratch.get_Item(j);
			ReleaseGroup(_pendingEvictions.get_Item(brgTileCoord2), hideFirst: true);
			RemoveJobOverrides(brgTileCoord2);
		}
		_pendingEvictions.Clear();
	}

	private BrgHlod0Entry ResolveAndRequest(BrgTileCoord brgTile)
	{
		BrgHlod0Entry result = new BrgHlod0Entry
		{
			state = BrgHlod0State.BrgToHlod0Waiting,
			assetIds = new int4(-1)
		};
		int4 assetIds = result.assetIds;
		for (int i = 0; i < _layout.Hlod0ChildCount; i++)
		{
			HlodTileCoord hlod0Child = _layout.GetHlod0Child(brgTile, i);
			if (_assets.TryResolve(hlod0Child, out var assetId))
			{
				assetIds.set_Item(i, assetId);
				result.requestedMask |= (byte)(1 << i);
			}
		}
		result.assetIds = assetIds;
		result.requiredMask = result.requestedMask;
		_assets.RequestHidden(result.assetIds, result.requestedMask);
		return result;
	}

	private BrgHlod0Entry BuildEntryFromFineAssets(HlodTileCoord hlod1Tile, BrgTileCoord brgTile, int4 fineAssetIds, byte fineFailedMask)
	{
		BrgHlod0Entry result = new BrgHlod0Entry
		{
			state = BrgHlod0State.BrgToHlod0Waiting,
			assetIds = new int4(-1)
		};
		int4 assetIds = result.assetIds;
		for (int i = 0; i < 4; i++)
		{
			int num = fineAssetIds.get_Item(i);
			if (num < 0)
			{
				continue;
			}
			HlodTileCoord fineTile = HlodRuntimeLayout.GetFineTile(hlod1Tile, i);
			if (_layout.Hlod0ToBrg(fineTile) != brgTile)
			{
				continue;
			}
			int hlod0ChildIndex = _layout.GetHlod0ChildIndex(brgTile.Xz, fineTile.Xz);
			if (hlod0ChildIndex >= 0)
			{
				assetIds.set_Item(hlod0ChildIndex, num);
				byte b = (byte)(1 << hlod0ChildIndex);
				result.requestedMask |= b;
				if ((fineFailedMask & (1 << i)) != 0)
				{
					result.failedMask |= b;
				}
			}
		}
		result.assetIds = assetIds;
		result.requiredMask = result.requestedMask;
		return result;
	}

	private byte GetReadyMask(BrgHlod0Entry entry)
	{
		byte b = 0;
		for (int i = 0; i < 4; i++)
		{
			byte b2 = (byte)(1 << i);
			if ((entry.requestedMask & b2) != 0 && _assets.GetStatus(entry.assetIds.get_Item(i)) == HlodAssetStatus.Ready)
			{
				b |= b2;
			}
		}
		return b;
	}

	private byte GetDroppedMask(BrgHlod0Entry entry)
	{
		byte b = 0;
		for (int i = 0; i < 4; i++)
		{
			byte b2 = (byte)(1 << i);
			if ((entry.requestedMask & b2) != 0 && (entry.failedMask & b2) == 0 && _assets.GetStatus(entry.assetIds.get_Item(i)) == HlodAssetStatus.Failed)
			{
				b |= b2;
			}
		}
		return b;
	}

	private static void MarkRequestsFailed(BrgTileCoord tile, ref BrgHlod0Entry entry, byte failedMask)
	{
		entry.failedMask |= failedMask;
		MJLog.LogError("[HlodRuntime] HLOD0 resource load failed; child remains empty after footprint handoff. brg=({0},{1}) failedMask={2} paths=({3},{4},{5},{6})", tile.Xz.x, tile.Xz.y, entry.failedMask, entry.assetIds.x, entry.assetIds.y, entry.assetIds.z, entry.assetIds.w);
	}

	private void SetGroupVisible(BrgHlod0Entry entry, byte visibilityMask, bool visible)
	{
		for (int i = 0; i < 4; i++)
		{
			byte b = (byte)(1 << i);
			if ((entry.requestedMask & b) != 0 && (visibilityMask & b) != 0)
			{
				_assets.SetVisible(entry.assetIds.get_Item(i), visible);
			}
		}
	}

	private void ReleaseGroup(BrgHlod0Entry entry, bool hideFirst)
	{
		for (int i = 0; i < 4; i++)
		{
			byte b = (byte)(1 << i);
			if ((entry.requestedMask & b) == 0)
			{
				continue;
			}
			int num = entry.assetIds.get_Item(i);
			if (num >= 0)
			{
				if (hideFirst)
				{
					_assets.SetVisible(num, visible: false);
				}
				_assets.Release(num);
			}
		}
	}

	private static void AddGroupAssetIds(BrgHlod0Entry entry, List<int> output)
	{
		for (int i = 0; i < 4; i++)
		{
			byte b = (byte)(1 << i);
			if ((entry.requestedMask & b) != 0)
			{
				int num = entry.assetIds.get_Item(i);
				if (num >= 0)
				{
					output.Add(num);
				}
			}
		}
	}

	private void RemoveJobOverrides(BrgTileCoord tile)
	{
		_suppressedBrgTiles.Remove(tile.Xz);
		_forceVisibleBrgTiles.Remove(tile.Xz);
	}

	private void ClearPendingChanges()
	{
		_pendingRemove.Clear();
		_pendingUpdateKeys.Clear();
		_pendingUpdateValues.Clear();
	}

	private void FillKeys<TValue>(NativeHashMap<BrgTileCoord, TValue> source) where TValue : unmanaged
	{
		_keyScratch.Clear();
		foreach (KVPair<BrgTileCoord, TValue> item in source)
		{
			_keyScratch.Add(item.Key);
		}
	}

	private void QueueUpdate(BrgTileCoord tile, BrgHlod0Entry entry)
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
		if (_suppressedBrgTiles.IsCreated)
		{
			_suppressedBrgTiles.Dispose();
		}
		if (_forceVisibleBrgTiles.IsCreated)
		{
			_forceVisibleBrgTiles.Dispose();
		}
	}
}
