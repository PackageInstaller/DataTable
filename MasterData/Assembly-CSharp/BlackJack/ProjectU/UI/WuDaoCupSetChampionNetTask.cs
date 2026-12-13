namespace BlackJack.ProjectU.UI;

public class WuDaoCupSetChampionNetTask : NetWorkTaskBase<WuDaoCupSetChampionNetTask>
{
	private readonly int m_entryId;

	private readonly int m_sectId;

	private readonly int m_charId;

	public int SectId { get; private set; }

	public int CharId { get; private set; }

	public WuDaoCupSetChampionNetTask(int _1, int _1, int _1)
	{
		m_entryId = _1;
		m_sectId = _1;
		m_charId = _1;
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

	private void OnAck(int _1, int _1, int _1)
	{
		Result = _1;
		SectId = _1;
		CharId = _1;
		OnTransactionComplete();
	}
}
