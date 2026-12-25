using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class BuddhaBuyAffixNetwork : NetWorkTaskBase
{
	private int m_buddhaId;

	public int m_affixId { get; private set; }

	public BuddhaBuyAffixNetwork(int p1, int p2)
		: base(10f, p2: true, p3: false)
	{
		m_buddhaId = p1;
		m_affixId = p2;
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

	private void OnEventBuddhaBuyAffix(int p1, int p2, int p3)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
