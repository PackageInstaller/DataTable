namespace BlackJack.ProjectU.UI;

public sealed class StarCrystalReforgeNetTask : NetWorkTaskBase
{
	private readonly int m_charId;

	private readonly int m_slotId;

	private readonly int m_crystalId;

	public StarCrystalReforgeNetTask(int _1, int _1, int _1)
		: base(10f, true, false)
	{
		m_charId = _1;
		m_slotId = _1;
		m_crystalId = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnCharacterStarCrystalReforgeAck += OnReforgeAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		m_playerContext.EventOnCharacterStarCrystalReforgeAck -= OnReforgeAck;
		base.UnregisterNetworkEvent();
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendCharacterStarCrystalReforgeReq(m_charId, m_slotId, m_crystalId);
	}

	private void OnReforgeAck(int _1, int _1, int _1, int _1)
	{
		if (_1 == m_charId && _1 == m_slotId)
		{
			Result = _1;
			OnTransactionComplete();
		}
	}
}
