using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufEffectTargetsCollectorBySelfWithDir : ActorBufEffectTargetsCollectorBySelf
{
	protected BattleDir? m_battleDir;

	public ActorBufEffectTargetsCollectorBySelfWithDir(ActorBufBase _1, int _1, int _1 = 0, int _1 = 0, bool _1 = false, bool _1 = false)
		: base(_1, _1, _1, _1, _1, _1)
	{
	}

	public override void _0024RkC()
	{
		m_battleDir = null;
		BattleActorChar battleActorChar = m_buf._0024al();
		ActorSkillBase currentContextSkill = battleActorChar._0024kgC().CurrentContextSkill;
		if (currentContextSkill != null)
		{
			BattleGrid battleGrid = currentContextSkill._0024yeA();
			if (battleGrid != null && Grid2D._0024cfb(battleGrid._0024DH(), battleActorChar._0024lFC()))
			{
				m_battleDir = battleActorChar._0024lFC()._0024ifb(battleGrid._0024DH());
				base._0024RkC();
			}
		}
	}

	public override void _0024UlC()
	{
		if (!m_battleDir.HasValue)
		{
			m_targets.Clear();
		}
		else
		{
			base._0024UlC();
		}
	}

	protected override BattleDir _0024WlC()
	{
		if (m_battleDir.HasValue)
		{
			return m_battleDir.Value;
		}
		return BattleDir.BattleDir_Up;
	}
}
