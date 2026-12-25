using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufFixedAttackDirBase(int p1, ConfigDataActorBufInfo p2, int p3, int p4) : ActorBufTriggerable(p1, p2, p3, p4)
{
	protected BattleDir? m_fixedDir = BattleDir.BattleDir_Up;

	protected override void _0024FlC()
	{
		m_fixedDir = null;
		ActorSkillNormalAttackBase actorSkillNormalAttackBase = m_owner._0024MJC();
		if (actorSkillNormalAttackBase == null)
		{
			return;
		}
		int num = 0;
		for (BattleDir battleDir = BattleDir.BattleDir_Up; battleDir <= BattleDir.BattleDir_Left; battleDir++)
		{
			int num2 = actorSkillNormalAttackBase._0024uEA(battleDir);
			if (num2 > num)
			{
				num = num2;
				m_fixedDir = battleDir;
			}
		}
		if (!m_fixedDir.HasValue)
		{
			m_fixedDir = _0024cp();
		}
		m_owner._0024gGC(m_fixedDir.Value);
		Grid2D p = Grid2D._0024kFb(m_owner._0024GGC(), m_fixedDir.Value._0024gf().Value);
		m_owner._0024NAb(m_owner, p);
	}

	protected BattleDir _0024cp()
	{
		return (BattleDir)_0024El()._0024Rgd(4);
	}

	public BattleDir? _0024Cp()
	{
		return m_fixedDir;
	}
}
