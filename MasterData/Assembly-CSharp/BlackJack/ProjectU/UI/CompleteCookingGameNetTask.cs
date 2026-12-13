using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public class CompleteCookingGameNetTask : NetWorkTaskBase
{
	private int m_foodId;

	private int m_knackCount;

	private IList<HomeCookingSeasoningType> m_seasonings;

	public CompleteCookingGameNetTask(int _1, int _1, IList<HomeCookingSeasoningType> _1 = null)
	{
		m_foodId = _1;
		m_knackCount = _1;
		m_seasonings = _1;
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
		return m_playerContext.SendCompletedCookingReq(m_foodId, m_knackCount, m_seasonings.Select((HomeCookingSeasoningType result) => (int)result));
	}

	private void OnCookingCompleteAck(int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
