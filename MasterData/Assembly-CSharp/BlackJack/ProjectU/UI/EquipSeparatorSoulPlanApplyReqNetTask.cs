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

	public EquipSeparatorSoulPlanApplyReqNetTask(EquipSeparatorType _1, int _1, int _1)
	{
		m_equipSeparatorType = _1;
		m_charId = _1;
		m_planId = _1;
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

	protected void OnEquipSkillAck(int _1, EquipSeparatorType _1, int _1, int _1, List<int> _1)
	{
		Result = _1;
		m_effectCharIds = _1;
		OnTransactionComplete();
	}
}
