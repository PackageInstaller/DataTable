using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class GetFundRewardNetTask : NetWorkTaskBase
{
	public ulong m_instanceId { get; private set; }

	public List<BagItem> m_rewardList { get; private set; }

	public int m_rewardId { get; private set; }

	public GetFundRewardNetTask(ulong p1, int p2)
	{
		m_instanceId = p1;
		m_rewardId = p2;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGetFundRewardAck += OnGetFundRewardAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGetFundRewardAck -= OnGetFundRewardAck;
		}
	}

	protected override bool StartNetWorking()
	{
		bool flag = base.StartNetWorking();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			flag &= projectUPlayerContext.SendGetFundRewardReq(m_rewardId);
		}
		return flag;
	}

	private void OnGetFundRewardAck(int p1, int p2, List<BagItem> p3)
	{
		m_rewardList = p3;
		m_rewardId = p2;
		Result = p1;
		OnTransactionComplete();
	}
}
