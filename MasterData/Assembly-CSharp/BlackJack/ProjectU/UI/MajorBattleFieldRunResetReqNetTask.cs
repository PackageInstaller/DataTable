namespace BlackJack.ProjectU.UI;

public sealed class MajorBattleFieldRunResetReqNetTask : NetWorkTaskBase<MajorBattleFieldRunResetReqNetTask>
{
	private readonly int m_entryId;

	public MajorBattleFieldRunResetReqNetTask(int p1)
	{
		m_entryId = p1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendMajorBattleFieldRunResetReq(m_entryId);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnMajorBattleFieldRunResetAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnMajorBattleFieldRunResetAck -= OnAck;
	}

	private void OnAck(int p1, int p2)
	{
		if (p2 == m_entryId || (p1 != 0 && p2 == 0))
		{
			if (p1 == 0)
			{
				MajorBattleFieldLocalRecord.Clear(m_entryId);
			}
			Result = p1;
			OnTransactionComplete();
		}
	}
}
