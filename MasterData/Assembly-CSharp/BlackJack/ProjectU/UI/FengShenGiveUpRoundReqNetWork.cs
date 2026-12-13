using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class FengShenGiveUpRoundReqNetWork : NetWorkTaskBase<FengShenGiveUpRoundReqNetWork>
{
	public FengShenFinalStatisticsInfo RoundStaticInfo { get; private set; }

	protected override bool StartNetWorking()
	{
		bool flag = base.StartNetWorking();
		if (GameStaticVar.playerContext == null)
		{
			return false;
		}
		return flag & GameStaticVar.playerContext.SendFengShenGiveUpRoundReq();
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameStaticVar.playerContext != null)
		{
			GameStaticVar.playerContext.EventOnFengShenGiveUpRoundAck += OnFengShenGiveUpRoundAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameStaticVar.playerContext != null)
		{
			GameStaticVar.playerContext.EventOnFengShenGiveUpRoundAck -= OnFengShenGiveUpRoundAck;
		}
	}

	private void OnFengShenGiveUpRoundAck(int _1, FengShenFinalStatisticsInfo _1)
	{
		m_result = _1;
		RoundStaticInfo = _1;
		OnTransactionComplete();
	}
}
