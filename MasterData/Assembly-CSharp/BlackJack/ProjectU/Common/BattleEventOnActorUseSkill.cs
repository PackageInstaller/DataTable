namespace BlackJack.ProjectU.Common;

public class BattleEventOnActorUseSkill : BattleEvent
{
	public BattleActorChar Actor => m_params[0] as BattleActorChar;

	public int SkillId => (int)m_params[1];

	public BattleEventOnActorUseSkill(BattleActorChar p1, int p2)
	{
		m_type = BattleEventType.BattleEventType_UseSkill;
		m_params[0] = p1;
		m_params[1] = p2;
	}
}
