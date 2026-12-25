using System.Collections.Generic;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorSkillRushAndReverseAttack : ActorSkillNonNormalAttackBase
{
	private Grid2D? _0024Kp;

	private bool _0024lp;

	private Grid2D? _0024Lp;

	public ActorSkillRushAndReverseAttack(ConfigDataSkillInfo p1, ISkillEnv p2)
		: base(p1, p2)
	{
	}

	protected override bool _0024fTC(BattleGrid p1)
	{
		if (_0024rgA(p1))
		{
			return base._0024fTC(p1);
		}
		return false;
	}

	protected override bool _0024OuC(BattleGrid p1)
	{
		if (_0024rgA(p1))
		{
			return base._0024OuC(p1);
		}
		return false;
	}

	private bool _0024rgA(BattleGrid p1)
	{
		if (p1 != null && Grid2D._0024HFb(p1._0024DH(), m_owner._0024GGC()))
		{
			return Grid2D._0024iFb(m_owner._0024GGC(), p1._0024DH());
		}
		return false;
	}

	protected override void _0024tTC()
	{
		if (!_0024Kp.HasValue)
		{
			_0024Kp = _0024seA();
		}
		base._0024tTC();
	}

	protected override BattleDir _0024KuC(BattleGrid p1, BattleGrid p2)
	{
		Grid2D grid2D = _0024Kp ?? Grid2D._0024KFb(p1._0024DH(), m_owner._0024GGC());
		return GridUtility._0024Gf(new Grid2D(-grid2D.X, -grid2D.Y));
	}

	protected override BattleGrid _0024luC(BattleGrid p1, BattleGrid p2)
	{
		if (!_0024lp)
		{
			return _0024RgA(p1);
		}
		return m_owner._0024oGC();
	}

	private BattleGrid _0024RgA(BattleGrid p1)
	{
		if (p1 == null || !m_charOwner._0024KI())
		{
			return m_owner._0024oGC();
		}
		return BattlePassiveMoveHelper._0024CDb(m_env._0024ERC(), m_charOwner, this, m_owner._0024GGC(), p1._0024DH()) ?? m_owner._0024oGC();
	}

	protected override void _0024eTC(BattleGrid p1, bool p2 = false, List<int> p3 = null)
	{
		BattleGrid battleGrid = _0024RgA(p1);
		_0024lp = true;
		if (battleGrid != m_owner._0024oGC())
		{
			_0024Lp = battleGrid._0024DH();
			BattlePassiveMoveHelper._0024dDb(m_env._0024ERC(), m_charOwner, this, battleGrid, p5: false);
			m_env._0024ERC()._0024Mgd();
		}
		if (m_owner._0024iGC() || m_charOwner._0024kkC())
		{
			_0024sgA();
			return;
		}
		_0024mDA();
		_0024oDA();
		m_skillPipeTargetList.Clear();
		m_skillPipeExtraLogicTargetList.Clear();
		base._0024tTC();
		_0024LDA();
		Grid2D grid2D = _0024Kp ?? _0024seA() ?? new Grid2D(0, 0);
		Grid2D p4 = m_owner._0024GGC();
		_0024WdA(Grid2D.Null);
		_0024xdA(p4);
		_0024XdA(new Grid2D(p4.X - grid2D.X, p4.Y - grid2D.Y));
		base._0024eTC(p1, p2, p3);
		_0024sgA();
	}

	protected override ActionProcessAttackBase _0024TuC()
	{
		ActionProcessAttackBase result = base._0024TuC();
		_0024sgA();
		return result;
	}

	private void _0024sgA()
	{
		if (_0024Lp.HasValue)
		{
			m_owner._0024cAb(m_owner, _0024Lp.Value, p4: true, 0, 0);
			_0024Lp = null;
		}
	}

	protected override void _0024ITC(bool p1 = false)
	{
		base._0024ITC(p1);
		_0024Kp = null;
		_0024lp = false;
		_0024Lp = null;
		_0024WdA(Grid2D.Null);
		_0024xdA(Grid2D.Null);
		_0024XdA(Grid2D.Null);
	}
}
