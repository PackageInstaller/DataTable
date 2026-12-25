using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class EquipSeparatorJewelryReqNetTask : NetWorkTaskBase<EquipSeparatorJewelryReqNetTask>
{
	public EquipSeparatorType m_equipSeparatorType;

	public int m_charId;

	public int m_equipType;

	public long m_scrollInstanceId;

	public bool m_isEquip;

	public List<int> m_effectCharIds;

	public EquipSeparatorJewelryReqNetTask(EquipSeparatorType p1, int p2, int p3, long p4, bool p5)
	{
		m_equipSeparatorType = p1;
		m_charId = p2;
		m_equipType = p3;
		m_scrollInstanceId = p4;
		m_isEquip = p5;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		GameStaticVar.playerContext.EquipSeparatorEquipScrollAck += OnEquipSkillAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		GameStaticVar.playerContext.EquipSeparatorEquipScrollAck -= OnEquipSkillAck;
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return GameStaticVar.playerContext.SendEquipSeparatorEquipScrollReq(m_equipSeparatorType, m_charId, m_equipType, m_scrollInstanceId, m_isEquip);
	}

	protected void OnEquipSkillAck(int p1, EquipSeparatorType p2, int p3, int p4, long p5, bool p6, List<int> p7)
	{
		Result = p1;
		m_effectCharIds = p7;
		OnTransactionComplete();
	}
}
