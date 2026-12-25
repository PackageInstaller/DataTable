using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public static class WebInfoUIUtil
{
	public static float m_askPollingLeftTime = 100f;

	private static float m_askPollingTime = 100f;

	private static int m_askStatus = 0;

	public static bool HaveWebInfo()
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return false;
		}
		WebInfoShowControl webInfoShowControl = projectUPlayerContext.GamePlayer._0024yzd();
		if (webInfoShowControl == null)
		{
			return false;
		}
		if (webInfoShowControl.BeginTime <= projectUPlayerContext.GetCurrServerTime() && projectUPlayerContext.GetCurrServerTime() <= webInfoShowControl.EndTime)
		{
			return true;
		}
		return false;
	}

	public static bool HaveRedPoint()
	{
		return m_askStatus > 0;
	}

	public static void SetRedPoint()
	{
	}

	public static void AskUserInfo()
	{
		Singleton<SDKProxy>.Instance.SDKRedPointNotify(0, "root_info");
		m_askPollingLeftTime = m_askPollingTime;
	}

	public static void UpdateUserInfoRed(float p1, int p2)
	{
		m_askPollingTime = p1;
		m_askPollingLeftTime = m_askPollingTime;
		m_askStatus = p2;
		if (WorldMapUITask.Instance != null)
		{
			WorldMapUITask.Instance.UpdateWebInfoBtn();
		}
	}
}
