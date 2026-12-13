using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorSkillSelectTargetAndDir : ActorSkillNonNormalAttackBase
{
	public ActorSkillSelectTargetAndDir(ConfigDataSkillInfo _1, ISkillEnv _1)
		: base(_1, _1)
	{
	}

	protected override bool _0024KSC(BattleGrid _1)
	{
		if (_1 == null)
		{
			return false;
		}
		return _0024ISC(_1);
	}

	protected override Grid2D _0024atC()
	{
		if (m_skillPipeSelectGrid2 == null || m_skillPipeSelectGrid == null)
		{
			return base._0024atC();
		}
		return Grid2D._0024Efb(m_skillPipeSelectGrid2._0024DH(), m_skillPipeSelectGrid._0024DH());
	}

	protected override BattleDir _0024KtC(BattleGrid _1, BattleGrid _1)
	{
		if (_1 == null)
		{
			return base._0024KtC(_1, null);
		}
		return _1._0024DH()._0024ifb(_1._0024DH());
	}

	protected override bool _0024iSC(BattleGrid _1, BattleActorBase _1, BattleGrid _1 = null)
	{
		if (_1 == null)
		{
			return base._0024iSC(_1, _1);
		}
		foreach (SkillTargetGridSelectCondType item in m_conf.GridSelectCond2)
		{
			if (item == SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_Dir && !_0024LEA(_1, _1._0024DH()))
			{
				return false;
			}
		}
		return true;
	}

	protected override Grid2D _0024PtC(Grid2D? _1 = null)
	{
		if (_1.HasValue)
		{
			return _1.Value;
		}
		if (m_skillPipeSelectGrid != null)
		{
			return m_skillPipeSelectGrid._0024DH();
		}
		return m_owner._0024lFC();
	}

	protected override bool _0024ISC(BattleGrid _1)
	{
		if (m_conf.GridSelectCond2.Count == 0)
		{
			return false;
		}
		if (!m_conf.GridSelectCond2.Contains(SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_Dir))
		{
			return false;
		}
		return _0024iSC(_1, null);
	}

	public override bool _0024qtC(BattleGrid _1, Grid2D _1, Grid2D _1, out int _1)
	{
		if (!base._0024qtC(_1, _1, _1, out _1))
		{
			return false;
		}
		if (_0024mEA(_1, _1))
		{
			_1 = 0;
			return true;
		}
		_1 = 1032;
		return false;
	}

	protected override BattleGrid _0024ltC(BattleGrid _1, BattleGrid _1)
	{
		return _1;
	}
}
