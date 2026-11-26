using System;
using System.Collections.Generic;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Rendering;

namespace VirtualTexture;

public class VTUpdater : IDisposable
{
	private VTConfigs _configs;

	private VTFeedbackConfigs _feedbackConfigs;

	private VTIndirectionTable _indirectTable;

	private VTIndirectionUpdater _indirectUpdater;

	private HashSet<int>[] _indirectUpdateSet;

	private RenderTexture _rtForClear;

	private Material _renderPageMat;

	private static readonly int s_VirtualTextureUVTransform = Shader.PropertyToID("_VirtualTextureUVTransform");

	private VTPhysicalTable _physicalTable;

	private VTPageCollector _pageCollector;

	public bool IsValid => _configs != null;

	public VTUpdater(VTConfigs configs, VTIndirectionTable indirection, VTPhysicalTable physical)
	{
		_configs = configs;
		_indirectTable = indirection;
		_physicalTable = physical;
		_indirectUpdateSet = new HashSet<int>[configs.MipNum];
		for (int i = 0; i < _indirectUpdateSet.Length; i++)
		{
			_indirectUpdateSet[i] = new HashSet<int>(1024);
		}
		_indirectUpdater = new VTIndirectionUpdater(configs, indirection);
		_pageCollector = new VTPageCollector(configs, indirection, physical, _indirectUpdater, this);
		_renderPageMat = new Material(configs.RenderPageShader);
		_renderPageMat.enableInstancing = true;
		_rtForClear = new RenderTexture(_indirectTable.Rt);
		_rtForClear.Create();
		ClearIT(_rtForClear);
	}

	public void SetFeedbackConfigs(VTFeedbackConfigs feedbackConfigs)
	{
		_feedbackConfigs = feedbackConfigs;
	}

	public NativeHashMap<uint, int> GetPageKeyToIndexMap()
	{
		return _configs.Data.GetPageKeyToIndexMap();
	}

	public NativeArray<VTPageData> GetPageStatusArray()
	{
		return _configs.Data.GetPageDataArray();
	}

	public NativeArray<VTPageData> GetPageDataArray()
	{
		return _configs.Data.GetPageDataArray();
	}

	public NativeArray<int> GetMipOffsets()
	{
		return _configs.Data.GetMipOffsets();
	}

	public uint GetLayerIndex()
	{
		return _configs.Data.LayerIndex;
	}

	public int GetIndirectionSize()
	{
		return _configs.Data.IndirectionSize;
	}

	public void ProcessLruRefresh(NativeArray<uint4> pages)
	{
		_pageCollector.ProcessLruRefresh(pages);
	}

	public int GetMaxMip()
	{
		return _configs.Data.MaxMip;
	}

	public VTPageCollector GetPageCollector()
	{
		return _pageCollector;
	}

	private void ClearIT(RenderTexture rt)
	{
		CommandBuffer commandBuffer = CommandBufferPool.Get();
		MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
		Vector4[] values = new Vector4[1] { Vector4.one };
		materialPropertyBlock.SetVectorArray(s_VirtualTextureUVTransform, values);
		Matrix4x4[] matrices = new Matrix4x4[1] { Matrix4x4.identity };
		commandBuffer.SetViewProjectionMatrices(Matrix4x4.identity, Matrix4x4.identity);
		for (int i = 0; i < rt.mipmapCount; i++)
		{
			commandBuffer.SetRenderTarget(rt, i);
			commandBuffer.ClearRenderTarget(clearDepth: false, clearColor: true, Color.white);
			commandBuffer.DrawMeshInstanced(VTUtils.fullscreenMesh, 0, _renderPageMat, 0, matrices, 1, materialPropertyBlock);
		}
		Graphics.ExecuteCommandBuffer(commandBuffer);
		CommandBufferPool.Release(commandBuffer);
	}

	public int Process(NativeList<uint4> pages, int maxProcess)
	{
		if (_feedbackConfigs != null && _feedbackConfigs.UseBatchProcessForFlagNone)
		{
			return _pageCollector.ProcessForFlagNoneBatch(pages.AsArray(), maxProcess);
		}
		int num = 0;
		for (int i = 0; i < pages.Length; i++)
		{
			if (num >= maxProcess)
			{
				break;
			}
			uint4 uint5 = pages.get_Item(i);
			num += Process(uint5.x, uint5.y, (int)uint5.z, safetyCheck: false);
		}
		return num;
	}

	public int Process(NativeArray<uint4> pages, int maxProcess)
	{
		if (_feedbackConfigs != null && _feedbackConfigs.UseBatchProcessForFlagNone)
		{
			return _pageCollector.ProcessForFlagNoneBatch(pages, maxProcess);
		}
		int num = 0;
		for (int i = 0; i < pages.Length; i++)
		{
			if (num >= maxProcess)
			{
				break;
			}
			uint4 uint5 = pages.get_Item(i);
			int z = (int)uint5.z;
			if (z >= 0 && z <= _configs.MaxMip)
			{
				num += Process(uint5.x, uint5.y, z, safetyCheck: false);
			}
		}
		return num;
	}

	public void LockAndProcess(int pageIndex)
	{
		_configs.Data.SetPageAlwaysInCache(pageIndex, value: true);
		_pageCollector.ProcessForFlagNone(pageIndex);
	}

	public int Process(uint pageIndexX, uint pageIndexY, int pageMip, bool safetyCheck = true)
	{
		if (safetyCheck && (pageMip < 0 || pageIndexX < 0 || pageIndexY < 0 || pageIndexX >= _indirectTable.TexWidth || pageIndexY >= _indirectTable.TexHeight || pageMip > _configs.MaxMip))
		{
			return 0;
		}
		int pageIndex = _indirectTable.GetPageIndex((int)pageIndexX, (int)pageIndexY, pageMip);
		if (pageIndex < 0)
		{
			return 0;
		}
		return _pageCollector.ProcessForFlagNone(pageIndex);
	}

	public CommandBuffer UpdateIndirectTexture(bool executeImmediately = true)
	{
		return _indirectUpdater.UpdateIndirectTexture(null, _pageCollector, _physicalTable, executeImmediately);
	}

	public void AfterExecute()
	{
		_indirectUpdater.AfterExecute();
	}

	public void UnbindTexObj(VTTextureObject texObj)
	{
	}

	public void OnFinalizerCallback(int pageIndex, Texture[] textures, CommandBuffer cmd, int srcSize, int srcOffsetX = 0, int srcOffsetY = 0)
	{
		VTPageData pageData = _configs.Data.GetPageData(pageIndex);
		if (textures != null && pageData.tileIndex >= 0)
		{
			_pageCollector.SetPageStatus(pageIndex, pageData.alwaysInCache ? LoadFlag.FLAG_IGNORE : LoadFlag.FLAG_LOADED);
			_pageCollector.UpdateCachedPhysData(pageIndex);
			if (_pageCollector.TryGetOldPage(pageIndex, out var oldPageIndex))
			{
				_pageCollector.RemapSubPageIndirect(oldPageIndex);
				_pageCollector.RemoveOldPage(pageIndex);
			}
			_indirectUpdater.AddIndirectUpdatePage(pageIndex, pageData.mip, _pageCollector);
			_pageCollector.AddToPendingSubPageUpdates(pageIndex);
			TileData tileData = _physicalTable.GetTileData(pageData.tileIndex);
			Texture2DArray[] textures2 = _physicalTable.Textures;
			for (int i = 0; i < textures2.Length && i < textures.Length; i++)
			{
				cmd.CopyTexture(textures[i], 0, 0, srcOffsetX, srcOffsetY, srcSize, srcSize, textures2[i], tileData.depth, 0, (int)tileData.rectX, (int)tileData.rectY);
			}
		}
	}

	public void AfterUpdatePages(CommandBuffer cmd)
	{
		_pageCollector.ProcessPendingSubPageUpdates();
		_indirectUpdater.UpdateIndirectTexture(cmd, _pageCollector, _physicalTable, VTGlobalConfigs.ExecuteImmediately);
	}

	public void Dispose()
	{
		if (!IsValid)
		{
			return;
		}
		_configs = null;
		_indirectTable = null;
		if (_indirectUpdateSet != null)
		{
			for (int i = 0; i < _indirectUpdateSet.Length; i++)
			{
				_indirectUpdateSet[i]?.Clear();
			}
			_indirectUpdateSet = null;
		}
		if (_renderPageMat != null)
		{
			UnityEngine.Object.DestroyImmediate(_renderPageMat);
			_renderPageMat = null;
		}
		if (_rtForClear != null)
		{
			_rtForClear.Release();
			_rtForClear = null;
		}
		_physicalTable = null;
		_pageCollector?.Dispose();
		_pageCollector = null;
		_indirectUpdater?.Dispose();
		_indirectUpdater = null;
	}
}
