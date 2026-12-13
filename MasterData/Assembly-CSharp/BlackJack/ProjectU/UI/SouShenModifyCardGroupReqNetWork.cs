using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

internal class SouShenModifyCardGroupReqNetWork : NetWorkTaskBase
{
	private int m_groupId;

	private int m_cardId;

	private bool m_isAdd;

	private bool m_isRefiner;

	public SouShenModifyCardGroupReqNetWork(bool _1, int _1, int _1, bool _1)
	{
		m_isAdd = _1;
		m_isRefiner = _1;
		m_groupId = _1;
		m_cardId = _1;
	}

	protected override bool StartNetWorking()
	{
		bool flag = base.StartNetWorking();
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext))
		{
			return flag;
		}
		return flag & projectUPlayerContext.SendSouShenSaveCardGroupReq(m_isAdd, m_groupId, m_cardId, m_isRefiner);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventSouShenSaveCardGroupAck += OnAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventSouShenSaveCardGroupAck -= OnAck;
		}
	}

	private void OnAck(int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
