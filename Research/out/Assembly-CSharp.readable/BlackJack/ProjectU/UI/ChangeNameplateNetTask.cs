using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class ChangeNameplateNetTask : NetWorkTaskBase
{
	private int m_nameplateId;

	public ChangeNameplateNetTask(int p1)
	{
		m_nameplateId = p1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnChangeTitleAck += OnNameplateSetAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnChangeTitleAck -= OnNameplateSetAck;
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendChangeTitleReq(m_nameplateId);
	}

	protected void OnNameplateSetAck(int p1)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
