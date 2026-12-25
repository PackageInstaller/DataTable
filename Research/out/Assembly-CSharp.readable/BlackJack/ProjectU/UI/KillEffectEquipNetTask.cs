using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class KillEffectEquipNetTask : NetWorkTaskBase<KillEffectEquipNetTask>
{
	public int m_characterId;

	public int m_killEffectId;

	public bool m_isEquip;

	public int m_displacedCharId;

	public KillEffectEquipNetTask(int p1, int p2, bool p3, int p4)
	{
		m_characterId = p1;
		m_killEffectId = p2;
		m_isEquip = p3;
		m_displacedCharId = p4;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		GameStaticVar.playerContext.EventOnKillEffectSkinChange += OnEquipSkillAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		GameStaticVar.playerContext.EventOnKillEffectSkinChange -= OnEquipSkillAck;
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return GameStaticVar.playerContext.SendKillEffectSkinChangeReq(m_characterId, m_killEffectId, m_isEquip, m_displacedCharId);
	}

	protected void OnEquipSkillAck(int p1, int p2, int p3, bool p4)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
