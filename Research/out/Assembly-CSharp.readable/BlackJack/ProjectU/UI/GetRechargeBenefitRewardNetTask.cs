using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class GetRechargeBenefitRewardNetTask : NetWorkTaskBase
{
	public ulong m_instanceId { get; private set; }

	public List<BagItem> m_rewardList { get; private set; }

	public string m_zilongError { get; private set; }

	public GetRechargeBenefitRewardNetTask(ulong p1)
	{
		m_instanceId = p1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGetRechargeBenefitRewardAck += OnTurntableOperationalActivityLotteryAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGetRechargeBenefitRewardAck -= OnTurntableOperationalActivityLotteryAck;
		}
	}

	protected override bool StartNetWorking()
	{
		bool flag = base.StartNetWorking();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			flag &= projectUPlayerContext.SendGetRechargeBenefitRewardReq(m_instanceId);
		}
		return flag;
	}

	private void OnTurntableOperationalActivityLotteryAck(int p1, string p2, List<BagItem> p3)
	{
		m_zilongError = p2;
		m_rewardList = p3;
		Result = p1;
		OnTransactionComplete();
	}
}
