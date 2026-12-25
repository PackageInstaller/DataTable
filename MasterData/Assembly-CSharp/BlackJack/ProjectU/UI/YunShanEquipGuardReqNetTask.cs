namespace BlackJack.ProjectU.UI;

public class YunShanEquipGuardReqNetTask : YunShanNetTaskBase<YunShanEquipGuardReqNetTask>
{
	public int entryId { get; private set; }

	public int charId { get; private set; }

	public ushort pos { get; private set; }

	public int instanceId { get; private set; }

	public YunShanEquipGuardReqNetTask(int p1, int p2, ushort p3, int p4)
	{
		entryId = p1;
		charId = p2;
		pos = p3;
		instanceId = p4;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendYunShanEquipGuardReq(entryId, charId, pos, instanceId);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnYunShanEquipGuardAck += OnReqYunShanEquipGuardAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnYunShanEquipGuardAck -= OnReqYunShanEquipGuardAck;
	}

	private void OnReqYunShanEquipGuardAck(int p1, int p2, int p3, ushort p4, int p5)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
