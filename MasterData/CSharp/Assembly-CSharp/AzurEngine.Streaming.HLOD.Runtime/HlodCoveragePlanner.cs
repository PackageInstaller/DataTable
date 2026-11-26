using System;
using Unity.Collections;
using Unity.Mathematics;

namespace AzurEngine.Streaming.HLOD.Runtime;

internal sealed class HlodCoveragePlanner : IDisposable
{
	private enum DebugTargetState : byte
	{
		Current,
		Retained
	}

	private HlodRuntimeLayout _layout;

	private NativeHashMap<int3, byte> _activeTileStatus;

	private NativeList<int3> _currentStatusKeys;

	private NativeList<int3> _outdatedStatusKeys;

	private NativeList<int3> _hlod2Indexes;

	private NativeList<int3> _hlod1Indexes;

	private NativeList<int3> _hlod0Indexes;

	private NativeList<int3> _brgIndexes;

	private BrgTileCoord _lastCameraBrg;

	private bool _hasLastCameraBrg;

	public HlodExpandMode ExpandMode { get; set; } = HlodExpandMode.BrgHlod0;

	public HlodRuntimeLayout Layout => _layout;

	public NativeList<int3> BrgIndexes => _brgIndexes;

	public NativeList<int3> Hlod0Indexes => _hlod0Indexes;

	public NativeList<int3> Hlod1Indexes => _hlod1Indexes;

	public NativeList<int3> Hlod2Indexes => _hlod2Indexes;

	public HlodCoveragePlanner(HlodRuntimeLayout layout)
	{
		_layout = layout;
		_activeTileStatus = new NativeHashMap<int3, byte>(128, Allocator.Persistent);
		_currentStatusKeys = new NativeList<int3>(128, Allocator.Persistent);
		_outdatedStatusKeys = new NativeList<int3>(128, Allocator.Persistent);
		_hlod2Indexes = new NativeList<int3>(49, Allocator.Persistent);
		_hlod1Indexes = new NativeList<int3>(100, Allocator.Persistent);
		_hlod0Indexes = new NativeList<int3>(100, Allocator.Persistent);
		_brgIndexes = new NativeList<int3>(25, Allocator.Persistent);
	}

	public int GetBrgRadius()
	{
		if (!_layout.isMobile)
		{
			return _layout.brgRadius;
		}
		if ((int)ExpandMode < 1)
		{
			return 1;
		}
		return 2;
	}

	public int GetHlod2Radius()
	{
		return _layout.hlod2Radius;
	}

	public void SetHlod2Radius(int radius)
	{
		_layout = _layout.WithHlod2Radius(radius);
		_hasLastCameraBrg = false;
	}

	public bool RefreshBeforeTiles(float3 cameraPosition)
	{
		BrgTileCoord cameraBrgCoord = _layout.GetCameraBrgCoord(cameraPosition);
		bool flag = _hasLastCameraBrg && cameraBrgCoord != _lastCameraBrg;
		if (_hasLastCameraBrg && !flag)
		{
			return false;
		}
		RefreshTargets(cameraPosition);
		_lastCameraBrg = cameraBrgCoord;
		_hasLastCameraBrg = true;
		return true;
	}

	public void RefreshAfterTiles(float3 cameraPosition)
	{
		RefreshTargets(cameraPosition);
		CommitDebugTargets();
		_lastCameraBrg = _layout.GetCameraBrgCoord(cameraPosition);
		_hasLastCameraBrg = true;
	}

	public void FillActiveDebugTiles(NativeList<HlodDebugTile> output)
	{
		output.Clear();
		if (output.Capacity < _activeTileStatus.Count)
		{
			output.SetCapacity(_activeTileStatus.Count);
		}
		foreach (KVPair<int3, byte> item in _activeTileStatus)
		{
			int3 key = item.Key;
			output.Add(new HlodDebugTile(key.x, key.y, key.z, item.Value));
		}
	}

	public void Reset()
	{
		if (_activeTileStatus.IsCreated)
		{
			_activeTileStatus.Clear();
		}
		_brgIndexes.Clear();
		_hlod0Indexes.Clear();
		_hlod1Indexes.Clear();
		_hlod2Indexes.Clear();
		_hasLastCameraBrg = false;
	}

	private void RefreshTargets(float3 cameraPosition)
	{
		int brgRadius = GetBrgRadius();
		int resolvedHlod0ParentRadius = ((!_layout.isMobile) ? _layout.hlod0ParentRadius : (((int)ExpandMode < 2) ? 1 : 2));
		int resolvedHlod1ParentRadius = ((!_layout.isMobile) ? _layout.hlod1ParentRadius : (((int)ExpandMode < 3) ? 1 : 2));
		int resolvedHlod2Radius = ((_layout.isMobile && (int)ExpandMode >= 3) ? (_layout.hlod2Radius + 1) : _layout.hlod2Radius);
		_layout.FillTileIndexes(cameraPosition, brgRadius, resolvedHlod0ParentRadius, resolvedHlod1ParentRadius, resolvedHlod2Radius, _brgIndexes, _hlod0Indexes, _hlod1Indexes, _hlod2Indexes);
		MarkCurrent(_brgIndexes);
		MarkCurrent(_hlod2Indexes);
		MarkCurrent(_hlod1Indexes);
		MarkCurrent(_hlod0Indexes);
	}

	private void MarkCurrent(NativeList<int3> indexes)
	{
		for (int i = 0; i < indexes.Length; i++)
		{
			int3 key = indexes.get_Item(i);
			if (!_activeTileStatus.TryAdd(key, 0))
			{
				_activeTileStatus.set_Item(key, (byte)0);
			}
		}
	}

	private void CommitDebugTargets()
	{
		_currentStatusKeys.Clear();
		_outdatedStatusKeys.Clear();
		foreach (KVPair<int3, byte> item in _activeTileStatus)
		{
			if (item.Value == 1)
			{
				_outdatedStatusKeys.Add(item.Key);
			}
			else
			{
				_currentStatusKeys.Add(item.Key);
			}
		}
		for (int i = 0; i < _currentStatusKeys.Length; i++)
		{
			_activeTileStatus.set_Item(_currentStatusKeys.get_Item(i), (byte)1);
		}
		for (int j = 0; j < _outdatedStatusKeys.Length; j++)
		{
			_activeTileStatus.Remove(_outdatedStatusKeys.get_Item(j));
		}
	}

	public void Dispose()
	{
		if (_activeTileStatus.IsCreated)
		{
			_activeTileStatus.Dispose();
		}
		if (_currentStatusKeys.IsCreated)
		{
			_currentStatusKeys.Dispose();
		}
		if (_outdatedStatusKeys.IsCreated)
		{
			_outdatedStatusKeys.Dispose();
		}
		if (_hlod2Indexes.IsCreated)
		{
			_hlod2Indexes.Dispose();
		}
		if (_hlod1Indexes.IsCreated)
		{
			_hlod1Indexes.Dispose();
		}
		if (_hlod0Indexes.IsCreated)
		{
			_hlod0Indexes.Dispose();
		}
		if (_brgIndexes.IsCreated)
		{
			_brgIndexes.Dispose();
		}
	}
}
