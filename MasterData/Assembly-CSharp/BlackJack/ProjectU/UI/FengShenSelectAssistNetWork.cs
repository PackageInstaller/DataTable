using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class FengShenSelectAssistNetWork : NetWorkTaskBase<FengShenSelectAssistNetWork>
{
	private int m_assistId;

	public FengShenSelectAssistNetWork(int p1)
	{
		m_assistId = p1;
	}

	protected override bool StartNetWorking()
	{
		bool flag = base.StartNetWorking();
		if (GameStaticVar.playerContext == null)
		{
			return false;
		}
		return flag & GameStaticVar.playerContext.SendFengShenSelectAssistReq(m_assistId);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameStaticVar.playerContext != null)
		{
			GameStaticVar.playerContext.EventOnFengShenSelectAssistAck += OnFengShenSelectAssistAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameStaticVar.playerContext != null)
		{
			GameStaticVar.playerContext.EventOnFengShenSelectAssistAck -= OnFengShenSelectAssistAck;
		}
	}

	private void OnFengShenSelectAssistAck(int p1)
	{
		m_result = p1;
		OnTransactionComplete();
	}
}
