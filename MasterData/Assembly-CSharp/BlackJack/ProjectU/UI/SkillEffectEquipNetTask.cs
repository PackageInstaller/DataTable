using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class SkillEffectEquipNetTask : NetWorkTaskBase<SkillEffectEquipNetTask>
{
	public int m_characterId;

	public int m_skillEffectId;

	public SkillEffectEquipNetTask(int _1, int _1)
	{
		m_characterId = _1;
		m_skillEffectId = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		GameStaticVar.playerContext.EventOnCharSkillEffectChangeAck += OnEquipSkillAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		GameStaticVar.playerContext.EventOnCharSkillEffectChangeAck -= OnEquipSkillAck;
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return GameStaticVar.playerContext.SendCharSkillEffectChangeReq(m_characterId, m_skillEffectId);
	}

	protected void OnEquipSkillAck(int _1, int _1, int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
