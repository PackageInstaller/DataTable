namespace BlackJack.ProjectU.UI;

public class WuDaoCupSetChampionNetTask : NetWorkTaskBase<WuDaoCupSetChampionNetTask>
{
	private readonly int m_entryId;

	private readonly int m_sectId;

	private readonly int m_charId;

	public int SectId { get; private set; }

	public int CharId { get; private set; }

	public WuDaoCupSetChampionNetTask(int p1, int p2, int p3)
	{
		m_entryId = p1;
		m_sectId = p2;
		m_charId = p3;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendWuDaoCupSetChampionReq(m_entryId, m_sectId, m_charId);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnWuDaoCupSetChampionAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnWuDaoCupSetChampionAck -= OnAck;
	}

	private void OnAck(int p1, int p2, int p3)
	{
		Result = p1;
		SectId = p2;
		CharId = p3;
		OnTransactionComplete();
	}
}
