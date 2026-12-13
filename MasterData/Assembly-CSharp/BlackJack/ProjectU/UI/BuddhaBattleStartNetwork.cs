using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class BuddhaBattleStartNetwork : NetWorkTaskBase
{
	public int m_levelId { get; private set; }

	public List<int> m_ourAffixIds { get; private set; }

	public List<int> m_enemyAffixIds { get; private set; }

	public BuddhaBattleStartNetwork(int _1, List<int> _1, List<int> _1)
		: base(10f, true, false)
	{
		m_levelId = _1;
		m_ourAffixIds = _1;
		m_enemyAffixIds = _1;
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

	private void OnEventBuddhaBattleStart(int _1, int _1, List<int> _1, List<int> _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
