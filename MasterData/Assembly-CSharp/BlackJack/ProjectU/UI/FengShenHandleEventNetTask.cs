using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class FengShenHandleEventNetTask : NetWorkTaskBase<FengShenHandleEventNetTask>
{
	private int m_eventId;

	private int m_chooseIndex;

	private int m_location;

	public FengShenHandleEventNetTask(int _1, int _1, int _1)
	{
		m_eventId = _1;
		m_chooseIndex = _1;
		m_location = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		GameStaticVar.playerContext.EventOnFengShenHandleEventAck += OnEquipSkillAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		GameStaticVar.playerContext.EventOnFengShenHandleEventAck -= OnEquipSkillAck;
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return GameStaticVar.playerContext.SendFengShenHandleEventReq(m_eventId, m_location, m_chooseIndex);
	}

	protected void OnEquipSkillAck(int _1, int _1, int _1, int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
