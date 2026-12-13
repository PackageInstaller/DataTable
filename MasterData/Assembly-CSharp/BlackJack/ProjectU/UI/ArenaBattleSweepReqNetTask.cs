using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class ArenaBattleSweepReqNetTask : ArenaNetTask
{
	private ulong m_instanceId;

	private List<BagItem> m_rewards;

	public ulong instanceId => m_instanceId;

	public List<BagItem> rewards => m_rewards;

	public ArenaBattleSweepReqNetTask(ulong _1)
	{
		m_instanceId = _1;
		m_autoRetry = false;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameStaticVar.playerContext != null)
		{
			GameStaticVar.playerContext.EventOnArenaSweepAck += OnArenaSweepAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameStaticVar.playerContext != null)
		{
			GameStaticVar.playerContext.EventOnArenaSweepAck -= OnArenaSweepAck;
		}
	}

	protected override bool StartNetWorking()
	{
		bool result = base.StartNetWorking();
		if (GameStaticVar.playerContext != null)
		{
			result = GameStaticVar.playerContext.SendArenaSweepReq(m_instanceId);
		}
		return result;
	}

	private void OnArenaSweepAck(int _1, ulong _1, List<BagItem> _1)
	{
		m_result = _1;
		m_instanceId = _1;
		m_rewards = _1;
		OnTransactionComplete();
	}
}
