using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class SkillEffectEquipNetTask : NetWorkTaskBase<SkillEffectEquipNetTask>
{
	public int m_characterId;

	public int m_skillEffectId;

	public SkillEffectEquipNetTask(int p1, int p2)
	{
		m_characterId = p1;
		m_skillEffectId = p2;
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

	protected void OnEquipSkillAck(int p1, int p2, int p3)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
