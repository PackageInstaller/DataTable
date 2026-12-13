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

	protected override bool _0024jkC()
	{
		if (_0024Zt() == 1)
		{
			m_summonedFacilities.RemoveAll((BattleActorFacilitie battleActorFacilitie) => battleActorFacilitie._0024MFC() || battleActorFacilitie._0024ojC());
			return m_summonedFacilities.Count == 0;
		}
		return true;
	}

	protected void _0024ut()
	{
		for (int i = 0; i < m_summonedFacilities.Count; i++)
		{
			if (m_summonedFacilities.get_Item(i) != null && (!m_summonedFacilities.get_Item(i)._0024MFC() || !m_summonedFacilities.get_Item(i)._0024ojC()))
			{
				m_summonedFacilities.get_Item(i)._0024OjC();
				m_summonedFacilities.get_Item(i)._0024Pab(m_summonedFacilities.get_Item(i), true);
			}
		}
		m_summonedFacilities.Clear();
	}

	protected override void _0024ikC()
	{
		if (_0024Zt() == 2)
		{
			_0024ut();
		}
		List<SummonGridInfo> list = _0024JMC();
		if (list.Count == 0)
		{
			return;
		}
		Dictionary<PropertiesId, Fix64>  = null;
		PropertyUtil._0024Rf(out , m_owner, _0024iMC(), m_srcActorChar);
		BattleActorChar battleActorChar = m_owner;
		if (_0024IMC() && m_srcActorChar != null)
		{
			battleActorChar = m_srcActorChar;
		}
		m_owner._0024Cab();
		m_owner._0024Oab(m_owner, ProcessType.ProcessType_SummonGroupStart);
		foreach (SummonGridInfo item in list)
		{
			BattleGrid destGrid = item.DestGrid;
			m_owner._0024Oab(m_owner, ProcessType.ProcessType_SummonOnceStart);
			if (_0024El()._0024efd(_0024zt(), 0, 10000, 7, _0024AT(), destGrid._0024DH().m_x, destGrid._0024DH().m_y, 0, out var _2, out var _, battleActorChar, _0024HMC(), ))
			{
				BattleActorFacilitie battleActorFacilitie = _2 as BattleActorFacilitie;
				battleActorFacilitie._0024OBA(battleActorChar, _0024pMC());
				_0024yt(battleActorFacilitie);
				m_summonedFacilities.Add(battleActorFacilitie);
				m_owner._0024Cab();
				Grid2D? grid2D = _0024LMC(battleActorFacilitie);
				Grid2D? grid2D2 = _0024Ut(battleActorFacilitie, grid2D, item.CenterGrid);
				m_owner._0024mab(m_owner, battleActorFacilitie, 0, 0, grid2D, null, grid2D2);
				if (grid2D2.HasValue)
				{
					battleActorFacilitie._0024ccA(grid2D2);
				}
				m_owner._0024Cab();
				if (_0024MMC())
				{
					_0024xt(battleActorFacilitie);
				}
			}
			else
			{
				DebugUtility._0024rdb("bufSummon fac error bufId:{0}", _0024wK());
			}
			m_owner._0024Oab(m_owner, ProcessType.ProcessType_SummonOnceEnd);
		}
		m_owner._0024Oab(m_owner, ProcessType.ProcessType_SummonGroupEnd);
		m_owner._0024Cab();
		_0024El()._0024Lfd();
		((IBattleActorCompOwner)m_owner)._0024qsC()._0024ked();
	}

	private Grid2D? _0024Ut(BattleActorFacilitie _1, Grid2D? _1, BattleGrid _1)
	{
		if (!_0024OMC())
		{
			return null;
		}
		if (_0024nMC())
		{
			ActorSkillBase actionInitiatorActiveSkill = _0024El()._0024Udd().ActionInitiatorActiveSkill;
			if (actionInitiatorActiveSkill != null)
			{
				Grid2D? grid2D = actionInitiatorActiveSkill._0024NeA();
				if (grid2D.HasValue)
				{
					return _0024wt(grid2D.Value);
				}
			}
		}
		if (!_1.HasValue)
		{
			return null;
		}
		Grid2D grid2D2 = _1._0024lFC();
		Grid2D grid2D3 = _1?._0024DH() ?? grid2D2;
		Grid2D grid2D4 = _0024vt(grid2D3, _1.Value);
		if (_0024Vt(grid2D4) && Grid2D._0024Bfb(grid2D2, _1.Value))
		{
			grid2D4 = _0024vt(grid2D2, _1.Value);
		}
		else if (Grid2D._0024bfb(grid2D3, _1.Value))
		{
			grid2D4 = _0024vt(m_owner._0024lFC(), _1.Value);
		}
		return _0024wt(grid2D4);
	}

	private Grid2D _0024vt(Grid2D _1, Grid2D _1)
	{
		Grid2D result = Grid2D._0024Efb(_1, _1);
		if (_0024oMC())
		{
			result = Grid2D._0024Efb(_1, _1);
		}
		return result;
	}

	private bool _0024Vt(Grid2D _1)
	{
		int num = Math.Abs(_1.m_x);
		int num2 = Math.Abs(_1.m_y);
		if (num == num2)
		{
			return num != 0;
		}
		return false;
	}

	private Grid2D _0024wt(Grid2D _1)
	{
		int num = Math.Abs(_1.m_x);
		int num2 = Math.Abs(_1.m_y);
		if (num >= num2)
		{
			return new Grid2D(_0024Wt(_1.m_x), 0);
		}
		return new Grid2D(0, _0024Wt(_1.m_y));
	}

	private int _0024Wt(int _1)
	{
		if (_1 < 0)
		{
			return -1;
		}
		return 1;
	}

	protected virtual List<SummonGridInfo> _0024JMC()
	{
		BattleGrid[,] array = _0024El()._0024idd();
		Grid2D grid2D = m_owner._0024lFC();
		BattleGrid centerGrid = m_owner._0024SFC();
		ConfigDataFacilitieInfo facInfo = ConfigDataLoader.Instance.GetConfigDataFacilitieInfo(_0024zt());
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
		IBattleCompMap map = ((IBattleCompOwner)_0024El())._0024QCd();
		GridUtility._0024ef(array, grid2D, _0024lMC(), (BattleGrid battleGrid) =>
		{
			if (battleGrid == null)
			{
				return false;
			}
			if (destGridRefs.Contains(battleGrid))
			{
				return false;
			}
			if (!BattleCompActorContainer._0024ejA(BattleDir.BattleDir_Up, battleGrid._0024DH(), facInfo, stateInfo, map, occgrids, BattleActorSourceType.Summon, m_owner))
			{
				return false;
			}
			destGridRefs.Add(battleGrid);
			destGrids.Add(new SummonGridInfo(battleGrid, centerGrid));
			return true;
		});
		return destGrids;
	}

	private void _0024xt(BattleActorFacilitie _1)
	{
		BattleActorChar stashedActor = _0024Xt();
		_1.StashedActor = stashedActor;
	}

	private BattleActorChar _0024Xt()
	{
		BattleActorChar battleActorChar = m_owner;
		for (BattleActorChar battleActorChar2 = battleActorChar._0024aI(); battleActorChar2 != null; battleActorChar2 = battleActorChar._0024aI())
		{
			battleActorChar = battleActorChar2;
		}
		return battleActorChar;
	}

	public virtual bool _0024kMC(List<BattleGrid> _1)
	{
		ConfigDataFacilitieInfo configDataFacilitieInfo = ConfigDataLoader.Instance.GetConfigDataFacilitieInfo(_0024zt());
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
		IBattleCompMap battleCompMap = ((IBattleCompOwner)((IBattleActorCompOwner)m_owner)._0024qsC())._0024QCd();
		Dictionary<PropertiesId, Fix64> _2 = null;
		PropertyUtil._0024Rf(out _2, m_owner, _0024iMC(), m_srcActorChar);
		BattleActorChar battleActorChar = m_owner;
		if (_0024IMC() && m_srcActorChar != null)
		{
			battleActorChar = m_srcActorChar;
		}
		int num = _0024El()._0024Pfd(_1.Count);
		for (int i = 0; i < _1.Count; i++)
		{
			int num2 = i + num;
			if (num2 >= _1.Count)
			{
				num2 -= _1.Count;
			}
			BattleGrid battleGrid = _1.get_Item(num2);
			bool flag = false;
			if (BattleCompActorContainer._0024ejA(BattleDir.BattleDir_Up, battleGrid._0024DH(), configDataFacilitieInfo, configDataFacilitieStateInfo, battleCompMap, list, BattleActorSourceType.Summon, m_owner) && _0024KMC(battleGrid))
			{
				m_owner._0024Oab(m_owner, ProcessType.ProcessType_SummonOnceStart);
				if (_0024El()._0024efd(_0024zt(), 0, 10000, 7, _0024AT(), battleGrid._0024DH().m_x, battleGrid._0024DH().m_y, 0, out var _3, out var _, battleActorChar, _0024HMC(), _2))
				{
					if (_3 is BattleActorFacilitie battleActorFacilitie)
					{
						battleActorFacilitie._0024OBA(battleActorChar, _1: false);
						_0024yt(battleActorFacilitie);
						m_summonedFacilities.Add(battleActorFacilitie);
						m_owner._0024Cab();
						m_owner._0024mab(m_owner, battleActorFacilitie, 0, 0, _0024LMC(battleActorFacilitie));
						m_owner._0024Cab();
						flag = true;
						_0024xt(battleActorFacilitie);
					}
				}
				else
				{
					DebugUtility._0024rdb("bufSummon fac error bufId:{0}", _0024wK());
				}
				m_owner._0024Oab(m_owner, ProcessType.ProcessType_SummonOnceEnd);
				_0024El()._0024Lfd();
			}
			if (flag)
			{
				return true;
			}
		}
		return false;
	}

	protected virtual bool _0024KMC(BattleGrid _1)
	{
		if (_0024jMC() || _1._0024JH() == null)
		{
			return _1._0024oH() == null;
		}
		return false;
	}

	protected void _0024yt(BattleActorFacilitie _1)
	{
		if (!_0024nMC())
		{
			return;
		}
		ActorSkillBase actionInitiatorActiveSkill = _0024El()._0024Udd().ActionInitiatorActiveSkill;
		if (actionInitiatorActiveSkill != null)
		{
			Grid2D? grid2D = actionInitiatorActiveSkill._0024NeA();
			if (grid2D.HasValue)
			{
				_1._0024KFC(_0024Yt(grid2D.Value));
			}
		}
	}

	protected BattleDir _0024Yt(Grid2D _1)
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

	protected int _0024zt()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected virtual int _0024lMC()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	protected int _0024Zt()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	protected int _0024aT()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}

	protected virtual Grid2D? _0024LMC(BattleActorBase _1)
	{
		if (_0024NMC())
		{
			BattleActorChar battleActorChar = _0024bl();
			if (battleActorChar != null)
			{
				return battleActorChar._0024lFC();
			}
		}
		return m_owner._0024lFC();
	}

	protected virtual bool _0024mMC()
	{
		return false;
	}

	protected int _0024AT()
	{
		if (_0024mMC() && m_srcActorChar != null)
		{
			return m_srcActorChar._0024FFC();
		}
		return m_owner._0024FFC();
	}

	protected virtual bool _0024HMC()
	{
		return false;
	}

	protected virtual int _0024iMC()
	{
		return 0;
	}

	protected virtual bool _0024IMC()
	{
		return false;
	}

	protected virtual bool _0024jMC()
	{
		return false;
	}

	protected virtual bool _0024MMC()
	{
		return false;
	}

	protected virtual bool _0024nMC()
	{
		return false;
	}

	protected virtual bool _0024NMC()
	{
		return false;
	}

	protected virtual bool _0024oMC()
	{
		return false;
	}

	protected virtual bool _0024OMC()
	{
		return false;
	}

	protected virtual bool _0024pMC()
	{
		return true;
	}
}
