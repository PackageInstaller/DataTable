using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class AppointAddEnergyFoodBoxNetTask : NetWorkTaskBase<AppointAddEnergyFoodBoxNetTask>
{
	public int Count { get; private set; }

	public AppointAddEnergyFoodBoxNetTask(int p1)
	{
		Count = p1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		ProjectUPlayerContext playerContext = GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();
		if (playerContext != null)
		{
			playerContext.EventOnAppointAddBoxEnergyAck += OnAppointAddEngeryFoodBoxAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		ProjectUPlayerContext playerContext = GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();
		if (playerContext != null)
		{
			playerContext.EventOnAppointAddBoxEnergyAck -= OnAppointAddEngeryFoodBoxAck;
		}
	}

	protected override bool StartNetWorking()
	{
		return GameStaticVar.playerContext.SendAppointAddBoxEnergyReq(Count);
	}

	protected void OnAppointAddEngeryFoodBoxAck(int p1, int p2)
	{
		Result = p1;
		if (p2 != Count)
		{
			Debug.LogWarning("AppointAddEnergyFoodBoxNetTask count != Count:" + p2 + " " + Count);
			Count = p2;
		}
		OnTransactionComplete();
	}
}
