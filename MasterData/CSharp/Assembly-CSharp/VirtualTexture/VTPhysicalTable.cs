using System;
using System.Text;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Experimental.Rendering;

namespace VirtualTexture;

public class VTPhysicalTable
{
	public static class PageTileBinder
	{
		public static uint CurrentLayerIndex { get; set; }

		public static event Action<int, uint> OnPageLoadFlagReset;

		public static event Action<int, int> OnPageTileIndexChanged;

		public static event Action<int, int> OnTileCachePageChanged;

		public static void Bind(int pageIndex, int tileIndex, NativeArray<TileData> tileDataArray, NativeArray<VTPageData> pageDataArray, out int oldPageIndex)
		{
			oldPageIndex = -1;
			if (pageIndex < 0 || tileIndex < 0 || !tileDataArray.IsCreated || !pageDataArray.IsCreated)
			{
				return;
			}
			TileData value = tileDataArray.get_Item(tileIndex);
			VTPageData value2 = pageDataArray.get_Item(pageIndex);
			int cachePageIndex = value.cachePageIndex;
			if (cachePageIndex >= 0 && cachePageIndex != pageIndex)
			{
				oldPageIndex = cachePageIndex;
				VTPageData value3 = pageDataArray.get_Item(cachePageIndex);
				if (oldPageIndex != pageIndex)
				{
					_ = value3.tileIndex;
					value3.tileIndex = -1;
					pageDataArray.set_Item(cachePageIndex, value3);
					OnPageLoadFlagReset?.Invoke(oldPageIndex, CurrentLayerIndex);
				}
			}
			int tileIndex2 = value2.tileIndex;
			if (tileIndex2 >= 0 && tileIndex2 != tileIndex)
			{
				int index = tileIndex2;
				TileData value4 = tileDataArray.get_Item(index);
				_ = value4.cachePageIndex;
				value4.cachePageIndex = -1;
				tileDataArray.set_Item(index, value4);
			}
			value2.tileIndex = tileIndex;
			pageDataArray.set_Item(pageIndex, value2);
			value.cachePageIndex = pageIndex;
			tileDataArray.set_Item(tileIndex, value);
			OnPageTileIndexChanged?.Invoke(pageIndex, tileIndex);
		}

		public static void Unbind(int pageIndex, NativeArray<TileData> tileDataArray, NativeArray<VTPageData> pageDataArray, bool resetPageLoadFlag = true)
		{
			if (pageIndex >= 0 && pageDataArray.IsCreated)
			{
				VTPageData value = pageDataArray.get_Item(pageIndex);
				int tileIndex = value.tileIndex;
				if (tileIndex >= 0)
				{
					TileData value2 = tileDataArray.get_Item(tileIndex);
					_ = value2.cachePageIndex;
					value2.cachePageIndex = -1;
					tileDataArray.set_Item(tileIndex, value2);
				}
				value.tileIndex = -1;
				pageDataArray.set_Item(pageIndex, value);
				OnPageTileIndexChanged?.Invoke(pageIndex, -1);
				if (resetPageLoadFlag)
				{
					OnPageLoadFlagReset?.Invoke(pageIndex, CurrentLayerIndex);
				}
			}
		}

		public static void Unbind(int pageIndex, NativeArray<TileData> tileDataArray, bool resetPageLoadFlag = true)
		{
		}
	}

	public Texture2DArray[] Textures;

	private int _pageSize;

	private int _realSize;

	private int _tileCount;

	private int _depth;

	private VTConfigs _configs;

	private VTMinHeap _lruHeap;

	public bool IsValid => _pageSize != 0;

	public VTPhysicalTable(VTConfigs configs)
	{
		_configs = configs;
		_pageSize = configs.TileSizeWithBoarder;
		_tileCount = VTUtils.GetTileNum(configs.PhysicalSize, _pageSize);
		_realSize = _tileCount * _pageSize;
		_depth = configs.PhysicalDepth;
		int num = _tileCount * _tileCount * _depth;
		_lruHeap = new VTMinHeap(num, Allocator.Persistent);
		for (int i = 0; i < num; i++)
		{
			int lruKey = VTMinHeap.EncodeLruKey(-10086, 0);
			_lruHeap.Push(i, lruKey);
		}
		CreateTexture(configs.Formats);
	}

	public void Dispose()
	{
		if (!IsValid)
		{
			return;
		}
		_pageSize = 0;
		if (_lruHeap.IsCreated)
		{
			_lruHeap.Dispose();
		}
		if (Textures == null)
		{
			return;
		}
		for (int i = 0; i < Textures.Length; i++)
		{
			if (Textures[i] != null)
			{
				UnityEngine.Object.DestroyImmediate(Textures[i]);
			}
		}
		Textures = null;
	}

	public void CreateTexture(GraphicsFormat[] formats)
	{
		Textures = new Texture2DArray[formats.Length];
		for (int i = 0; i < formats.Length; i++)
		{
			Texture2DArray texture2DArray = new Texture2DArray(_realSize, _realSize, _depth, formats[i], TextureCreationFlags.None);
			texture2DArray.filterMode = FilterMode.Bilinear;
			texture2DArray.name = "VT" + i;
			Textures[i] = texture2DArray;
		}
	}

	public void MarkRecently(int tileIndex, bool alwaysInCache = false, VTPageCollector pageCollector = null)
	{
		int frameCount = Time.frameCount;
		TileData tileData = _configs.Data.GetTileData(tileIndex);
		tileData.lastFrame = frameCount;
		_configs.Data.SetTileData(tileIndex, tileData);
		if (!alwaysInCache)
		{
			int mip = 0;
			if (tileData.cachePageIndex >= 0 && pageCollector != null)
			{
				mip = _configs.Data.GetPageData(tileData.cachePageIndex).mip;
			}
			int newLruKey = VTMinHeap.EncodeLruKey(frameCount, mip);
			_lruHeap.UpdatePriority(tileIndex, newLruKey);
		}
		else
		{
			_lruHeap.Remove(tileIndex);
		}
	}

	public NativeArray<TileData> GetTileDataArray()
	{
		return _configs.Data.GetTileDataArray();
	}

	public TileData GetTileData(int tileIndex)
	{
		return _configs.Data.GetTileData(tileIndex);
	}

	public void MoveToFront(int tileIndex)
	{
		int num = -10010;
		TileData tileData = _configs.Data.GetTileData(tileIndex);
		tileData.lastFrame = num;
		_configs.Data.SetTileData(tileIndex, tileData);
		int newLruKey = VTMinHeap.EncodeLruKey(num, 0);
		_lruHeap.UpdatePriority(tileIndex, newLruKey);
	}

	private void LogTiles()
	{
		new StringBuilder().Append($"Heap count: {_lruHeap.Count}, Peek: {_lruHeap.Peek()}");
	}

	public bool AllocAddress(int pageIndex, out int oldPageIndex, int minCacheFrame, VTPageCollector pageCollector)
	{
		oldPageIndex = -1;
		bool alwaysInCache = _configs.Data.GetPageData(pageIndex).alwaysInCache;
		int num = _lruHeap.Peek();
		if (num < 0)
		{
			return false;
		}
		TileData tileData = _configs.Data.GetTileData(num);
		bool flag = true;
		if (tileData.cachePageIndex >= 0)
		{
			if (_configs.Data.GetPageData(tileData.cachePageIndex).alwaysInCache)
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
			PageTileBinder.Bind(pageIndex, num, _configs.Data.GetTileDataArray(), _configs.Data.GetPageDataArray(), out oldPageIndex);
			MarkRecently(num, alwaysInCache, pageCollector);
			return true;
		}
		return false;
	}

	public ref VTMinHeap GetLruHeap()
	{
		return ref _lruHeap;
	}
}
