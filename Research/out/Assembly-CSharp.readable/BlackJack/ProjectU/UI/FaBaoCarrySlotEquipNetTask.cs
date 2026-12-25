using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class FaBaoCarrySlotEquipNetTask : NetWorkTaskBase
{
	public int m_faBaoId;

	public int m_slotId;

	public bool m_isRemove;

	public FaBaoCarrySlotEquipNetTask(int p1, int p2, bool p3)
	{
		m_faBaoId = p1;
		m_slotId = p2;
		m_isRemove = p3;
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			return projectUPlayerContext.SendFaBaoCarrySlotEquipReq((!m_isRemove) ? m_faBaoId : 0, m_slotId);
		}
		return false;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnFaBaoCarrySlotEquipAck += OnChatMessageAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnFaBaoCarrySlotEquipAck -= OnChatMessageAck;
		}
	}

	protected void OnChatMessageAck(int p1, int p2, int p3)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
