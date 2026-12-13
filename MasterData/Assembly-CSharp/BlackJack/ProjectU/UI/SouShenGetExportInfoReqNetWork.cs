using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

internal class SouShenGetExportInfoReqNetWork : NetWorkTaskBase
{
	private string m_key;

	public SouShenCardGroupExportInfo ExportInfo { get; private set; }

	public bool IsPartValid { get; private set; }

	public SouShenGetExportInfoReqNetWork(string _1)
	{
		m_key = _1;
	}

	protected override bool StartNetWorking()
	{
		bool flag = base.StartNetWorking();
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext))
		{
			return flag;
		}
		return flag & projectUPlayerContext.SendSouShenCardGroupExportGetReq(m_key);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventSouShenGetExportInfoAck += OnAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventSouShenGetExportInfoAck -= OnAck;
		}
	}

	private void OnAck(int _1, SouShenCardGroupExportInfo _1, bool _1)
	{
		Result = _1;
		ExportInfo = _1;
		IsPartValid = _1;
		OnTransactionComplete();
	}
}
