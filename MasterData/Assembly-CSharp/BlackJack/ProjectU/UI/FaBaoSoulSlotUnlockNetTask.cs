using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class FaBaoSoulSlotUnlockNetTask : NetWorkTaskBase
{
	public int m_faBaoId;

	public int m_slotId;

	public FaBaoSoulSlotUnlockNetTask(int _1, int _1)
	{
		m_faBaoId = _1;
		m_slotId = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnFaBaoSoulSlotUnlockAck += OnItemUserAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnFaBaoSoulSlotUnlockAck -= OnItemUserAck;
		}
	}

	protected void OnItemUserAck(int _1, int _1, int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendFaBaoSoulSlotUnlockReq(m_faBaoId, m_slotId);
	}
}
