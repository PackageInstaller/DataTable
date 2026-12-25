using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class EquipSeparatorBigStarSelectReqNetTask : NetWorkTaskBase<EquipSeparatorBigStarSelectReqNetTask>
{
	public EquipSeparatorType m_equipSeparatorType;

	public int m_charId;

	public int m_stepId;

	public EquipSeparatorBigStarSelectReqNetTask(EquipSeparatorType p1, int p2, int p3)
	{
		m_equipSeparatorType = p1;
		m_charId = p2;
		m_stepId = p3;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		GameStaticVar.playerContext.EquipSeparatorBigStarSelectAck += OnEquipSkillAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		GameStaticVar.playerContext.EquipSeparatorBigStarSelectAck -= OnEquipSkillAck;
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return GameStaticVar.playerContext.SendEquipSeparatorBigStarSelectReq(m_equipSeparatorType, m_charId, m_stepId);
	}

	protected void OnEquipSkillAck(int p1, EquipSeparatorType p2, int p3, int p4)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
