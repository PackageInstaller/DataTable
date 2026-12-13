using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public sealed class TearlessGateBattleFinishNetTask : NetWorkTaskBase
{
	public Grid2D m_pos;

	public BattleRecord m_record;

	public TearlessGateBattleFinishResult finishResult;

	public TearlessGateBattleFinishNetTask(Grid2D _1, BattleRecord _1)
	{
		m_pos = _1;
		m_record = _1;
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

	private void OnTearlessGateBattleFinishAck(int _1, Grid2D _1, TearlessGateBattleFinishResult _1)
	{
		Result = _1;
		finishResult = _1;
		OnTransactionComplete();
	}
}
