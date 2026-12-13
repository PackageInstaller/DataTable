using BlackJack.BJFramework.Runtime;
using BlackJack.ConfigData;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.SDK;

namespace BlackJack.ProjectU.UI;

public class PlayerPushSettingUIUtil
{
	public static bool HaveRedPoint()
	{
		if (HaveOpenPushFlag() && !HaveGotReward())
		{
			return true;
		}
		bool flag = false;
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext)
		{
			flag = projectUPlayerContext.GamePlayer._0024lUd(GameFunctionType.GameFunctionType_Push, 1);
		}
		if (!flag && !HaveOpenPushFlag())
		{
			return true;
		}
		return false;
	}

	public static bool HaveGotReward()
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext)
		{
			return projectUPlayerContext.GamePlayer._0024xud();
		}
		return false;
	}

	public static bool HaveOpenPushFlag()
	{
		if (!SDKHelper.IsUseSdk())
		{
			return false;
		}
		int num = PDSDK.Instance.checkSystemPushFlag();
		Debug.Log("PlayerPushSettingUITask checkSystemPushFlag: " + num);
		return num == 1;
	}
}
