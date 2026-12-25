using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Battle;

public class ArenaBattleCancelNetTask : BattleFinishedNetTask
{
	private new int m_result = int.MinValue;

	public new int Result
	{
		get
		{
			return m_result;
		}
		set
		{
			m_result = value;
		}
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnBattleCancelAck += OnBattleCancelReqAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnBattleCancelAck -= OnBattleCancelReqAck;
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			return projectUPlayerContext.SendBattleCancelReq();
		}
		return false;
	}

	private void OnBattleCancelReqAck(BattleCancelAck p1)
	{
		Result = p1.Result;
		Stop();
	}
}
