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

	public GetRechargeSignActivityRewardsNetTask(ulong _1, int _1, int _1)
	{
		m_instanceId = _1;
		m_weekCnfId = _1;
		m_dayId = _1;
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

	private void OnGetRechargeSignActivityRewardsAck(int _1, ulong _1, int _1, int _1, List<BagItem> _1)
	{
		m_rewardList = _1;
		Result = _1;
		OnTransactionComplete();
	}
}
