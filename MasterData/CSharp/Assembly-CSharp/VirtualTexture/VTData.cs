using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.Collections;
using Unity.Mathematics;

namespace VirtualTexture;

public class VTData : IDisposable
{
	private NativeArray<VTPageData> _pageData;

	private NativeArray<int> _mipOffsets;

	private NativeHashMap<uint, int> _pageKeyToIndex;

	private NativeArray<TileData> _tileData;

	public NativeHashSet<int> FeedbackOutput;

	private List<VTTextureObject> _texObjs = new List<VTTextureObject>();

	private List<int> _freeTexObjSlots = new List<int>();

	public VTPageTableData PageTableData { get; private set; }

	public VTPhysicalData PhysicalData { get; private set; }

	public VTIndirectionData IndirectionData { get; set; }

	public VTFeedbackProcessData FeedbackProcessData { get; set; }

	public VTPhysicalTable PhysicalTable { get; set; }

	public int TotalPageCount { get; private set; }

	public int TotalTileCount { get; private set; }

	public uint LayerIndex { get; private set; }

	public int IndirectionSize { get; private set; }

	public int MaxMip { get; private set; }

	public bool IsInitialized
	{
		get
		{
			if (!_pageData.IsCreated)
			{
				if (PageTableData != null)
				{
					return PageTableData.IsInitialized;
				}
				return false;
			}
			return true;
		}
	}

	public bool IsTileDataInitialized
	{
		get
		{
			if (!_tileData.IsCreated)
			{
				if (PhysicalData != null)
				{
					return PhysicalData.IsInitialized;
				}
				return false;
			}
			return true;
		}
	}

	public int TexObjSlotCount
	{
		get
		{
			if (PageTableData != null && PageTableData.IsInitialized)
			{
				return PageTableData.TexObjSlotCount;
			}
			return _texObjs.Count;
		}
	}

	public int ActiveTexObjCount
	{
		get
		{
			if (PageTableData != null && PageTableData.IsInitialized)
			{
				return PageTableData.ActiveTexObjCount;
			}
			return _texObjs.Count - _freeTexObjSlots.Count;
		}
	}

	public VTPageData GetPageData(int index)
	{
		if (PageTableData != null && PageTableData.IsInitialized)
		{
			return PageTableData.GetPageData(index);
		}
		return _pageData.get_Item(index);
	}

	public void SetPageData(int index, VTPageData data)
	{
		if (PageTableData != null && PageTableData.IsInitialized)
		{
			PageTableData.SetPageData(index, data);
		}
		else
		{
			_pageData.set_Item(index, data);
		}
	}

	public NativeArray<VTPageData> GetPageDataArray()
	{
		if (PageTableData != null && PageTableData.IsInitialized)
		{
			return PageTableData.PageDataArray;
		}
		return _pageData;
	}

	public NativeArray<int> GetMipOffsets()
	{
		if (PageTableData != null && PageTableData.IsInitialized)
		{
			return PageTableData.MipOffsets;
		}
		return _mipOffsets;
	}

	public NativeHashMap<uint, int> GetPageKeyToIndexMap()
	{
		if (PageTableData != null && PageTableData.IsInitialized)
		{
			return PageTableData.PageKeyToIndex;
		}
		return _pageKeyToIndex;
	}

	[MethodImpl((MethodImplOptions)256)]
	public int GetPageDataIndex(int mip, int mortonID)
	{
		if (PageTableData != null && PageTableData.IsInitialized)
		{
			return PageTableData.GetPageDataIndex(mip, mortonID);
		}
		return _mipOffsets.get_Item(mip) + mortonID;
	}

	public VTPageData GetPageDataByMorton(int mip, int mortonID)
	{
		if (PageTableData != null && PageTableData.IsInitialized)
		{
			return PageTableData.GetPageDataByMorton(mip, mortonID);
		}
		return _pageData.get_Item(_mipOffsets.get_Item(mip) + mortonID);
	}

	public void SetPageDataByMorton(int mip, int mortonID, VTPageData data)
	{
		if (PageTableData != null && PageTableData.IsInitialized)
		{
			PageTableData.SetPageDataByMorton(mip, mortonID, data);
		}
		else
		{
			_pageData.set_Item(_mipOffsets.get_Item(mip) + mortonID, data);
		}
	}

	public bool TryGetPageIndex(uint key, out int index)
	{
		if (PageTableData != null && PageTableData.IsInitialized)
		{
			return PageTableData.TryGetPageIndex(key, out index);
		}
		return _pageKeyToIndex.TryGetValue(key, out index);
	}

	public LoadFlag GetPageLoadFlag(int index)
	{
		if (PageTableData != null && PageTableData.IsInitialized)
		{
			return PageTableData.GetPageLoadFlag(index);
		}
		return _pageData.get_Item(index).loadFlag;
	}

	public void SetPageLoadFlag(int index, LoadFlag flag)
	{
		if (PageTableData != null && PageTableData.IsInitialized)
		{
			PageTableData.SetPageLoadFlag(index, flag);
			return;
		}
		VTPageData value = _pageData.get_Item(index);
		value.loadFlag = flag;
		_pageData.set_Item(index, value);
	}

	public LoadFlag GetPageLoadFlagByMorton(int mip, int mortonID)
	{
		if (PageTableData != null && PageTableData.IsInitialized)
		{
			return PageTableData.GetPageLoadFlagByMorton(mip, mortonID);
		}
		return _pageData.get_Item(_mipOffsets.get_Item(mip) + mortonID).loadFlag;
	}

	public void SetPageLoadFlagByMorton(int mip, int mortonID, LoadFlag flag)
	{
		if (PageTableData != null && PageTableData.IsInitialized)
		{
			PageTableData.SetPageLoadFlagByMorton(mip, mortonID, flag);
			return;
		}
		int index = _mipOffsets.get_Item(mip) + mortonID;
		VTPageData value = _pageData.get_Item(index);
		value.loadFlag = flag;
		_pageData.set_Item(index, value);
	}

	public void SetPageTileIndex(int index, int tileIndex)
	{
		if (PageTableData != null && PageTableData.IsInitialized)
		{
			PageTableData.SetPageTileIndex(index, tileIndex);
			return;
		}
		VTPageData value = _pageData.get_Item(index);
		value.tileIndex = tileIndex;
		_pageData.set_Item(index, value);
	}

	public void SetPageAlwaysInCache(int index, bool value)
	{
		if (PageTableData != null && PageTableData.IsInitialized)
		{
			PageTableData.SetPageAlwaysInCache(index, value);
			return;
		}
		VTPageData value2 = _pageData.get_Item(index);
		value2.alwaysInCache = value;
		_pageData.set_Item(index, value2);
	}

	public void SetPageCachedPhysData(int index, float4 physData)
	{
		if (PageTableData != null && PageTableData.IsInitialized)
		{
			PageTableData.SetPageCachedPhysData(index, physData);
			return;
		}
		VTPageData value = _pageData.get_Item(index);
		value.cachedPhysData = physData;
		_pageData.set_Item(index, value);
	}

	public void SetPageMipMask(int index, uint mipMask)
	{
		if (PageTableData != null && PageTableData.IsInitialized)
		{
			PageTableData.SetPageMipMask(index, mipMask);
			return;
		}
		VTPageData value = _pageData.get_Item(index);
		value.mipMask = mipMask;
		_pageData.set_Item(index, value);
	}

	public void SetPageMipMaskByMorton(int mip, int mortonID, uint mipMask)
	{
		if (PageTableData != null && PageTableData.IsInitialized)
		{
			PageTableData.SetPageMipMaskByMorton(mip, mortonID, mipMask);
			return;
		}
		int index = _mipOffsets.get_Item(mip) + mortonID;
		VTPageData value = _pageData.get_Item(index);
		value.mipMask = mipMask;
		_pageData.set_Item(index, value);
	}

	public void SetPageTexObjInfo(int index, int texObjIndex, int otCoordX, int otCoordY)
	{
		if (PageTableData != null && PageTableData.IsInitialized)
		{
			PageTableData.SetPageTexObjInfo(index, texObjIndex, otCoordX, otCoordY);
			return;
		}
		VTPageData value = _pageData.get_Item(index);
		value.texObjIndex = texObjIndex;
		value.otCoordX = otCoordX;
		value.otCoordY = otCoordY;
		_pageData.set_Item(index, value);
	}

	public void ResetPageData(int index)
	{
		if (PageTableData != null && PageTableData.IsInitialized)
		{
			PageTableData.ResetPageData(index);
			return;
		}
		VTPageData value = _pageData.get_Item(index);
		value.Reset();
		_pageData.set_Item(index, value);
	}

	public NativeArray<TileData> GetTileDataArray()
	{
		if (PhysicalData != null && PhysicalData.IsInitialized)
		{
			return PhysicalData.TileDataArray;
		}
		return _tileData;
	}

	public TileData GetTileData(int index)
	{
		if (PhysicalData != null && PhysicalData.IsInitialized)
		{
			return PhysicalData.GetTileData(index);
		}
		return _tileData.get_Item(index);
	}

	public void SetTileData(int index, TileData data)
	{
		if (PhysicalData != null && PhysicalData.IsInitialized)
		{
			PhysicalData.SetTileData(index, data);
		}
		else
		{
			_tileData.set_Item(index, data);
		}
	}

	public void InitTileData(int tileCount, int depth, int pageWidth)
	{
		if (_tileData.IsCreated)
		{
			_tileData.Dispose();
		}
		TotalTileCount = tileCount * tileCount * depth;
		_tileData = new NativeArray<TileData>(TotalTileCount, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
		int num = 0;
		for (int i = 0; i < depth; i++)
		{
			for (int j = 0; j < tileCount; j++)
			{
				for (int k = 0; k < tileCount; k++)
				{
					float num2 = k * pageWidth;
					float num3 = j * pageWidth;
					float cachedX = (float)(int)(num2 / (float)pageWidth + 0.5f) / 255f;
					float cachedY = (float)(int)(num3 / (float)pageWidth + 0.5f) / 255f;
					float cachedDepth = (float)(int)(byte)i / 255f;
					_tileData.set_Item(num, new TileData
					{
						debugIndex = num,
						rectX = num2,
						rectY = num3,
						rectZ = pageWidth,
						rectW = pageWidth,
						depth = (byte)i,
						cachedX = cachedX,
						cachedY = cachedY,
						cachedDepth = cachedDepth,
						lastFrame = -10086,
						cachePageIndex = -1
					});
					num++;
				}
			}
		}
	}

	public int AddTexObj(VTTextureObject texObj)
	{
		if (PageTableData != null && PageTableData.IsInitialized)
		{
			return PageTableData.AddTexObj(texObj);
		}
		int num;
		if (_freeTexObjSlots.Count > 0)
		{
			num = _freeTexObjSlots.get_Item(_freeTexObjSlots.Count - 1);
			_freeTexObjSlots.RemoveAt(_freeTexObjSlots.Count - 1);
			_texObjs.set_Item(num, texObj);
		}
		else
		{
			num = _texObjs.Count;
			_texObjs.Add(texObj);
		}
		texObj.TexObjIndex = num;
		return num;
	}

	public void RemoveTexObj(int index)
	{
		if (PageTableData != null && PageTableData.IsInitialized)
		{
			PageTableData.RemoveTexObj(index);
		}
		else if (index >= 0 && index < _texObjs.Count && _texObjs.get_Item(index) != null)
		{
			_texObjs.get_Item(index).TexObjIndex = -1;
			_texObjs.set_Item(index, (VTTextureObject)null);
			_freeTexObjSlots.Add(index);
		}
	}

	public VTTextureObject GetTexObj(int index)
	{
		if (PageTableData != null && PageTableData.IsInitialized)
		{
			return PageTableData.GetTexObj(index);
		}
		if (index >= 0 && index < _texObjs.Count)
		{
			return _texObjs.get_Item(index);
		}
		return null;
	}

	public NativeHashSet<int> GetFirstFinalizerPendingSet()
	{
		foreach (VTTextureObject item in (PageTableData != null && PageTableData.IsInitialized) ? PageTableData.TexObjs : _texObjs)
		{
			_ = item?.Finalizer;
		}
		return default;
	}

	public void Init(VTConfigs configs, VTIndirectionTable indirectTable, uint layerIndex, int indirectionSize, int maxMip)
	{
		Dispose();
		LayerIndex = layerIndex;
		IndirectionSize = indirectionSize;
		MaxMip = maxMip;
		int num = indirectTable.Mips.Length;
		_mipOffsets = new NativeArray<int>(num, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
		TotalPageCount = 0;
		for (int i = 0; i < num; i++)
		{
			_mipOffsets.set_Item(i, TotalPageCount);
			indirectTable.Mips[i].pageDataOffset = TotalPageCount;
			TotalPageCount += indirectTable.Mips[i].pageCount;
		}
		_pageKeyToIndex = new NativeHashMap<uint, int>(TotalPageCount, Allocator.Persistent);
		_pageData = new NativeArray<VTPageData>(TotalPageCount, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
		int num2 = 0;
		for (int j = 0; j < num; j++)
		{
			Mipmap obj = indirectTable.Mips[j];
			int pageCount = obj.pageCount;
			int size = obj.size;
			float num3 = 1f / (float)size;
			float num4 = 1f / (float)size;
			float num5 = num3 * 0.5f;
			float num6 = num4 * 0.5f;
			for (int k = 0; k < pageCount; k++)
			{
				MortonCode.Decode((uint)k, out var x, out var y);
				float num7 = (float)x * num3 + num5;
				float num8 = (float)y * num4 + num6;
				float ndcPosX = num7 * 2f - 1f;
				float ndcPosY = num8 * 2f - 1f;
				uint key = VTPageKey.Calculate(layerIndex, (byte)j, x, y);
				_pageData.set_Item(num2, new VTPageData
				{
					mip = (byte)j,
					mortonID = k,
					key = key,
					index = num2,
					localIndexX = x,
					localIndexY = y,
					ndcPosX = ndcPosX,
					ndcPosY = ndcPosY,
					scaleX = num3,
					scaleY = num4,
					cachedMip = (float)j / 255f,
					tileIndex = -1,
					texObjIndex = -1,
					otCoordX = int.MaxValue,
					otCoordY = int.MaxValue,
					loadFlag = LoadFlag.FLAG_IGNORE,
					alwaysInCache = false,
					mipMask = 0u
				});
				_pageKeyToIndex.set_Item(key, num2);
				num2++;
			}
		}
		int tileSizeWithBoarder = configs.TileSizeWithBoarder;
		int tileNum = VTUtils.GetTileNum(configs.PhysicalSize, tileSizeWithBoarder);
		int physicalDepth = configs.PhysicalDepth;
		InitTileData(tileNum, physicalDepth, tileSizeWithBoarder);
		configs.PhysicalSize = tileNum * tileSizeWithBoarder;
		FeedbackOutput = new NativeHashSet<int>(16, Allocator.Persistent);
		if (IndirectionData == null || !IndirectionData.IsInitialized)
		{
			IndirectionData = new VTIndirectionData();
			IndirectionData.Init(configs);
		}
		if (PhysicalData == null || !PhysicalData.IsInitialized)
		{
			PhysicalData = new VTPhysicalData();
			PhysicalData.Init(configs);
		}
		if (PageTableData == null || !PageTableData.IsInitialized)
		{
			PageTableData = new VTPageTableData();
			PageTableData.Init(configs, indirectTable.Mips, layerIndex);
		}
	}

	public void InitWithModuleData(VTConfigs configs, uint layerIndex)
	{
		Dispose();
		LayerIndex = layerIndex;
		IndirectionSize = configs.IndirectionSize;
		MaxMip = configs.MaxMip;
		IndirectionData = new VTIndirectionData();
		IndirectionData.Init(configs);
		PageTableData = new VTPageTableData();
		PageTableData.Init(configs, IndirectionData.Mips, layerIndex);
		PhysicalData = new VTPhysicalData();
		PhysicalData.Init(configs);
		TotalPageCount = PageTableData.TotalPageCount;
		TotalTileCount = PhysicalData.TotalTileCount;
		FeedbackOutput = new NativeHashSet<int>(16, Allocator.Persistent);
	}

	public void Dispose()
	{
		PageTableData?.Dispose();
		PageTableData = null;
		PhysicalData?.Dispose();
		PhysicalData = null;
		IndirectionData?.Dispose();
		IndirectionData = null;
		if (_pageData.IsCreated)
		{
			_pageData.Dispose();
		}
		if (_mipOffsets.IsCreated)
		{
			_mipOffsets.Dispose();
		}
		if (_pageKeyToIndex.IsCreated)
		{
			_pageKeyToIndex.Dispose();
		}
		if (_tileData.IsCreated)
		{
			_tileData.Dispose();
		}
		if (FeedbackOutput.IsCreated)
		{
			FeedbackOutput.Dispose();
		}
		_texObjs?.Clear();
		_freeTexObjSlots?.Clear();
		TotalPageCount = 0;
		TotalTileCount = 0;
		LayerIndex = 0u;
		IndirectionSize = 0;
		MaxMip = 0;
	}
}
