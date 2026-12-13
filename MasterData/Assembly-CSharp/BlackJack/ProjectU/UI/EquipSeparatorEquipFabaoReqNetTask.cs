using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class EquipSeparatorEquipFabaoReqNetTask : NetWorkTaskBase<EquipSeparatorEquipFabaoReqNetTask>
{
	public EquipSeparatorType m_equipSeparatorType;

	public int m_charId;

	public int m_fabaoId;

	public int m_enhanceslot;

	public bool m_isEquip;

	public EquipSeparatorEquipFabaoReqNetTask(EquipSeparatorType _1, int _1, int _1, int _1, bool _1)
	{
		m_equipSeparatorType = _1;
		m_charId = _1;
		m_fabaoId = _1;
		m_enhanceslot = _1;
		m_isEquip = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		GameStaticVar.playerContext.EquipSeparatorEquipFabaoAck += OnEquipSkillAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		GameStaticVar.playerContext.EquipSeparatorEquipFabaoAck -= OnEquipSkillAck;
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return GameStaticVar.playerContext.SendEquipSeparatorEquipFabaoReq(m_equipSeparatorType, m_charId, m_fabaoId, m_enhanceslot, m_isEquip);
	}

	protected void OnEquipSkillAck(int _1, EquipSeparatorType _1, int _1, int _1, int _1, bool _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
