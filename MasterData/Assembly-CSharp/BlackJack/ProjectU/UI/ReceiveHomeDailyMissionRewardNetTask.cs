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

	public ReceiveHomeDailyMissionRewardNetTask(int _1)
	{
		m_charId = _1;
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

	private void OnReceiveHomeDailyMissionRewardAck(int _1, int _1, List<BagItem> _1, int _1)
	{
		Result = _1;
		m_charId = _1;
		m_items = _1;
		m_exp = _1;
		OnTransactionComplete();
	}
}
