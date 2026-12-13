using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class SouShenBattleFinishNetTask : NetWorkTaskBase<SouShenBattleFinishNetTask>
{
	private BattleRecord m_record;

	public SouShenBattleResultInfo ResultInfo { get; set; }

	public SouShenBattleFinishNetTask(BattleRecord _1)
	{
		m_record = _1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendSouShenBattleFinishReq(m_record);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnSouShenBattleFinishAck += OnBattleFinishAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnSouShenBattleFinishAck -= OnBattleFinishAck;
	}

	private void OnBattleFinishAck(int _1, SouShenBattleResultInfo _1)
	{
		Result = _1;
		ResultInfo = _1;
		OnTransactionComplete();
	}
}
