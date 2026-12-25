using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufEffectTargetsCollectorByFixedLocation : ActorBufEffectTargetsCollectorBySelf
{
	protected BattleGrid m_fixedGrid;

	protected SkillFormType? m_skillFormType;

	public ActorBufEffectTargetsCollectorByFixedLocation(ActorBufBase p1, BattleGrid p2, SkillFormType? p3, int p4 = 0, int p5 = 0, bool p6 = false, bool p7 = false, bool p8 = false)
		: base(p1, 0, p4, p5, p6, p7, p8)
	{
		m_fixedGrid = p2;
		m_skillFormType = p3;
	}

	protected override SkillFormType? _0024TmC()
	{
		return m_skillFormType;
	}

	protected override BattleGrid _0024VmC()
	{
		return m_fixedGrid;
	}

	public void _0024GO(SkillFormType? p1)
	{
		m_skillFormType = p1;
	}
}
