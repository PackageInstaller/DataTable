using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class BusinessCardDescUpdateNetTask : NetWorkTaskBase
{
	private string m_desc;

	public BusinessCardDescUpdateNetTask(string p1)
	{
		m_desc = p1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnBusinessCardDescUpdateAck += OnBusinessCardDescUpdateAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnBusinessCardDescUpdateAck -= OnBusinessCardDescUpdateAck;
		}
	}

	protected void OnBusinessCardDescUpdateAck(int p1)
	{
		Result = p1;
		OnTransactionComplete();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendBusinessCardSetDescReq(m_desc);
	}
}
