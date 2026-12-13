using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class EquipSeparatorCharacterSyncReqNetTask : NetWorkTaskBase<EquipSeparatorCharacterSyncReqNetTask>
{
	public EquipSeparatorType m_equipSeparatorType;

	public int m_charId;

	public bool m_fullCover;

	public EquipSeparatorCharacterSyncReqNetTask(EquipSeparatorType _1, int _1, bool _1)
	{
		m_equipSeparatorType = _1;
		m_charId = _1;
		m_fullCover = _1;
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

	protected void OnEquipSkillAck(int _1, EquipSeparatorType _1, int _1, bool _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
