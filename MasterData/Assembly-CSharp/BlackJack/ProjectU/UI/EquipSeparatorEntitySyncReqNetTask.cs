using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class EquipSeparatorEntitySyncReqNetTask : NetWorkTaskBase<EquipSeparatorEntitySyncReqNetTask>
{
	public EquipSeparatorType m_equipSeparatorType;

	public EquipSeparatorEntitySyncReqNetTask(EquipSeparatorType p1)
	{
		m_equipSeparatorType = p1;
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

	protected void OnEquipSkillAck(int p1, EquipSeparatorType p2)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
