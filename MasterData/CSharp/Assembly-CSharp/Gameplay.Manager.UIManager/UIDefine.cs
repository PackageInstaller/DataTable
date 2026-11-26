using System.Collections.Generic;

namespace Gameplay.Manager.UIManager;

public static class UIDefine
{
	private static HashSet<string> openLogicWhiteFilter = new HashSet<string> { "loading", "pageNetworkWaiting" };

	public static readonly HashSet<string> FreedomWhiteList = new HashSet<string> { "pageFps", "loading", "battle", "interactive", "pageNetworkWaiting", "pageChallengeMain", "pageCommonDungeonTimer", "flymsgRoot", "pageScreenHud" };

	public static bool isOpenWhite(string pName)
	{
		return openLogicWhiteFilter.Contains(pName);
	}
}
