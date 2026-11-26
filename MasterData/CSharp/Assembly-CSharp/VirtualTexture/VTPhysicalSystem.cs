using System;
using UnityEngine;

namespace VirtualTexture;

public class VTPhysicalSystem : IDisposable
{
	private VTConfigs _configs;

	private VTData _data;

	public VTPhysicalSystem(VTConfigs configs, VTData data)
	{
		_configs = configs;
		_data = data;
	}

	public bool AllocTile(int pageIndex, out int oldPageIndex, int minCacheFrame = 0)
	{
		oldPageIndex = -1;
		VTPhysicalData physicalData = _data.PhysicalData;
		VTMinHeap lruHeap = physicalData.LruHeap;
		_ = physicalData.TileDataArray;
		_data.GetPageDataArray();
		bool alwaysInCache = _data.GetPageData(pageIndex).alwaysInCache;
		int num = lruHeap.Peek();
		if (num < 0)
		{
			return false;
		}
		TileData tileData = physicalData.GetTileData(num);
		bool flag = true;
		if (tileData.cachePageIndex >= 0)
		{
			if (_data.GetPageData(tileData.cachePageIndex).alwaysInCache)
			{
				flag = false;
			}
		}
		else if (Time.frameCount - tileData.lastFrame < minCacheFrame)
		{
			flag = false;
		}
		if (flag)
		{
			BindPageTile(pageIndex, num, out oldPageIndex);
			MarkRecently(num, alwaysInCache);
			return true;
		}
		return false;
	}

	public void MarkRecently(int tileIndex, bool alwaysInCache = false)
	{
		VTPhysicalData physicalData = _data.PhysicalData;
		VTMinHeap lruHeap = physicalData.LruHeap;
		int frameCount = Time.frameCount;
		TileData tileData = physicalData.GetTileData(tileIndex);
		tileData.lastFrame = frameCount;
		physicalData.SetTileData(tileIndex, tileData);
		if (!alwaysInCache)
		{
			int mip = 0;
			if (tileData.cachePageIndex >= 0)
			{
				mip = _data.GetPageData(tileData.cachePageIndex).mip;
			}
			int newLruKey = VTMinHeap.EncodeLruKey(frameCount, mip);
			lruHeap.UpdatePriority(tileIndex, newLruKey);
		}
		else
		{
			lruHeap.Remove(tileIndex);
		}
	}

	public void BindPageTile(int pageIndex, int tileIndex, out int oldPageIndex)
	{
		oldPageIndex = -1;
		if (pageIndex < 0 || tileIndex < 0)
		{
			return;
		}
		VTPhysicalData physicalData = _data.PhysicalData;
		_data.GetPageDataArray();
		_ = physicalData.TileDataArray;
		TileData tileData = physicalData.GetTileData(tileIndex);
		VTPageData pageData = _data.GetPageData(pageIndex);
		int cachePageIndex = tileData.cachePageIndex;
		if (cachePageIndex >= 0 && cachePageIndex != pageIndex)
		{
			oldPageIndex = cachePageIndex;
			VTPageData pageData2 = _data.GetPageData(cachePageIndex);
			if (oldPageIndex != pageIndex)
			{
				_ = pageData2.tileIndex;
				pageData2.tileIndex = -1;
				_data.SetPageData(cachePageIndex, pageData2);
				pageData2.loadFlag = LoadFlag.FLAG_NONE;
				_data.SetPageData(cachePageIndex, pageData2);
			}
		}
		int tileIndex2 = pageData.tileIndex;
		if (tileIndex2 >= 0 && tileIndex2 != tileIndex)
		{
			int index = tileIndex2;
			TileData tileData2 = physicalData.GetTileData(index);
			_ = tileData2.cachePageIndex;
			tileData2.cachePageIndex = -1;
			physicalData.SetTileData(index, tileData2);
		}
		pageData.tileIndex = tileIndex;
		_data.SetPageData(pageIndex, pageData);
		tileData.cachePageIndex = pageIndex;
		physicalData.SetTileData(tileIndex, tileData);
	}

	public void UnbindPageTile(int pageIndex, bool resetLoadFlag = true)
	{
		if (pageIndex >= 0)
		{
			VTPhysicalData physicalData = _data.PhysicalData;
			VTPageData pageData = _data.GetPageData(pageIndex);
			int tileIndex = pageData.tileIndex;
			if (tileIndex >= 0)
			{
				TileData tileData = physicalData.GetTileData(tileIndex);
				_ = tileData.cachePageIndex;
				tileData.cachePageIndex = -1;
				physicalData.SetTileData(tileIndex, tileData);
			}
			pageData.tileIndex = -1;
			_data.SetPageData(pageIndex, pageData);
			if (resetLoadFlag)
			{
				pageData.loadFlag = LoadFlag.FLAG_NONE;
				_data.SetPageData(pageIndex, pageData);
			}
		}
	}

	public void MoveToFront(int tileIndex)
	{
		VTPhysicalData physicalData = _data.PhysicalData;
		VTMinHeap lruHeap = physicalData.LruHeap;
		int num = -10010;
		TileData tileData = physicalData.GetTileData(tileIndex);
		tileData.lastFrame = num;
		physicalData.SetTileData(tileIndex, tileData);
		int newLruKey = VTMinHeap.EncodeLruKey(num, 0);
		lruHeap.UpdatePriority(tileIndex, newLruKey);
	}

	public void Dispose()
	{
		_configs = null;
		_data = null;
	}
}
