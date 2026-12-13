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

	private void OnSBSectBattleMatchAck(int _1, ulong _1, SBSectDefenceInfo _1, SBSectDefencePlayerSummaryInfo _1, long _1, int _1)
	{
		Result = _1;
		MatchInstanceId = _1;
		DefenseInfo = _1;
		DefenseSummaryInfo = _1;
		MatchEndTime = _1;
		OtherForce = _1;
		Singleton<SBSectAttackMatchLocalDataManager>.Instance.Save(MatchInstanceId, _1);
		OnTransactionComplete();
	}
}
