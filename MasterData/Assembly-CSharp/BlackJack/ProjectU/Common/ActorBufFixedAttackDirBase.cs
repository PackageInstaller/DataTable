using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufFixedAttackDirBase(int _1, ConfigDataActorBufInfo _1, int _1, int _1) : ActorBufTriggerable(_1, _1, _1, _1)
{
	protected BattleDir? m_fixedDir = BattleDir.BattleDir_Up;

	protected override void _0024ikC()
	{
		m_fixedDir = null;
		ActorSkillNormalAttackBase actorSkillNormalAttackBase = m_owner._0024QIC();
		if (actorSkillNormalAttackBase == null)
		{
			return;
		}
		int num = 0;
		for (BattleDir battleDir = BattleDir.BattleDir_Up; battleDir <= BattleDir.BattleDir_Left; battleDir++)
		{
			int num2 = actorSkillNormalAttackBase._0024pEA(battleDir);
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
		m_owner._0024KFC(m_fixedDir.Value);
		Grid2D grid2D = Grid2D._0024efb(m_owner._0024lFC(), m_fixedDir.Value._0024gf().Value);
		m_owner._0024jab(m_owner, grid2D);
	}

	protected BattleDir _0024cp()
	{
		return (BattleDir)_0024El()._0024Pfd(4);
	}

	public BattleDir? _0024Cp()
	{
		return m_fixedDir;
	}
}
