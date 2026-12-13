using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class OperationalTurntableReqNetTask : NetWorkTaskBase
{
	public int m_rewardId { get; private set; }

	public List<BagItem> m_rewardList { get; private set; }

	public ulong m_instanceId { get; private set; }

	public int m_activtyId { get; private set; }

	public OperationalTurntableReqNetTask(ulong _1, int _1)
	{
		m_instanceId = _1;
		m_activtyId = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnTurntableOperationalActivityLotteryAck += OnTurntableOperationalActivityLotteryAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnTurntableOperationalActivityLotteryAck -= OnTurntableOperationalActivityLotteryAck;
		}
	}

	protected override bool StartNetWorking()
	{
		bool flag = base.StartNetWorking();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			flag &= projectUPlayerContext.SendTurntableOperationalActivityLotteryReq(m_activtyId);
		}
		return flag;
	}

	private void OnTurntableOperationalActivityLotteryAck(int _1, int _1, List<BagItem> _1)
	{
		m_rewardId = _1;
		m_rewardList = _1;
		Result = _1;
		OnTransactionComplete();
	}
}
