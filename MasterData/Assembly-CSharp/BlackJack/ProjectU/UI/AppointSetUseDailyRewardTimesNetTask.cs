using BlackJack.BJFramework.Runtime;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class AppointSetUseDailyRewardTimesNetTask : NetWorkTaskBase
{
	private GameFunctionType m_functionType;

	private bool m_canUse;

	public AppointSetUseDailyRewardTimesNetTask(GameFunctionType p1, bool p2)
	{
		m_functionType = p1;
		m_canUse = p2;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		ProjectUPlayerContext playerContext = GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();
		if (playerContext != null)
		{
			playerContext.EventOnAppointSetUseDailyRewardTimesAck += OnAppointSetUseDailyRewardTimesAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		ProjectUPlayerContext playerContext = GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();
		if (playerContext != null)
		{
			playerContext.EventOnAppointSetUseDailyRewardTimesAck -= OnAppointSetUseDailyRewardTimesAck;
		}
	}

	protected override bool StartNetWorking()
	{
		return GameStaticVar.playerContext.SendAppointSetUseDailyRewardTimesReq(m_functionType, m_canUse);
	}

	protected void OnAppointSetUseDailyRewardTimesAck(int p1, GameFunctionType p2, bool p3)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
