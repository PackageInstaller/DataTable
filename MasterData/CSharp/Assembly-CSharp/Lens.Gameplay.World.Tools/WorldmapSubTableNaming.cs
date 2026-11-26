using System;

namespace Lens.Gameplay.World.Tools;

public static class WorldmapSubTableNaming
{
	public const char Separator = '#';

	public const char SubSeparator = '&';

	public static string BuildDesignerSuffix(string designerName)
	{
		if (!string.IsNullOrEmpty(designerName))
		{
			return designerName;
		}
		return string.Empty;
	}

	public static string BuildRegionCategorySuffix(string region, EWorldmapSubCategory category)
	{
		if (string.IsNullOrEmpty(region))
		{
			return string.Empty;
		}
		return $"{region}{'&'}{category}";
	}

	public static string CombineRegion(string bigRegion, string subRegion)
	{
		if (string.IsNullOrEmpty(bigRegion))
		{
			return string.Empty;
		}
		if (string.IsNullOrEmpty(subRegion))
		{
			return bigRegion;
		}
		return bigRegion + subRegion;
	}

	public static void SplitRegionToken(string token, out string bigRegion, out string subRegion)
	{
		bigRegion = string.Empty;
		subRegion = string.Empty;
		if (!string.IsNullOrEmpty(token))
		{
			int i;
			for (i = 0; i < token.Length && char.IsDigit(token.get_Chars(i)); i++)
			{
			}
			bigRegion = ((i > 0) ? token.Substring(0, i) : string.Empty);
			subRegion = ((i < token.Length) ? token.Substring(i) : string.Empty);
		}
	}

	public static int GetIdPrefix(string region, EWorldmapSubCategory category)
	{
		int result = 0;
		if (!string.IsNullOrEmpty(region))
		{
			int i;
			for (i = 0; i < region.Length && char.IsDigit(region.get_Chars(i)); i++)
			{
			}
			if (i > 0)
			{
				int.TryParse(region.Substring(0, i), out result);
			}
		}
		return result * 100 + category switch
		{
			EWorldmapSubCategory.other => 1, 
			EWorldmapSubCategory.shurb => 2, 
			EWorldmapSubCategory.collection => 2, 
			EWorldmapSubCategory.creature => 3, 
			EWorldmapSubCategory.playable => 4, 
			_ => 1, 
		};
	}

	public static bool TryParseSceneIdFromFileName(string fileNameWithoutExtension, out int sceneId)
	{
		sceneId = 0;
		if (string.IsNullOrEmpty(fileNameWithoutExtension) || !fileNameWithoutExtension.StartsWith("worldmap_", StringComparison.Ordinal))
		{
			return false;
		}
		string text = fileNameWithoutExtension.Substring("worldmap_".Length);
		int num = text.IndexOf('#');
		if (num >= 0)
		{
			text = text.Substring(0, num);
		}
		return int.TryParse(text, out sceneId);
	}

	public static int ParseSuffix(string suffix, out string designerName, out string region, out EWorldmapSubCategory category)
	{
		designerName = string.Empty;
		region = string.Empty;
		category = EWorldmapSubCategory.other;
		if (string.IsNullOrEmpty(suffix))
		{
			return 0;
		}
		string[] array = suffix.Split('&');
		switch (array.Length)
		{
		case 1:
			designerName = array[0];
			return 1;
		case 2:
			region = array[0];
			if (Enum.TryParse<EWorldmapSubCategory>(array[1], out category))
			{
				return 2;
			}
			return -1;
		default:
			return -1;
		}
	}
}
