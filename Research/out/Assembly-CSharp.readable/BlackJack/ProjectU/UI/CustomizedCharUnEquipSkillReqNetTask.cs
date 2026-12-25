namespace BlackJack.ProjectU.UI;

public class CustomizedCharUnEquipSkillReqNetTask : PeakArenaNetTaskBase<CustomizedCharUnEquipSkillReqNetTask>
{
	public int charId { get; private set; }

	public int skillId { get; private set; }

	public bool isActiveSkill { get; private set; }

	public bool fromBattle { get; private set; }

	public CustomizedCharUnEquipSkillReqNetTask(int p1, int p2, bool p3, bool p4)
	{
		charId = p1;
		skillId = p2;
		isActiveSkill = p3;
		fromBattle = p4;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendCustomizedCharUnEquipSkillReq(charId, skillId, isActiveSkill, fromBattle);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnCustomizedCharUnEquipSkillAck += OnReqCustomizedCharUnEquipSkillAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnCustomizedCharUnEquipSkillAck -= OnReqCustomizedCharUnEquipSkillAck;
	}

	private void OnReqCustomizedCharUnEquipSkillAck(int p1, int p2, int p3, bool p4, bool p5)
	{
		if (p2 == charId && p3 == skillId && p4 == isActiveSkill && p5 == fromBattle)
		{
			Result = p1;
			OnTransactionComplete();
		}
	}
}
