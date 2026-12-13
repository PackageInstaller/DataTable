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

	public DreamSealBattleNetTask(int _1, BattleRecord _1)
	{
		m_record = _1;
		m_levelID = _1;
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

	private void OnBattleFinishAck(int _1, int _1, bool _1, List<BagItem> _1)
	{
		m_result = _1;
		Rewards = _1;
		Stop();
	}
}
