using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public sealed class GiveHomeCharacterGiftTask : NetWorkTaskBase
{
	public int m_charId;

	public BagItem m_item;

	public GiveHomeCharacterGiftTask(int p1, BagItem p2)
	{
		m_charId = p1;
		m_item = p2;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGiveHomeCharacterGiftAck += OnGiveHomeCharacterGiftAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGiveHomeCharacterGiftAck -= OnGiveHomeCharacterGiftAck;
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendGiveHomeCharacterGiftReq(m_charId, m_item);
	}

	private void OnGiveHomeCharacterGiftAck(int p1)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
