using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public sealed class TearlessGateGetRewardNetTask : NetWorkTaskBase
{
	public int m_rewardId;

	public List<BagItem> m_items;

	public TearlessGateGetRewardNetTask(int _1)
	{
		m_rewardId = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnTearlessGateGetRewardAck += OnTearlessGateExchangeItemAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnTearlessGateGetRewardAck -= OnTearlessGateExchangeItemAck;
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendTearlessGateGetRewardReq(m_rewardId);
	}

	private void OnTearlessGateExchangeItemAck(int _1, List<BagItem> _1)
	{
		Result = _1;
		m_items = _1;
		OnTransactionComplete();
	}
}
