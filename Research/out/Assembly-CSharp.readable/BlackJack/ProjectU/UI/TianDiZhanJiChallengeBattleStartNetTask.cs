using System.Collections.Generic;

namespace BlackJack.ProjectU.UI;

public class TianDiZhanJiChallengeBattleStartNetTask : TianDiZhanJiNetTaskBase<TianDiZhanJiChallengeBattleStartNetTask>
{
	private int m_levelId;

	private int m_battleSceneLevel;

	private IEnumerable<int> m_affixIds;

	public TianDiZhanJiChallengeBattleStartNetTask(int p1, int p2, IEnumerable<int> p3)
	{
		m_levelId = p1;
		m_battleSceneLevel = p2;
		m_affixIds = p3;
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

	private void OnTianDiZhanJiChallengeBattleStart(int p1, int p2, int p3)
	{
		m_result = p1;
		OnTransactionComplete();
	}
}
