using System;
using Unity.Collections;
using UnityEngine;

namespace VirtualTexture;

public class VTFinalizer : IDisposable
{
	protected NativeHashSet<int> _pendingSet;

	protected int[] _offsetsInIT;

	protected VTConfigs _configs;

	public virtual void Dispose()
	{
		_pendingSet = default;
		_configs = null;
	}

	public void SetVTConfigs(VTConfigs configs)
	{
		_configs = configs;
	}

	public virtual void Request(int pageIndex)
	{
		if (_pendingSet.IsCreated && pageIndex >= 0)
		{
			VTPageData? vTPageData = _configs?.Data.GetPageData(pageIndex);
			if (!vTPageData.HasValue)
			{
				Debug.LogError($"[VT] Cannot get page data for page index: {pageIndex}");
			}
			else if (vTPageData.Value.otCoordX == int.MaxValue || vTPageData.Value.otCoordY == int.MaxValue)
			{
				Debug.LogError($"[VT] invalid page: {vTPageData.Value.mip} {vTPageData.Value.mortonID} ({vTPageData.Value.otCoordX}, {vTPageData.Value.otCoordY})");
			}
			else
			{
				_pendingSet.Add(pageIndex);
			}
		}
	}

	public virtual void Cancel(int pageIndex)
	{
		if (_pendingSet.IsCreated)
		{
			_pendingSet.Remove(pageIndex);
		}
	}

	public virtual void RequestBatch(NativeArray<int> pageIndices)
	{
		if (!_pendingSet.IsCreated)
		{
			return;
		}
		for (int i = 0; i < pageIndices.Length; i++)
		{
			int num = pageIndices.get_Item(i);
			if (num < 0)
			{
				continue;
			}
			VTPageData? vTPageData = _configs?.Data.GetPageData(num);
			if (vTPageData.HasValue)
			{
				if (vTPageData.Value.otCoordX == int.MaxValue || vTPageData.Value.otCoordY == int.MaxValue)
				{
					Debug.LogError($"[VT] invalid page: {vTPageData.Value.mip} {vTPageData.Value.mortonID} ({vTPageData.Value.otCoordX}, {vTPageData.Value.otCoordY})");
				}
				else
				{
					_pendingSet.Add(num);
				}
			}
		}
	}

	public virtual void Update(bool executeImmediately = true)
	{
	}
}
