using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public sealed class ReceiveHomeCharacterLevelRewardTask : NetWorkTaskBase
{
	public int m_charId;

	public List<BagItem> m_items = new List<BagItem>();

	public ReceiveHomeCharacterLevelRewardTask(int _1)
	{
		m_charId = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnReceiveHomeCharacterLevelRewardAck += OnGiveHomeCharacterGiftAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnReceiveHomeCharacterLevelRewardAck -= OnGiveHomeCharacterGiftAck;
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendReceiveHomeCharacterLevelRewardReq(m_charId);
	}

	private void OnGiveHomeCharacterGiftAck(int _1, int _1, List<BagItem> _1)
	{
		Result = _1;
		m_items = _1;
		OnTransactionComplete();
	}
}
