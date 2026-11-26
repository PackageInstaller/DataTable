using System;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Experimental.Rendering;

namespace VirtualTexture;

public class VTIndirectionData : IDisposable
{
	private NativeHashMap<int, int> _oldPageMap;

	private VTConfigs _configs;

	public RenderTexture IndirectionRT { get; private set; }

	public int TexWidth { get; private set; }

	public int TexHeight { get; private set; }

	public Mipmap[] Mips { get; private set; }

	public PageTableAllocator Allocator { get; private set; }

	public NativeHashMap<int, int> OldPageMap => _oldPageMap;

	public bool IsInitialized => IndirectionRT != null;

	public void InitializeOldPageMapOnly()
	{
		if (!_oldPageMap.IsCreated)
		{
			_oldPageMap = new NativeHashMap<int, int>(128, Unity.Collections.Allocator.Persistent);
		}
	}

	public void Init(VTConfigs configs)
	{
		Dispose();
		_configs = configs;
		Init(configs.MipNum, configs.IndirectionSize, configs.IndirectionSize, configs.TileSizeWithBoarder);
	}

	public void Init(int mipNum, int w, int h, int pageSize)
	{
		TexWidth = w;
		TexHeight = h;
		IndirectionRT = RenderTexture.GetTemporary(TexWidth, TexHeight, 0, GraphicsFormat.R8G8B8A8_UNorm);
		IndirectionRT.useMipMap = true;
		IndirectionRT.autoGenerateMips = false;
		IndirectionRT.filterMode = FilterMode.Point;
		IndirectionRT.enableRandomWrite = true;
		Mips = new Mipmap[mipNum];
		for (int i = 0; i < mipNum; i++)
		{
			Mips[i] = new Mipmap((_configs != null) ? _configs.VTIndex : 0u, (byte)i, TexWidth, pageSize);
		}
		int maxLevel = Mathf.CeilToInt(Mathf.Log(Mathf.Max(w, h), 2f));
		if (_configs != null && _configs.ITUseAllocator)
		{
			Allocator = new PageTableAllocator(maxLevel);
			Allocator.AddDebugger();
		}
		_oldPageMap = new NativeHashMap<int, int>(128, Unity.Collections.Allocator.Persistent);
	}

	public int GetPageIndex(int x, int y, int mip)
	{
		if (mip < 0 || mip >= Mips.Length)
		{
			return -1;
		}
		Mipmap obj = Mips[mip];
		int morton = (int)MortonCode.Encode((uint)x, (uint)y);
		return obj.GetPageIndex(morton);
	}

	public int GetPageIndex(int mortonID, int mip)
	{
		return Mips[mip].GetPageIndex(mortonID);
	}

	public int FindValidParent(int childPageIndex, NativeArray<VTPageData> pageDataArray)
	{
		VTPageData vTPageData = pageDataArray.get_Item(childPageIndex);
		int num = vTPageData.mip + 1;
		int num2 = vTPageData.mortonID >> 2;
		while (num < Mips.Length)
		{
			int pageIndex = Mips[num].GetPageIndex(num2);
			if (pageIndex < 0)
			{
				return -1;
			}
			if (pageDataArray.get_Item(pageIndex).IsLoaded)
			{
				return pageIndex;
			}
			num++;
			num2 >>= 2;
		}
		return -1;
	}

	public void Dispose()
	{
		_configs = null;
		Allocator = null;
		Mips = null;
		if (IndirectionRT != null)
		{
			RenderTexture.ReleaseTemporary(IndirectionRT);
			IndirectionRT = null;
		}
		if (_oldPageMap.IsCreated)
		{
			_oldPageMap.Dispose();
		}
		TexWidth = 0;
		TexHeight = 0;
	}
}
