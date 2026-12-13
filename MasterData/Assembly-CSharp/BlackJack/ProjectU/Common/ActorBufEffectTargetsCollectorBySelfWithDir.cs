using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufEffectTargetsCollectorBySelfWithDir : ActorBufEffectTargetsCollectorBySelf
{
	protected BattleDir? m_battleDir;

	public ActorBufEffectTargetsCollectorBySelfWithDir(ActorBufBase _1, int _1, int _1 = 0, int _1 = 0, bool _1 = false, bool _1 = false)
		: base(_1, _1, _1, _1, _1, _1)
	{
	}

	public override void _0024vFC()
	{
		m_battleDir = null;
		BattleActorChar battleActorChar = m_buf._0024al();
		ActorSkillBase currentContextSkill = battleActorChar._0024OBC().CurrentContextSkill;
		if (currentContextSkill != null)
		{
			BattleGrid battleGrid = currentContextSkill._0024aEA();
			if (battleGrid != null && Grid2D._0024Afb(battleGrid._0024dH(), battleActorChar._0024pbC()))
			{
				m_battleDir = battleActorChar._0024pbC()._0024Gfb(battleGrid._0024dH());
				base._0024vFC();
			}
		}
	}

	public override void _0024yGC()
	{
		if (!m_battleDir.HasValue)
		{
			m_targets.Clear();
		}
		else
		{
			base._0024yGC();
		}
	}

	protected override BattleDir _0024ahC()
	{
		if (m_battleDir.HasValue)
		{
			return m_battleDir.Value;
		}
		return BattleDir.BattleDir_Up;
	}
}
