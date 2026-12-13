using System.Collections.Generic;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorSkillTeleportAndCastDirSkill : ActorSkillNonNormalAttackBase
{
	public ActorSkillTeleportAndCastDirSkill(ConfigDataSkillInfo _1, ISkillEnv _1)
		: base(_1, _1)
	{
	}

	protected override bool _0024NoC(BattleGrid _1)
	{
		if (_1 == null)
		{
			return false;
		}
		return _0024LoC(_1);
	}

	public override bool _0024FoC(out int _1, List<int> _1 = null)
	{
		if (!base._0024FoC(out _1, _1))
		{
			return false;
		}
		return !m_owner._0024FcC(FightLogicFlag.FightLogicFlag_BanTeleportPostive);
	}

	protected override Grid2D _0024DOC()
	{
		if (m_skillPipeSelectGrid2 == null || m_skillPipeSelectGrid == null)
		{
			return base._0024DOC();
		}
		return Grid2D._0024dfb(m_skillPipeSelectGrid2._0024dH(), m_skillPipeSelectGrid._0024dH());
	}

	protected override BattleDir _0024oOC(BattleGrid _1, BattleGrid _1)
	{
		if (_1 == null)
		{
			return base._0024oOC(_1, _1);
		}
		return _1._0024dH()._0024Gfb(_1._0024dH());
	}

	protected override BattleGrid _0024OOC(BattleGrid _1, BattleGrid _1)
	{
		return _1;
	}

	protected override bool _0024JoC(BattleGrid _1)
	{
		if (!base._0024JoC(_1))
		{
			return false;
		}
		if (!(m_owner is BattleActorChar battleActorChar))
		{
			return false;
		}
		if (!_1._0024fH(battleActorChar))
		{
			return false;
		}
		return true;
	}

	protected override bool _0024loC(BattleGrid _1, BattleActorBase _1, BattleGrid _1 = null)
	{
		if (_1 == null)
		{
			return base._0024loC(_1, _1, _1);
		}
		foreach (SkillTargetGridSelectCondType item in m_conf.GridSelectCond2)
		{
			if (item == SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_Dir && !_0024oEA(_1._0024dH(), _1._0024dH()))
			{
				return false;
			}
		}
		return true;
	}

	protected override Grid2D _0024tOC(Grid2D? _1 = null)
	{
		if (_1.HasValue)
		{
			return _1.Value;
		}
		if (m_skillPipeSelectGrid != null)
		{
			return m_skillPipeSelectGrid._0024dH();
		}
		return m_owner._0024pbC();
	}

	protected override bool _0024LoC(BattleGrid _1)
	{
		BattleActorBase owner = m_owner;
		if (!_0024loC(_1, owner))
		{
			return false;
		}
		BattleDir value = _0024oOC(m_skillPipeSelectGrid, _1);
		ListUsePool<BattleGrid> listUsePool = _0024JEA(m_skillPipeSelectGrid, _0024GEA(), value);
		bool result = listUsePool.Contains(_1);
		listUsePool._0024Hf();
		return result;
	}

	public override bool _0024TOC(BattleGrid _1, Grid2D _1, Grid2D _1, out int _1)
	{
		if (!base._0024TOC(_1, _1, _1, out _1))
		{
			return false;
		}
		if (_0024oEA(_1, _1))
		{
			_1 = 0;
			return true;
		}
		_1 = 1032;
		return false;
	}

	protected override void _0024IoC(BattleGrid _1, bool _1 = false, List<int> _1 = null)
	{
		ActionProcessAttackBase actionProcessAttackBase = _0024xOC();
		m_owner._0024zZA(m_owner, m_skillPipeSelectGrid._0024dH(), _1: true, actionProcessAttackBase?.m_id ?? 0, 0);
		m_env._0024JmC()._0024dZC(m_owner as BattleActorChar, m_skillPipeSelectGrid._0024dH());
		_0024KeA(m_owner);
		m_charOwner._0024nDC(m_owner as BattleActorChar);
		m_charOwner._0024NDC(m_owner._0024EbC());
		base._0024WoC();
		foreach (BattleActorBase skillPipeTarget in m_skillPipeTargetList)
		{
			actionProcessAttackBase._0024KZA(skillPipeTarget._0024EbC());
		}
		base._0024IoC(_1, true);
		_0024fDA();
		m_env._0024JmC()._0024JAd();
	}
}
