using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class FengShenPracticeNetTask : NetWorkTaskBase<FengShenPracticeNetTask>
{
	private int m_nodeId;

	public FengShenPracticeNetTask(int _1)
	{
		m_nodeId = _1;
	}

	protected override bool StartNetWorking()
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext))
		{
			return false;
		}
		return base.StartNetWorking() & projectUPlayerContext.SendFengShenPracticeReq(m_nodeId);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnFengShenPracticeAck += OnEventFengShenPractice;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnFengShenPracticeAck -= OnEventFengShenPractice;
		}
	}

	private void OnEventFengShenPractice(int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
