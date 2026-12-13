using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class KillEffectEquipNetTask : NetWorkTaskBase<KillEffectEquipNetTask>
{
	public int m_characterId;

	public int m_killEffectId;

	public bool m_isEquip;

	public int m_displacedCharId;

	public KillEffectEquipNetTask(int _1, int _1, bool _1, int _1)
	{
		m_characterId = _1;
		m_killEffectId = _1;
		m_isEquip = _1;
		m_displacedCharId = _1;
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

	protected void OnEquipSkillAck(int _1, int _1, int _1, bool _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
