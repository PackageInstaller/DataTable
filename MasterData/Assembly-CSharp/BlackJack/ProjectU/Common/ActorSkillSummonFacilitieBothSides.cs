using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorSkillSummonFacilitieBothSides(ConfigDataSkillInfo _1, ISkillEnv _1) : ActorSkillNonNormalAttackBase(_1, _1)
{
	protected List<BattleGrid> m_summonDestGrids = new List<BattleGrid>();

	private List<BattleActorFacilitie> _0024Jp = new List<BattleActorFacilitie>();

	protected int SummonFacilitieActorId => m_conf.FuncParams.get_Item(0);

	protected virtual int SummonType => m_conf.FuncParams.get_Item(1);

	private int _0024a => m_conf.FuncParams.get_Item(3);

	private int _0024A => m_conf.FuncParams.get_Item(4);

	public override List<BattleGridInfo4Attack> _0024KoC(BattleGrid _1, bool _1 = false, bool _1 = false, BattleGrid _1 = null, SkillFormType? _1 = null)
	{
		_0024ngA(_1);
		List<BattleGridInfo4Attack> list = new List<BattleGridInfo4Attack>();
		foreach (BattleGrid summonDestGrid in m_summonDestGrids)
		{
			if (summonDestGrid._0024BH() != GridType.GridType_Invalid || !_0024NOC())
			{
				list.Add(new BattleGridInfo4Attack
				{
					m_battleGrid = summonDestGrid
				});
			}
		}
		_0024lEA(list);
		ActorSkillBase._0024zeA(list, _1);
		return list;
	}

	protected override void _0024WoC()
	{
	}

	protected override bool _0024MoC(BattleGrid _1, BattleGrid _1, IEnumerable<BattleActorBase> _1)
	{
		if (!base._0024MoC(_1, _1, _1))
		{
			return false;
		}
		_0024ngA(m_skillPipeSelectGrid);
		return true;
	}

	protected override void _0024noC(bool _1 = false)
	{
		base._0024noC(_1);
		_0024OgA();
		_0024Jp.Clear();
	}

	public override bool _0024NOC()
	{
		return false;
	}

	public override bool _0024FoC(out int _1, List<int> _1 = null)
	{
		if (!base._0024FoC(out _1, _1))
		{
			return false;
		}
		switch (SummonType)
		{
		case 0:
		case 2:
			return true;
		case 1:
		{
			for (int num = _0024Jp.Count - 1; num >= 0; num--)
			{
				if (_0024Jp.get_Item(num) == null || (_0024Jp.get_Item(num)._0024QbC() && _0024Jp.get_Item(num)._0024sEC()))
				{
					_0024Jp.RemoveAt(num);
				}
			}
			if (_0024Jp.Count > 0)
			{
				_1 = 1033;
				return false;
			}
			break;
		}
		}
		return true;
	}

	protected override void _0024IoC(BattleGrid _1, bool _1 = false, List<int> _1 = null)
	{
		ActionProcessAttackBase actionProcessAttackBase = _0024xOC();
		ConfigDataFacilitieInfo facInfo = ConfigDataLoader.Instance.GetConfigDataFacilitieInfo(SummonFacilitieActorId);
		if (facInfo == null || facInfo.States.Count == 0)
		{
			return;
		}
		ConfigDataFacilitieStateInfo stateInfo = ConfigDataLoader.Instance.GetConfigDataFacilitieStateInfo(facInfo.States.get_Item(0));
		if (stateInfo == null)
		{
			return;
		}
		IBattleCompMap map = ((IBattleCompOwner)((IBattleActorCharCompOwner)m_owner)._0024tNC())._0024OyC();
		m_owner._0024nab(m_owner, ProcessType.ProcessType_SummonOnceStart);
		foreach (BattleGrid summonDestGrid in m_summonDestGrids)
		{
			BattleGrid[,] array = _0024TdA()._0024gYC();
			Grid2D grid2D = summonDestGrid._0024dH();
			List<BattleGrid> destGrids = new List<BattleGrid>();
			List<BattleGrid> occGrids = new List<BattleGrid>();
			GridUtility._0024Df(array, grid2D, 1, (BattleGrid battleGrid) =>
			{
				if (battleGrid == null)
				{
					return false;
				}
				if (battleGrid._0024jH() != null)
				{
					return false;
				}
				if (!BattleCompActorContainer._0024ZIA(BattleDir.BattleDir_Up, battleGrid._0024dH(), facInfo, stateInfo, map, occGrids, BattleActorSourceType.Summon, m_owner))
				{
					return false;
				}
				destGrids.Add(battleGrid);
				return true;
			});
			foreach (BattleGrid item in destGrids)
			{
				BattleActorBase battleActorBase = _0024MgA(item);
				if (battleActorBase != null)
				{
					m_owner._0024Kab(m_owner, battleActorBase, actionProcessAttackBase.m_id);
					battleActorBase._0024IaC();
				}
			}
		}
		m_owner._0024nab(m_owner, ProcessType.ProcessType_SummonOnceEnd);
		_0024TdA()._0024JAd();
	}

	protected override ActionProcessAttackBase _0024xOC()
	{
		if (SummonType == 2)
		{
			for (int i = 0; i < _0024Jp.Count; i++)
			{
				if (_0024Jp.get_Item(i) != null && (!_0024Jp.get_Item(i)._0024QbC() || !_0024Jp.get_Item(i)._0024sEC()))
				{
					_0024Jp.get_Item(i)._0024SEC();
					_0024Jp.get_Item(i)._0024oab(_0024Jp.get_Item(i), true);
				}
			}
			_0024Jp.Clear();
		}
		return base._0024xOC();
	}

	protected BattleActorBase _0024MgA(BattleGrid _1)
	{
		BattleActorChar battleActorChar = m_owner as BattleActorChar;
		bool flag = _0024RpC();
		Dictionary<PropertiesId, Fix64> _2 = null;
		PropertyUtil._0024rf(out _2, m_charOwner, _0024spC());
		if (m_env._0024JmC()._0024cAd(SummonFacilitieActorId, 0, 10000, (int)m_charOwner._0024kbC(), m_charOwner._0024JbC(), _1._0024dH().m_x, _1._0024dH().m_y, 0, out var _3, out var _, battleActorChar, flag, _2))
		{
			(_3 as BattleActorFacilitie)._0024rBA(battleActorChar);
			_0024Jp.Add(_3 as BattleActorFacilitie);
			return _3;
		}
		return null;
	}

	public void _0024ngA(BattleGrid _1)
	{
		m_summonDestGrids.Clear();
		if (_0024a == 0)
		{
			Grid2D grid2D = new Grid2D(0, _0024A);
			Grid2D grid2D2 = new Grid2D(0, -_0024A);
			_0024NgA(_1, grid2D, grid2D2);
		}
		else if (_0024a == 1)
		{
			Grid2D grid2D3 = new Grid2D(_0024A, 0);
			Grid2D grid2D4 = new Grid2D(-_0024A, 0);
			_0024NgA(_1, grid2D3, grid2D4);
		}
		else if (_0024a == 2)
		{
			Grid2D grid2D5 = Grid2D._0024dfb(_1._0024dH(), m_owner._0024WbC()._0024dH());
			if (grid2D5.m_x == 0 && grid2D5.m_y != 0)
			{
				Grid2D grid2D6 = new Grid2D(_0024A, 0);
				Grid2D grid2D7 = new Grid2D(-_0024A, 0);
				_0024NgA(_1, grid2D6, grid2D7);
			}
			else if (grid2D5.m_y == 0 && grid2D5.m_x != 0)
			{
				Grid2D grid2D8 = new Grid2D(0, _0024A);
				Grid2D grid2D9 = new Grid2D(0, -_0024A);
				_0024NgA(_1, grid2D8, grid2D9);
			}
		}
	}

	public void _0024NgA(BattleGrid _1, Grid2D _1, Grid2D _1)
	{
		BattleGrid battleGrid = m_env._0024JmC()._0024rad(Grid2D._0024Cfb(_1._0024dH(), _1));
		if (battleGrid != null)
		{
			m_summonDestGrids.Add(battleGrid);
		}
		else
		{
			m_summonDestGrids.Add(_1);
		}
		battleGrid = m_env._0024JmC()._0024rad(Grid2D._0024Cfb(_1._0024dH(), _1));
		if (battleGrid != null)
		{
			m_summonDestGrids.Add(battleGrid);
		}
		else
		{
			m_summonDestGrids.Add(_1);
		}
	}

	public List<BattleGrid> _0024ogA()
	{
		return m_summonDestGrids;
	}

	public void _0024OgA()
	{
		m_summonDestGrids.Clear();
	}

	protected virtual bool _0024RpC()
	{
		if (m_conf.FuncParams.Count > 5)
		{
			return m_conf.FuncParams.get_Item(5) > 0;
		}
		return true;
	}

	protected virtual int _0024spC()
	{
		if (m_conf.FuncParams.Count > 6)
		{
			return m_conf.FuncParams.get_Item(6);
		}
		return 0;
	}
}
