using System;
using UnityEngine;
using UnityEngine.Experimental.Rendering;

namespace VirtualTexture;

public class VTIndirectionTable : IDisposable
{
	public Mipmap[] Mips;

	public RenderTexture Rt;

	public int TexWidth = 1024;

	public int TexHeight = 1024;

	public VTConfigs _configs;

	private PageTableAllocator _allocator;

	public bool IsValid => _configs != null;

	public VTIndirectionTable(VTConfigs configs)
	{
		_configs = configs;
		Init(_configs.MipNum, _configs.IndirectionSize, _configs.IndirectionSize, _configs.TileSizeWithBoarder);
	}

	public void Init(int mipNum, int w, int h, int pageSize)
	{
		TexWidth = w;
		TexHeight = h;
		Rt = RenderTexture.GetTemporary(TexWidth, TexHeight, 0, GraphicsFormat.R8G8B8A8_UNorm);
		Rt.useMipMap = true;
		Rt.autoGenerateMips = false;
		Rt.filterMode = FilterMode.Point;
		Rt.enableRandomWrite = true;
		Mips = new Mipmap[mipNum];
		for (int i = 0; i < mipNum; i++)
		{
			Mips[i] = new Mipmap(_configs.VTIndex, (byte)i, TexWidth, pageSize);
		}
		int maxLevel = Mathf.CeilToInt(Mathf.Log(Mathf.Max(w, h), 2f));
		if (_configs.ITUseAllocator)
		{
			_allocator = new PageTableAllocator(maxLevel);
			_allocator.AddDebugger();
		}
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

	public int FindValidParent(int childPageIndex, VTConfigs configs = null)
	{
		VTPageData pageData = configs.Data.GetPageData(childPageIndex);
		int num = pageData.mip + 1;
		int num2 = pageData.mortonID >> 2;
		while (num < Mips.Length)
		{
			int pageIndex = Mips[num].GetPageIndex(num2);
			if (pageIndex < 0)
			{
				return -1;
			}
			if (configs.Data.GetPageData(pageIndex).IsLoaded)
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
		if (IsValid)
		{
			_configs = null;
			_allocator = null;
			Mips = null;
			if (Rt != null)
			{
				RenderTexture.ReleaseTemporary(Rt);
				Rt = null;
			}
		}
	}

	public bool BindFinalizer(VTTextureObject texObj, VTConfigs configs)
	{
		uint num = uint.MaxValue;
		num = ((_allocator == null) ? texObj.Offsets[0] : _allocator.Alloc(texObj.PageX, texObj.PageY));
		if (num == uint.MaxValue)
		{
			return false;
		}
		for (int i = 0; i < Mips.Length && i <= texObj.MaxMip; i++)
		{
			texObj.Offsets[i] = MortonCode.GetMipAddress(num, i);
			texObj.Configs.MaxValidOffsetIndex = i;
			Mips[i].BindFinalizer(texObj, texObj.Offsets[i], configs);
		}
		return true;
	}

	public void UnbindFinalizer(VTTextureObject texObj, VTPhysicalTable _physicalTable, VTConfigs configs)
	{
		if (_allocator != null)
		{
			_allocator.Free(texObj.Offsets[0]);
		}
		for (int i = 0; i <= texObj.MaxValidOffsetIndex; i++)
		{
			uint offset = texObj.Offsets[i];
			Mips[i].UnbindFinalizer(texObj, offset, _physicalTable, configs);
		}
	}
}
