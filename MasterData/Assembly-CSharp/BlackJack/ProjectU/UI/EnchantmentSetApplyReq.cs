namespace BlackJack.ProjectU.UI;

public class EnchantmentSetApplyReq : NetWorkTaskBase
{
	private int m_charId;

	private int m_index;

	public EnchantmentSetApplyReq(int _1, int _1)
	{
		m_charId = _1;
		m_index = _1;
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

	private void OnEnchantmentSetApplyAck(int _1)
	{
		Result = _1;
		Stop();
	}
}
