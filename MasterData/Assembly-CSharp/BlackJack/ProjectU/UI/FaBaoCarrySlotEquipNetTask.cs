using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class FaBaoCarrySlotEquipNetTask : NetWorkTaskBase
{
	public int m_faBaoId;

	public int m_slotId;

	public bool m_isRemove;

	public FaBaoCarrySlotEquipNetTask(int _1, int _1, bool _1)
	{
		m_faBaoId = _1;
		m_slotId = _1;
		m_isRemove = _1;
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

	protected void OnChatMessageAck(int _1, int _1, int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
