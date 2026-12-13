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

	public TianLuNaCaiGameCompleteNetTask(Dictionary<int, int> _1, int _1, long _1)
	{
		m_dropCollectedStatistics = _1;
		m_offsetScore = _1;
		m_instanceId = _1;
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

	private void OnCompletedGameAck(int _1, List<BagItem> _1)
	{
		Result = _1;
		m_rewards = _1;
		OnTransactionComplete();
	}
}
