using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class GetRechargeSignActivityRewardsNetTask : NetWorkTaskBase
{
	private int m_weekCnfId;

	private int m_dayId;

	public ulong m_instanceId { get; private set; }

	public List<BagItem> m_rewardList { get; private set; }

	public int m_rewardId { get; private set; }

	public GetRechargeSignActivityRewardsNetTask(ulong p1, int p2, int p3)
	{
		m_instanceId = p1;
		m_weekCnfId = p2;
		m_dayId = p3;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGetRechargeSignActivityRewardsAck += OnGetRechargeSignActivityRewardsAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGetRechargeSignActivityRewardsAck -= OnGetRechargeSignActivityRewardsAck;
		}
	}

	protected override bool StartNetWorking()
	{
		bool flag = base.StartNetWorking();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			flag &= projectUPlayerContext.SendGetRechargeSignActivityRewardsReq(m_instanceId, m_weekCnfId, m_dayId);
		}
		return flag;
	}

	private void OnGetRechargeSignActivityRewardsAck(int p1, ulong p2, int p3, int p4, List<BagItem> p5)
	{
		m_rewardList = p5;
		Result = p1;
		OnTransactionComplete();
	}
}
