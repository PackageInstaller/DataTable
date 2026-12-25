using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public sealed class TearlessGateGetRewardNetTask : NetWorkTaskBase
{
	public int m_rewardId;

	public List<BagItem> m_items;

	public TearlessGateGetRewardNetTask(int p1)
	{
		m_rewardId = p1;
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

	private void OnTearlessGateExchangeItemAck(int p1, List<BagItem> p2)
	{
		Result = p1;
		m_items = p2;
		OnTransactionComplete();
	}
}
