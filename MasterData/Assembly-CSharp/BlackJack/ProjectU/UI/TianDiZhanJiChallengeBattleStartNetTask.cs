using System.Collections.Generic;

namespace BlackJack.ProjectU.UI;

public class TianDiZhanJiChallengeBattleStartNetTask : TianDiZhanJiNetTaskBase<TianDiZhanJiChallengeBattleStartNetTask>
{
	private int m_levelId;

	private int m_battleSceneLevel;

	private IEnumerable<int> m_affixIds;

	public TianDiZhanJiChallengeBattleStartNetTask(int _1, int _1, IEnumerable<int> _1)
	{
		m_levelId = _1;
		m_battleSceneLevel = _1;
		m_affixIds = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (playerContext != null)
		{
			playerContext.EventOnTianDiZhanJiBattleStartAck += OnTianDiZhanJiChallengeBattleStart;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (playerContext != null)
		{
			playerContext.EventOnTianDiZhanJiBattleStartAck -= OnTianDiZhanJiChallengeBattleStart;
		}
	}

	protected override bool StartNetWorking()
	{
		bool result = base.StartNetWorking();
		if (playerContext != null)
		{
			result = playerContext.SendTianDiZhanJiBattleStartReq(m_levelId, m_battleSceneLevel, m_affixIds);
		}
		return result;
	}

	private void OnTianDiZhanJiChallengeBattleStart(int _1, int _1, int _1)
	{
		m_result = _1;
		OnTransactionComplete();
	}
}
