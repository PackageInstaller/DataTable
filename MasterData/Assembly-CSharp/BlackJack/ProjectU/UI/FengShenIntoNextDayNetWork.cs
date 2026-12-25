using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class FengShenIntoNextDayNetWork : NetWorkTaskBase<FengShenIntoNextDayNetWork>
{
	protected override bool StartNetWorking()
	{
		bool flag = base.StartNetWorking();
		if (GameStaticVar.playerContext == null)
		{
			return false;
		}
		return flag & GameStaticVar.playerContext.SendFengShenIntoNextDayReq();
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameStaticVar.playerContext != null)
		{
			GameStaticVar.playerContext.EventOnFengShenIntoNextDayAck += OnFengShenIntoNextDayAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameStaticVar.playerContext != null)
		{
			GameStaticVar.playerContext.EventOnFengShenIntoNextDayAck -= OnFengShenIntoNextDayAck;
		}
	}

	private void OnFengShenIntoNextDayAck(int p1)
	{
		m_result = p1;
		OnTransactionComplete();
	}
}
