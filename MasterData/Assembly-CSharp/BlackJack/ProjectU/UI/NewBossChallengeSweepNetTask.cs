using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class NewBossChallengeSweepNetTask : NetWorkTaskBase
{
	private int m_levelId;

	public List<BagItem> m_reward;

	public NewBossChallengeSweepNetTask(int _1)
	{
		m_levelId = _1;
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

	protected void OnOldRegionBattleSweepAck(int _1, int _1, List<BagItem> _1)
	{
		Result = _1;
		m_levelId = _1;
		m_reward = _1;
		OnTransactionComplete();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendBossChallengeExBattleSweepReq(m_levelId);
	}
}
