using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorSkillSelectTargetAndDir : ActorSkillNonNormalAttackBase
{
	public ActorSkillSelectTargetAndDir(ConfigDataSkillInfo _1, ISkillEnv _1)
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
			return base._0024oOC(_1, null);
		}
		return _1._0024dH()._0024Gfb(_1._0024dH());
	}

	protected override bool _0024loC(BattleGrid _1, BattleActorBase _1, BattleGrid _1 = null)
	{
		if (_1 == null)
		{
			return base._0024loC(_1, _1);
		}
		foreach (SkillTargetGridSelectCondType item in m_conf.GridSelectCond2)
		{
			if (item == SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_Dir && !_0024NEA(_1, _1._0024dH()))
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
		if (m_conf.GridSelectCond2.Count == 0)
		{
			return false;
		}
		if (!m_conf.GridSelectCond2.Contains(SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_Dir))
		{
			return false;
		}
		return _0024loC(_1, null);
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

	protected override BattleGrid _0024OOC(BattleGrid _1, BattleGrid _1)
	{
		return _1;
	}
}
