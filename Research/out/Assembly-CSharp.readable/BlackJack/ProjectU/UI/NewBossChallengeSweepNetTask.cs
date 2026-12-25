using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class NewBossChallengeSweepNetTask : NetWorkTaskBase
{
	private int m_levelId;

	public List<BagItem> m_reward;

	public NewBossChallengeSweepNetTask(int p1)
	{
		m_levelId = p1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnBossChallengeExBattleSweepAck += OnOldRegionBattleSweepAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnBossChallengeExBattleSweepAck -= OnOldRegionBattleSweepAck;
		}
	}

	protected void OnOldRegionBattleSweepAck(int p1, int p2, List<BagItem> p3)
	{
		Result = p1;
		m_levelId = p2;
		m_reward = p3;
		OnTransactionComplete();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendBossChallengeExBattleSweepReq(m_levelId);
	}
}
