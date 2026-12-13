using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class EquipSeparatorEquipSoulReqNetTask : NetWorkTaskBase<EquipSeparatorEquipSoulReqNetTask>
{
	public EquipSeparatorType m_equipSeparatorType;

	public int m_charId;

	public int m_slotIndex;

	public long m_soulInstanceId;

	public bool m_equip;

	public EquipSeparatorEquipSoulReqNetTask(EquipSeparatorType _1, int _1, int _1, long _1, bool _1)
	{
		m_equipSeparatorType = _1;
		m_charId = _1;
		m_slotIndex = _1;
		m_soulInstanceId = _1;
		m_equip = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		GameStaticVar.playerContext.EquipSeparatorEquipSoulAck += OnEquipSkillAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		GameStaticVar.playerContext.EquipSeparatorEquipSoulAck -= OnEquipSkillAck;
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return GameStaticVar.playerContext.SendEquipSeparatorEquipSoulReq(m_equipSeparatorType, m_charId, m_slotIndex, m_soulInstanceId, m_equip);
	}

	protected void OnEquipSkillAck(int _1, EquipSeparatorType _1, int _1, int _1, long _1, bool _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
