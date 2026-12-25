using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public static class AchievementUtility
{
	public static bool IsAchievementCompleted(int p1)
	{
		if (GameManager.Instance != null && GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			foreach (int item in projectUPlayerContext.GamePlayer._0024sKd())
			{
				if (item == p1)
				{
					return true;
				}
			}
		}
		return false;
	}
}
