using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.Battle;

public class DreamSealBattleNetTask : BattleFinishedNetTask
{
	private readonly BattleRecord m_record;

	private readonly int m_levelID;

	public List<BagItem> Rewards { get; private set; }

	public DreamSealBattleNetTask(int p1, BattleRecord p2)
	{
		m_record = p2;
		m_levelID = p1;
		m_autoRetry = true;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnHalloweenBattleFinish += OnBattleFinishAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnHalloweenBattleFinish -= OnBattleFinishAck;
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			return projectUPlayerContext.SendHalloweenBattleFinishReq(m_levelID, m_record);
		}
		return false;
	}

	private void OnBattleFinishAck(int p1, int p2, bool p3, List<BagItem> p4)
	{
		m_result = p1;
		Rewards = p4;
		Stop();
	}
}
