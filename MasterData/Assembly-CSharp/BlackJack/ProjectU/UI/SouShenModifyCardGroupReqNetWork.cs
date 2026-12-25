using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

internal class SouShenModifyCardGroupReqNetWork : NetWorkTaskBase
{
	private int m_groupId;

	private int m_cardId;

	private bool m_isAdd;

	private bool m_isRefiner;

	public SouShenModifyCardGroupReqNetWork(bool p1, int p2, int p3, bool p4)
	{
		m_isAdd = p1;
		m_isRefiner = p4;
		m_groupId = p2;
		m_cardId = p3;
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

	private void OnAck(int p1)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
