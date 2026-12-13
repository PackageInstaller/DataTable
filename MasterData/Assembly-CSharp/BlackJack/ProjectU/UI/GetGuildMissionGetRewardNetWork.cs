using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class GetGuildMissionGetRewardNetWork : NetWorkTaskBase
{
	private readonly int m_missionId;

	public List<BagItem> RewardBagItems { get; private set; }

	public GetGuildMissionGetRewardNetWork(int _1)
	{
		m_missionId = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGuildMissionGetRewardAck += OnGuildMissionGetRewardAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGuildMissionGetRewardAck -= OnGuildMissionGetRewardAck;
		}
	}

	protected override bool StartNetWorking()
	{
		bool flag = base.StartNetWorking();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			flag &= projectUPlayerContext.SendGuildMissionGetRewardReq(m_missionId);
		}
		return flag;
	}

	private void OnGuildMissionGetRewardAck(int _1, List<BagItem> _1)
	{
		Result = _1;
		RewardBagItems = _1;
		OnTransactionComplete();
	}
}
