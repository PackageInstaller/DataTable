using System.Text.RegularExpressions;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.worldExplore;
using Lens.Gameplay.UI.worldExplore.ServerData;

namespace Gameplay.UI.Page.Map.BigMap.Module;

public static class ExploreGroupUtility
{
	private static readonly Regex s_iconShadowRegex = new Regex("(\\d+_\\d+)", RegexOptions.Compiled);

	public static bool TryGetMissionInfo(int missionId, out bool complete, out int num)
	{
		complete = false;
		num = 0;
		ExplorationMissionInfoData explorationMissionInfoData = StoreManager.GetStore<WorldExploreStore>()?.GetMissionInfoById(missionId);
		if (explorationMissionInfoData == null)
		{
			return false;
		}
		complete = explorationMissionInfoData.complete;
		num = explorationMissionInfoData.num;
		return true;
	}

	public static string GetIconShadowToken(string iconPath)
	{
		if (string.IsNullOrEmpty(iconPath))
		{
			return string.Empty;
		}
		Match match = s_iconShadowRegex.Match(iconPath);
		if (!match.Success)
		{
			return string.Empty;
		}
		return match.Value;
	}
}
