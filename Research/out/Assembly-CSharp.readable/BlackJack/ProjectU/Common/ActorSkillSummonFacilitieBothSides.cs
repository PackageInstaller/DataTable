using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorSkillSummonFacilitieBothSides(ConfigDataSkillInfo p1, ISkillEnv p2) : ActorSkillNonNormalAttackBase(p1, p2)
{
	protected List<BattleGrid> m_summonDestGrids = new List<BattleGrid>();

	private List<BattleActorFacilitie> _0024op = new List<BattleActorFacilitie>();

	protected int SummonFacilitieActorId => m_conf.FuncParams.get_Item(0);

	protected virtual int SummonType => m_conf.FuncParams.get_Item(1);

	private int _0024a => m_conf.FuncParams.get_Item(3);

	private int _0024A => m_conf.FuncParams.get_Item(4);

	public override List<BattleGridInfo4Attack> _0024gTC(BattleGrid p1, bool p2 = false, bool p3 = false, BattleGrid p4 = null, SkillFormType? p5 = null)
	{
		_0024YgA(p1);
		List<BattleGridInfo4Attack> list = new List<BattleGridInfo4Attack>();
		foreach (BattleGrid summonDestGrid in m_summonDestGrids)
		{
			if (summonDestGrid._0024cH() != GridType.GridType_Invalid || !_0024kuC())
			{
				list.Add(new BattleGridInfo4Attack
				{
					m_battleGrid = summonDestGrid
				});
			}
		}
		_0024oEA(list);
		ActorSkillBase._0024BEA(list, p1);
		return list;
	}

	protected override void _0024tTC()
	{
	}

	protected override bool _0024iTC(BattleGrid p1, BattleGrid p2, IEnumerable<BattleActorBase> p3)
	{
		if (!base._0024iTC(p1, p2, p3))
		{
			return false;
		}
		_0024YgA(m_skillPipeSelectGrid);
		return true;
	}

	protected override void _0024ITC(bool p1 = false)
	{
		base._0024ITC(p1);
		_0024aGA();
		_0024op.Clear();
	}

	public override bool _0024kuC()
	{
		return false;
	}

	public override bool _0024bTC(out int p1, List<int> p2 = null)
	{
		if (!base._0024bTC(out p1, p2))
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
			for (int num = _0024op.Count - 1; num >= 0; num--)
			{
				if (_0024op.get_Item(num) == null || (_0024op.get_Item(num)._0024iGC() && _0024op.get_Item(num)._0024kkC()))
				{
					_0024op.RemoveAt(num);
				}
			}
			if (_0024op.Count > 0)
			{
				p1 = 1033;
				return false;
			}
			break;
		}
		}
		return true;
	}

	protected override void _0024eTC(BattleGrid p1, bool p2 = false, List<int> p3 = null)
	{
		ActionProcessAttackBase actionProcessAttackBase = _0024TuC();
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
		IBattleCompMap map = ((IBattleCompOwner)((IBattleActorCharCompOwner)m_owner)._0024OtC())._0024SDd();
		m_owner._0024tAb(m_owner, ProcessType.ProcessType_SummonOnceStart);
		foreach (BattleGrid summonDestGrid in m_summonDestGrids)
		{
			BattleGrid[,] p4 = _0024wdA()._0024ked();
			Grid2D p5 = summonDestGrid._0024DH();
			List<BattleGrid> destGrids = new List<BattleGrid>();
			List<BattleGrid> occGrids = new List<BattleGrid>();
			GridUtility._0024ef(p4, p5, 1, (BattleGrid battleGrid) =>
			{
				if (battleGrid == null)
				{
					return false;
				}
				if (battleGrid._0024JH() != null)
				{
					return false;
				}
				if (!BattleCompActorContainer._0024ujA(BattleDir.BattleDir_Up, battleGrid._0024DH(), facInfo, stateInfo, map, occGrids, BattleActorSourceType.Summon, m_owner))
				{
					return false;
				}
				destGrids.Add(battleGrid);
				return true;
			});
			foreach (BattleGrid item in destGrids)
			{
				BattleActorBase battleActorBase = _0024ygA(item);
				if (battleActorBase != null)
				{
					m_owner._0024QAb(m_owner, battleActorBase, actionProcessAttackBase.m_id);
					battleActorBase._0024ZfC();
				}
			}
		}
		m_owner._0024tAb(m_owner, ProcessType.ProcessType_SummonOnceEnd);
		_0024wdA()._0024Ngd();
	}

	protected override ActionProcessAttackBase _0024TuC()
	{
		if (SummonType == 2)
		{
			for (int i = 0; i < _0024op.Count; i++)
			{
				if (_0024op.get_Item(i) != null && (!_0024op.get_Item(i)._0024iGC() || !_0024op.get_Item(i)._0024kkC()))
				{
					_0024op.get_Item(i)._0024KkC();
					_0024op.get_Item(i)._0024uAb(_0024op.get_Item(i), p3: true);
				}
			}
			_0024op.Clear();
		}
		return base._0024TuC();
	}

	protected BattleActorBase _0024ygA(BattleGrid p1)
	{
		BattleActorChar battleActorChar = m_owner as BattleActorChar;
		bool p2 = _0024OUC();
		Dictionary<PropertiesId, Fix64> p3 = null;
		PropertyUtil._0024Rf(out p3, m_charOwner, _0024pUC());
		if (m_env._0024ERC()._0024ggd(SummonFacilitieActorId, 0, 10000, (int)m_charOwner._0024BGC(), m_charOwner._0024bGC(), p1._0024DH().m_x, p1._0024DH().m_y, 0, out var p4, out var _, battleActorChar, p2, p3))
		{
			(p4 as BattleActorFacilitie)._0024TBA(battleActorChar);
			_0024op.Add(p4 as BattleActorFacilitie);
			return p4;
		}
		return null;
	}

	public void _0024YgA(BattleGrid p1)
	{
		m_summonDestGrids.Clear();
		if (_0024a == 0)
		{
			Grid2D p2 = new Grid2D(0, _0024A);
			Grid2D p3 = new Grid2D(0, -_0024A);
			_0024zgA(p1, p2, p3);
		}
		else if (_0024a == 1)
		{
			Grid2D p4 = new Grid2D(_0024A, 0);
			Grid2D p5 = new Grid2D(-_0024A, 0);
			_0024zgA(p1, p4, p5);
		}
		else if (_0024a == 2)
		{
			Grid2D grid2D = Grid2D._0024KFb(p1._0024DH(), m_owner._0024oGC()._0024DH());
			if (grid2D.m_x == 0 && grid2D.m_y != 0)
			{
				Grid2D p6 = new Grid2D(_0024A, 0);
				Grid2D p7 = new Grid2D(-_0024A, 0);
				_0024zgA(p1, p6, p7);
			}
			else if (grid2D.m_y == 0 && grid2D.m_x != 0)
			{
				Grid2D p8 = new Grid2D(0, _0024A);
				Grid2D p9 = new Grid2D(0, -_0024A);
				_0024zgA(p1, p8, p9);
			}
		}
	}

	public void _0024zgA(BattleGrid p1, Grid2D p2, Grid2D p3)
	{
		BattleGrid battleGrid = m_env._0024ERC()._0024vFd(Grid2D._0024kFb(p1._0024DH(), p2));
		if (battleGrid != null)
		{
			m_summonDestGrids.Add(battleGrid);
		}
		else
		{
			m_summonDestGrids.Add(p1);
		}
		battleGrid = m_env._0024ERC()._0024vFd(Grid2D._0024kFb(p1._0024DH(), p3));
		if (battleGrid != null)
		{
			m_summonDestGrids.Add(battleGrid);
		}
		else
		{
			m_summonDestGrids.Add(p1);
		}
	}

	public List<BattleGrid> _0024ZgA()
	{
		return m_summonDestGrids;
	}

	public void _0024aGA()
	{
		m_summonDestGrids.Clear();
	}

	protected virtual bool _0024OUC()
	{
		if (m_conf.FuncParams.Count > 5)
		{
			return m_conf.FuncParams.get_Item(5) > 0;
		}
		return true;
	}

	protected virtual int _0024pUC()
	{
		if (m_conf.FuncParams.Count > 6)
		{
			return m_conf.FuncParams.get_Item(6);
		}
		return 0;
	}
}
