namespace BlackJack.ProjectU.Common;

public class BattleEventActorSwapSkill : BattleEvent
{
	public int ActorId => (int)m_params[0];

	public SkillTypeEnum SkillType => (SkillTypeEnum)m_params[3];

	public int SrcSkillId => (int)m_params[1];

	public int SwapSkillId => (int)m_params[2];

	public BattleEventActorSwapSkill(int _1, SkillTypeEnum _1, int _1, int _1)
	{
		m_type = BattleEventType.BattleEventType_ActorSwapSkill;
		m_params[0] = _1;
		m_params[1] = _1;
		m_params[2] = _1;
		m_params[3] = _1;
	}
}
