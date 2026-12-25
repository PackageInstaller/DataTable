using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class ChangeHeadPetNetTask : NetWorkTaskBase
{
	private int m_headPetId;

	public ChangeHeadPetNetTask(int p1)
	{
		m_headPetId = p1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnPetSetAck += OnPetSetAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnPetSetAck -= OnPetSetAck;
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendPetSetReq(m_headPetId);
	}

	protected void OnPetSetAck(int p1)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
