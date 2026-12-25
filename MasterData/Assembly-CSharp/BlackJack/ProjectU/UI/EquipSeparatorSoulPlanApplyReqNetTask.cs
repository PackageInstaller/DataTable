using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class EquipSeparatorSoulPlanApplyReqNetTask : NetWorkTaskBase<EquipSeparatorSoulPlanApplyReqNetTask>
{
	public EquipSeparatorType m_equipSeparatorType;

	public int m_charId;

	public int m_planId;

	public List<int> m_effectCharIds;

	public EquipSeparatorSoulPlanApplyReqNetTask(EquipSeparatorType p1, int p2, int p3)
	{
		m_equipSeparatorType = p1;
		m_charId = p2;
		m_planId = p3;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		GameStaticVar.playerContext.EquipSeparatorSoulPlanApplyAck += OnEquipSkillAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		GameStaticVar.playerContext.EquipSeparatorSoulPlanApplyAck -= OnEquipSkillAck;
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return GameStaticVar.playerContext.SendEquipSeparatorSoulPlanApplyReq(m_equipSeparatorType, m_charId, m_planId);
	}

	protected void OnEquipSkillAck(int p1, EquipSeparatorType p2, int p3, int p4, List<int> p5)
	{
		Result = p1;
		m_effectCharIds = p5;
		OnTransactionComplete();
	}
}
