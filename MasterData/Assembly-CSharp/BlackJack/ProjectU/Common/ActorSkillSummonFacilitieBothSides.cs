using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorSkillSummonFacilitieBothSides(ConfigDataSkillInfo _1, ISkillEnv _1) : ActorSkillNonNormalAttackBase(_1, _1)
{
	protected List<BattleGrid> m_summonDestGrids = new List<BattleGrid>();

	private List<BattleActorFacilitie> _0024ep = new List<BattleActorFacilitie>();

	protected int SummonFacilitieActorId => m_conf.FuncParams.get_Item(0);

	protected virtual int SummonType => m_conf.FuncParams.get_Item(1);

	private int _0024a => m_conf.FuncParams.get_Item(3);

	private int _0024A => m_conf.FuncParams.get_Item(4);

	public override List<BattleGridInfo4Attack> _0024HSC(BattleGrid _1, bool _1 = false, bool _1 = false, BattleGrid _1 = null, SkillFormType? _1 = null)
	{
		_0024kgA(_1);
		List<BattleGridInfo4Attack> list = new List<BattleGridInfo4Attack>();
		foreach (BattleGrid summonDestGrid in m_summonDestGrids)
		{
			if (summonDestGrid._0024cH() != GridType.GridType_Invalid || !_0024ktC())
			{
				list.Add(new BattleGridInfo4Attack
				{
					m_battleGrid = summonDestGrid
				});
			}
		}
		_0024jEA(list);
		ActorSkillBase._0024xeA(list, _1);
		return list;
	}

	protected override void _0024tSC()
	{
	}

	protected override bool _0024JSC(BattleGrid _1, BattleGrid _1, IEnumerable<BattleActorBase> _1)
	{
		if (!base._0024JSC(_1, _1, _1))
		{
			return false;
		}
		_0024kgA(m_skillPipeSelectGrid);
		return true;
	}

	protected override void _0024kSC(bool _1 = false)
	{
		base._0024kSC(_1);
		_0024LgA();
		_0024ep.Clear();
	}

	public override bool _0024ktC()
	{
		return false;
	}

	public override bool _0024CSC(out int _1, List<int> _1 = null)
	{
		if (!base._0024CSC(out _1, _1))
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
			for (int num = _0024ep.Count - 1; num >= 0; num--)
			{
				if (_0024ep.get_Item(num) == null || (_0024ep.get_Item(num)._0024MFC() && _0024ep.get_Item(num)._0024ojC()))
				{
					_0024ep.RemoveAt(num);
				}
			}
			if (_0024ep.Count > 0)
			{
				_1 = 1033;
				return false;
			}
			break;
		}
		}
		return true;
	}

	protected override void _0024FSC(BattleGrid _1, bool _1 = false, List<int> _1 = null)
	{
		ActionProcessAttackBase actionProcessAttackBase = _0024TtC();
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
		IBattleCompMap map = ((IBattleCompOwner)((IBattleActorCharCompOwner)m_owner)._0024qsC())._0024QCd();
		m_owner._0024Oab(m_owner, ProcessType.ProcessType_SummonOnceStart);
		foreach (BattleGrid summonDestGrid in m_summonDestGrids)
		{
			BattleGrid[,] array = _0024rdA()._0024idd();
			Grid2D grid2D = summonDestGrid._0024DH();
			List<BattleGrid> destGrids = new List<BattleGrid>();
			List<BattleGrid> occGrids = new List<BattleGrid>();
			GridUtility._0024ef(array, grid2D, 1, (BattleGrid battleGrid) =>
			{
				if (battleGrid == null)
				{
					return false;
				}
				if (battleGrid._0024JH() != null)
				{
					return false;
				}
				if (!BattleCompActorContainer._0024ejA(BattleDir.BattleDir_Up, battleGrid._0024DH(), facInfo, stateInfo, map, occGrids, BattleActorSourceType.Summon, m_owner))
				{
					return false;
				}
				destGrids.Add(battleGrid);
				return true;
			});
			foreach (BattleGrid item in destGrids)
			{
				BattleActorBase battleActorBase = _0024JgA(item);
				if (battleActorBase != null)
				{
					m_owner._0024mab(m_owner, battleActorBase, actionProcessAttackBase.m_id);
					battleActorBase._0024eEC();
				}
			}
		}
		m_owner._0024Oab(m_owner, ProcessType.ProcessType_SummonOnceEnd);
		_0024rdA()._0024Lfd();
	}

	protected override ActionProcessAttackBase _0024TtC()
	{
		if (SummonType == 2)
		{
			for (int i = 0; i < _0024ep.Count; i++)
			{
				if (_0024ep.get_Item(i) != null && (!_0024ep.get_Item(i)._0024MFC() || !_0024ep.get_Item(i)._0024ojC()))
				{
					_0024ep.get_Item(i)._0024OjC();
					_0024ep.get_Item(i)._0024Pab(_0024ep.get_Item(i), true);
				}
			}
			_0024ep.Clear();
		}
		return base._0024TtC();
	}

	protected BattleActorBase _0024JgA(BattleGrid _1)
	{
		BattleActorChar battleActorChar = m_owner as BattleActorChar;
		bool flag = _0024oTC();
		Dictionary<PropertiesId, Fix64> _2 = null;
		PropertyUtil._0024Rf(out _2, m_charOwner, _0024OTC());
		if (m_env._0024gQC()._0024efd(SummonFacilitieActorId, 0, 10000, (int)m_charOwner._0024gFC(), m_charOwner._0024FFC(), _1._0024DH().m_x, _1._0024DH().m_y, 0, out var _3, out var _, battleActorChar, flag, _2))
		{
			(_3 as BattleActorFacilitie)._0024OBA(battleActorChar);
			_0024ep.Add(_3 as BattleActorFacilitie);
			return _3;
		}
		return null;
	}

	public void _0024kgA(BattleGrid _1)
	{
		m_summonDestGrids.Clear();
		if (_0024a == 0)
		{
			Grid2D grid2D = new Grid2D(0, _0024A);
			Grid2D grid2D2 = new Grid2D(0, -_0024A);
			_0024KgA(_1, grid2D, grid2D2);
		}
		else if (_0024a == 1)
		{
			Grid2D grid2D3 = new Grid2D(_0024A, 0);
			Grid2D grid2D4 = new Grid2D(-_0024A, 0);
			_0024KgA(_1, grid2D3, grid2D4);
		}
		else if (_0024a == 2)
		{
			Grid2D grid2D5 = Grid2D._0024Efb(_1._0024DH(), m_owner._0024SFC()._0024DH());
			if (grid2D5.m_x == 0 && grid2D5.m_y != 0)
			{
				Grid2D grid2D6 = new Grid2D(_0024A, 0);
				Grid2D grid2D7 = new Grid2D(-_0024A, 0);
				_0024KgA(_1, grid2D6, grid2D7);
			}
			else if (grid2D5.m_y == 0 && grid2D5.m_x != 0)
			{
				Grid2D grid2D8 = new Grid2D(0, _0024A);
				Grid2D grid2D9 = new Grid2D(0, -_0024A);
				_0024KgA(_1, grid2D8, grid2D9);
			}
		}
	}

	public void _0024KgA(BattleGrid _1, Grid2D _1, Grid2D _1)
	{
		BattleGrid battleGrid = m_env._0024gQC()._0024tEd(Grid2D._0024efb(_1._0024DH(), _1));
		if (battleGrid != null)
		{
			m_summonDestGrids.Add(battleGrid);
		}
		else
		{
			m_summonDestGrids.Add(_1);
		}
		battleGrid = m_env._0024gQC()._0024tEd(Grid2D._0024efb(_1._0024DH(), _1));
		if (battleGrid != null)
		{
			m_summonDestGrids.Add(battleGrid);
		}
		else
		{
			m_summonDestGrids.Add(_1);
		}
	}

	public List<BattleGrid> _0024lgA()
	{
		return m_summonDestGrids;
	}

	public void _0024LgA()
	{
		m_summonDestGrids.Clear();
	}

	protected virtual bool _0024oTC()
	{
		if (m_conf.FuncParams.Count > 5)
		{
			return m_conf.FuncParams.get_Item(5) > 0;
		}
		return true;
	}

	protected virtual int _0024OTC()
	{
		if (m_conf.FuncParams.Count > 6)
		{
			return m_conf.FuncParams.get_Item(6);
		}
		return 0;
	}
}
