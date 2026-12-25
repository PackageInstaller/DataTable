using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class AppointAddEnergyFishNetTask : NetWorkTaskBase
{
	private int m_count;

	public AppointAddEnergyFishNetTask(int p1)
	{
		m_count = p1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		ProjectUPlayerContext playerContext = GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();
		if (playerContext != null)
		{
			playerContext.EventOnAppointAddEngeryFishAck += OnAppointAddEngeryFishAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		ProjectUPlayerContext playerContext = GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();
		if (playerContext != null)
		{
			playerContext.EventOnAppointAddEngeryFishAck -= OnAppointAddEngeryFishAck;
		}
	}

	protected override bool StartNetWorking()
	{
		return GameStaticVar.playerContext.SendAppointAddEngeryFishReq(m_count);
	}

	protected void OnAppointAddEngeryFishAck(int p1, int p2)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
