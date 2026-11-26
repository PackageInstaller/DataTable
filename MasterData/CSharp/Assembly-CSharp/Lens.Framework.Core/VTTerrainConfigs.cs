using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using VirtualTexture;
using VirtualTexture.Clipmap;

namespace Lens.Framework.Core;

[CreateAssetMenu(fileName = "ast_terrain_vt_config", menuName = "VT/Configs/Terrain")]
public class VTTerrainConfigs : ScriptableObject
{
	public VTConfigs VT;

	public RVTConfigs RVT;

	public VTFeedbackConfigs Feedback;

	[HideInInspector]
	public Rect WorldBounds;

	[HideInInspector]
	public int SectorSize;

	public int PageNumPerSector = 32;

	public int PagePass;

	[Header("Clipmap 配置")]
	[Tooltip("Clipmap 补充配置，包含 ITComputeShader、LoadRange、IT 更新模式等")]
	public ClipmapSupplementConfigs ClipmapSupplement = new ClipmapSupplementConfigs();

	[HideInInspector]
	public Material TerrainMat;

	[HideInInspector]
	public Material TerrainFallbackMat;

	public static VTTerrainConfigs MergeOverride(VTTerrainConfigs baseConfig, VTTerrainConfigOverride overrideConfig)
	{
		MergeValidationResult validation;
		return MergeOverride(baseConfig, overrideConfig, out validation);
	}

	public static VTTerrainConfigs MergeOverride(VTTerrainConfigs baseConfig, VTTerrainConfigOverride overrideConfig, out MergeValidationResult validation)
	{
		if (baseConfig == null)
		{
			validation = null;
			return null;
		}
		VTTerrainConfigs vTTerrainConfigs = Object.Instantiate(baseConfig);
		if (overrideConfig == null)
		{
			validation = ValidateMergedConfig(vTTerrainConfigs, null);
			return vTTerrainConfigs;
		}
		if (overrideConfig.TileSize >= 0)
		{
			vTTerrainConfigs.VT.TileSize = overrideConfig.TileSize;
		}
		if (overrideConfig.BoarderSize >= 0)
		{
			vTTerrainConfigs.VT.BoarderSize = overrideConfig.BoarderSize;
		}
		if (overrideConfig.PhysicalSize >= 0)
		{
			vTTerrainConfigs.VT.PhysicalSize = overrideConfig.PhysicalSize;
		}
		if (overrideConfig.PageWorldSize >= 0)
		{
			vTTerrainConfigs.PageNumPerSector = vTTerrainConfigs.SectorSize / overrideConfig.PageWorldSize;
			vTTerrainConfigs.VT.MaxMip = (int)Mathf.Log(vTTerrainConfigs.SectorSize / overrideConfig.PageWorldSize, 2f);
		}
		if (overrideConfig.DefaultLoadRange >= 0)
		{
			vTTerrainConfigs.ClipmapSupplement.DefaultLoadRange = overrideConfig.DefaultLoadRange;
		}
		if (overrideConfig.OverrideLoadRanges != null && overrideConfig.OverrideLoadRanges.Length != 0)
		{
			vTTerrainConfigs.ClipmapSupplement.OverrideLoadRanges = overrideConfig.OverrideLoadRanges;
		}
		if (overrideConfig.MaxPagePerFrame >= 0)
		{
			vTTerrainConfigs.ClipmapSupplement.MaxPagePerFrame = overrideConfig.MaxPagePerFrame;
		}
		if (overrideConfig.SkipMips != null && overrideConfig.SkipMips.Count > 0)
		{
			vTTerrainConfigs.ClipmapSupplement.SkipMips = new List<int>(overrideConfig.SkipMips);
		}
		if (overrideConfig.FinalizerIdleThreshold >= -1)
		{
			vTTerrainConfigs.RVT.FinalizerIdleThreshold = overrideConfig.FinalizerIdleThreshold;
		}
		validation = ValidateMergedConfig(vTTerrainConfigs, overrideConfig);
		return vTTerrainConfigs;
	}

	private static MergeValidationResult ValidateMergedConfig(VTTerrainConfigs merged, VTTerrainConfigOverride overrideConfig)
	{
		MergeValidationResult mergeValidationResult = new MergeValidationResult();
		if (merged.VT == null)
		{
			return mergeValidationResult;
		}
		int tileSizeWithBoarder = merged.VT.TileSizeWithBoarder;
		int physicalSize = merged.VT.PhysicalSize;
		mergeValidationResult.PageSize = tileSizeWithBoarder;
		mergeValidationResult.PhysicalSize = physicalSize;
		bool flag = overrideConfig != null && overrideConfig.name != null && overrideConfig.name.ToLower().Contains("mobile");
		mergeValidationResult.Platform = (flag ? "Mobile" : "PC");
		int num = 4;
		if (flag && merged.VT.MobileFormats != null)
		{
			GraphicsFormat[] mobileFormats = merged.VT.MobileFormats;
			for (int i = 0; i < mobileFormats.Length; i++)
			{
				int blockSizeFromGraphicsFormat = GetBlockSizeFromGraphicsFormat(mobileFormats[i]);
				if (blockSizeFromGraphicsFormat > num)
				{
					num = blockSizeFromGraphicsFormat;
				}
			}
		}
		mergeValidationResult.BlockSize = num;
		mergeValidationResult.PageSizeDivisibleByBlockSize = tileSizeWithBoarder % num == 0;
		mergeValidationResult.PhysicalSizeDivisibleByPageSize = physicalSize % tileSizeWithBoarder == 0;
		int num2 = (mergeValidationResult.PageWorldSize = merged.SectorSize / merged.PageNumPerSector);
		mergeValidationResult.PageWorldSizePowerOfTwoAndWithinLimit = num2 > 0 && num2 <= 256 && (num2 & (num2 - 1)) == 0;
		if (merged.ClipmapSupplement.SkipMips != null)
		{
			int num3 = ((merged.VT != null) ? merged.VT.MaxMip : 0);
			foreach (int skipMip in merged.ClipmapSupplement.SkipMips)
			{
				if (skipMip == 0)
				{
					mergeValidationResult.Errors.Add("最低 Mip level 0 不能被跳过");
				}
				if (skipMip == num3)
				{
					mergeValidationResult.Errors.Add("最高 Mip level maxMip 不能被跳过");
				}
			}
		}
		return mergeValidationResult;
	}

	private static int GetBlockSizeFromGraphicsFormat(GraphicsFormat format)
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
