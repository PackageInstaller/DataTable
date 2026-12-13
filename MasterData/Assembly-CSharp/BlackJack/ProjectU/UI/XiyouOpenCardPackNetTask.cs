using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class XiyouOpenCardPackNetTask : NetWorkTaskBase<XiyouOpenCardPackNetTask>
{
	private readonly int m_packId;

	public int m_addCardPackCount;

	public bool IsLucky { get; private set; }

	public List<int> CardList { get; private set; }

	public XiyouOpenCardPackNetTask(int _1)
	{
		m_packId = _1;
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

	private void OnFinishAck(int _1, XiyouOpenedCardPackInfo _1, int _1)
	{
		if (_1.PackId == m_packId)
		{
			Result = _1;
			CardList = _1.PackCards;
			IsLucky = _1.IsLucky;
			m_addCardPackCount = _1;
			OnTransactionComplete();
		}
	}
}
