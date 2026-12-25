using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class FengShenHandleEventNetTask : NetWorkTaskBase<FengShenHandleEventNetTask>
{
	private int m_eventId;

	private int m_chooseIndex;

	private int m_location;

	public FengShenHandleEventNetTask(int p1, int p2, int p3)
	{
		m_eventId = p1;
		m_chooseIndex = p3;
		m_location = p2;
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

	protected void OnEquipSkillAck(int p1, int p2, int p3, int p4)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
