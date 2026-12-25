using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class SubmitChasmItemNetwork : NetWorkTaskBase
{
	private int m_chasmId;

	private int m_submitItemCount;

	public List<BagItem> RewardItems { get; private set; }

	public SubmitChasmItemNetwork(int p1, int p2)
		: base(10f, p2: true, p3: false)
	{
		m_chasmId = p1;
		m_submitItemCount = p2;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnSubmitChasmItemAck += OnSubmitChasmItemAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnSubmitChasmItemAck -= OnSubmitChasmItemAck;
		}
	}

	protected override bool StartNetWorking()
	{
		bool flag = base.StartNetWorking();
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext))
		{
			return false;
		}
		return flag | projectUPlayerContext.SendSubmitChasmItemReq(m_chasmId, m_submitItemCount);
	}

	private void OnSubmitChasmItemAck(int p1, List<BagItem> p2)
	{
		Result = p1;
		RewardItems = p2;
		OnTransactionComplete();
	}
}
