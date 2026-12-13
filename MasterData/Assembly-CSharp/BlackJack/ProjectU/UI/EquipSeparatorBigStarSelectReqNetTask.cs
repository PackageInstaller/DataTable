using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class EquipSeparatorBigStarSelectReqNetTask : NetWorkTaskBase<EquipSeparatorBigStarSelectReqNetTask>
{
	public EquipSeparatorType m_equipSeparatorType;

	public int m_charId;

	public int m_stepId;

	public EquipSeparatorBigStarSelectReqNetTask(EquipSeparatorType _1, int _1, int _1)
	{
		m_equipSeparatorType = _1;
		m_charId = _1;
		m_stepId = _1;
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

	protected void OnEquipSkillAck(int _1, EquipSeparatorType _1, int _1, int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
