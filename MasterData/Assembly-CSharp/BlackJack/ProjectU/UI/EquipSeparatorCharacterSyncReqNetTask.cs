using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class EquipSeparatorCharacterSyncReqNetTask : NetWorkTaskBase<EquipSeparatorCharacterSyncReqNetTask>
{
	public EquipSeparatorType m_equipSeparatorType;

	public int m_charId;

	public bool m_fullCover;

	public EquipSeparatorCharacterSyncReqNetTask(EquipSeparatorType p1, int p2, bool p3)
	{
		m_equipSeparatorType = p1;
		m_charId = p2;
		m_fullCover = p3;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		GameStaticVar.playerContext.EquipSeparatorCharacterSyncAck += OnEquipSkillAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		GameStaticVar.playerContext.EquipSeparatorCharacterSyncAck -= OnEquipSkillAck;
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return GameStaticVar.playerContext.SendEquipSeparatorCharacterSyncReq(m_equipSeparatorType, m_charId, m_fullCover);
	}

	protected void OnEquipSkillAck(int p1, EquipSeparatorType p2, int p3, bool p4)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
