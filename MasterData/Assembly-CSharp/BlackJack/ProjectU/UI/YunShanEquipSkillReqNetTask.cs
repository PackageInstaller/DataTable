namespace BlackJack.ProjectU.UI;

public class YunShanEquipSkillReqNetTask : YunShanNetTaskBase<YunShanEquipSkillReqNetTask>
{
	public int EntryId { get; private set; }

	public int charId { get; private set; }

	public int skillId { get; private set; }

	public bool isActiveSkill { get; private set; }

	public YunShanEquipSkillReqNetTask(int _1, int _1, int _1, bool _1)
	{
		EntryId = _1;
		charId = _1;
		skillId = _1;
		isActiveSkill = _1;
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

	private void OnReqYunShanEquipSkillAck(int _1, int _1, int _1, int _1, bool _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
