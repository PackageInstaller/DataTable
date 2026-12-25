using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class FaBaoUnlockNetTask : NetWorkTaskBase
{
	public int m_faBaoId;

	public FaBaoUnlockNetTask(int p1)
	{
		m_faBaoId = p1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnFaBaoUnlockAck += OnItemUserAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnFaBaoUnlockAck -= OnItemUserAck;
		}
	}

	protected void OnItemUserAck(int p1, int p2)
	{
		Result = p1;
		m_faBaoId = p2;
		OnTransactionComplete();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendFaBaoUnlockReq(m_faBaoId);
	}
}
