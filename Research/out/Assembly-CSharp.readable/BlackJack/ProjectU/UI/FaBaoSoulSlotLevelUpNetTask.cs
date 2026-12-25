using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class FaBaoSoulSlotLevelUpNetTask : NetWorkTaskBase
{
	public int m_faBaoId;

	public int m_slotId;

	public FaBaoSoulSlotLevelUpNetTask(int p1, int p2)
	{
		m_faBaoId = p1;
		m_slotId = p2;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnFaBaoSoulSlotLevelUpAck += OnItemUserAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnFaBaoSoulSlotLevelUpAck -= OnItemUserAck;
		}
	}

	protected void OnItemUserAck(int p1, int p2, int p3)
	{
		Result = p1;
		OnTransactionComplete();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendFaBaoSoulSlotLevelUpReq(m_faBaoId, m_slotId);
	}
}
