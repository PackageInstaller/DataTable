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

	public SubmitChasmItemNetwork(int _1, int _1)
		: base(10f, true, false)
	{
		m_chasmId = _1;
		m_submitItemCount = _1;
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

	private void OnSubmitChasmItemAck(int _1, List<BagItem> _1)
	{
		Result = _1;
		RewardItems = _1;
		OnTransactionComplete();
	}
}
