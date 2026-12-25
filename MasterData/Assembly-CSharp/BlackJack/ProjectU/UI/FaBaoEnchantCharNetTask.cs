namespace BlackJack.ProjectU.UI;

public class FaBaoEnchantCharNetTask : PeakArenaNetTaskBase<FaBaoEnchantCharNetTask>
{
	public int fabaoId { get; private set; }

	public int slotId { get; private set; }

	public int charId { get; private set; }

	public FaBaoEnchantCharNetTask(int p1, int p2, int p3)
	{
		fabaoId = p1;
		slotId = p2;
		charId = p3;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnFaBaoEnchantCharAck += OnEnchantCharAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnFaBaoEnchantCharAck -= OnEnchantCharAck;
	}

	protected void OnEnchantCharAck(int p1, int p2, int p3, int p4)
	{
		Result = p1;
		OnTransactionComplete();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return m_playerContext.SendFaBaoEnchantCharReq(fabaoId, slotId, charId);
	}
}
