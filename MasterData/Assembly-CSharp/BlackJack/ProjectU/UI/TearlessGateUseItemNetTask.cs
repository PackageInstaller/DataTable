using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public sealed class TearlessGateUseItemNetTask : NetWorkTaskBase
{
	public List<TearlessGateResultInfo> m_resultInfo;

	public BagItem m_item;

	public Grid2D m_pos;

	public TearlessGateUseItemNetTask(BagItem _1, Grid2D _1)
	{
		m_item = _1;
		m_pos = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnTearlessGateUseItemAck += OnTearlessGateUseItemAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnTearlessGateUseItemAck -= OnTearlessGateUseItemAck;
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendTearlessGateUseItemReq(m_item.m_itemId, m_pos);
	}

	private void OnTearlessGateUseItemAck(int _1, int _1, Grid2D _1, List<TearlessGateResultInfo> _1)
	{
		Result = _1;
		m_pos = _1;
		m_resultInfo = _1;
		OnTransactionComplete();
	}
}
