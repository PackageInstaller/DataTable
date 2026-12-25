using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public class CompleteCookingGameNetTask : NetWorkTaskBase
{
	private int m_foodId;

	private int m_knackCount;

	private IList<HomeCookingSeasoningType> m_seasonings;

	public CompleteCookingGameNetTask(int p1, int p2, IList<HomeCookingSeasoningType> p3 = null)
	{
		m_foodId = p1;
		m_knackCount = p2;
		m_seasonings = p3;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnCompletedCookingAck += OnCookingCompleteAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnCompletedCookingAck -= OnCookingCompleteAck;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendCompletedCookingReq(m_foodId, m_knackCount, m_seasonings.Select((HomeCookingSeasoningType p1) => (int)p1));
	}

	private void OnCookingCompleteAck(int p1)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
