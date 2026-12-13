using BlackJack.BJFramework.Runtime;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class AppointSetUseDailyRewardTimesNetTask : NetWorkTaskBase
{
	private GameFunctionType m_functionType;

	private bool m_canUse;

	public AppointSetUseDailyRewardTimesNetTask(GameFunctionType _1, bool _1)
	{
		m_functionType = _1;
		m_canUse = _1;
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

	protected void OnAppointSetUseDailyRewardTimesAck(int _1, GameFunctionType _1, bool _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
