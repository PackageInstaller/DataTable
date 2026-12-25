using System.Collections.Generic;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorSkillTeleportAndCastDirSkill : ActorSkillNonNormalAttackBase
{
	public ActorSkillTeleportAndCastDirSkill(ConfigDataSkillInfo p1, ISkillEnv p2)
		: base(p1, p2)
	{
	}

	protected override bool _0024jTC(BattleGrid p1)
	{
		if (p1 == null)
		{
			return false;
		}
		return _0024hTC(p1);
	}

	public override bool _0024bTC(out int p1, List<int> p2 = null)
	{
		if (!base._0024bTC(out p1, p2))
		{
			return false;
		}
		return !m_owner._0024xhC(FightLogicFlag.FightLogicFlag_BanTeleportPostive);
	}

	protected override Grid2D _0024auC()
	{
		if (m_skillPipeSelectGrid2 == null || m_skillPipeSelectGrid == null)
		{
			return base._0024auC();
		}
		return Grid2D._0024KFb(m_skillPipeSelectGrid2._0024DH(), m_skillPipeSelectGrid._0024DH());
	}

	protected override BattleDir _0024KuC(BattleGrid p1, BattleGrid p2)
	{
		if (p2 == null)
		{
			return base._0024KuC(p1, p2);
		}
		return p1._0024DH()._0024oFb(p2._0024DH());
	}

	protected override BattleGrid _0024luC(BattleGrid p1, BattleGrid p2)
	{
		return p1;
	}

	protected override bool _0024fTC(BattleGrid p1)
	{
		if (!base._0024fTC(p1))
		{
			return false;
		}
		if (!(m_owner is BattleActorChar p2))
		{
			return false;
		}
		if (!p1._0024FH(p2))
		{
			return false;
		}
		return true;
	}

	protected override bool _0024GTC(BattleGrid p1, BattleActorBase p2, BattleGrid p3 = null)
	{
		if (p3 == null)
		{
			return base._0024GTC(p1, p2, p3);
		}
		foreach (SkillTargetGridSelectCondType item in m_conf.GridSelectCond2)
		{
			if (item == SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_Dir && !_0024rEA(p1._0024DH(), p3._0024DH()))
			{
				return false;
			}
		}
		return true;
	}

	protected override Grid2D _0024PuC(Grid2D? p1 = null)
	{
		if (p1.HasValue)
		{
			return p1.Value;
		}
		if (m_skillPipeSelectGrid != null)
		{
			return m_skillPipeSelectGrid._0024DH();
		}
		return m_owner._0024GGC();
	}

	protected override bool _0024hTC(BattleGrid p1)
	{
		BattleActorBase owner = m_owner;
		if (!_0024GTC(p1, owner))
		{
			return false;
		}
		BattleDir value = _0024KuC(m_skillPipeSelectGrid, p1);
		ListUsePool<BattleGrid> listUsePool = _0024mEA(m_skillPipeSelectGrid, _0024jEA(), value);
		bool result = listUsePool.Contains(p1);
		listUsePool._0024if();
		return result;
	}

	public override bool _0024quC(BattleGrid p1, Grid2D p2, Grid2D p3, out int p4)
	{
		if (!base._0024quC(p1, p2, p3, out p4))
		{
			return false;
		}
		if (_0024rEA(p2, p3))
		{
			p4 = 0;
			return true;
		}
		p4 = 1032;
		return false;
	}

	protected override void _0024eTC(BattleGrid p1, bool p2 = false, List<int> p3 = null)
	{
		ActionProcessAttackBase actionProcessAttackBase = _0024TuC();
		m_owner._0024fAb(m_owner, m_skillPipeSelectGrid._0024DH(), p4: true, actionProcessAttackBase?.m_id ?? 0, 0);
		m_env._0024ERC()._0024hfd(m_owner as BattleActorChar, m_skillPipeSelectGrid._0024DH());
		_0024neA(m_owner);
		m_charOwner._0024EjC(m_owner as BattleActorChar);
		m_charOwner._0024fjC(m_owner._0024wgC());
		base._0024tTC();
		foreach (BattleActorBase skillPipeTarget in m_skillPipeTargetList)
		{
			actionProcessAttackBase._0024Qab(skillPipeTarget._0024wgC());
		}
		base._0024eTC(p1, p2: true);
		_0024HDA();
		m_env._0024ERC()._0024Ngd();
	}
}
