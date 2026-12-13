namespace BlackJack.ProjectU.UI;

public class YunShanEquipGuardReqNetTask : YunShanNetTaskBase<YunShanEquipGuardReqNetTask>
{
	public int entryId { get; private set; }

	public int charId { get; private set; }

	public ushort pos { get; private set; }

	public int instanceId { get; private set; }

	public YunShanEquipGuardReqNetTask(int _1, int _1, ushort _1, int _1)
	{
		entryId = _1;
		charId = _1;
		pos = _1;
		instanceId = _1;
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

	private void OnReqYunShanEquipGuardAck(int _1, int _1, int _1, ushort _1, int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
