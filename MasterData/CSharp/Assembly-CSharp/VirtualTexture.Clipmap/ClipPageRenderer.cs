using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Rendering;

namespace VirtualTexture.Clipmap;

public class ClipPageRenderer
{
	private struct PageUVParams
	{
		public Vector4 LocalBounds;

		public Vector4 UVPrm;
	}

	private ClipConfigs _configs;

	private ClipFinalizer _finalizer;

	private VTRenderConfigs _renderConfigs;

	private Rect _worldBounds;

	private float4 _sectorBounds;

	private static readonly int _LocalBoundsID = Shader.PropertyToID("_LocalBounds");

	private static readonly int _UVPrmID = Shader.PropertyToID("_UVPrm");

	private static readonly int _WorldBoundsID = Shader.PropertyToID("_WorldBounds");

	public VTRenderConfigs RenderConfigs => _renderConfigs;

	public void Init(ClipConfigs configs, ClipFinalizer finalizer, Material terrainMaterial, Material fallbackMaterial, int pagePass, Rect worldBounds)
	{
		_configs = configs;
		_finalizer = finalizer;
		_worldBounds = worldBounds;
		_renderConfigs = CreateClipmapRenderConfigs(terrainMaterial, fallbackMaterial, pagePass, worldBounds);
	}

	public void SetupPageUV(ClipDatas datas, ClipPageData page)
	{
		PageUVParams pageUVParams = ComputePageUVParams(page);
		_renderConfigs.Block.SetVector(_LocalBoundsID, pageUVParams.LocalBounds);
		_renderConfigs.Block.SetVector(_UVPrmID, pageUVParams.UVPrm);
	}

	public void SetupPageUVToBlock(MaterialPropertyBlock block, ClipDatas datas, ClipPageData page)
	{
		PageUVParams pageUVParams = ComputePageUVParams(page);
		block.SetVector(_LocalBoundsID, pageUVParams.LocalBounds);
		block.SetVector(_UVPrmID, pageUVParams.UVPrm);
		block.SetVector(_WorldBoundsID, new Vector4(_worldBounds.width, _worldBounds.height, _worldBounds.xMin, _worldBounds.yMin));
	}

	private PageUVParams ComputePageUVParams(ClipPageData page)
	{
		float num = _configs.terrainConfigs.SectorSize;
		float xMin = _worldBounds.xMin;
		float yMin = _worldBounds.yMin;
		int num2 = Mathf.FloorToInt(page.WorldRect.xMin / num);
		int num3 = Mathf.FloorToInt(page.WorldRect.yMin / num);
		float num4 = xMin + (float)num2 * num;
		float num5 = yMin + (float)num3 * num;
		Vector4 localBounds = new Vector4(num, num, num4, num5);
		Vector4 uVPrm = ComputeClipmapSectorUVPrm(page, num, num4, num5);
		return new PageUVParams
		{
			LocalBounds = localBounds,
			UVPrm = uVPrm
		};
	}

	public void DrawPage(CommandBuffer cmd, ClipDatas datas, ClipPageData page)
	{
		using (ClipProfilerHelper.PageRendererDrawPage.Auto())
		{
			ClipTileData tile = datas.TileDatas.Tiles.get_Item(page.TargetTileIndex);
			SetupPageUV(datas, page);
			_finalizer.DrawPage(cmd, page, tile, _renderConfigs, datas.PhysicalIds);
		}
	}

	public void DrawPages(CommandBuffer cmd, ClipDatas datas, NativeList<int> drawPageIndices)
	{
		using (ClipProfilerHelper.PageRendererDrawPages.Auto())
		{
			NativeArray<ClipPageData> pages = datas.PageDatas.Pages;
			int atlasCapacity = _finalizer.AtlasCapacity;
			if (!ClipGlobalConfigs.EffectiveUseAtlas(_configs.UseAtlas) || drawPageIndices.Length <= 2 || atlasCapacity <= 1)
			{
				using (ClipProfilerHelper.PageRendererDrawPagesSingle.Auto())
				{
					for (int i = 0; i < drawPageIndices.Length; i++)
					{
						DrawPage(cmd, datas, pages.get_Item(drawPageIndices.get_Item(i)));
					}
					return;
				}
			}
			using (ClipProfilerHelper.PageRendererDrawPagesAtlas.Auto())
			{
				int num;
				for (int j = 0; j < drawPageIndices.Length; j += num)
				{
					num = Mathf.Min(atlasCapacity, drawPageIndices.Length - j);
					_finalizer.DrawPagesAtlas(cmd, datas, drawPageIndices, j, num, this);
				}
			}
		}
	}

	public void UpdateSectorBounds(float4 sectorBounds)
	{
		_sectorBounds = sectorBounds;
	}

	public void SetMaterial(Material terrainMaterial, Material fallbackMaterial, ClipDatas datas, Vector4 vtPrm, ClipConfigs configs)
	{
		if (_renderConfigs != null)
		{
			_renderConfigs.Mat = terrainMaterial;
			_renderConfigs.FallbackMat = fallbackMaterial;
		}
		terrainMaterial.SetTexture("_ITTex", datas.PageDatas.IndirectionTexture);
		for (int i = 0; i < datas.PhysicalTextures.Length; i++)
		{
			terrainMaterial.SetTexture($"_PTTex{i}", datas.PhysicalTextures[i]);
		}
		terrainMaterial.SetVector("_VTPrm", vtPrm);
		terrainMaterial.SetVector("_BoarderPrm", configs.BoarderPrm);
	}

	private Vector4 ComputeClipmapSectorUVPrm(ClipPageData page, float sectorSize, float sectorWorldXMin, float sectorWorldYMin)
	{
		int boarderSize = _configs.BoarderSize;
		int tileSize = _configs.TileSize;
		float width = page.WorldRect.width;
		float height = page.WorldRect.height;
		float num = width * (float)boarderSize / (float)tileSize;
		float num2 = height * (float)boarderSize / (float)tileSize;
		float xMin = _worldBounds.xMin;
		float yMin = _worldBounds.yMin;
		float num3 = page.WorldRect.xMin + xMin - num;
		float num4 = page.WorldRect.yMin + yMin - num2;
		float num5 = width + num * 2f;
		float num6 = height + num2 * 2f;
		float x = num5 / sectorSize;
		float y = num6 / sectorSize;
		float z = (num3 - sectorWorldXMin) / sectorSize;
		float w = (num4 - sectorWorldYMin) / sectorSize;
		return new Vector4(x, y, z, w);
	}

	private VTRenderConfigs CreateClipmapRenderConfigs(Material terrainMaterial, Material fallbackMaterial, int pagePass, Rect worldBounds)
	{
		VTRenderConfigs vTRenderConfigs = new VTRenderConfigs();
		vTRenderConfigs.Mat = terrainMaterial;
		vTRenderConfigs.FallbackMat = fallbackMaterial;
		vTRenderConfigs.RenderPass = pagePass;
		vTRenderConfigs.Block = new MaterialPropertyBlock();
		vTRenderConfigs.Block.SetVector(_WorldBoundsID, new Vector4(worldBounds.width, worldBounds.height, worldBounds.xMin, worldBounds.yMin));
		return vTRenderConfigs;
	}
}
