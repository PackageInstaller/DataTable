namespace BlackJack.ProjectU.UI;

public sealed class StarCrystalReforgeNetTask : NetWorkTaskBase
{
	private readonly int m_charId;

	private readonly int m_slotId;

	private readonly int m_crystalId;

	public StarCrystalReforgeNetTask(int p1, int p2, int p3)
		: base(10f, p2: true, p3: false)
	{
		m_charId = p1;
		m_slotId = p2;
		m_crystalId = p3;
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

	private void OnReforgeAck(int p1, int p2, int p3, int p4)
	{
		if (p2 == m_charId && p3 == m_slotId)
		{
			Result = p1;
			OnTransactionComplete();
		}
	}
}
