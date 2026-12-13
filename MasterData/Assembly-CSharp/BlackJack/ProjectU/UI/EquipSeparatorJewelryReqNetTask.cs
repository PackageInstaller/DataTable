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

	public EquipSeparatorJewelryReqNetTask(EquipSeparatorType _1, int _1, int _1, long _1, bool _1)
	{
		m_equipSeparatorType = _1;
		m_charId = _1;
		m_equipType = _1;
		m_scrollInstanceId = _1;
		m_isEquip = _1;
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

	protected void OnEquipSkillAck(int _1, EquipSeparatorType _1, int _1, int _1, long _1, bool _1, List<int> _1)
	{
		Result = _1;
		m_effectCharIds = _1;
		OnTransactionComplete();
	}
}
