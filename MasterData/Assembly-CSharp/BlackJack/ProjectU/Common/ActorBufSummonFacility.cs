using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufSummonFacility(int _1, ConfigDataActorBufInfo _1, int _1, int _1) : ActorBufTriggerable(_1, _1, _1, _1)
{
	protected struct SummonGridInfo(BattleGrid _1, BattleGrid _1)
	{
		public readonly BattleGrid DestGrid = _1;

		public readonly BattleGrid CenterGrid = _1;
	}

	protected static readonly List<SummonGridInfo> EmptySummonGridInfos = new List<SummonGridInfo>();

	protected readonly List<BattleActorFacilitie> m_summonedFacilities = new List<BattleActorFacilitie>();

	protected override bool _0024MFC()
	{
		if (_0024aT() == 1)
		{
			m_summonedFacilities.RemoveAll((BattleActorFacilitie battleActorFacilitie) => battleActorFacilitie._0024QbC() || battleActorFacilitie._0024sEC());
			return m_summonedFacilities.Count == 0;
		}
		return true;
	}

	protected void _0024Ut()
	{
		for (int i = 0; i < m_summonedFacilities.Count; i++)
		{
			if (m_summonedFacilities.get_Item(i) != null && (!m_summonedFacilities.get_Item(i)._0024QbC() || !m_summonedFacilities.get_Item(i)._0024sEC()))
			{
				m_summonedFacilities.get_Item(i)._0024SEC();
				m_summonedFacilities.get_Item(i)._0024oab(m_summonedFacilities.get_Item(i), true);
			}
		}
		m_summonedFacilities.Clear();
	}

	protected override void _0024LFC()
	{
		if (_0024aT() == 2)
		{
			_0024Ut();
		}
		List<SummonGridInfo> list = _0024niC();
		if (list.Count == 0)
		{
			return;
		}
		Dictionary<PropertiesId, Fix64>  = null;
		PropertyUtil._0024rf(out , m_owner, _0024LiC(), m_srcActorChar);
		BattleActorChar battleActorChar = m_owner;
		if (_0024miC() && m_srcActorChar != null)
		{
			battleActorChar = m_srcActorChar;
		}
		m_owner._0024bab();
		m_owner._0024nab(m_owner, ProcessType.ProcessType_SummonGroupStart);
		foreach (SummonGridInfo item in list)
		{
			BattleGrid destGrid = item.DestGrid;
			m_owner._0024nab(m_owner, ProcessType.ProcessType_SummonOnceStart);
			if (_0024El()._0024cAd(_0024Zt(), 0, 10000, 7, _0024bT(), destGrid._0024dH().m_x, destGrid._0024dH().m_y, 0, out var _2, out var _, battleActorChar, _0024liC(), ))
			{
				BattleActorFacilitie battleActorFacilitie = _2 as BattleActorFacilitie;
				battleActorFacilitie._0024rBA(battleActorChar, _0024SiC());
				_0024Yt(battleActorFacilitie);
				m_summonedFacilities.Add(battleActorFacilitie);
				m_owner._0024bab();
				Grid2D? grid2D = _0024piC(battleActorFacilitie);
				Grid2D? grid2D2 = _0024vt(battleActorFacilitie, grid2D, item.CenterGrid);
				m_owner._0024Kab(m_owner, battleActorFacilitie, 0, 0, grid2D, null, grid2D2);
				if (grid2D2.HasValue)
				{
					battleActorFacilitie._0024EcA(grid2D2);
				}
				m_owner._0024bab();
				if (_0024qiC())
				{
					_0024Xt(battleActorFacilitie);
				}
			}
			else
			{
				DebugUtility._0024Pdb("bufSummon fac error bufId:{0}", _0024wK());
			}
			m_owner._0024nab(m_owner, ProcessType.ProcessType_SummonOnceEnd);
		}
		m_owner._0024nab(m_owner, ProcessType.ProcessType_SummonGroupEnd);
		m_owner._0024bab();
		_0024El()._0024JAd();
		((IBattleActorCompOwner)m_owner)._0024tNC()._0024iZC();
	}

	private Grid2D? _0024vt(BattleActorFacilitie _1, Grid2D? _1, BattleGrid _1)
	{
		if (!_0024siC())
		{
			return null;
		}
		if (_0024QiC())
		{
			ActorSkillBase actionInitiatorActiveSkill = _0024El()._0024SYC().ActionInitiatorActiveSkill;
			if (actionInitiatorActiveSkill != null)
			{
				Grid2D? grid2D = actionInitiatorActiveSkill._0024PeA();
				if (grid2D.HasValue)
				{
					return _0024Wt(grid2D.Value);
				}
			}
		}
		if (!_1.HasValue)
		{
			return null;
		}
		Grid2D grid2D2 = _1._0024pbC();
		Grid2D grid2D3 = _1?._0024dH() ?? grid2D2;
		Grid2D grid2D4 = _0024Vt(grid2D3, _1.Value);
		if (_0024wt(grid2D4) && Grid2D._0024afb(grid2D2, _1.Value))
		{
			grid2D4 = _0024Vt(grid2D2, _1.Value);
		}
		else if (Grid2D._0024ZEb(grid2D3, _1.Value))
		{
			grid2D4 = _0024Vt(m_owner._0024pbC(), _1.Value);
		}
		return _0024Wt(grid2D4);
	}

	private Grid2D _0024Vt(Grid2D _1, Grid2D _1)
	{
		Grid2D result = Grid2D._0024dfb(_1, _1);
		if (_0024RiC())
		{
			result = Grid2D._0024dfb(_1, _1);
		}
		return result;
	}

	private bool _0024wt(Grid2D _1)
	{
		int num = Math.Abs(_1.m_x);
		int num2 = Math.Abs(_1.m_y);
		if (num == num2)
		{
			return num != 0;
		}
		return false;
	}

	private Grid2D _0024Wt(Grid2D _1)
	{
		int num = Math.Abs(_1.m_x);
		int num2 = Math.Abs(_1.m_y);
		if (num >= num2)
		{
			return new Grid2D(_0024xt(_1.m_x), 0);
		}
		return new Grid2D(0, _0024xt(_1.m_y));
	}

	private int _0024xt(int _1)
	{
		if (_1 < 0)
		{
			return -1;
		}
		return 1;
	}

	protected virtual List<SummonGridInfo> _0024niC()
	{
		BattleGrid[,] array = _0024El()._0024gYC();
		Grid2D grid2D = m_owner._0024pbC();
		BattleGrid centerGrid = m_owner._0024WbC();
		ConfigDataFacilitieInfo facInfo = ConfigDataLoader.Instance.GetConfigDataFacilitieInfo(_0024Zt());
		if (facInfo == null || facInfo.States.Count == 0)
		{
			return EmptySummonGridInfos;
		}
		ConfigDataFacilitieStateInfo stateInfo = ConfigDataLoader.Instance.GetConfigDataFacilitieStateInfo(facInfo.States.get_Item(0));
		if (stateInfo == null)
		{
			return EmptySummonGridInfos;
		}
		List<SummonGridInfo> destGrids = new List<SummonGridInfo>();
		List<BattleGrid> destGridRefs = new List<BattleGrid>();
		List<BattleGrid> occgrids = new List<BattleGrid>();
		IBattleCompMap map = ((IBattleCompOwner)_0024El())._0024OyC();
		GridUtility._0024Df(array, grid2D, _0024OiC(), (BattleGrid battleGrid) =>
		{
			if (battleGrid == null)
			{
				return false;
			}
			if (destGridRefs.Contains(battleGrid))
			{
				return false;
			}
			if (!BattleCompActorContainer._0024ZIA(BattleDir.BattleDir_Up, battleGrid._0024dH(), facInfo, stateInfo, map, occgrids, BattleActorSourceType.Summon, m_owner))
			{
				return false;
			}
			destGridRefs.Add(battleGrid);
			destGrids.Add(new SummonGridInfo(battleGrid, centerGrid));
			return true;
		});
		return destGrids;
	}

	private void _0024Xt(BattleActorFacilitie _1)
	{
		BattleActorChar stashedActor = _0024yt();
		_1.StashedActor = stashedActor;
	}

	private BattleActorChar _0024yt()
	{
		BattleActorChar battleActorChar = m_owner;
		for (BattleActorChar battleActorChar2 = battleActorChar._0024aI(); battleActorChar2 != null; battleActorChar2 = battleActorChar._0024aI())
		{
			battleActorChar = battleActorChar2;
		}
		return battleActorChar;
	}

	public virtual bool _0024NiC(List<BattleGrid> _1)
	{
		ConfigDataFacilitieInfo configDataFacilitieInfo = ConfigDataLoader.Instance.GetConfigDataFacilitieInfo(_0024Zt());
		if (configDataFacilitieInfo == null || configDataFacilitieInfo.States.Count == 0)
		{
			return false;
		}
		ConfigDataFacilitieStateInfo configDataFacilitieStateInfo = ConfigDataLoader.Instance.GetConfigDataFacilitieStateInfo(configDataFacilitieInfo.States.get_Item(0));
		if (configDataFacilitieStateInfo == null)
		{
			return false;
		}
		List<BattleGrid> list = new List<BattleGrid>();
		IBattleCompMap battleCompMap = ((IBattleCompOwner)((IBattleActorCompOwner)m_owner)._0024tNC())._0024OyC();
		Dictionary<PropertiesId, Fix64> _2 = null;
		PropertyUtil._0024rf(out _2, m_owner, _0024LiC(), m_srcActorChar);
		BattleActorChar battleActorChar = m_owner;
		if (_0024miC() && m_srcActorChar != null)
		{
			battleActorChar = m_srcActorChar;
		}
		int num = _0024El()._0024NAd(_1.Count);
		for (int i = 0; i < _1.Count; i++)
		{
			int num2 = i + num;
			if (num2 >= _1.Count)
			{
				num2 -= _1.Count;
			}
			BattleGrid battleGrid = _1.get_Item(num2);
			bool flag = false;
			if (BattleCompActorContainer._0024ZIA(BattleDir.BattleDir_Up, battleGrid._0024dH(), configDataFacilitieInfo, configDataFacilitieStateInfo, battleCompMap, list, BattleActorSourceType.Summon, m_owner) && _0024oiC(battleGrid))
			{
				m_owner._0024nab(m_owner, ProcessType.ProcessType_SummonOnceStart);
				if (_0024El()._0024cAd(_0024Zt(), 0, 10000, 7, _0024bT(), battleGrid._0024dH().m_x, battleGrid._0024dH().m_y, 0, out var _3, out var _, battleActorChar, _0024liC(), _2))
				{
					if (_3 is BattleActorFacilitie battleActorFacilitie)
					{
						battleActorFacilitie._0024rBA(battleActorChar, _1: false);
						_0024Yt(battleActorFacilitie);
						m_summonedFacilities.Add(battleActorFacilitie);
						m_owner._0024bab();
						m_owner._0024Kab(m_owner, battleActorFacilitie, 0, 0, _0024piC(battleActorFacilitie));
						m_owner._0024bab();
						flag = true;
						_0024Xt(battleActorFacilitie);
					}
				}
				else
				{
					DebugUtility._0024Pdb("bufSummon fac error bufId:{0}", _0024wK());
				}
				m_owner._0024nab(m_owner, ProcessType.ProcessType_SummonOnceEnd);
				_0024El()._0024JAd();
			}
			if (flag)
			{
				return true;
			}
		}
		return false;
	}

	protected virtual bool _0024oiC(BattleGrid _1)
	{
		if (_0024MiC() || _1._0024jH() == null)
		{
			return _1._0024NH() == null;
		}
		return false;
	}

	protected void _0024Yt(BattleActorFacilitie _1)
	{
		if (!_0024QiC())
		{
			return;
		}
		ActorSkillBase actionInitiatorActiveSkill = _0024El()._0024SYC().ActionInitiatorActiveSkill;
		if (actionInitiatorActiveSkill != null)
		{
			Grid2D? grid2D = actionInitiatorActiveSkill._0024PeA();
			if (grid2D.HasValue)
			{
				_1._0024ObC(_0024zt(grid2D.Value));
			}
		}
	}

	protected BattleDir _0024zt(Grid2D _1)
	{
		if (_1.X == 0 && _1.Y > 0)
		{
			return BattleDir.BattleDir_Right;
		}
		if (_1.X == 0 && _1.Y < 0)
		{
			return BattleDir.BattleDir_Left;
		}
		if (_1.X > 0 && _1.Y == 0)
		{
			return BattleDir.BattleDir_Up;
		}
		if (_1.X < 0 && _1.Y == 0)
		{
			return BattleDir.BattleDir_Down;
		}
		return BattleDir.BattleDir_Up;
	}

	protected int _0024Zt()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected virtual int _0024OiC()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	protected int _0024aT()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	protected int _0024AT()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}

	protected virtual Grid2D? _0024piC(BattleActorBase _1)
	{
		if (_0024riC())
		{
			BattleActorChar battleActorChar = _0024bl();
			if (battleActorChar != null)
			{
				return battleActorChar._0024pbC();
			}
		}
		return m_owner._0024pbC();
	}

	protected virtual bool _0024PiC()
	{
		return false;
	}

	protected int _0024bT()
	{
		if (_0024PiC() && m_srcActorChar != null)
		{
			return m_srcActorChar._0024JbC();
		}
		return m_owner._0024JbC();
	}

	protected virtual bool _0024liC()
	{
		return false;
	}

	protected virtual int _0024LiC()
	{
		return 0;
	}

	protected virtual bool _0024miC()
	{
		return false;
	}

	protected virtual bool _0024MiC()
	{
		return false;
	}

	protected virtual bool _0024qiC()
	{
		return false;
	}

	protected virtual bool _0024QiC()
	{
		return false;
	}

	protected virtual bool _0024riC()
	{
		return false;
	}

	protected virtual bool _0024RiC()
	{
		return false;
	}

	protected virtual bool _0024siC()
	{
		return false;
	}

	protected virtual bool _0024SiC()
	{
		return true;
	}
}
