namespace BlackJack.ProjectU.UI;

public class YunShanUnequipGuardReqNetTask : YunShanNetTaskBase<YunShanUnequipGuardReqNetTask>
{
	public int entryId { get; private set; }

	public int charId { get; private set; }

	public ushort pos { get; private set; }

	public YunShanUnequipGuardReqNetTask(int p1, int p2, ushort p3)
	{
		entryId = p1;
		charId = p2;
		pos = p3;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendYunShanUnequipGuardReq(entryId, charId, pos);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnYunShanUnequipGuardAck += OnReqYunShanUnequipGuardAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnYunShanUnequipGuardAck -= OnReqYunShanUnequipGuardAck;
	}

	private void OnReqYunShanUnequipGuardAck(int p1, int p2, int p3, ushort p4)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
