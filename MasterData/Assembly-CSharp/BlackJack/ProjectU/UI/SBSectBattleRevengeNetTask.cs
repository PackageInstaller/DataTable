using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class SBSectBattleRevengeNetTask : NetWorkTaskBase
{
	private ulong m_revengeId;

	public ulong MatchInstanceId { get; private set; }

	public SBSectDefenceInfo DefenseInfo { get; private set; }

	public SBSectDefencePlayerSummaryInfo DefenseSummaryInfo { get; private set; }

	public long MatchEndTime { get; private set; }

	public int OtherForce { get; private set; }

	public SBSectBattleRevengeNetTask(ulong p1)
	{
		m_revengeId = p1;
	}

	protected override bool StartNetWorking()
	{
		return GameStaticVar.playerContext.SendSBSectBattleRevengeReq(m_revengeId);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnSBSectBattleRevengeAck += OnSBSectBattleMatchAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		m_playerContext.EventOnSBSectBattleRevengeAck -= OnSBSectBattleMatchAck;
		base.UnregisterNetworkEvent();
	}

	private void OnSBSectBattleMatchAck(int p1, ulong p2, SBSectDefenceInfo p3, SBSectDefencePlayerSummaryInfo p4, long p5, int p6)
	{
		Result = p1;
		MatchInstanceId = p2;
		DefenseInfo = p3;
		DefenseSummaryInfo = p4;
		MatchEndTime = p5;
		OtherForce = p6;
		OnTransactionComplete();
	}
}
