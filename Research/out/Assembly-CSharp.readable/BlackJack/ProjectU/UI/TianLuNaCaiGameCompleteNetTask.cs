using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class TianLuNaCaiGameCompleteNetTask : NetWorkTaskBase
{
	public List<BagItem> m_rewards;

	public Dictionary<int, int> m_dropCollectedStatistics;

	public int m_offsetScore;

	public long m_instanceId;

	private new ProjectUPlayerContext m_playerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public TianLuNaCaiGameCompleteNetTask(Dictionary<int, int> p1, int p2, long p3)
	{
		m_dropCollectedStatistics = p1;
		m_offsetScore = p2;
		m_instanceId = p3;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnCompletedMakeMoneyAck += OnCompletedGameAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnCompletedMakeMoneyAck -= OnCompletedGameAck;
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return m_playerContext.SendCompletedMakeMoneyReq(m_dropCollectedStatistics, m_offsetScore);
	}

	private void OnCompletedGameAck(int p1, List<BagItem> p2)
	{
		Result = p1;
		m_rewards = p2;
		OnTransactionComplete();
	}
}
