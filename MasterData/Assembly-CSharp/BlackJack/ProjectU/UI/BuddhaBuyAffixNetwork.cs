using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class BuddhaBuyAffixNetwork : NetWorkTaskBase
{
	private int m_buddhaId;

	public int m_affixId { get; private set; }

	public BuddhaBuyAffixNetwork(int _1, int _1)
		: base(10f, true, false)
	{
		m_buddhaId = _1;
		m_affixId = _1;
	}

	protected override bool StartNetWorking()
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext))
		{
			return false;
		}
		return base.StartNetWorking() & projectUPlayerContext.SendBuddhaBuyAffix(m_buddhaId, m_affixId);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnBuddhaBuyAffix += OnEventBuddhaBuyAffix;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnBuddhaBuyAffix -= OnEventBuddhaBuyAffix;
		}
	}

	private void OnEventBuddhaBuyAffix(int _1, int _1, int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
