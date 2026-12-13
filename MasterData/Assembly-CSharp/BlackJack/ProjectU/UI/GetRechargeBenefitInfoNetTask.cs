using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class GetRechargeBenefitInfoNetTask : NetWorkTaskBase
{
	public ulong m_instanceId { get; private set; }

	public GetRechargeBenefitInfoNetTask(ulong _1)
	{
		m_instanceId = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGetRechargeBenefitInfoAck += OnTurntableOperationalActivityLotteryAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGetRechargeBenefitInfoAck -= OnTurntableOperationalActivityLotteryAck;
		}
	}

	protected override bool StartNetWorking()
	{
		bool flag = base.StartNetWorking();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			flag &= projectUPlayerContext.SendGetRechargeBenefitInfoReq(m_instanceId);
		}
		return flag;
	}

	private void OnTurntableOperationalActivityLotteryAck(int _1, ulong _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
