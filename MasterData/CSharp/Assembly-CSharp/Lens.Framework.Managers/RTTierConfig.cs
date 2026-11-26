using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering.Azur;

namespace Lens.Framework.Managers;

public static class RTTierConfig
{
	private static readonly Dictionary<ERTTier, int> s_tierDefsMobile = new Dictionary<ERTTier, int>
	{
		[ERTTier.Tier1] = 2457600,
		[ERTTier.Tier2] = 921600,
		[ERTTier.Tier3] = 589824,
		[ERTTier.Tier4] = 291600,
		[ERTTier.Tier5] = 147456,
		[ERTTier.Fallback] = 9216
	};

	private static readonly Dictionary<ERTTier, int> s_tierDefs = new Dictionary<ERTTier, int>
	{
		[ERTTier.Tier1] = 8294400,
		[ERTTier.Tier2] = 3686400,
		[ERTTier.Tier3] = 2073600,
		[ERTTier.Tier4] = 921600,
		[ERTTier.Tier5] = 291600,
		[ERTTier.Fallback] = 9216
	};

	internal static int DebugMaxPixels;

	private static readonly ERTTier[] s_tierByPixelsAsc = new ERTTier[6]
	{
		ERTTier.Fallback,
		ERTTier.Tier5,
		ERTTier.Tier4,
		ERTTier.Tier3,
		ERTTier.Tier2,
		ERTTier.Tier1
	};

	public static int GetPixels(ERTTier tier)
	{
		if (DebugMaxPixels > 0)
		{
			return DebugMaxPixels;
		}
		return GetTierPixelsRaw(tier);
	}

	internal static int GetTierPixelsRaw(ERTTier tier)
	{
		Dictionary<ERTTier, int> dictionary = (AppConfigManager.IsMobilePlatformForUI ? s_tierDefsMobile : s_tierDefs);
		if (dictionary.TryGetValue(tier, out var value))
		{
			return value;
		}
		return dictionary.get_Item(ERTTier.Tier3);
	}

	public static ERTTier MatchTier(int width, int height)
	{
		long num = (long)Mathf.Max(1, width) * (long)Mathf.Max(1, height);
		ERTTier[] array = s_tierByPixelsAsc;
		for (int i = 0; i < array.Length; i++)
		{
			if (num <= GetPixels(array[i]))
			{
				return array[i];
			}
		}
		return ERTTier.Tier1;
	}

	public static RenderTextureDescriptor Resolve(ERTTier tier, int width, int height, RenderTextureFormat format, ColorSpace colorSpace, bool strict = false)
	{
		int pixels = GetPixels(tier);
		width = Mathf.Max(1, width);
		height = Mathf.Max(1, height);
		if (!strict)
		{
			ClampToPixelBudget(ref width, ref height, pixels);
		}
		int num = 0;
		while (!IsPlaceholderFormat(format) && !RenderingUtils.SupportsRenderTextureFormat(format) && num++ < 8)
		{
			RenderTextureFormat renderTextureFormat = FallbackFormat(format);
			if (renderTextureFormat == format)
			{
				break;
			}
			format = renderTextureFormat;
		}
		bool sRGB = colorSpace != ColorSpace.Linear;
		RenderTextureDescriptor result = new RenderTextureDescriptor(width, height, format, 0);
		result.msaaSamples = 1;
		result.sRGB = sRGB;
		return result;
	}

	internal static bool IsPlaceholderFormat(RenderTextureFormat format)
	{
		if (format != RenderTextureFormat.Default)
		{
			return format == RenderTextureFormat.DefaultHDR;
		}
		return true;
	}

	private static bool HasSrgbVariant(RenderTextureFormat format)
	{
		GraphicsFormat graphicsFormat = GraphicsFormatUtility.GetGraphicsFormat(format, isSRGB: false);
		return GraphicsFormatUtility.GetSRGBFormat(graphicsFormat) != graphicsFormat;
	}

	private static void ClampToPixelBudget(ref int width, ref int height, int maxPixels)
	{
		if (maxPixels > 0 && (long)width * (long)height > maxPixels)
		{
			double num = (double)width / (double)height;
			height = Mathf.Max(1, (int)Math.Floor(Math.Sqrt((double)maxPixels / num)));
			width = Mathf.Max(1, maxPixels / height);
		}
	}

	private static RenderTextureFormat FallbackFormat(RenderTextureFormat format)
	{
		return format switch
		{
			RenderTextureFormat.ARGBFloat => RenderTextureFormat.ARGBHalf, 
			RenderTextureFormat.RGB111110Float => RenderTextureFormat.ARGBHalf, 
			RenderTextureFormat.RGFloat => RenderTextureFormat.RGHalf, 
			RenderTextureFormat.RFloat => RenderTextureFormat.RHalf, 
			RenderTextureFormat.ARGBHalf => RenderTextureFormat.ARGB32, 
			RenderTextureFormat.RGHalf => RenderTextureFormat.RG16, 
			RenderTextureFormat.RHalf => RenderTextureFormat.R8, 
			_ => format, 
		};
	}
}
