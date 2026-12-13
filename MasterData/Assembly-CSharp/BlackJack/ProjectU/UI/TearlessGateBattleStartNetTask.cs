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

	public TearlessGateBattleStartNetTask(Grid2D _1, List<int> _1 = null, int _1 = int.MinValue)
	{
		m_pos = _1;
		m_index = _1;
		m_useItems.Clear();
		if (_1 != null)
		{
			m_useItems.AddRange(_1);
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

	private void OnTearlessGateBattleStartAck(int _1, Grid2D _1)
	{
		Result = _1;
		m_pos = _1;
		OnTransactionComplete();
	}
}
