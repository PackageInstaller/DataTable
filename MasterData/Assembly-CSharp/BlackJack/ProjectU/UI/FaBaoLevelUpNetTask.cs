using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class FaBaoLevelUpNetTask : PeakArenaNetTaskBase<FaBaoLevelUpNetTask>
{
	public int m_faBaoId;

	public FaBaoLevelUpNetTask(int p1)
	{
		m_faBaoId = p1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnFaBaoLevelUpAck += OnLevelUpAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnFaBaoLevelUpAck -= OnLevelUpAck;
		}
	}

	protected void OnLevelUpAck(int p1, int p2)
	{
		Result = p1;
		OnTransactionComplete();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendFaBaoLevelUpReq(m_faBaoId);
	}
}
