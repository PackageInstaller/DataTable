using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class XiyouOpenCardPackNetTask : NetWorkTaskBase<XiyouOpenCardPackNetTask>
{
	private readonly int m_packId;

	public int m_addCardPackCount;

	public bool IsLucky { get; private set; }

	public List<int> CardList { get; private set; }

	public XiyouOpenCardPackNetTask(int p1)
	{
		m_packId = p1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendXiyouOpenCardPackReq(m_packId);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnXiyouOpenCardPackAck += OnFinishAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnXiyouOpenCardPackAck -= OnFinishAck;
	}

	private void OnFinishAck(int p1, XiyouOpenedCardPackInfo p2, int p3)
	{
		if (p2.PackId == m_packId)
		{
			Result = p1;
			CardList = p2.PackCards;
			IsLucky = p2.IsLucky;
			m_addCardPackCount = p3;
			OnTransactionComplete();
		}
	}
}
