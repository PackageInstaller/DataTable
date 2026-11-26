using System;
using Unity.Collections;
using Unity.Mathematics;

namespace AzurEngine.Streaming.HLOD.Runtime;

internal sealed class HlodHierarchy : IDisposable
{
	private readonly HlodRuntimeLayout _layout;

	private readonly IHlodAssets _assets;

	private readonly BrgHlod0Transition _brgHlod0;

	private readonly HlodPairTransition _hlod01;

	private readonly HlodPairTransition _hlod12;

	private NativeList<HlodTileCoord> _scratchTiles;

	public HlodHierarchy(HlodRuntimeLayout layout, IHlodAssets assets, BrgHlod0Transition brgHlod0, HlodPairTransition hlod01, HlodPairTransition hlod12)
	{
		_layout = layout;
		_assets = assets;
		_brgHlod0 = brgHlod0;
		_hlod01 = hlod01;
		_hlod12 = hlod12;
		_scratchTiles = new NativeList<HlodTileCoord>(128, Allocator.Persistent);
	}

	public void RebuildDesiredAndMigrate(HlodCoveragePlanner planner)
	{
		BuildHlod01Desired(planner);
		BuildHlod12Desired(planner);
		BuildBrgHlod0Desired(planner);
		_brgHlod0.Migrate(this);
		_hlod01.Migrate(this);
		_hlod12.Migrate(this);
	}

	public void TickTransitions(HlodCoveragePlanner planner, bool waitForLoaded)
	{
		_brgHlod0.TickTransitions(this, waitForLoaded);
		bool num = _hlod01.Tick(this, waitForLoaded) | _hlod12.Tick(this, waitForLoaded);
		_brgHlod0.TickPendingEvictions(this);
		if (num)
		{
			RebuildDesiredAndMigrate(planner);
		}
	}

	public bool IsBrgCoveredByCoarser(BrgTileCoord brgTile)
	{
		HlodTileCoord hlodTileCoord = new HlodTileCoord(HlodLevel.Hlod1, _layout.BrgToHlod1(brgTile.Xz));
		if (_hlod01.IsCoarseOwner(hlodTileCoord))
		{
			return true;
		}
		HlodTileCoord coarseTile = HlodRuntimeLayout.GetCoarseTile(hlodTileCoord);
		return _hlod12.IsCoarseOwner(coarseTile);
	}

	public bool IsAncestorOwner(HlodPairId pairId, HlodTileCoord coarseTile)
	{
		if (pairId != HlodPairId.Hlod0Hlod1)
		{
			return false;
		}
		return _hlod12.IsCoarseOwner(HlodRuntimeLayout.GetCoarseTile(coarseTile));
	}

	public bool TryGetAllFineActive(HlodPairId pairId, HlodTileCoord coarseTile, out int4 fineAssetIds, out byte fineRequiredMask)
	{
		fineAssetIds = new int4(-1);
		fineRequiredMask = 0;
		for (int i = 0; i < 4; i++)
		{
			HlodTileCoord fineTile = HlodRuntimeLayout.GetFineTile(coarseTile, i);
			if (_assets.TryResolve(fineTile, out var _))
			{
				if (!((pairId != HlodPairId.Hlod0Hlod1) ? _hlod01.TryGetCoarseActiveAsset(fineTile, out var assetId2) : _brgHlod0.TryGetActiveHlod0(fineTile, out assetId2)))
				{
					return false;
				}
				fineAssetIds.set_Item(i, assetId2);
				fineRequiredMask |= (byte)(1 << i);
			}
		}
		return fineRequiredMask != 0;
	}

	public bool HasFinerDesired(HlodPairId pairId, HlodTileCoord coarseTile)
	{
		for (int i = 0; i < 4; i++)
		{
			HlodTileCoord fineTile = HlodRuntimeLayout.GetFineTile(coarseTile, i);
			if (pairId == HlodPairId.Hlod0Hlod1)
			{
				if (_brgHlod0.HasDesired(_layout.Hlod0ToBrg(fineTile)))
				{
					return true;
				}
			}
			else if (_hlod01.HasDesired(fineTile))
			{
				return true;
			}
		}
		return false;
	}

	public void GetFineTerminalMasks(HlodPairId pairId, HlodTileCoord coarseTile, HlodPairEntry entry, out byte readyMask, out byte droppedMask)
	{
		readyMask = 0;
		droppedMask = 0;
		for (int i = 0; i < 4; i++)
		{
			byte b = (byte)(1 << i);
			if ((entry.fineRequiredMask & b) == 0)
			{
				continue;
			}
			HlodTileCoord fineTile = HlodRuntimeLayout.GetFineTile(coarseTile, i);
			int num = entry.fineAssetIds.get_Item(i);
			if (num < 0)
			{
				continue;
			}
			if (pairId == HlodPairId.Hlod1Hlod2 && IsChildHlod1DescendedToHlod0(fineTile))
			{
				readyMask |= b;
				continue;
			}
			HlodAssetStatus status = _assets.GetStatus(num);
			if (status == HlodAssetStatus.Ready)
			{
				readyMask |= b;
			}
			else if ((entry.fineFailedMask & b) == 0 && status == HlodAssetStatus.Failed)
			{
				droppedMask |= b;
			}
		}
	}

	public void CommitCoarseToFine(HlodPairId pairId, HlodTileCoord coarseTile, HlodPairEntry entry, byte visibleMask, bool waitForLoaded)
	{
		if (pairId == HlodPairId.Hlod0Hlod1)
		{
			_brgHlod0.InjectAfterHlod1Descent(coarseTile, entry.fineAssetIds, entry.fineFailedMask, waitForLoaded);
			return;
		}
		for (int i = 0; i < 4; i++)
		{
			int num = entry.fineAssetIds.get_Item(i);
			if (num >= 0)
			{
				HlodTileCoord fineTile = HlodRuntimeLayout.GetFineTile(coarseTile, i);
				if (IsChildHlod1DescendedToHlod0(fineTile))
				{
					_assets.Release(num);
					continue;
				}
				byte b = (byte)(1 << i);
				_assets.SetVisible(num, (visibleMask & b) != 0);
				_hlod01.InjectCoarseActive(fineTile, num, (entry.fineFailedMask & b) != 0);
			}
		}
	}

	public void ReleaseFinerDescendants(HlodPairId pairId, HlodTileCoord coarseTile)
	{
		for (int i = 0; i < 4; i++)
		{
			HlodTileCoord fineTile = HlodRuntimeLayout.GetFineTile(coarseTile, i);
			if (pairId == HlodPairId.Hlod1Hlod2)
			{
				if (!_hlod01.ReleaseOwnedTile(fineTile))
				{
					ReleaseFinerDescendants(HlodPairId.Hlod0Hlod1, fineTile);
				}
			}
			else
			{
				_brgHlod0.ReleaseDescendant(_layout.Hlod0ToBrg(fineTile));
			}
		}
	}

	public bool IsPairEvictionTargetReady(HlodPairId pairId, HlodTileCoord coarseTile)
	{
		int assetId;
		if (pairId == HlodPairId.Hlod0Hlod1)
		{
			HlodTileCoord coarseTile2 = HlodRuntimeLayout.GetCoarseTile(coarseTile);
			if (_hlod12.IsCoarseOwner(coarseTile2))
			{
				return true;
			}
			bool flag = true;
			bool flag2 = false;
			for (int i = 0; i < 4; i++)
			{
				HlodTileCoord fineTile = HlodRuntimeLayout.GetFineTile(coarseTile, i);
				if (_assets.TryResolve(fineTile, out assetId))
				{
					flag2 = true;
					if (!_brgHlod0.IsVisuallyReady(_layout.Hlod0ToBrg(fineTile)))
					{
						flag = false;
						break;
					}
				}
			}
			if (flag2 & flag)
			{
				return true;
			}
			if (!_hlod01.HasDesired(coarseTile) && (!_assets.TryResolve(coarseTile2, out assetId) || !_hlod12.HasDesired(coarseTile2)))
			{
				return true;
			}
			return false;
		}
		if (!_hlod12.HasDesired(coarseTile))
		{
			bool flag3 = false;
			for (int j = 0; j < 4; j++)
			{
				if (_hlod01.HasDesired(HlodRuntimeLayout.GetFineTile(coarseTile, j)))
				{
					flag3 = true;
					break;
				}
			}
			if (!flag3)
			{
				return true;
			}
		}
		bool result = false;
		for (int k = 0; k < 4; k++)
		{
			HlodTileCoord fineTile2 = HlodRuntimeLayout.GetFineTile(coarseTile, k);
			if (_assets.TryResolve(fineTile2, out assetId))
			{
				result = true;
				if (!_hlod01.IsCoarseOwner(fineTile2) && !IsChildHlod1DescendedToHlod0(fineTile2))
				{
					return false;
				}
			}
		}
		return result;
	}

	public bool IsBrgHlod0EvictionTargetReady(BrgTileCoord brgTile)
	{
		HlodTileCoord hlodTileCoord = new HlodTileCoord(HlodLevel.Hlod1, _layout.BrgToHlod1(brgTile.Xz));
		if (_hlod01.IsCoarseOwner(hlodTileCoord))
		{
			return true;
		}
		HlodTileCoord coarseTile = HlodRuntimeLayout.GetCoarseTile(hlodTileCoord);
		if (_hlod12.IsCoarseOwner(coarseTile))
		{
			return true;
		}
		if (!_brgHlod0.HasDesired(brgTile))
		{
			bool num = _hlod01.TryGetDesired(hlodTileCoord, out var role) && _assets.TryResolve(hlodTileCoord, out var assetId) && role == HlodPairDesired.Coarse;
			bool flag = _assets.TryResolve(coarseTile, out assetId) && _hlod12.HasDesired(coarseTile);
			if (!num && !flag)
			{
				return true;
			}
		}
		return false;
	}

	private bool IsChildHlod1DescendedToHlod0(HlodTileCoord h1Tile)
	{
		bool result = false;
		for (int i = 0; i < 4; i++)
		{
			HlodTileCoord fineTile = HlodRuntimeLayout.GetFineTile(h1Tile, i);
			if (_assets.TryResolve(fineTile, out var _))
			{
				result = true;
				BrgTileCoord tile = _layout.Hlod0ToBrg(fineTile);
				if (!_brgHlod0.IsVisuallyReady(tile))
				{
					return false;
				}
			}
		}
		return result;
	}

	private void BuildHlod01Desired(HlodCoveragePlanner planner)
	{
		_hlod01.ClearDesired();
		NativeList<int3> hlod1Indexes = planner.Hlod1Indexes;
		int assetId;
		for (int i = 0; i < hlod1Indexes.Length; i++)
		{
			int3 int5 = hlod1Indexes.get_Item(i);
			HlodTileCoord tile = new HlodTileCoord(HlodLevel.Hlod1, new int2(int5.y, int5.z));
			if (_assets.TryResolve(tile, out assetId))
			{
				_hlod01.SetDesired(tile, HlodPairDesired.Coarse, overwrite: true);
			}
		}
		NativeList<int3> hlod0Indexes = planner.Hlod0Indexes;
		for (int j = 0; j < hlod0Indexes.Length; j++)
		{
			int3 int6 = hlod0Indexes.get_Item(j);
			HlodTileCoord fineTile = new HlodTileCoord(HlodLevel.Hlod0, new int2(int6.y, int6.z));
			_hlod01.SetDesired(HlodRuntimeLayout.GetCoarseTile(fineTile), HlodPairDesired.Fine, overwrite: false);
		}
		NativeList<int3> brgIndexes = planner.BrgIndexes;
		for (int k = 0; k < brgIndexes.Length; k++)
		{
			int3 int7 = brgIndexes.get_Item(k);
			BrgTileCoord brgTileCoord = new BrgTileCoord(int7.y, int7.z);
			_hlod01.SetDesired(new HlodTileCoord(HlodLevel.Hlod1, _layout.BrgToHlod1(brgTileCoord.Xz)), HlodPairDesired.Fine, overwrite: false);
		}
		_hlod12.FillStateTiles(HlodPairState.FineToCoarseWaiting, _scratchTiles);
		for (int l = 0; l < _scratchTiles.Length; l++)
		{
			HlodTileCoord coarseTile = _scratchTiles.get_Item(l);
			for (int m = 0; m < 4; m++)
			{
				HlodTileCoord fineTile2 = HlodRuntimeLayout.GetFineTile(coarseTile, m);
				if (_assets.TryResolve(fineTile2, out assetId))
				{
					_hlod01.SetDesired(fineTile2, HlodPairDesired.Coarse, overwrite: true);
				}
			}
		}
	}

	private void BuildHlod12Desired(HlodCoveragePlanner planner)
	{
		_hlod12.ClearDesired();
		NativeList<int3> hlod2Indexes = planner.Hlod2Indexes;
		for (int i = 0; i < hlod2Indexes.Length; i++)
		{
			int3 int5 = hlod2Indexes.get_Item(i);
			HlodTileCoord tile = new HlodTileCoord(HlodLevel.Hlod2, new int2(int5.y, int5.z));
			if (_assets.TryResolve(tile, out var _))
			{
				_hlod12.SetDesired(tile, HlodPairDesired.Coarse, overwrite: true);
			}
		}
		NativeList<int3> hlod1Indexes = planner.Hlod1Indexes;
		for (int j = 0; j < hlod1Indexes.Length; j++)
		{
			int3 int6 = hlod1Indexes.get_Item(j);
			HlodTileCoord fineTile = new HlodTileCoord(HlodLevel.Hlod1, new int2(int6.y, int6.z));
			_hlod12.SetDesired(HlodRuntimeLayout.GetCoarseTile(fineTile), HlodPairDesired.Fine, overwrite: false);
		}
		NativeList<int3> hlod0Indexes = planner.Hlod0Indexes;
		for (int k = 0; k < hlod0Indexes.Length; k++)
		{
			int3 int7 = hlod0Indexes.get_Item(k);
			HlodTileCoord coarseTile = HlodRuntimeLayout.GetCoarseTile(HlodRuntimeLayout.GetCoarseTile(new HlodTileCoord(HlodLevel.Hlod0, new int2(int7.y, int7.z))));
			_hlod12.SetDesired(coarseTile, HlodPairDesired.Fine, overwrite: false);
		}
		NativeList<int3> brgIndexes = planner.BrgIndexes;
		for (int l = 0; l < brgIndexes.Length; l++)
		{
			int3 int8 = brgIndexes.get_Item(l);
			BrgTileCoord brgTileCoord = new BrgTileCoord(int8.y, int8.z);
			_hlod12.SetDesired(new HlodTileCoord(HlodLevel.Hlod2, _layout.BrgToHlod2(brgTileCoord.Xz)), HlodPairDesired.Fine, overwrite: false);
		}
	}

	private void BuildBrgHlod0Desired(HlodCoveragePlanner planner)
	{
		_brgHlod0.ClearDesired();
		NativeList<int3> brgIndexes = planner.BrgIndexes;
		for (int i = 0; i < brgIndexes.Length; i++)
		{
			int3 int5 = brgIndexes.get_Item(i);
			_brgHlod0.SetDesired(new BrgTileCoord(int5.y, int5.z), BrgTileDesired.Brg, overwrite: true);
		}
		NativeList<int3> hlod0Indexes = planner.Hlod0Indexes;
		for (int j = 0; j < hlod0Indexes.Length; j++)
		{
			int3 int6 = hlod0Indexes.get_Item(j);
			HlodTileCoord hlod0Tile = new HlodTileCoord(HlodLevel.Hlod0, new int2(int6.y, int6.z));
			_brgHlod0.SetDesired(_layout.Hlod0ToBrg(hlod0Tile), BrgTileDesired.Hlod0, overwrite: false);
		}
		_hlod01.FillStateTiles(HlodPairState.FineToCoarseWaiting, _scratchTiles);
		for (int k = 0; k < _scratchTiles.Length; k++)
		{
			HlodTileCoord hlod1Tile = _scratchTiles.get_Item(k);
			int footprintCountUnderHlod = _brgHlod0.GetFootprintCountUnderHlod1();
			for (int l = 0; l < footprintCountUnderHlod; l++)
			{
				_brgHlod0.SetDesired(_brgHlod0.GetFootprintUnderHlod1(hlod1Tile, l), BrgTileDesired.Hlod0, overwrite: true);
			}
		}
	}

	public void Dispose()
	{
		if (_scratchTiles.IsCreated)
		{
			_scratchTiles.Dispose();
		}
	}
}
