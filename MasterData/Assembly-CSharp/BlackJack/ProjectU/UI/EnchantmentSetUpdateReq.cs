using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class EnchantmentSetUpdateReq : NetWorkTaskBase
{
	private JewelryPlanInfo m_planInfo;

	public EnchantmentSetUpdateReq(JewelryPlanInfo p1)
	{
		m_planInfo = p1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnJewelryPlanUpdateAck += OnEnchantmentSetUpdateAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnJewelryPlanUpdateAck -= OnEnchantmentSetUpdateAck;
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return m_playerContext.SendJewelryPlanUpdateReq(m_planInfo);
	}

	protected override void OnGameServerDisconnected()
	{
		base.OnGameServerDisconnected();
	}

	private void OnEnchantmentSetUpdateAck(int p1, JewelryPlanInfo p2)
	{
		Result = p1;
		m_planInfo = p2;
		Stop();
	}
}
