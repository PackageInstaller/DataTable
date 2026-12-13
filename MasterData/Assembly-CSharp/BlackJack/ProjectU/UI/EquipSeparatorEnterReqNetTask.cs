using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class EquipSeparatorEnterReqNetTask : NetWorkTaskBase<EquipSeparatorEnterReqNetTask>
{
	public EquipSeparatorType m_equipSeparatorType;

	protected override bool IsAutoShowErrorCode => false;

	public EquipSeparatorEnterReqNetTask(EquipSeparatorType _1)
	{
		m_equipSeparatorType = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		GameStaticVar.playerContext.EquipSeparatorEnterAck += OnEquipSeparatorEnterAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		GameStaticVar.playerContext.EquipSeparatorEnterAck -= OnEquipSeparatorEnterAck;
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return GameStaticVar.playerContext.SendEquipSeparatorEnterReq(m_equipSeparatorType);
	}

	protected void OnEquipSeparatorEnterAck(int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
