using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class OperatePushTypeNetTask : NetWorkTaskBase
{
	private bool m_isOpenOperate;

	private int m_pushType;

	public OperatePushTypeNetTask(bool _1, int _1)
	{
		m_isOpenOperate = _1;
		m_pushType = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnOperatePushTypeAck += OnOperatePushTypeAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnOperatePushTypeAck -= OnOperatePushTypeAck;
		}
	}

	protected override bool StartNetWorking()
	{
		bool flag = base.StartNetWorking();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			flag |= projectUPlayerContext.SendOperatePushTypeReq(m_isOpenOperate, m_pushType);
		}
		return flag;
	}

	protected void OnOperatePushTypeAck(int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
