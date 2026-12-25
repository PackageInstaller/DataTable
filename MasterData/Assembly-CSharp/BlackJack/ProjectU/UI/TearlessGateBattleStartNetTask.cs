using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public sealed class TearlessGateBattleStartNetTask : NetWorkTaskBase
{
	public Grid2D m_pos;

	public List<int> m_useItems = new List<int>();

	private int m_index = int.MinValue;

	public TearlessGateBattleStartNetTask(Grid2D p1, List<int> p2 = null, int p3 = int.MinValue)
	{
		m_pos = p1;
		m_index = p3;
		m_useItems.Clear();
		if (p2 != null)
		{
			m_useItems.AddRange(p2);
		}
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnTearlessGateBattleStartAck += OnTearlessGateBattleStartAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnTearlessGateBattleStartAck -= OnTearlessGateBattleStartAck;
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendTearlessGateBattleStartReq(m_pos, m_useItems, m_index);
	}

	private void OnTearlessGateBattleStartAck(int p1, Grid2D p2)
	{
		Result = p1;
		m_pos = p2;
		OnTransactionComplete();
	}
}
