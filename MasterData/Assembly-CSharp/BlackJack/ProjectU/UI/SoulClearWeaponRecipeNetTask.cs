namespace BlackJack.ProjectU.UI;

public class SoulClearWeaponRecipeNetTask : NetWorkTaskBase<SoulClearWeaponRecipeNetTask>
{
	protected override bool StartNetWorking()
	{
		return m_playerContext.SendClearWeaponRecipeReq();
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnClearWeaponRecipeAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnClearWeaponRecipeAck -= OnAck;
	}

	private void OnAck(int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
