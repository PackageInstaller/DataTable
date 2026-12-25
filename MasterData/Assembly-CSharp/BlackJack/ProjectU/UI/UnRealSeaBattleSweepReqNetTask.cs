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

	public UnRealSeaBattleSweepReqNetTask(int p1, ConfigDataUnrealSeaLevelInfo p2)
	{
		m_activityId = p1;
		mCfgBattlesec = p2;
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

	private void OnUnrealSeaBattleSweepAck(int p1, int p2, List<BagItem> p3)
	{
		Stop();
		Result = p1;
		Reward = p3;
		if (EventOnUnrealSeaDlgRecRewardAck != null)
		{
			EventOnUnrealSeaDlgRecRewardAck(p1, p2, p3);
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendUnrealSeaBattleSectionSweepReq(m_activityId, mCfgBattlesec.ID);
	}
}
