using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class HomeTravelCompleteNetTask : NetWorkTaskBase
{
	private int m_cityId;

	public HomeTravelHistoryInfo RespHistoryInfo { get; private set; }

	public HomeTravelCompleteNetTask(int _1)
	{
		m_cityId = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnHomeTravelCompleteAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnHomeTravelCompleteAck -= OnAck;
		}
	}

	protected void OnAck(int _1, HomeTravelHistoryInfo _1)
	{
		Result = _1;
		RespHistoryInfo = _1;
		OnTransactionComplete();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendHomeTravelCompleteReq(m_cityId);
	}
}
