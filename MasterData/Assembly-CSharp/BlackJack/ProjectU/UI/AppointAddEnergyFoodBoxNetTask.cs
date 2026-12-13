using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class AppointAddEnergyFoodBoxNetTask : NetWorkTaskBase<AppointAddEnergyFoodBoxNetTask>
{
	public int Count { get; private set; }

	public AppointAddEnergyFoodBoxNetTask(int _1)
	{
		Count = _1;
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

	protected void OnAppointAddEngeryFoodBoxAck(int _1, int _1)
	{
		Result = _1;
		if (_1 != Count)
		{
			Debug.LogWarning("AppointAddEnergyFoodBoxNetTask count != Count:" + _1 + " " + Count);
			Count = _1;
		}
		OnTransactionComplete();
	}
}
