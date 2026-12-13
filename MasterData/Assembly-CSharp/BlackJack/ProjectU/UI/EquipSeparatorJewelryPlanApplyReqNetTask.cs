using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class EquipSeparatorJewelryPlanApplyReqNetTask : NetWorkTaskBase<EquipSeparatorJewelryPlanApplyReqNetTask>
{
	public EquipSeparatorType m_equipSeparatorType;

	public int m_charId;

	public int m_jewelryIndex;

	public List<int> m_effectCharIds;

	public EquipSeparatorJewelryPlanApplyReqNetTask(EquipSeparatorType _1, int _1, int _1)
	{
		m_equipSeparatorType = _1;
		m_charId = _1;
		m_jewelryIndex = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		GameStaticVar.playerContext.EquipSeparatorJewelryPlanApplyAck += OnEquipSkillAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		GameStaticVar.playerContext.EquipSeparatorJewelryPlanApplyAck -= OnEquipSkillAck;
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return GameStaticVar.playerContext.SendEquipSeparatorJewelryPlanApplyReq(m_equipSeparatorType, m_charId, m_jewelryIndex);
	}

	protected void OnEquipSkillAck(int _1, EquipSeparatorType _1, int _1, int _1, List<int> _1)
	{
		Result = _1;
		m_effectCharIds = _1;
		OnTransactionComplete();
	}
}
