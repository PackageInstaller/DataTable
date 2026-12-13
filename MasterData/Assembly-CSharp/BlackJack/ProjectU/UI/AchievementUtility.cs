using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public static class AchievementUtility
{
	public static bool IsAchievementCompleted(int _1)
	{
		if (GameManager.Instance != null && GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			foreach (int item in projectUPlayerContext.GamePlayer._0024qJd())
			{
				if (item == _1)
				{
					return true;
				}
			}
		}
		return false;
	}
}
