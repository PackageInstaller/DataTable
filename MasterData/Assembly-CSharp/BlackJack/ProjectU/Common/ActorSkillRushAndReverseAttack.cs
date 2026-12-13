using System.Collections.Generic;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorSkillRushAndReverseAttack : ActorSkillNonNormalAttackBase
{
	private Grid2D? _0024Hp;

	private bool _0024ip;

	public ActorSkillRushAndReverseAttack(ConfigDataSkillInfo _1, ISkillEnv _1)
		: base(_1, _1)
	{
	}

	protected override bool _0024JoC(BattleGrid _1)
	{
		if (_0024HgA(_1))
		{
			return base._0024JoC(_1);
		}
		return false;
	}

	protected override bool _0024sOC(BattleGrid _1)
	{
		if (_0024HgA(_1))
		{
			return base._0024sOC(_1);
		}
		return false;
	}

	private bool _0024HgA(BattleGrid _1)
	{
		if (_1 != null && Grid2D._0024afb(_1._0024dH(), m_owner._0024pbC()))
		{
			return Grid2D._0024Afb(m_owner._0024pbC(), _1._0024dH());
		}
		return false;
	}

	protected override void _0024WoC()
	{
		if (!_0024Hp.HasValue)
		{
			_0024Hp = _0024PeA();
		}
		base._0024WoC();
	}

	protected override BattleDir _0024oOC(BattleGrid _1, BattleGrid _1)
	{
		Grid2D grid2D = _0024Hp ?? Grid2D._0024dfb(_1._0024dH(), m_owner._0024pbC());
		return GridUtility._0024gf(new Grid2D(-grid2D.X, -grid2D.Y));
	}

	protected override BattleGrid _0024OOC(BattleGrid _1, BattleGrid _1)
	{
		if (!_0024ip)
		{
			return _0024igA(_1);
		}
		return m_owner._0024WbC();
	}

	private BattleGrid _0024igA(BattleGrid _1)
	{
		if (_1 == null || !m_charOwner._0024KI())
		{
			return m_owner._0024WbC();
		}
		return BattlePassiveMoveHelper._0024VCb(m_env._0024JmC(), m_charOwner, this, m_owner._0024pbC(), _1._0024dH()) ?? m_owner._0024WbC();
	}

	protected override void _0024IoC(BattleGrid _1, bool _1 = false, List<int> _1 = null)
	{
		BattleGrid battleGrid = _0024igA(_1);
		_0024ip = true;
		if (battleGrid != m_owner._0024WbC())
		{
			BattlePassiveMoveHelper._0024wCb(m_env._0024JmC(), m_charOwner, this, battleGrid);
			m_env._0024JmC()._0024IAd();
			m_owner._0024bab();
		}
		if (!m_owner._0024QbC() && !m_charOwner._0024sEC())
		{
			_0024JDA();
			_0024LDA();
			m_skillPipeTargetList.Clear();
			m_skillPipeExtraLogicTargetList.Clear();
			base._0024WoC();
			_0024jDA();
			Grid2D grid2D = _0024Hp ?? _0024PeA() ?? new Grid2D(0, 0);
			Grid2D grid2D2 = m_owner._0024pbC();
			_0024udA(grid2D2);
			_0024UdA(grid2D2);
			_0024vdA(new Grid2D(grid2D2.X - grid2D.X, grid2D2.Y - grid2D.Y));
			base._0024IoC(_1, _1, _1);
		}
	}

	protected override void _0024noC(bool _1 = false)
	{
		base._0024noC(_1);
		_0024Hp = null;
		_0024ip = false;
		_0024udA(Grid2D.Null);
		_0024UdA(Grid2D.Null);
		_0024vdA(Grid2D.Null);
	}
}
