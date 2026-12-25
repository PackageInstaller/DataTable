using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class BuddhaBattleStartNetwork : NetWorkTaskBase
{
	public int m_levelId { get; private set; }

	public List<int> m_ourAffixIds { get; private set; }

	public List<int> m_enemyAffixIds { get; private set; }

	public BuddhaBattleStartNetwork(int p1, List<int> p2, List<int> p3)
		: base(10f, p2: true, p3: false)
	{
		m_levelId = p1;
		m_ourAffixIds = p2;
		m_enemyAffixIds = p3;
	}

	protected override bool StartNetWorking()
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext))
		{
			return false;
		}
		return base.StartNetWorking() & projectUPlayerContext.SendBuddhaBattleStart(m_levelId, m_ourAffixIds, m_enemyAffixIds);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnBuddhaBattleStart += OnEventBuddhaBattleStart;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnBuddhaBattleStart -= OnEventBuddhaBattleStart;
		}
	}

	private void OnEventBuddhaBattleStart(int p1, int p2, List<int> p3, List<int> p4)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
