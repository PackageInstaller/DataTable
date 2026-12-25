namespace BlackJack.ProjectU.UI;

public class YunShanEquipSkillReqNetTask : YunShanNetTaskBase<YunShanEquipSkillReqNetTask>
{
	public int EntryId { get; private set; }

	public int charId { get; private set; }

	public int skillId { get; private set; }

	public bool isActiveSkill { get; private set; }

	public YunShanEquipSkillReqNetTask(int p1, int p2, int p3, bool p4)
	{
		EntryId = p1;
		charId = p2;
		skillId = p3;
		isActiveSkill = p4;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendYunShanEquipSkillReq(EntryId, charId, skillId, isActiveSkill);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnYunShanEquipSkill += OnReqYunShanEquipSkillAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnYunShanEquipSkill -= OnReqYunShanEquipSkillAck;
	}

	private void OnReqYunShanEquipSkillAck(int p1, int p2, int p3, int p4, bool p5)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
