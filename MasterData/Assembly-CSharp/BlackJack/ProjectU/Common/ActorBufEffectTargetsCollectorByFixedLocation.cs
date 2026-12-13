using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufEffectTargetsCollectorByFixedLocation : ActorBufEffectTargetsCollectorBySelf
{
	protected BattleGrid m_fixedGrid;

	protected SkillFormType? m_skillFormType;

	public ActorBufEffectTargetsCollectorByFixedLocation(ActorBufBase _1, BattleGrid _1, SkillFormType? _1, int _1 = 0, int _1 = 0, bool _1 = false, bool _1 = false, bool _1 = false)
		: base(_1, 0, _1, _1, _1, _1, _1)
	{
		m_fixedGrid = _1;
		m_skillFormType = _1;
	}

	protected override SkillFormType? _0024ZGC()
	{
		return m_skillFormType;
	}

	protected override BattleGrid _0024BhC()
	{
		return m_fixedGrid;
	}

	public void _0024GO(SkillFormType? _1)
	{
		m_skillFormType = _1;
	}
}
