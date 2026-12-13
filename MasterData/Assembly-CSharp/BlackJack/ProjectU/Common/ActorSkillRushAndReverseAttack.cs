using System.Collections.Generic;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorSkillRushAndReverseAttack : ActorSkillNonNormalAttackBase
{
	private Grid2D? _0024cp;

	private bool _0024Cp;

	public ActorSkillRushAndReverseAttack(ConfigDataSkillInfo _1, ISkillEnv _1)
		: base(_1, _1)
	{
	}

	protected override bool _0024GSC(BattleGrid _1)
	{
		if (_0024EgA(_1))
		{
			return base._0024GSC(_1);
		}
		return false;
	}

	protected override bool _0024OtC(BattleGrid _1)
	{
		if (_0024EgA(_1))
		{
			return base._0024OtC(_1);
		}
		return false;
	}

	private bool _0024EgA(BattleGrid _1)
	{
		if (_1 != null && Grid2D._0024Bfb(_1._0024DH(), m_owner._0024lFC()))
		{
			return Grid2D._0024cfb(m_owner._0024lFC(), _1._0024DH());
		}
		return false;
	}

	protected override void _0024tSC()
	{
		if (!_0024cp.HasValue)
		{
			_0024cp = _0024NeA();
		}
		base._0024tSC();
	}

	protected override BattleDir _0024KtC(BattleGrid _1, BattleGrid _1)
	{
		Grid2D grid2D = _0024cp ?? Grid2D._0024Efb(_1._0024DH(), m_owner._0024lFC());
		return GridUtility._0024Gf(new Grid2D(-grid2D.X, -grid2D.Y));
	}

	protected override BattleGrid _0024ltC(BattleGrid _1, BattleGrid _1)
	{
		if (!_0024Cp)
		{
			return _0024fgA(_1);
		}
		return m_owner._0024SFC();
	}

	private BattleGrid _0024fgA(BattleGrid _1)
	{
		if (_1 == null || !m_charOwner._0024KI())
		{
			return m_owner._0024SFC();
		}
		return BattlePassiveMoveHelper._0024xCb(m_env._0024gQC(), m_charOwner, this, m_owner._0024lFC(), _1._0024DH()) ?? m_owner._0024SFC();
	}

	protected override void _0024FSC(BattleGrid _1, bool _1 = false, List<int> _1 = null)
	{
		BattleGrid battleGrid = _0024fgA(_1);
		_0024Cp = true;
		if (battleGrid != m_owner._0024SFC())
		{
			BattlePassiveMoveHelper._0024XCb(m_env._0024gQC(), m_charOwner, this, battleGrid);
			m_env._0024gQC()._0024Kfd();
			m_owner._0024Cab();
		}
		if (!m_owner._0024MFC() && !m_charOwner._0024ojC())
		{
			_0024HDA();
			_0024JDA();
			m_skillPipeTargetList.Clear();
			m_skillPipeExtraLogicTargetList.Clear();
			base._0024tSC();
			_0024hDA();
			Grid2D grid2D = _0024cp ?? _0024NeA() ?? new Grid2D(0, 0);
			Grid2D grid2D2 = m_owner._0024lFC();
			_0024RdA(grid2D2);
			_0024sdA(grid2D2);
			_0024SdA(new Grid2D(grid2D2.X - grid2D.X, grid2D2.Y - grid2D.Y));
			base._0024FSC(_1, _1, _1);
		}
	}

	protected override void _0024kSC(bool _1 = false)
	{
		base._0024kSC(_1);
		_0024cp = null;
		_0024Cp = false;
		_0024RdA(Grid2D.Null);
		_0024sdA(Grid2D.Null);
		_0024SdA(Grid2D.Null);
	}
}
