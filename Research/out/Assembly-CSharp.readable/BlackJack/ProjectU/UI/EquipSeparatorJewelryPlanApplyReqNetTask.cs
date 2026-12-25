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

	public EquipSeparatorJewelryPlanApplyReqNetTask(EquipSeparatorType p1, int p2, int p3)
	{
		m_equipSeparatorType = p1;
		m_charId = p2;
		m_jewelryIndex = p3;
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

	protected void OnEquipSkillAck(int p1, EquipSeparatorType p2, int p3, int p4, List<int> p5)
	{
		Result = p1;
		m_effectCharIds = p5;
		OnTransactionComplete();
	}
}
