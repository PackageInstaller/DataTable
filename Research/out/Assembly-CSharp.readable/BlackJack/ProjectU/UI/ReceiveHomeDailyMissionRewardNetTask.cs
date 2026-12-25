using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public sealed class ReceiveHomeDailyMissionRewardNetTask : NetWorkTaskBase
{
	public int m_exp;

	public int m_charId;

	public List<BagItem> m_items;

	public ReceiveHomeDailyMissionRewardNetTask(int p1)
	{
		m_charId = p1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnReceiveHomeDailyMissionRewardAck += OnReceiveHomeDailyMissionRewardAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnReceiveHomeDailyMissionRewardAck -= OnReceiveHomeDailyMissionRewardAck;
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendReceiveHomeDailyMissionRewardReq(m_charId);
	}

	private void OnReceiveHomeDailyMissionRewardAck(int p1, int p2, List<BagItem> p3, int p4)
	{
		Result = p1;
		m_charId = p2;
		m_items = p3;
		m_exp = p4;
		OnTransactionComplete();
	}
}
