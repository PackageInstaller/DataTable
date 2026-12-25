using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class SBSectPVPMatchNetTask : NetWorkTaskBase
{
	public ulong MatchInstanceId { get; private set; }

	public SBSectDefenceInfo DefenseInfo { get; private set; }

	public SBSectDefencePlayerSummaryInfo DefenseSummaryInfo { get; private set; }

	public long MatchEndTime { get; private set; }

	public int OtherForce { get; private set; }

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendSBSectBattleMatchReq();
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnSBSectBattleMatchAck += OnSBSectBattleMatchAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		m_playerContext.EventOnSBSectBattleMatchAck -= OnSBSectBattleMatchAck;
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
		Singleton<SBSectAttackMatchLocalDataManager>.Instance.Save(MatchInstanceId, p5);
		OnTransactionComplete();
	}
}
