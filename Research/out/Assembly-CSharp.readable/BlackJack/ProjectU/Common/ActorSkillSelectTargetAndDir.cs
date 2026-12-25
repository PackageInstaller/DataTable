using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorSkillSelectTargetAndDir : ActorSkillNonNormalAttackBase
{
	public ActorSkillSelectTargetAndDir(ConfigDataSkillInfo p1, ISkillEnv p2)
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
			return base._0024KuC(p1, null);
		}
		return p1._0024DH()._0024oFb(p2._0024DH());
	}

	protected override bool _0024GTC(BattleGrid p1, BattleActorBase p2, BattleGrid p3 = null)
	{
		if (p3 == null)
		{
			return base._0024GTC(p1, p2);
		}
		foreach (SkillTargetGridSelectCondType item in m_conf.GridSelectCond2)
		{
			if (item == SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_Dir && !_0024QEA(p1, p3._0024DH()))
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
		if (m_conf.GridSelectCond2.Count == 0)
		{
			return false;
		}
		if (!m_conf.GridSelectCond2.Contains(SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_Dir))
		{
			return false;
		}
		return _0024GTC(p1, null);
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

	protected override BattleGrid _0024luC(BattleGrid p1, BattleGrid p2)
	{
		return p1;
	}
}
