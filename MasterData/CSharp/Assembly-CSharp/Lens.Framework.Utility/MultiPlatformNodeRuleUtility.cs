using System.Collections.Generic;

namespace Lens.Framework.Utility;

public static class MultiPlatformNodeRuleUtility
{
	private static readonly EPlatform[] s_editablePlatforms = new EPlatform[3]
	{
		EPlatform.Standalone,
		EPlatform.Mobile,
		EPlatform.PS5
	};

	public static IReadOnlyList<EPlatform> EditablePlatforms => s_editablePlatforms;

	public static int DefaultMask => GetMask(s_editablePlatforms);

	public static int GetMask(IEnumerable<EPlatform> platforms)
	{
		int num = 0;
		foreach (EPlatform platform in platforms)
		{
			num |= (int)platform;
		}
		return num;
	}

	public static int SanitizeMask(int mask)
	{
		return mask & DefaultMask;
	}

	public static bool ContainsPlatform(int mask, EPlatform platform)
	{
		return ((uint)SanitizeMask(mask) & (uint)platform) != 0;
	}

	public static IEnumerable<EPlatform> EnumeratePlatforms(int mask)
	{
		mask = SanitizeMask(mask);
		EPlatform[] array = s_editablePlatforms;
		foreach (EPlatform ePlatform in array)
		{
			if (((uint)mask & (uint)ePlatform) != 0)
			{
				yield return ePlatform;
			}
		}
	}

	public static string GetPlatformButtonName(EPlatform platform)
	{
		return platform switch
		{
			EPlatform.Standalone => "PC", 
			EPlatform.Mobile => "Mobile", 
			EPlatform.PS5 => "PS", 
			_ => platform.ToString(), 
		};
	}

	public static string GetMaskSummary(int mask)
	{
		mask = SanitizeMask(mask);
		if (mask == DefaultMask)
		{
			return "ALL";
		}
		return mask switch
		{
			1 => "PC", 
			16 => "M", 
			8 => "PS5", 
			9 => "PC", 
			17 => "PC+M", 
			24 => "M+PS5", 
			0 => "NONE", 
			_ => mask.ToString(), 
		};
	}
}
