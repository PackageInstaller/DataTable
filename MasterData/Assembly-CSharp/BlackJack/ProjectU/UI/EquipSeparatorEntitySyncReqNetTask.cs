using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class EquipSeparatorEntitySyncReqNetTask : NetWorkTaskBase<EquipSeparatorEntitySyncReqNetTask>
{
	public EquipSeparatorType m_equipSeparatorType;

	public EquipSeparatorEntitySyncReqNetTask(EquipSeparatorType _1)
	{
		m_equipSeparatorType = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		GameStaticVar.playerContext.EquipSeparatorEntitySyncAck += OnEquipSkillAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		GameStaticVar.playerContext.EquipSeparatorEntitySyncAck -= OnEquipSkillAck;
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return GameStaticVar.playerContext.SendEquipSeparatorEntitySyncReq(m_equipSeparatorType);
	}

	protected void OnEquipSkillAck(int _1, EquipSeparatorType _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
