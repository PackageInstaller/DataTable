using System.Collections.Generic;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class XiYouRogueBuyOrRemoveCardNetTask : NetWorkTaskBase
{
	private int m_shopItemId;

	private List<int> m_param;

	public XiYouRogueBuyOrRemoveCardNetTask(int _1, List<int> _1 = null)
	{
		m_shopItemId = _1;
		m_param = _1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendXiyouWayPointShopBuyReq(m_shopItemId, m_param ?? new List<int>(0));
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnXiyouWayPointShopBuyAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnXiyouWayPointShopBuyAck -= OnAck;
	}

	private void OnAck(int _1, int _1, List<int> _1)
	{
		Result = _1;
		if (Result != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(Result);
		}
		OnTransactionComplete();
	}
}
