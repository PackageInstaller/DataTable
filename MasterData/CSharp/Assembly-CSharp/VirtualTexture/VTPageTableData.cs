using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.Collections;
using Unity.Mathematics;

namespace VirtualTexture;

public class VTPageTableData : IDisposable
{
	private NativeArray<VTPageData> _pageDataArray;

	private NativeArray<int> _mipOffsets;

	private NativeHashMap<uint, int> _pageKeyToIndex;

	private List<VTTextureObject> _texObjs;

	private List<int> _freeTexObjSlots;

	public NativeArray<VTPageData> PageDataArray => _pageDataArray;

	public NativeArray<int> MipOffsets => _mipOffsets;

	public NativeHashMap<uint, int> PageKeyToIndex => _pageKeyToIndex;

	public List<VTTextureObject> TexObjs => _texObjs;

	public List<int> FreeTexObjSlots => _freeTexObjSlots;

	public int TotalPageCount { get; private set; }

	public bool IsInitialized => _pageDataArray.IsCreated;

	public int TexObjSlotCount => _texObjs?.Count ?? 0;

	public int ActiveTexObjCount => (_texObjs?.Count ?? 0) - (_freeTexObjSlots?.Count ?? 0);

	public void Init(VTConfigs configs, Mipmap[] mips, uint layerIndex)
	{
		Dispose();
		_texObjs = new List<VTTextureObject>();
		_freeTexObjSlots = new List<int>();
		if (mips == null || mips.Length == 0)
		{
			return;
		}
		int num = mips.Length;
		_mipOffsets = new NativeArray<int>(num, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
		TotalPageCount = 0;
		for (int i = 0; i < num; i++)
		{
			_mipOffsets.set_Item(i, TotalPageCount);
			mips[i].pageDataOffset = TotalPageCount;
			TotalPageCount += mips[i].pageCount;
		}
		_pageKeyToIndex = new NativeHashMap<uint, int>(TotalPageCount, Allocator.Persistent);
		_pageDataArray = new NativeArray<VTPageData>(TotalPageCount, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
		int num2 = 0;
		for (int j = 0; j < num; j++)
		{
			Mipmap obj = mips[j];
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
				_pageDataArray.set_Item(num2, new VTPageData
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
	}

	public VTPageData GetPageData(int index)
	{
		return _pageDataArray.get_Item(index);
	}

	public void SetPageData(int index, VTPageData data)
	{
		_pageDataArray.set_Item(index, data);
	}

	[MethodImpl((MethodImplOptions)256)]
	public int GetPageDataIndex(int mip, int mortonID)
	{
		return _mipOffsets.get_Item(mip) + mortonID;
	}

	public VTPageData GetPageDataByMorton(int mip, int mortonID)
	{
		return _pageDataArray.get_Item(_mipOffsets.get_Item(mip) + mortonID);
	}

	public void SetPageDataByMorton(int mip, int mortonID, VTPageData data)
	{
		_pageDataArray.set_Item(_mipOffsets.get_Item(mip) + mortonID, data);
	}

	public bool TryGetPageIndex(uint key, out int index)
	{
		return _pageKeyToIndex.TryGetValue(key, out index);
	}

	public LoadFlag GetPageLoadFlag(int index)
	{
		return _pageDataArray.get_Item(index).loadFlag;
	}

	public void SetPageLoadFlag(int index, LoadFlag flag)
	{
		VTPageData value = _pageDataArray.get_Item(index);
		value.loadFlag = flag;
		_pageDataArray.set_Item(index, value);
	}

	public LoadFlag GetPageLoadFlagByMorton(int mip, int mortonID)
	{
		return _pageDataArray.get_Item(_mipOffsets.get_Item(mip) + mortonID).loadFlag;
	}

	public void SetPageLoadFlagByMorton(int mip, int mortonID, LoadFlag flag)
	{
		int index = _mipOffsets.get_Item(mip) + mortonID;
		VTPageData value = _pageDataArray.get_Item(index);
		value.loadFlag = flag;
		_pageDataArray.set_Item(index, value);
	}

	public void SetPageTileIndex(int index, int tileIndex)
	{
		VTPageData value = _pageDataArray.get_Item(index);
		value.tileIndex = tileIndex;
		_pageDataArray.set_Item(index, value);
	}

	public void SetPageAlwaysInCache(int index, bool value)
	{
		VTPageData value2 = _pageDataArray.get_Item(index);
		value2.alwaysInCache = value;
		_pageDataArray.set_Item(index, value2);
	}

	public void SetPageCachedPhysData(int index, float4 physData)
	{
		VTPageData value = _pageDataArray.get_Item(index);
		value.cachedPhysData = physData;
		_pageDataArray.set_Item(index, value);
	}

	public void SetPageMipMask(int index, uint mipMask)
	{
		VTPageData value = _pageDataArray.get_Item(index);
		value.mipMask = mipMask;
		_pageDataArray.set_Item(index, value);
	}

	public void SetPageMipMaskByMorton(int mip, int mortonID, uint mipMask)
	{
		int index = _mipOffsets.get_Item(mip) + mortonID;
		VTPageData value = _pageDataArray.get_Item(index);
		value.mipMask = mipMask;
		_pageDataArray.set_Item(index, value);
	}

	public void SetPageTexObjInfo(int index, int texObjIndex, int otCoordX, int otCoordY)
	{
		VTPageData value = _pageDataArray.get_Item(index);
		value.texObjIndex = texObjIndex;
		value.otCoordX = otCoordX;
		value.otCoordY = otCoordY;
		_pageDataArray.set_Item(index, value);
	}

	public void ResetPageData(int index)
	{
		VTPageData value = _pageDataArray.get_Item(index);
		value.Reset();
		_pageDataArray.set_Item(index, value);
	}

	public int AddTexObj(VTTextureObject texObj)
	{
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
		if (index >= 0 && index < _texObjs.Count && _texObjs.get_Item(index) != null)
		{
			_texObjs.get_Item(index).TexObjIndex = -1;
			_texObjs.set_Item(index, (VTTextureObject)null);
			_freeTexObjSlots.Add(index);
		}
	}

	public VTTextureObject GetTexObj(int index)
	{
		if (index >= 0 && index < _texObjs.Count)
		{
			return _texObjs.get_Item(index);
		}
		return null;
	}

	public void Dispose()
	{
		if (_pageDataArray.IsCreated)
		{
			_pageDataArray.Dispose();
		}
		if (_mipOffsets.IsCreated)
		{
			_mipOffsets.Dispose();
		}
		if (_pageKeyToIndex.IsCreated)
		{
			_pageKeyToIndex.Dispose();
		}
		_texObjs?.Clear();
		_freeTexObjSlots?.Clear();
		TotalPageCount = 0;
	}
}
