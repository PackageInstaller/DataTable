using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufEffectTargetsCollectorBySelfWithDir : ActorBufEffectTargetsCollectorBySelf
{
	protected BattleDir? m_battleDir;

	public ActorBufEffectTargetsCollectorBySelfWithDir(ActorBufBase p1, int p2, int p3 = 0, int p4 = 0, bool p5 = false, bool p6 = false)
		: base(p1, p2, p3, p4, p5, p6)
	{
	}

	public override void _0024plC()
	{
		m_battleDir = null;
		BattleActorChar battleActorChar = m_buf._0024al();
		ActorSkillBase currentContextSkill = battleActorChar._0024ghC().CurrentContextSkill;
		if (currentContextSkill != null)
		{
			BattleGrid battleGrid = currentContextSkill._0024CEA();
			if (battleGrid != null && Grid2D._0024iFb(battleGrid._0024DH(), battleActorChar._0024GGC()))
			{
				m_battleDir = battleActorChar._0024GGC()._0024oFb(battleGrid._0024DH());
				base._0024plC();
			}
		}
	}

	public override void _0024smC()
	{
		if (!m_battleDir.HasValue)
		{
			m_targets.Clear();
		}
		else
		{
			base._0024smC();
		}
	}

	protected override BattleDir _0024umC()
	{
		if (m_battleDir.HasValue)
		{
			return m_battleDir.Value;
		}
		return BattleDir.BattleDir_Up;
	}
}
