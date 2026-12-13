namespace BlackJack.ProjectU.Common;

public class BattleEventOnActorUseSkill : BattleEvent
{
	public BattleActorChar Actor => m_params[0] as BattleActorChar;

	public int SkillId => (int)m_params[1];

	public BattleEventOnActorUseSkill(BattleActorChar _1, int _1)
	{
		m_type = BattleEventType.BattleEventType_UseSkill;
		m_params[0] = _1;
		m_params[1] = _1;
	}
}
