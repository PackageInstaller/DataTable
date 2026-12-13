using BlackJack.BJFramework.Runtime;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class AppointSetPreferDailyRewardTimesNetTask : NetWorkTaskBase
{
	private GameFunctionType m_functionType;

	public AppointSetPreferDailyRewardTimesNetTask(GameFunctionType _1)
	{
		m_functionType = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		ProjectUPlayerContext playerContext = GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();
		if (playerContext != null)
		{
			playerContext.EventOnAppointSetPreferDailyRewardTimesAck += OnAppointSetPreferDailyRewardTimesAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		ProjectUPlayerContext playerContext = GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();
		if (playerContext != null)
		{
			playerContext.EventOnAppointSetPreferDailyRewardTimesAck -= OnAppointSetPreferDailyRewardTimesAck;
		}
	}

	protected override bool StartNetWorking()
	{
		return GameStaticVar.playerContext.SendAppointSetPreferDailyRewardTimesReq(m_functionType);
	}

	protected void OnAppointSetPreferDailyRewardTimesAck(int _1, GameFunctionType _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
