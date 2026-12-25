using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public sealed class MajorBattleFieldDayEndReqNetTask : NetWorkTaskBase<MajorBattleFieldDayEndReqNetTask>
{
	private readonly int m_entryId;

	public MajorBattleFieldOperationResultInfo Changes { get; private set; }

	public MajorBattleFieldDayEndReqNetTask(int p1)
	{
		m_entryId = p1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendMajorBattleFieldDayEndReq(m_entryId);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnMajorBattleFieldDayEndAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnMajorBattleFieldDayEndAck -= OnAck;
	}

	private void OnAck(int p1, int p2, MajorBattleFieldOperationResultInfo p3)
	{
		if (p2 == m_entryId || (p1 != 0 && p2 == 0))
		{
			Changes = ((p1 == 0) ? p3 : null);
			Result = p1;
			OnTransactionComplete();
		}
	}
}
