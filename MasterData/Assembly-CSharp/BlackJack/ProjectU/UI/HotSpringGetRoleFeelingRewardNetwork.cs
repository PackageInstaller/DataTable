using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class HotSpringGetRoleFeelingRewardNetwork : NetWorkTaskBase<HotSpringGetRoleFeelingRewardNetwork>
{
	private int m_roleID;

	private int m_index;

	public List<BagItem> Rewards { get; private set; }

	public HotSpringGetRoleFeelingRewardNetwork(int _1, int _1)
	{
		m_roleID = _1;
		m_index = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnHotSpringGetRoleFeelingRewardAck += OnHotSpringGetRoleFeelingRewardAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnHotSpringGetRoleFeelingRewardAck -= OnHotSpringGetRoleFeelingRewardAck;
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			return projectUPlayerContext.SendHotSpringGetRoleFeelingRewardReq(m_roleID, m_index);
		}
		return false;
	}

	private void OnHotSpringGetRoleFeelingRewardAck(int _1, List<BagItem> _1)
	{
		Result = _1;
		Rewards = _1;
		OnTransactionComplete();
	}
}
