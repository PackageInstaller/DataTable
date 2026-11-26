using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace VirtualTexture.Clipmap;

public static class ClipPageSystem
{
	public static void UpdatePages(ClipConfigs configs, ClipDatas datas, float3 worldPos, float4 sectorBounds)
	{
		using (ClipProfilerHelper.PageUpdate.Auto())
		{
			float3 pos = worldPos - configs.terrainConfigs.OriginPos;
			int maxPagePerFrame = (VTGlobalConfigs.ForceRefreshAllPages ? int.MaxValue : configs.MaxPagePerFrame);
			int skipMipMask = configs.GetSkipMipMask();
			NativeList<int> drawPageIndices = datas.PageTempDatas.DrawPageIndices;
			NativeList<int> fallbackPageIndices = datas.PageTempDatas.FallbackPageIndices;
			if (configs.UseFullValidate)
			{
				new ClipPageValidateJob
				{
					Pages = datas.PageDatas.Pages,
					Mips = datas.PageDatas.Mips,
					PageWorldSize = configs.PageWorldSize,
					Pos = pos,
					SectorBounds = sectorBounds,
					AddPages = datas.PageTempDatas.AddPages,
					ClearPages = datas.PageTempDatas.ClearPages,
					PendingPages = datas.PageTempDatas.PendingPages,
					EvictPages = datas.PageTempDatas.EvictPages,
					MaxMip = configs.MaxMip,
					MaxPagePerFrame = maxPagePerFrame,
					DrawPageIndices = drawPageIndices,
					FallbackIndices = fallbackPageIndices,
					SkipMipMask = skipMipMask
				}.Run();
			}
			else
			{
				new ClipPageUpdateJob
				{
					Pages = datas.PageDatas.Pages,
					Mips = datas.PageDatas.Mips,
					PageWorldSize = configs.PageWorldSize,
					Pos = pos,
					SectorBounds = sectorBounds,
					AddPages = datas.PageTempDatas.AddPages,
					ClearPages = datas.PageTempDatas.ClearPages,
					PendingPages = datas.PageTempDatas.PendingPages,
					MaxMip = configs.MaxMip,
					MaxPagePerFrame = maxPagePerFrame,
					DrawPageIndices = drawPageIndices,
					FallbackIndices = fallbackPageIndices,
					SkipMipMask = skipMipMask
				}.Run();
			}
		}
	}
}
