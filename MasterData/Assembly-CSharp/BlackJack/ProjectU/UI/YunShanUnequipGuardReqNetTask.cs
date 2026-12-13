namespace BlackJack.ProjectU.UI;

public class YunShanUnequipGuardReqNetTask : YunShanNetTaskBase<YunShanUnequipGuardReqNetTask>
{
	public int entryId { get; private set; }

	public int charId { get; private set; }

	public ushort pos { get; private set; }

	public YunShanUnequipGuardReqNetTask(int _1, int _1, ushort _1)
	{
		entryId = _1;
		charId = _1;
		pos = _1;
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

	private void OnReqYunShanUnequipGuardAck(int _1, int _1, int _1, ushort _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
