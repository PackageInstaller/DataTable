using Azur.Gameplay.Table;

namespace Azur.Gameplay.WorldPlayable.FarmOneStroke;

internal static class FarmOneStrokeMediaPackUtil
{
	public static bool TryResolvePlayName(string packName, out string resolvedName)
	{
		resolvedName = packName;
		if (string.IsNullOrEmpty(packName))
		{
			return false;
		}
		if (IsRegistered(packName))
		{
			return true;
		}
		string alias = GetAlias(packName);
		if (!string.IsNullOrEmpty(alias) && IsRegistered(alias))
		{
			resolvedName = alias;
			return true;
		}
		return false;
	}

	private static bool IsRegistered(string packName)
	{
		return TDMediaPackTable.GetMediaPack(packName).id > 0;
	}

	private static string GetAlias(string packName)
	{
		if (!(packName == "pre_wood_puzzle_fertilize_01"))
		{
			if (packName == "pre_wood_puzzle_fertilize_02")
			{
				return "21_0025";
			}
			return null;
		}
		return "21_0024";
	}
}
