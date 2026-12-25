using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class GetGuildMissionGetRewardNetWork : NetWorkTaskBase
{
	private readonly int m_missionId;

	public List<BagItem> RewardBagItems { get; private set; }

	public GetGuildMissionGetRewardNetWork(int p1)
	{
		m_missionId = p1;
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

	private void OnGuildMissionGetRewardAck(int p1, List<BagItem> p2)
	{
		Result = p1;
		RewardBagItems = p2;
		OnTransactionComplete();
	}
}
