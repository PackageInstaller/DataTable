namespace BlackJack.ProjectU.Common;

public class BattleEventActorSwapSkill : BattleEvent
{
	public int ActorId => (int)m_params[0];

	public SkillTypeEnum SkillType => (SkillTypeEnum)m_params[3];

	public int SrcSkillId => (int)m_params[1];

	public int SwapSkillId => (int)m_params[2];

	public BattleEventActorSwapSkill(int p1, SkillTypeEnum p2, int p3, int p4)
	{
		m_type = BattleEventType.BattleEventType_ActorSwapSkill;
		m_params[0] = p1;
		m_params[1] = p3;
		m_params[2] = p4;
		m_params[3] = p2;
	}
}
