using System.Runtime.InteropServices;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine;
using UnityEngine.Experimental.Rendering;

namespace VirtualTexture.Clipmap;

public static class ClipMemoryProfiler
{
	public static ClipMemoryStats Profile(ClipConfigs configs, ClipDatas datas)
	{
		ClipMemoryStats clipMemoryStats = new ClipMemoryStats();
		if (datas.PageDatas != null)
		{
			ClipPageDatas pageDatas = datas.PageDatas;
			if (pageDatas.Pages.IsCreated)
			{
				int num = UnsafeUtility.SizeOf<ClipPageData>();
				long sizeBytes = pageDatas.Pages.Length * num;
				clipMemoryStats.Add("Pages", "CPU/NativeArray", sizeBytes, "{0} × {1}B", pageDatas.Pages.Length, num);
			}
			if (pageDatas.Mips.IsCreated)
			{
				int num2 = UnsafeUtility.SizeOf<ClipMips>();
				long sizeBytes2 = pageDatas.Mips.Length * num2;
				clipMemoryStats.Add("Mips", "CPU/NativeArray", sizeBytes2, "{0} × {1}B", pageDatas.Mips.Length, num2);
			}
			if (pageDatas.IndirectionTexture != null)
			{
				RenderTexture indirectionTexture = pageDatas.IndirectionTexture;
				long sizeBytes3 = ComputeSize(indirectionTexture.width, indirectionTexture.height, 1, indirectionTexture.graphicsFormat);
				clipMemoryStats.Add("IndirectionTexture", "GPU/RenderTexture", sizeBytes3, "{0}×{1} {2}", indirectionTexture.width, indirectionTexture.height, indirectionTexture.graphicsFormat);
			}
		}
		if (datas.PageTempDatas != null)
		{
			ClipPageTempDatas pageTempDatas = datas.PageTempDatas;
			int elementSize = UnsafeUtility.SizeOf<int>();
			AddNativeList(clipMemoryStats, "AddPages", pageTempDatas.AddPages, elementSize);
			AddNativeList(clipMemoryStats, "ClearPages", pageTempDatas.ClearPages, elementSize);
			AddNativeList(clipMemoryStats, "PendingPages", pageTempDatas.PendingPages, elementSize);
			AddNativeList(clipMemoryStats, "EvictPages", pageTempDatas.EvictPages, elementSize);
			AddNativeList(clipMemoryStats, "DrawPageIndices", pageTempDatas.DrawPageIndices, elementSize);
			AddNativeList(clipMemoryStats, "FallbackPageIndices", pageTempDatas.FallbackPageIndices, elementSize);
		}
		if (datas.TileDatas != null && datas.TileDatas.Tiles.IsCreated)
		{
			int num3 = UnsafeUtility.SizeOf<ClipTileData>();
			long sizeBytes4 = datas.TileDatas.Tiles.Length * num3;
			clipMemoryStats.Add("Tiles", "CPU/NativeArray", sizeBytes4, "{0} × {1}B", datas.TileDatas.Tiles.Length, num3);
		}
		if (datas.PhysicalTextures != null)
		{
			for (int i = 0; i < datas.PhysicalTextures.Length; i++)
			{
				Texture2DArray texture2DArray = datas.PhysicalTextures[i];
				if (texture2DArray != null)
				{
					long sizeBytes5 = ComputeSize(texture2DArray.width, texture2DArray.height, texture2DArray.depth, texture2DArray.format);
					clipMemoryStats.Add($"PT[{i}]", "GPU/Texture2DArray", sizeBytes5, "{0}×{1}×{2} {3}", texture2DArray.width, texture2DArray.height, texture2DArray.depth, texture2DArray.format);
				}
			}
		}
		if (datas.ITDatas != null && datas.ITDatas.RequestBuffer != null)
		{
			ComputeBuffer requestBuffer = datas.ITDatas.RequestBuffer;
			int num4 = Marshal.SizeOf<ITWriteRequest>();
			long sizeBytes6 = requestBuffer.count * num4;
			clipMemoryStats.Add("IT RequestBuffer", "GPU/ComputeBuffer", sizeBytes6, "{0} × {1}B", requestBuffer.count, num4);
		}
		if (datas.ITTempDatas != null)
		{
			AddNativeList(clipMemoryStats, "IT WriteRequests", datas.ITTempDatas.WriteRequests, Marshal.SizeOf<ITWriteRequest>());
		}
		if (datas.FinalizerDatas != null)
		{
			ClipFinalizerDatas finalizerDatas = datas.FinalizerDatas;
			if (finalizerDatas.RT != null)
			{
				for (int j = 0; j < finalizerDatas.RT.Length; j++)
				{
					if (finalizerDatas.RT[j] != null)
					{
						RenderTexture renderTexture = finalizerDatas.RT[j];
						long sizeBytes7 = ComputeSize(renderTexture.width, renderTexture.height, 1, renderTexture.graphicsFormat);
						clipMemoryStats.Add($"PageRT[{j}]", "GPU/RenderTexture", sizeBytes7, "{0}×{1} {2}", renderTexture.width, renderTexture.height, renderTexture.graphicsFormat);
					}
				}
			}
			if (finalizerDatas.AtlasRT != null)
			{
				for (int k = 0; k < finalizerDatas.AtlasRT.Length; k++)
				{
					if (finalizerDatas.AtlasRT[k] != null)
					{
						RenderTexture renderTexture2 = finalizerDatas.AtlasRT[k];
						long sizeBytes8 = ComputeSize(renderTexture2.width, renderTexture2.height, 1, renderTexture2.graphicsFormat);
						clipMemoryStats.Add($"AtlasRT[{k}]", "GPU/RenderTexture", sizeBytes8, "{0}×{1} {2}", renderTexture2.width, renderTexture2.height, renderTexture2.graphicsFormat);
					}
				}
			}
			if (finalizerDatas.Encoder != null)
			{
				AddEncoderBuffers(clipMemoryStats, "PageEncoder", finalizerDatas.Encoder);
			}
			if (finalizerDatas.AtlasEncoder != null)
			{
				AddEncoderBuffers(clipMemoryStats, "AtlasEncoder", finalizerDatas.AtlasEncoder);
			}
			clipMemoryStats.Add("FinalizerIdleFrames", "CPU/State", finalizerDatas.IdleFrameCount, "IdleFrameCount={0}", finalizerDatas.IdleFrameCount);
			clipMemoryStats.Add("FinalizerResourcesCreated", "CPU/State", finalizerDatas.IsResourcesCreated ? 1 : 0, "IsResourcesCreated={0}", finalizerDatas.IsResourcesCreated);
		}
		return clipMemoryStats;
	}

	public static ClipMemoryStats Estimate(ClipConfigs configs, bool isMobile = false)
	{
		ClipMemoryStats clipMemoryStats = new ClipMemoryStats();
		int indirectionSize = configs.IndirectionSize;
		int tileSizeWithBoarder = configs.TileSizeWithBoarder;
		int maxMip = configs.MaxMip;
		int skipMipMask = configs.GetSkipMipMask();
		int num = 0;
		int num2 = 0;
		for (int i = 0; i <= maxMip; i++)
		{
			if ((skipMipMask & (1 << i)) == 0)
			{
				int num3 = configs.GetLoadRange(i) * 2 + 2;
				num += num3 * num3;
				num2++;
			}
		}
		int num4 = UnsafeUtility.SizeOf<ClipPageData>();
		clipMemoryStats.Add("Pages", "CPU/NativeArray", (long)num * (long)num4, "{0} × {1}B", num, num4);
		int num5 = UnsafeUtility.SizeOf<ClipMips>();
		clipMemoryStats.Add("Mips", "CPU/NativeArray", (long)(maxMip + 1) * (long)num5, "{0} × {1}B", maxMip + 1, num5);
		clipMemoryStats.Add("AddPages", "CPU/NativeList", (long)(num / 2) * 4L, "{0} × 4B", num / 2);
		clipMemoryStats.Add("ClearPages", "CPU/NativeList", (long)(num / 4) * 4L, "{0} × 4B", num / 4);
		clipMemoryStats.Add("PendingPages", "CPU/NativeList", (long)(num / 4) * 4L, "{0} × 4B", num / 4);
		clipMemoryStats.Add("EvictPages", "CPU/NativeList", (long)(num / 4) * 4L, "{0} × 4B", num / 4);
		clipMemoryStats.Add("DrawPageIndices", "CPU/NativeList", (long)(num / 2) * 4L, "{0} × 4B", num / 2);
		clipMemoryStats.Add("FallbackPageIndices", "CPU/NativeList", (long)(num / 4) * 4L, "{0} × 4B", num / 4);
		int num6 = UnsafeUtility.SizeOf<ClipTileData>();
		clipMemoryStats.Add("Tiles", "CPU/NativeArray", (long)num * (long)num6, "{0} × {1}B", num, num6);
		int num7 = Marshal.SizeOf<ITWriteRequest>();
		clipMemoryStats.Add("IT WriteRequests", "CPU/NativeList", (long)indirectionSize * (long)indirectionSize * num7, "{0} × {1}B", indirectionSize * indirectionSize, num7);
		clipMemoryStats.Add("IndirectionTexture", "GPU/RenderTexture", (long)indirectionSize * (long)indirectionSize * 4, "{0}×{1} R8G8B8A8", indirectionSize, indirectionSize);
		int num8 = Mathf.CeilToInt((float)configs.PhysicalTextureSize / (float)tileSizeWithBoarder);
		int num9 = num8 * tileSizeWithBoarder;
		int num10 = num8 * num8;
		int num11 = (num + num10 - 1) / num10;
		GraphicsFormat[] array = configs.Formats ?? new GraphicsFormat[1] { GraphicsFormat.R8G8B8A8_UNorm };
		for (int j = 0; j < array.Length; j++)
		{
			long sizeBytes = ComputeSize(num9, num9, num11, array[j]);
			clipMemoryStats.Add($"PT[{j}]", "GPU/Texture2DArray", sizeBytes, "{0}×{1}×{2} {3}", num9, num9, num11, array[j]);
		}
		clipMemoryStats.Add("IT RequestBuffer", "GPU/ComputeBuffer", (long)indirectionSize * (long)indirectionSize * num7, "{0} × {1}B", indirectionSize * indirectionSize, num7);
		for (int k = 0; k < array.Length; k++)
		{
			clipMemoryStats.Add($"PageRT[{k}]", "GPU/RenderTexture", (long)tileSizeWithBoarder * (long)tileSizeWithBoarder * 4, "{0}×{1} R8G8B8A8", tileSizeWithBoarder, tileSizeWithBoarder);
		}
		bool flag = ((!isMobile) ? configs.UseAtlas : (configs.UseAtlas && ClipGlobalConfigs.MobileUseAtlas));
		int maxBlockSize = GetMaxBlockSize(array);
		int num12 = tileSizeWithBoarder / maxBlockSize;
		clipMemoryStats.Add("PageEncoderBuffer", "GPU/RenderTexture", (long)num12 * (long)num12 * 16, "{0}×{1} R32G32B32A32_UInt", num12, num12);
		if (flag)
		{
			int num13 = tileSizeWithBoarder * configs.AtlasGridSize;
			for (int l = 0; l < array.Length; l++)
			{
				clipMemoryStats.Add($"AtlasRT[{l}]", "GPU/RenderTexture", (long)num13 * (long)num13 * 4, "{0}×{1} R8G8B8A8", num13, num13);
			}
			int num14 = num13 / maxBlockSize;
			clipMemoryStats.Add("AtlasEncoderBuffer", "GPU/RenderTexture", (long)num14 * (long)num14 * 16, "{0}×{1} R32G32B32A32_UInt", num14, num14);
		}
		return clipMemoryStats;
	}

	private static void AddNativeList<T>(ClipMemoryStats stats, string name, NativeList<T> list, int elementSize) where T : unmanaged
	{
		if (list.IsCreated)
		{
			long sizeBytes = (long)list.Capacity * (long)elementSize;
			stats.Add(name, "CPU/NativeList", sizeBytes, "cap={0} × {1}B (len={2})", list.Capacity, elementSize, list.Length);
		}
	}

	private static void AddEncoderBuffers(ClipMemoryStats stats, string prefix, UnifiedFormatEncoder encoder)
	{
		if (encoder.EncoderBuffers == null)
		{
			return;
		}
		for (int i = 0; i < encoder.EncoderBuffers.Length; i++)
		{
			RenderTexture renderTexture = encoder.EncoderBuffers[i];
			if (renderTexture != null)
			{
				long sizeBytes = (long)renderTexture.width * (long)renderTexture.height * 16;
				stats.Add($"{prefix}Buffer[{i}]", "GPU/RenderTexture", sizeBytes, "{0}×{1} R32G32B32A32_UInt", renderTexture.width, renderTexture.height);
			}
		}
	}

	private static long ComputeSize(int width, int height, int depth, GraphicsFormat format)
	{
		int blockWidth = (int)GraphicsFormatUtility.GetBlockWidth(format);
		int blockHeight = (int)GraphicsFormatUtility.GetBlockHeight(format);
		int blockSize = (int)GraphicsFormatUtility.GetBlockSize(format);
		int num = (width + blockWidth - 1) / blockWidth;
		int num2 = (height + blockHeight - 1) / blockHeight;
		return (long)num * (long)num2 * depth * blockSize;
	}

	private static long ComputeSize(int width, int height, int depth, TextureFormat format)
	{
		return ComputeSize(width, height, depth, GraphicsFormatUtility.GetGraphicsFormat(format, isSRGB: false));
	}

	private static int GetMaxBlockSize(GraphicsFormat[] formats)
	{
		int num = 4;
		if (formats == null)
		{
			return num;
		}
		for (int i = 0; i < formats.Length; i++)
		{
			int blockSizeFromFormat = GetBlockSizeFromFormat(formats[i]);
			if (blockSizeFromFormat > num)
			{
				num = blockSizeFromFormat;
			}
		}
		return num;
	}

	private static int GetBlockSizeFromFormat(GraphicsFormat format)
	{
		switch (format)
		{
		case GraphicsFormat.RGBA_ASTC4X4_SRGB:
		case GraphicsFormat.RGBA_ASTC4X4_UNorm:
			return 4;
		case GraphicsFormat.RGBA_ASTC6X6_SRGB:
		case GraphicsFormat.RGBA_ASTC6X6_UNorm:
			return 6;
		default:
			return 4;
		}
	}
}
