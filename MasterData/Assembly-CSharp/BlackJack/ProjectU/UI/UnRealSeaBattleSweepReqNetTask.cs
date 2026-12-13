using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class UnRealSeaBattleSweepReqNetTask : NetWorkTaskBase
{
	public Action<int, int, List<BagItem>> EventOnUnrealSeaDlgRecRewardAck;

	private int m_activityId;

	private ConfigDataUnrealSeaLevelInfo mCfgBattlesec;

	public List<BagItem> Reward { get; private set; }

	public UnRealSeaBattleSweepReqNetTask(int _1, ConfigDataUnrealSeaLevelInfo _1)
	{
		m_activityId = _1;
		mCfgBattlesec = _1;
		m_autoRetry = false;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnUnrealSeaBattleSectionSweepAck += OnUnrealSeaBattleSweepAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnUnrealSeaBattleSectionSweepAck -= OnUnrealSeaBattleSweepAck;
		}
	}

	private void OnUnrealSeaBattleSweepAck(int _1, int _1, List<BagItem> _1)
	{
		Stop();
		Result = _1;
		Reward = _1;
		if (EventOnUnrealSeaDlgRecRewardAck != null)
		{
			EventOnUnrealSeaDlgRecRewardAck(_1, _1, _1);
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendUnrealSeaBattleSectionSweepReq(m_activityId, mCfgBattlesec.ID);
	}
}
