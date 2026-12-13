using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class FaBaoSoulSlotLinbaoEquipNetTask : NetWorkTaskBase
{
	public int m_faBaoId;

	public int m_slotId;

	public int m_linbaoHandBookId;

	public FaBaoSoulSlotLinbaoEquipNetTask(int _1, int _1, int _1)
	{
		m_faBaoId = _1;
		m_slotId = _1;
		m_linbaoHandBookId = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnFaBaoSoulSlotLinbaoEquipAck += OnItemUserAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnFaBaoSoulSlotLinbaoEquipAck -= OnItemUserAck;
		}
	}

	protected void OnItemUserAck(int _1, int _1, int _1, int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendFaBaoSoulSlotLinbaoEquipReq(m_faBaoId, m_slotId, m_linbaoHandBookId);
	}
}
