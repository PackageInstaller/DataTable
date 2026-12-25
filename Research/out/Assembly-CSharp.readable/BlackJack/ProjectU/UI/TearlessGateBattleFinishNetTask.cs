using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public sealed class TearlessGateBattleFinishNetTask : NetWorkTaskBase
{
	public Grid2D m_pos;

	public BattleRecord m_record;

	public TearlessGateBattleFinishResult finishResult;

	public TearlessGateBattleFinishNetTask(Grid2D p1, BattleRecord p2)
	{
		m_pos = p1;
		m_record = p2;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnTearlessGateBattleFinishAck += OnTearlessGateBattleFinishAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnTearlessGateBattleFinishAck -= OnTearlessGateBattleFinishAck;
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendTearlessGateBattleFinishReq(m_pos, m_record);
	}

	private void OnTearlessGateBattleFinishAck(int p1, Grid2D p2, TearlessGateBattleFinishResult p3)
	{
		Result = p1;
		finishResult = p3;
		OnTransactionComplete();
	}
}
