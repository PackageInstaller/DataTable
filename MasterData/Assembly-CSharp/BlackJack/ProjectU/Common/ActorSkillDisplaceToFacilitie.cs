using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorSkillDisplaceToFacilitie : ActorSkillNonNormalAttackBase
{
	private BattleGrid _0024wO;

	public ActorSkillDisplaceToFacilitie(ConfigDataSkillInfo p1, ISkillEnv p2)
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

	protected override bool _0024fTC(BattleGrid p1)
	{
		if (!base._0024fTC(p1))
		{
			return false;
		}
		return _0024aFA(p1._0024oH());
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

	public override void _0024NuC(List<BattleGridInfo4Attack> p1, BattleGrid p2, BattleGrid p3)
	{
		_0024wO = null;
		if (p1 == null || p1.Count == 0)
		{
			return;
		}
		BattleActorFacilitie battleActorFacilitie = p2._0024oH();
		if (battleActorFacilitie == null)
		{
			return;
		}
		IBattleCompMap p4 = ((IBattleCompOwner)_0024wdA())._0024SDd();
		List<BattleGridInfo4Attack> list = new List<BattleGridInfo4Attack>();
		for (int i = 0; i < p1.Count; i++)
		{
			BattleGridInfo4Attack item = p1.get_Item(i);
			BattleGrid battleGrid = item.m_battleGrid;
			if (battleGrid == null)
			{
				continue;
			}
			BattleActorChar battleActorChar = battleGrid._0024JH();
			BattleActorFacilitie battleActorFacilitie2 = battleGrid._0024oH();
			if (battleActorChar != null)
			{
				if (!BattleTeamTypeRelationship._0024bYA(m_owner, battleActorChar))
				{
					item.m_attackable = true;
				}
				if (battleGrid != p2)
				{
					list.Add(item);
				}
				break;
			}
			if (battleActorFacilitie2 != null)
			{
				if (battleGrid != p2)
				{
					list.Add(item);
				}
				break;
			}
			if (!BattleCompActorContainer._0024ujA(BattleDir.BattleDir_Up, battleGrid._0024DH(), battleActorFacilitie.Config, null, p4, null, battleActorFacilitie._0024vgC(), battleActorFacilitie.Master))
			{
				break;
			}
			_0024wO = battleGrid;
			list.Add(item);
		}
		p1.Clear();
		p1.AddRange(list);
	}

	protected override void _0024wTC(bool p1)
	{
		if (_0024wO != null && m_skillPipeSelectGrid != null)
		{
			BattleActorFacilitie battleActorFacilitie = m_skillPipeSelectGrid._0024oH();
			if (battleActorFacilitie != null)
			{
				BattleGrid battleGrid = _0024wO;
				((IBattleCompOwner)_0024wdA())._0024SDd()._0024CfC(battleActorFacilitie, battleGrid._0024DH(), null, p4: true);
				battleActorFacilitie._0024tBA(battleGrid);
				battleActorFacilitie._0024cAb(battleActorFacilitie, battleGrid._0024DH(), p4: true, 0, 0);
				battleActorFacilitie._0024EjC(battleActorFacilitie);
			}
		}
	}

	private bool _0024aFA(BattleActorFacilitie p1)
	{
		if (p1 == null || p1._0024AcA())
		{
			return false;
		}
		BattleTeamType p2 = p1._0024BGC();
		if (!p2._0024cYA())
		{
			return p2._0024CYA();
		}
		return true;
	}
}
