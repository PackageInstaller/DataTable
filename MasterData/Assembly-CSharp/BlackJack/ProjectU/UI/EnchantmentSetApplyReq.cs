namespace BlackJack.ProjectU.UI;

public class EnchantmentSetApplyReq : NetWorkTaskBase
{
	private int m_charId;

	private int m_index;

	public EnchantmentSetApplyReq(int p1, int p2)
	{
		m_charId = p1;
		m_index = p2;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnJewelryPlanApplyAck += OnEnchantmentSetApplyAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnJewelryPlanApplyAck -= OnEnchantmentSetApplyAck;
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return m_playerContext.SendJewelryPlanApplyReq(m_charId, m_index);
	}

	protected override void OnGameServerDisconnected()
	{
		base.OnGameServerDisconnected();
	}

	private void OnEnchantmentSetApplyAck(int p1)
	{
		Result = p1;
		Stop();
	}
}
