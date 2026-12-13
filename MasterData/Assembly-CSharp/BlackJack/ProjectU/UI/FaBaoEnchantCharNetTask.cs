namespace BlackJack.ProjectU.UI;

public class FaBaoEnchantCharNetTask : PeakArenaNetTaskBase<FaBaoEnchantCharNetTask>
{
	public int fabaoId { get; private set; }

	public int slotId { get; private set; }

	public int charId { get; private set; }

	public FaBaoEnchantCharNetTask(int _1, int _1, int _1)
	{
		fabaoId = _1;
		slotId = _1;
		charId = _1;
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

	protected void OnEnchantCharAck(int _1, int _1, int _1, int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return m_playerContext.SendFaBaoEnchantCharReq(fabaoId, slotId, charId);
	}
}
