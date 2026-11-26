using System;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Rendering;

namespace VirtualTexture.Clipmap;

public class ClipObject : IDisposable
{
	private ClipConfigs _configs;

	private ClipDatas _datas;

	private ClipITUpdater _itUpdater;

	private ClipFinalizer _finalizer;

	private ClipPageRenderer _pageRenderer;

	private ClipITModeResolver _itModeResolver = new ClipITModeResolver();

	private Vector4 _VTPrm;

	private float4 _sectorBounds = new float4(float.MaxValue, float.MaxValue, float.MinValue, float.MinValue);

	public ClipConfigs Configs => _configs;

	public ClipDatas Datas => _datas;

	public Vector4 VTPrm => _VTPrm;

	public ClipMemoryStats GetMemoryStats()
	{
		if (_configs == null || _datas == null)
		{
			return null;
		}
		return ClipMemoryProfiler.Profile(_configs, _datas);
	}

	public void Init(ClipConfigs configs, VTConfigs vtConfigs, RVTConfigs rvtConfigs, Rect worldBounds, Material terrainMaterial, Material fallbackMaterial, int pagePass)
	{
		VTManager.Inst.EnsureFeatureInitialized();
		ClipGlobalConfigs.IsMobile = vtConfigs.IsMobile;
		_configs = configs;
		_datas = new ClipDatas();
		ClipInitSystem.Init(_configs, _datas);
		ClipInitSystem.CreateIT(_configs, _datas);
		_itUpdater = new ClipITUpdater();
		_itUpdater.Init(_datas);
		if (rvtConfigs.FinalizerIdleThreshold == -1)
		{
			ClipInitSystem.CreateFinalizer(_datas, vtConfigs, rvtConfigs);
		}
		else
		{
			_datas.FinalizerDatas = new ClipFinalizerDatas();
		}
		_finalizer = new ClipFinalizer(_datas, _configs, vtConfigs, rvtConfigs);
		if (ClipGlobalConfigs.EffectiveUseAtlas(_configs.UseAtlas) && rvtConfigs.FinalizerIdleThreshold == -1)
		{
			_finalizer.EnsureAtlasResources(_configs.AtlasGridSize);
		}
		_pageRenderer = new ClipPageRenderer();
		_pageRenderer.Init(_configs, _finalizer, terrainMaterial, fallbackMaterial, pagePass, worldBounds);
		int width = _datas.PageDatas.IndirectionTexture.width;
		int pageWorldSize = _configs.PageWorldSize;
		int num = width * pageWorldSize;
		_VTPrm = new Vector4(num, num, width, _configs.PhysicalTextureSize / _configs.TileSizeWithBoarder);
	}

	public void Update(float3 cameraPosition)
	{
		if (_configs != null && _datas != null && _finalizer != null)
		{
			float3 originPos = _configs.terrainConfigs.OriginPos;
			float3 terrainPos = cameraPosition - originPos;
			if (VTGlobalConfigs.ForceRefreshAllPages)
			{
				ForceResetAllPages();
			}
			_datas.PageTempDatas.DrawPageIndices.Clear();
			_datas.PageTempDatas.FallbackPageIndices.Clear();
			ClipPageSystem.UpdatePages(_configs, _datas, cameraPosition, _sectorBounds);
			bool flag = _itModeResolver.Resolve(_configs, _datas.PageTempDatas, VTGlobalConfigs.ForceRefreshAllPages);
			if (flag)
			{
				_itUpdater.ResetClearPagesBookkeeping(_datas);
				ProcessClipmapPages(flag, terrainPos);
			}
			else
			{
				_itUpdater.BeginITUpdate();
				_itUpdater.CollectEvictPagesIT(_configs, _datas);
				_itUpdater.CollectClearPagesIT(_configs, _datas);
				ProcessClipmapPages(flag, terrainPos);
				_itUpdater.EndITUpdate();
			}
			bool hasDrawPages = _datas.PageTempDatas.DrawPageIndices.Length > 0 || _datas.PageTempDatas.FallbackPageIndices.Length > 0;
			_finalizer?.TickIdleCheck(hasDrawPages);
		}
	}

	public void SetMaterial(Material terrainMaterial, Material fallbackMaterial)
	{
		_pageRenderer.SetMaterial(terrainMaterial, fallbackMaterial, _datas, _VTPrm, _configs);
	}

	public void UpdateSectorBounds(float4 sectorBounds)
	{
		_sectorBounds = sectorBounds;
		_pageRenderer.UpdateSectorBounds(sectorBounds);
	}

	public void Dispose()
	{
		if (_configs != null && _datas != null)
		{
			ClipInitSystem.Dispose(_configs, _datas);
		}
		_itUpdater = null;
		if (_finalizer != null)
		{
			_finalizer.Dispose();
			_finalizer = null;
		}
		_pageRenderer = null;
	}

	private void ProcessClipmapPages(bool isRebuildMode, float3 terrainPos)
	{
		if (_pageRenderer == null || _pageRenderer.RenderConfigs == null || _pageRenderer.RenderConfigs.Mat == null)
		{
			return;
		}
		NativeList<int> drawPageIndices = _datas.PageTempDatas.DrawPageIndices;
		NativeList<int> fallbackPageIndices = _datas.PageTempDatas.FallbackPageIndices;
		if (drawPageIndices.Length > 0 || fallbackPageIndices.Length > 0)
		{
			CommandBuffer cmd = CommandBufferPool.Get("Clipmap PT+IT Update");
			_pageRenderer.DrawPages(cmd, _datas, drawPageIndices);
			if (isRebuildMode)
			{
				_itUpdater.RebuildIndirectionTexture(cmd, _configs, terrainPos);
			}
			else
			{
				_itUpdater.CollectLoadedPagesIT(_configs, _datas, drawPageIndices);
				_itUpdater.CollectFallbackPagesIT(_configs, _datas, fallbackPageIndices);
				_itUpdater.DispatchITUpdate(cmd, _datas.PageDatas.IndirectionId);
			}
			SubmitCommandBuffer(cmd);
			_datas.PageTempDatas.AddPages.Clear();
			_datas.PageTempDatas.PendingPages.Clear();
		}
	}

	private static void SubmitCommandBuffer(CommandBuffer cmd)
	{
		if (VTFinalizerFeature.Instance != null)
		{
			VTFinalizerFeature.Instance.AddPendingCommand(cmd);
			return;
		}
		Graphics.ExecuteCommandBuffer(cmd);
		cmd.Clear();
		CommandBufferPool.Release(cmd);
	}

	private void ForceResetAllPages()
	{
		NativeArray<ClipPageData> pages = _datas.PageDatas.Pages;
		for (int i = 0; i < pages.Length; i++)
		{
			ClipPageData value = pages.get_Item(i);
			if (value.Status != EClipPageStatus.None)
			{
				if (value.WorldCoord.x != int.MaxValue && value.WorldCoord.y != int.MaxValue)
				{
					value.OldWorldCoord = value.WorldCoord;
				}
				value.Status = EClipPageStatus.None;
				pages.set_Item(i, value);
			}
		}
	}
}
