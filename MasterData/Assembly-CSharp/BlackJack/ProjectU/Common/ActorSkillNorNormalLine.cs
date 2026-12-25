using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorSkillNorNormalLine : ActorSkillNonNormalAttackBase
{
	public ActorSkillNorNormalLine(ConfigDataSkillInfo p1, ISkillEnv p2)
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

	protected override BattleGrid _0024FTC(BattleGrid p1)
	{
		return p1;
	}

	protected override bool _0024fTC(BattleGrid p1)
	{
		if (!base._0024fTC(p1))
		{
			return false;
		}
		return _0024ggA(p1);
	}

	protected override bool _0024GTC(BattleGrid p1, BattleActorBase p2, BattleGrid p3 = null)
	{
		if (p3 == null || p1 == null || p1 == p3)
		{
			return false;
		}
		if (!Grid2D._0024iFb(p3._0024DH(), p1._0024DH()))
		{
			return false;
		}
		if (!base._0024GTC(p1, p2, p3))
		{
			return false;
		}
		return _0024ggA(p1);
	}

	protected override bool _0024hTC(BattleGrid p1)
	{
		return _0024GTC(p1, null, m_skillPipeSelectGrid);
	}

	public override bool _0024quC(BattleGrid p1, Grid2D p2, Grid2D p3, out int p4)
	{
		if (Grid2D._0024hFb(p3, Grid2D.Null))
		{
			p4 = 1032;
			return false;
		}
		if (!base._0024quC(p1, p2, p3, out p4))
		{
			return false;
		}
		BattleGrid battleGrid = m_env._0024ZUC(p2);
		BattleGrid battleGrid2 = m_env._0024ZUC(p3);
		if (battleGrid == null || battleGrid2 == null || !_0024GTC(battleGrid2, null, battleGrid))
		{
			p4 = 1032;
			return false;
		}
		p4 = 0;
		return true;
	}

	private bool _0024ggA(BattleGrid p1)
	{
		if (m_conf.FacilitieID <= 0)
		{
			return true;
		}
		if (p1 == null)
		{
			return false;
		}
		if (!_0024GgA(out var p2, out var p3))
		{
			return false;
		}
		if (!(m_owner is IBattleActorCharCompOwner battleActorCharCompOwner))
		{
			return false;
		}
		if (!(battleActorCharCompOwner._0024OtC() is IBattleCompOwner battleCompOwner))
		{
			return false;
		}
		IBattleCompMap p4 = battleCompOwner._0024SDd();
		return BattleCompActorContainer._0024ujA(BattleDir.BattleDir_Up, p1._0024DH(), p2, p3, p4, null, BattleActorSourceType.Summon, m_owner);
	}

	private bool _0024GgA(out ConfigDataFacilitieInfo p1, out ConfigDataFacilitieStateInfo p2)
	{
		p1 = ConfigDataLoader.Instance.GetConfigDataFacilitieInfo(m_conf.FacilitieID);
		p2 = null;
		if (p1 == null || p1.States.Count == 0)
		{
			return false;
		}
		p2 = ConfigDataLoader.Instance.GetConfigDataFacilitieStateInfo(p1.States.get_Item(0));
		return p2 != null;
	}

	public override List<BattleGridInfo4Attack> _0024gTC(BattleGrid p1, bool p2 = false, bool p3 = false, BattleGrid p4 = null, SkillFormType? p5 = null)
	{
		if (p1 == null || p4 == null)
		{
			return base._0024gTC(p1, p2, p3, p4, p5);
		}
		Grid2D grid2D = p1._0024DH();
		Grid2D grid2D2 = p4._0024DH();
		if (!Grid2D._0024iFb(grid2D, grid2D2))
		{
			return base._0024gTC(p1, p2, p3, p4, p5);
		}
		List<Grid2D> list = Grid2D._0024IFb(grid2D, grid2D2);
		list.Add(grid2D);
		list.Add(grid2D2);
		List<BattleGridInfo4Attack> list2 = new List<BattleGridInfo4Attack>();
		foreach (Grid2D item in list)
		{
			BattleGrid battleGrid = m_env._0024avC(item.X, item.Y);
			if (battleGrid != null && (battleGrid._0024cH() != GridType.GridType_Invalid || !_0024kuC()))
			{
				list2.Add(new BattleGridInfo4Attack
				{
					m_battleGrid = battleGrid
				});
			}
		}
		_0024oEA(list2);
		ActorSkillBase._0024BEA(list2, p1);
		return list2;
	}
}
