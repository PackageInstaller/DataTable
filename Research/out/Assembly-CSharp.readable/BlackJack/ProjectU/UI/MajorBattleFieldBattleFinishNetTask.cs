using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class MajorBattleFieldBattleFinishNetTask : NetWorkTaskBase
{
	private readonly int m_entryId;

	private readonly BattleRecord m_record;

	public MajorBattleFieldOperationResultInfo Changes { get; private set; }

	public int TeamId { get; private set; }

	public MajorBattleFieldBattleFinishNetTask(int p1, BattleRecord p2)
	{
		m_entryId = p1;
		m_record = p2;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendMajorBattleFieldBattleFinishReq(m_entryId, m_record);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnMajorBattleFieldBattleFinishAck += OnBattleFinishAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnMajorBattleFieldBattleFinishAck -= OnBattleFinishAck;
	}

	private void OnBattleFinishAck(int p1, int p2, int p3, MajorBattleFieldOperationResultInfo p4)
	{
		if (p2 == 0 || p2 == m_entryId)
		{
			Changes = p4;
			TeamId = p3;
			Result = p1;
			OnTransactionComplete();
		}
	}
}
