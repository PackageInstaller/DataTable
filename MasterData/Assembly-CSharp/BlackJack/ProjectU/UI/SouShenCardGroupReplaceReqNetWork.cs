using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

internal class SouShenCardGroupReplaceReqNetWork : NetWorkTaskBase
{
	public SouShenCardGroupExportInfo m_exportInfo;

	public int GroupId { get; private set; }

	public SouShenCardGroupReplaceReqNetWork(int _1, SouShenCardGroupExportInfo _1)
	{
		GroupId = _1;
		m_exportInfo = _1;
	}

	protected override bool StartNetWorking()
	{
		bool flag = base.StartNetWorking();
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext))
		{
			return flag;
		}
		return flag & projectUPlayerContext.SendSouShenCardGroupReplaceReq(GroupId, m_exportInfo);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventSouShenReplaceCardGroupAck += OnAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventSouShenReplaceCardGroupAck -= OnAck;
		}
	}

	private void OnAck(int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
