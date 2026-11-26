using System.Runtime.InteropServices;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;

namespace VirtualTexture.Clipmap;

public static class ClipInitSystem
{
	public static void Init(ClipConfigs configs, ClipDatas datas)
	{
		using (ClipProfilerHelper.Init.Auto())
		{
			CreatePage(configs, datas);
			CreateTile(configs, datas);
		}
	}

	public static void Dispose(ClipConfigs configs, ClipDatas datas)
	{
		using (ClipProfilerHelper.InitDispose.Auto())
		{
			DisposePage(datas);
			DisposeTile(datas);
			DisposeIT(datas);
			DisposeFinalizer(datas);
		}
	}

	public static void CreateIT(ClipConfigs configs, ClipDatas datas)
	{
		if (datas.ITDatas != null)
		{
			DisposeIT(datas);
		}
		ClipITDatas clipITDatas = new ClipITDatas();
		int indirectionSize = configs.IndirectionSize;
		int num = indirectionSize * indirectionSize;
		clipITDatas.ITComputeShader = configs.ITComputeShader;
		clipITDatas.WriteITKernel = configs.ITComputeShader.FindKernel("CSWriteIT");
		clipITDatas.RequestBufferCapacity = num;
		clipITDatas.RequestBuffer = new ComputeBuffer(num, Marshal.SizeOf<ITWriteRequest>());
		clipITDatas.ITSize = indirectionSize;
		datas.ITDatas = clipITDatas;
		datas.ITTempDatas = new ClipITTempDatas();
		datas.ITTempDatas.WriteRequests = new NativeList<ITWriteRequest>(num, Allocator.Persistent);
		datas.ITTempDatas.FrameActive = false;
	}

	public static void DisposeIT(ClipDatas datas)
	{
		if (datas.ITDatas != null)
		{
			if (datas.ITDatas.RequestBuffer != null)
			{
				datas.ITDatas.RequestBuffer.Release();
				datas.ITDatas.RequestBuffer = null;
			}
			datas.ITDatas = null;
		}
		if (datas.ITTempDatas != null)
		{
			if (datas.ITTempDatas.WriteRequests.IsCreated)
			{
				datas.ITTempDatas.WriteRequests.Dispose();
			}
			datas.ITTempDatas = null;
		}
	}

	public static void CreateFinalizer(ClipDatas datas, VTConfigs vtConfigs, RVTConfigs rvtConfigs)
	{
		ClipFinalizerDatas finalizerDatas = datas.FinalizerDatas;
		if (finalizerDatas != null && finalizerDatas.Encoder != null)
		{
			ReleaseRTOnly(finalizerDatas);
			CreateFinalizerRT(finalizerDatas, vtConfigs);
			finalizerDatas.Encoder.UpdateSourceTextures(finalizerDatas.RT);
			return;
		}
		if (datas.FinalizerDatas != null)
		{
			DisposeFinalizer(datas);
		}
		finalizerDatas = new ClipFinalizerDatas();
		CreateFinalizerRT(finalizerDatas, vtConfigs);
		int2 int5 = new int2(vtConfigs.TileSizeWithBoarder, vtConfigs.TileSizeWithBoarder);
		finalizerDatas.Encoder = new UnifiedFormatEncoder();
		finalizerDatas.Encoder.Init(rvtConfigs.CompressShader, vtConfigs.UseMobileFormats, vtConfigs.Formats, finalizerDatas.RT, int5.x, int5.y, rvtConfigs.EnableEncoderOptimized);
		datas.FinalizerDatas = finalizerDatas;
	}

	public static void DisposeFinalizer(ClipDatas datas)
	{
		ReleaseFinalizerResources(datas);
		datas.FinalizerDatas = null;
	}

	public static void ReleaseFinalizerResources(ClipDatas datas)
	{
		if (datas.FinalizerDatas != null)
		{
			ClipFinalizerDatas finalizerDatas = datas.FinalizerDatas;
			ReleaseAtlasRTOnly(finalizerDatas);
			ReleaseRTOnly(finalizerDatas);
			finalizerDatas.IdleFrameCount = 0;
		}
	}

	public static void EnsureAtlasResources(ClipDatas datas, VTConfigs vtConfigs, RVTConfigs rvtConfigs, int atlasGridSize)
	{
		ClipFinalizerDatas finalizerDatas = datas.FinalizerDatas;
		if (finalizerDatas != null && finalizerDatas.AtlasRT == null)
		{
			bool flag = finalizerDatas.AtlasEncoder != null;
			ReleaseAtlasRTOnly(finalizerDatas);
			int tileSizeWithBoarder = vtConfigs.TileSizeWithBoarder;
			int tileSizeWithBoarder2 = vtConfigs.TileSizeWithBoarder;
			int width = tileSizeWithBoarder * atlasGridSize;
			int height = tileSizeWithBoarder2 * atlasGridSize;
			GraphicsFormat[] formats = vtConfigs.Formats;
			finalizerDatas.AtlasRT = new RenderTexture[formats.Length];
			finalizerDatas.AtlasRTIds = new RenderTargetIdentifier[formats.Length];
			for (int i = 0; i < formats.Length; i++)
			{
				finalizerDatas.AtlasRT[i] = new RenderTexture(width, height, (i == 0) ? 24 : 0, GraphicsFormat.R8G8B8A8_UNorm)
				{
					enableRandomWrite = false,
					useMipMap = false,
					filterMode = FilterMode.Point,
					wrapMode = TextureWrapMode.Clamp,
					name = "Clipmap Atlas RT " + i
				};
				finalizerDatas.AtlasRT[i].Create();
				finalizerDatas.AtlasRTIds[i] = new RenderTargetIdentifier(finalizerDatas.AtlasRT[i]);
			}
			if (flag)
			{
				finalizerDatas.AtlasEncoder.UpdateSourceTextures(finalizerDatas.AtlasRT);
				return;
			}
			finalizerDatas.AtlasEncoder = new UnifiedFormatEncoder();
			finalizerDatas.AtlasEncoder.Init(rvtConfigs.CompressShader, vtConfigs.UseMobileFormats, vtConfigs.Formats, finalizerDatas.AtlasRT, width, height, rvtConfigs.EnableEncoderOptimized);
		}
	}

	private static void CreateFinalizerRT(ClipFinalizerDatas finalizerDatas, VTConfigs vtConfigs)
	{
		int2 int5 = new int2(vtConfigs.TileSizeWithBoarder, vtConfigs.TileSizeWithBoarder);
		GraphicsFormat[] formats = vtConfigs.Formats;
		finalizerDatas.RT = new RenderTexture[formats.Length];
		finalizerDatas.RTIds = new RenderTargetIdentifier[formats.Length];
		for (int i = 0; i < formats.Length; i++)
		{
			finalizerDatas.RT[i] = new RenderTexture(int5.x, int5.y, (i == 0) ? 24 : 0, GraphicsFormat.R8G8B8A8_UNorm)
			{
				enableRandomWrite = false,
				useMipMap = false,
				filterMode = FilterMode.Point,
				wrapMode = TextureWrapMode.Clamp
			};
			finalizerDatas.RT[i].Create();
			finalizerDatas.RTIds[i] = new RenderTargetIdentifier(finalizerDatas.RT[i]);
		}
	}

	private static void ReleaseRTOnly(ClipFinalizerDatas fd)
	{
		if (fd.RT == null)
		{
			return;
		}
		for (int i = 0; i < fd.RT.Length; i++)
		{
			if (fd.RT[i] != null)
			{
				fd.RT[i].Release();
				fd.RT[i] = null;
			}
		}
		fd.RT = null;
		fd.RTIds = null;
	}

	private static void ReleaseAtlasRTOnly(ClipFinalizerDatas fd)
	{
		if (fd.AtlasRT == null)
		{
			return;
		}
		for (int i = 0; i < fd.AtlasRT.Length; i++)
		{
			if (fd.AtlasRT[i] != null)
			{
				fd.AtlasRT[i].Release();
				fd.AtlasRT[i] = null;
			}
		}
		fd.AtlasRT = null;
		fd.AtlasRTIds = null;
	}

	private static void DisposeAtlasResources(ClipFinalizerDatas finalizerDatas)
	{
		if (finalizerDatas.AtlasRT != null)
		{
			for (int i = 0; i < finalizerDatas.AtlasRT.Length; i++)
			{
				if (finalizerDatas.AtlasRT[i] != null)
				{
					finalizerDatas.AtlasRT[i].Release();
					finalizerDatas.AtlasRT[i] = null;
				}
			}
			finalizerDatas.AtlasRT = null;
			finalizerDatas.AtlasRTIds = null;
		}
		if (finalizerDatas.AtlasEncoder != null)
		{
			finalizerDatas.AtlasEncoder.Dispose();
			finalizerDatas.AtlasEncoder = null;
		}
	}

	private static void CreatePage(ClipConfigs configs, ClipDatas datas)
	{
		using (ClipProfilerHelper.InitCreatePage.Auto())
		{
			if (datas.PageDatas != null)
			{
				DisposePage(datas);
			}
			datas.PageDatas = new ClipPageDatas();
			ClipPageDatas pageDatas = datas.PageDatas;
			_ = configs.terrainConfigs.SectorSize;
			int indirectionSize = configs.IndirectionSize;
			pageDatas.IndirectionTexture = new RenderTexture(indirectionSize, indirectionSize, 0, GraphicsFormat.R8G8B8A8_UNorm)
			{
				enableRandomWrite = true,
				useMipMap = false,
				filterMode = FilterMode.Point,
				wrapMode = TextureWrapMode.Repeat,
				name = "Clipmap IT"
			};
			pageDatas.IndirectionTexture.Create();
			pageDatas.IndirectionId = new RenderTargetIdentifier(pageDatas.IndirectionTexture);
			CommandBuffer commandBuffer = CommandBufferPool.Get("Clipmap IT Init");
			commandBuffer.SetRenderTarget(pageDatas.IndirectionTexture);
			commandBuffer.ClearRenderTarget(clearDepth: false, clearColor: true, Color.white);
			Graphics.ExecuteCommandBuffer(commandBuffer);
			commandBuffer.Clear();
			CommandBufferPool.Release(commandBuffer);
			pageDatas.Mips = new NativeArray<ClipMips>(configs.MaxMip + 1, Allocator.Persistent);
			int skipMipMask = configs.GetSkipMipMask();
			int num = 0;
			for (int i = 0; i <= configs.MaxMip; i++)
			{
				int loadRange = configs.GetLoadRange(i);
				int num2 = loadRange * 2 + 2;
				int num3 = num2 * num2;
				ClipMips value = new ClipMips
				{
					Mip = i,
					LoadRange = loadRange
				};
				if (((skipMipMask >> i) & 1) != 0)
				{
					value.PageNum = 0;
					value.PageOffset = num;
				}
				else
				{
					value.PageNum = num3;
					value.PageOffset = num;
					num += num3;
				}
				pageDatas.Mips.set_Item(i, value);
			}
			pageDatas.Pages = new NativeArray<ClipPageData>(num, Allocator.Persistent);
			int num4 = 0;
			for (int j = 0; j <= configs.MaxMip; j++)
			{
				ClipMips clipMips = pageDatas.Mips.get_Item(j);
				if (((skipMipMask >> j) & 1) == 0)
				{
					int num5 = configs.GetLoadRange(j) * 2 + 2;
					for (int k = 0; k < clipMips.PageNum; k++)
					{
						int num6 = clipMips.PageOffset + k;
						ClipPageData value2 = new ClipPageData
						{
							Mip = j,
							Status = EClipPageStatus.None,
							WorldCoord = new int2(int.MaxValue, int.MaxValue),
							OldWorldCoord = new int2(int.MaxValue, int.MaxValue),
							SelfIndex = num6,
							TargetTileIndex = num4,
							ParentIndex = -1,
							OverrideTileIndex = -1
						};
						int x = k % num5;
						int y = k / num5;
						value2.LocalCoord = new int2(x, y);
						pageDatas.Pages.set_Item(num6, value2);
						num4++;
					}
				}
			}
			datas.PageDatas = pageDatas;
			datas.PageTempDatas = new ClipPageTempDatas();
			datas.PageTempDatas.AddPages = new NativeList<int>(num / 2, Allocator.Persistent);
			datas.PageTempDatas.ClearPages = new NativeList<int>(num / 4, Allocator.Persistent);
			datas.PageTempDatas.PendingPages = new NativeList<int>(num / 4, Allocator.Persistent);
			datas.PageTempDatas.EvictPages = new NativeList<int>(num / 4, Allocator.Persistent);
			datas.PageTempDatas.DrawPageIndices = new NativeList<int>(num / 2, Allocator.Persistent);
			datas.PageTempDatas.FallbackPageIndices = new NativeList<int>(num / 4, Allocator.Persistent);
		}
	}

	private static void DisposePage(ClipDatas datas)
	{
		if (datas.PageDatas != null)
		{
			if (datas.PageDatas.Pages.IsCreated)
			{
				datas.PageDatas.Pages.Dispose();
			}
			if (datas.PageDatas.Mips.IsCreated)
			{
				datas.PageDatas.Mips.Dispose();
			}
			if (datas.PageDatas.IndirectionTexture != null)
			{
				datas.PageDatas.IndirectionTexture.Release();
				Object.Destroy(datas.PageDatas.IndirectionTexture);
				datas.PageDatas.IndirectionTexture = null;
				datas.PageDatas.IndirectionId = 0;
			}
		}
		if (datas.PageTempDatas != null)
		{
			if (datas.PageTempDatas.AddPages.IsCreated)
			{
				datas.PageTempDatas.AddPages.Dispose();
			}
			if (datas.PageTempDatas.ClearPages.IsCreated)
			{
				datas.PageTempDatas.ClearPages.Dispose();
			}
			if (datas.PageTempDatas.PendingPages.IsCreated)
			{
				datas.PageTempDatas.PendingPages.Dispose();
			}
			if (datas.PageTempDatas.EvictPages.IsCreated)
			{
				datas.PageTempDatas.EvictPages.Dispose();
			}
			if (datas.PageTempDatas.DrawPageIndices.IsCreated)
			{
				datas.PageTempDatas.DrawPageIndices.Dispose();
			}
			if (datas.PageTempDatas.FallbackPageIndices.IsCreated)
			{
				datas.PageTempDatas.FallbackPageIndices.Dispose();
			}
		}
	}

	private static void CreateTile(ClipConfigs configs, ClipDatas datas)
	{
		using (ClipProfilerHelper.InitCreateTile.Auto())
		{
			if (datas.TileDatas != null && datas.TileDatas.Tiles.IsCreated)
			{
				DisposeTile(datas);
			}
			int length = datas.PageDatas.Pages.Length;
			int num = Mathf.CeilToInt((float)configs.PhysicalTextureSize / (float)configs.TileSizeWithBoarder);
			int num2 = num * configs.TileSizeWithBoarder;
			int num3 = num * num;
			int depth = (length + num3 - 1) / num3;
			ClipTileDatas clipTileDatas = new ClipTileDatas();
			clipTileDatas.Tiles = new NativeArray<ClipTileData>(length, Allocator.Persistent);
			for (int i = 0; i < length; i++)
			{
				ClipTileData value = default;
				value.SelfIndex = i;
				value.PageIndex = i;
				value.Status = ClipTileStatus.None;
				int num4 = i % num3;
				value.TileX = (byte)(num4 % num);
				value.TileY = (byte)(num4 / num);
				value.Depth = (byte)(i / num3);
				value.FTileX = ((float)(int)value.TileX + 0.5f) / (float)num;
				value.FTileY = ((float)(int)value.TileY + 0.5f) / (float)num;
				value.FDepth = (int)value.Depth;
				clipTileDatas.Tiles.set_Item(i, value);
			}
			datas.TileDatas = clipTileDatas;
			GraphicsFormat[] array = configs.Formats ?? new GraphicsFormat[1] { GraphicsFormat.R8G8B8A8_UNorm };
			Texture2DArray[] array2 = new Texture2DArray[array.Length];
			RenderTargetIdentifier[] array3 = new RenderTargetIdentifier[array.Length];
			for (int j = 0; j < array.Length; j++)
			{
				Texture2DArray texture2DArray = new Texture2DArray(num2, num2, depth, array[j], TextureCreationFlags.None);
				texture2DArray.filterMode = FilterMode.Bilinear;
				texture2DArray.wrapMode = TextureWrapMode.Clamp;
				texture2DArray.name = "Clipmap PT " + j;
				array2[j] = texture2DArray;
				array3[j] = new RenderTargetIdentifier(texture2DArray);
			}
			datas.PhysicalTextures = array2;
			datas.PhysicalIds = array3;
			configs.PhysicalTextureSize = num2;
		}
	}

	private static void DisposeTile(ClipDatas datas)
	{
		if (datas.TileDatas != null && datas.TileDatas.Tiles.IsCreated)
		{
			datas.TileDatas.Tiles.Dispose();
		}
		if (datas.PhysicalTextures == null)
		{
			return;
		}
		for (int i = 0; i < datas.PhysicalTextures.Length; i++)
		{
			if (datas.PhysicalTextures[i] != null)
			{
				Object.Destroy(datas.PhysicalTextures[i]);
				datas.PhysicalTextures[i] = null;
			}
		}
		datas.PhysicalTextures = null;
		datas.PhysicalIds = null;
	}
}
