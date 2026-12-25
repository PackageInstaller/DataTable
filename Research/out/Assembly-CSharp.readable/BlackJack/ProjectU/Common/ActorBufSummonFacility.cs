using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufSummonFacility(int p1, ConfigDataActorBufInfo p2, int p3, int p4) : ActorBufTriggerable(p1, p2, p3, p4)
{
	protected struct SummonGridInfo(BattleGrid p1, BattleGrid p2)
	{
		public readonly BattleGrid DestGrid = p1;

		public readonly BattleGrid CenterGrid = p2;
	}

	protected static readonly List<SummonGridInfo> EmptySummonGridInfos = new List<SummonGridInfo>();

	protected readonly List<BattleActorFacilitie> m_summonedFacilities = new List<BattleActorFacilitie>();

	protected override bool _0024GlC()
	{
		if (_0024bT() == 1)
		{
			m_summonedFacilities.RemoveAll((BattleActorFacilitie p1) => p1._0024iGC() || p1._0024kkC());
			return m_summonedFacilities.Count == 0;
		}
		return true;
	}

	protected void _0024Vt()
	{
		for (int i = 0; i < m_summonedFacilities.Count; i++)
		{
			if (m_summonedFacilities.get_Item(i) != null && (!m_summonedFacilities.get_Item(i)._0024iGC() || !m_summonedFacilities.get_Item(i)._0024kkC()))
			{
				m_summonedFacilities.get_Item(i)._0024KkC();
				m_summonedFacilities.get_Item(i)._0024uAb(m_summonedFacilities.get_Item(i), p3: true);
			}
		}
		m_summonedFacilities.Clear();
	}

	protected override void _0024FlC()
	{
		if (_0024bT() == 2)
		{
			_0024Vt();
		}
		List<SummonGridInfo> list = _0024HNC();
		if (list.Count == 0)
		{
			return;
		}
		Dictionary<PropertiesId, Fix64> p = null;
		PropertyUtil._0024Rf(out p, m_owner, _0024gNC(), m_srcActorChar);
		BattleActorChar battleActorChar = m_owner;
		if (_0024GNC() && m_srcActorChar != null)
		{
			battleActorChar = m_srcActorChar;
		}
		m_owner._0024hAb();
		m_owner._0024tAb(m_owner, ProcessType.ProcessType_SummonGroupStart);
		foreach (SummonGridInfo item in list)
		{
			BattleGrid destGrid = item.DestGrid;
			m_owner._0024tAb(m_owner, ProcessType.ProcessType_SummonOnceStart);
			if (_0024El()._0024ggd(_0024AT(), 0, 10000, 7, _0024cT(), destGrid._0024DH().m_x, destGrid._0024DH().m_y, 0, out var p2, out var _, battleActorChar, _0024FNC(), p))
			{
				BattleActorFacilitie battleActorFacilitie = p2 as BattleActorFacilitie;
				battleActorFacilitie._0024TBA(battleActorChar, _0024NNC());
				_0024Zt(battleActorFacilitie);
				m_summonedFacilities.Add(battleActorFacilitie);
				m_owner._0024hAb();
				Grid2D? grid2D = _0024kNC(battleActorFacilitie);
				Grid2D? grid2D2 = _0024wt(battleActorFacilitie, grid2D, item.CenterGrid);
				m_owner._0024QAb(m_owner, battleActorFacilitie, 0, 0, grid2D, null, grid2D2);
				if (grid2D2.HasValue)
				{
					battleActorFacilitie._0024hcA(grid2D2);
				}
				m_owner._0024hAb();
				if (_0024lNC())
				{
					_0024Yt(battleActorFacilitie);
				}
			}
			else
			{
				DebugUtility._0024WDb("bufSummon fac error bufId:{0}", _0024wK());
			}
			m_owner._0024tAb(m_owner, ProcessType.ProcessType_SummonOnceEnd);
		}
		m_owner._0024tAb(m_owner, ProcessType.ProcessType_SummonGroupEnd);
		m_owner._0024hAb();
		_0024El()._0024Ngd();
		((IBattleActorCompOwner)m_owner)._0024OtC()._0024mfd();
	}

	private Grid2D? _0024wt(BattleActorFacilitie p1, Grid2D? p2, BattleGrid p3)
	{
		if (!_0024nNC())
		{
			return null;
		}
		if (_0024LNC())
		{
			ActorSkillBase actionInitiatorActiveSkill = _0024El()._0024Wed().ActionInitiatorActiveSkill;
			if (actionInitiatorActiveSkill != null)
			{
				Grid2D? grid2D = actionInitiatorActiveSkill._0024seA();
				if (grid2D.HasValue)
				{
					return _0024Xt(grid2D.Value);
				}
			}
		}
		if (!p2.HasValue)
		{
			return null;
		}
		Grid2D grid2D2 = p1._0024GGC();
		Grid2D p4 = p3?._0024DH() ?? grid2D2;
		Grid2D p5 = _0024Wt(p4, p2.Value);
		if (_0024xt(p5) && Grid2D._0024HFb(grid2D2, p2.Value))
		{
			p5 = _0024Wt(grid2D2, p2.Value);
		}
		else if (Grid2D._0024hFb(p4, p2.Value))
		{
			p5 = _0024Wt(m_owner._0024GGC(), p2.Value);
		}
		return _0024Xt(p5);
	}

	private Grid2D _0024Wt(Grid2D p1, Grid2D p2)
	{
		Grid2D result = Grid2D._0024KFb(p2, p1);
		if (_0024MNC())
		{
			result = Grid2D._0024KFb(p1, p2);
		}
		return result;
	}

	private bool _0024xt(Grid2D p1)
	{
		int num = Math.Abs(p1.m_x);
		int num2 = Math.Abs(p1.m_y);
		if (num == num2)
		{
			return num != 0;
		}
		return false;
	}

	private Grid2D _0024Xt(Grid2D p1)
	{
		int num = Math.Abs(p1.m_x);
		int num2 = Math.Abs(p1.m_y);
		if (num >= num2)
		{
			return new Grid2D(_0024yt(p1.m_x), 0);
		}
		return new Grid2D(0, _0024yt(p1.m_y));
	}

	private int _0024yt(int p1)
	{
		if (p1 < 0)
		{
			return -1;
		}
		return 1;
	}

	protected virtual List<SummonGridInfo> _0024HNC()
	{
		BattleGrid[,] p = _0024El()._0024ked();
		Grid2D p2 = m_owner._0024GGC();
		BattleGrid centerGrid = m_owner._0024oGC();
		ConfigDataFacilitieInfo facInfo = ConfigDataLoader.Instance.GetConfigDataFacilitieInfo(_0024AT());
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
		IBattleCompMap map = ((IBattleCompOwner)_0024El())._0024SDd();
		GridUtility._0024ef(p, p2, _0024JNC(), (BattleGrid battleGrid) =>
		{
			if (battleGrid == null)
			{
				return false;
			}
			if (destGridRefs.Contains(battleGrid))
			{
				return false;
			}
			if (!BattleCompActorContainer._0024ujA(BattleDir.BattleDir_Up, battleGrid._0024DH(), facInfo, stateInfo, map, occgrids, BattleActorSourceType.Summon, m_owner))
			{
				return false;
			}
			destGridRefs.Add(battleGrid);
			destGrids.Add(new SummonGridInfo(battleGrid, centerGrid));
			return true;
		});
		return destGrids;
	}

	private void _0024Yt(BattleActorFacilitie p1)
	{
		BattleActorChar stashedActor = _0024zt();
		p1.StashedActor = stashedActor;
	}

	private BattleActorChar _0024zt()
	{
		BattleActorChar battleActorChar = m_owner;
		for (BattleActorChar battleActorChar2 = battleActorChar._0024aI(); battleActorChar2 != null; battleActorChar2 = battleActorChar._0024aI())
		{
			battleActorChar = battleActorChar2;
		}
		return battleActorChar;
	}

	public virtual bool _0024iNC(List<BattleGrid> p1)
	{
		ConfigDataFacilitieInfo configDataFacilitieInfo = ConfigDataLoader.Instance.GetConfigDataFacilitieInfo(_0024AT());
		if (configDataFacilitieInfo == null || configDataFacilitieInfo.States.Count == 0)
		{
			return false;
		}
		ConfigDataFacilitieStateInfo configDataFacilitieStateInfo = ConfigDataLoader.Instance.GetConfigDataFacilitieStateInfo(configDataFacilitieInfo.States.get_Item(0));
		if (configDataFacilitieStateInfo == null)
		{
			return false;
		}
		List<BattleGrid> p2 = new List<BattleGrid>();
		IBattleCompMap p3 = ((IBattleCompOwner)((IBattleActorCompOwner)m_owner)._0024OtC())._0024SDd();
		Dictionary<PropertiesId, Fix64> p4 = null;
		PropertyUtil._0024Rf(out p4, m_owner, _0024gNC(), m_srcActorChar);
		BattleActorChar battleActorChar = m_owner;
		if (_0024GNC() && m_srcActorChar != null)
		{
			battleActorChar = m_srcActorChar;
		}
		int num = _0024El()._0024Rgd(p1.Count);
		for (int i = 0; i < p1.Count; i++)
		{
			int num2 = i + num;
			if (num2 >= p1.Count)
			{
				num2 -= p1.Count;
			}
			BattleGrid battleGrid = p1.get_Item(num2);
			bool flag = false;
			if (BattleCompActorContainer._0024ujA(BattleDir.BattleDir_Up, battleGrid._0024DH(), configDataFacilitieInfo, configDataFacilitieStateInfo, p3, p2, BattleActorSourceType.Summon, m_owner) && _0024INC(battleGrid))
			{
				m_owner._0024tAb(m_owner, ProcessType.ProcessType_SummonOnceStart);
				if (_0024El()._0024ggd(_0024AT(), 0, 10000, 7, _0024cT(), battleGrid._0024DH().m_x, battleGrid._0024DH().m_y, 0, out var p5, out var _, battleActorChar, _0024FNC(), p4))
				{
					if (p5 is BattleActorFacilitie battleActorFacilitie)
					{
						battleActorFacilitie._0024TBA(battleActorChar, p2: false);
						_0024Zt(battleActorFacilitie);
						m_summonedFacilities.Add(battleActorFacilitie);
						m_owner._0024hAb();
						int num3 = _0024jNC();
						if (num3 > 0)
						{
							m_owner._0024gbb(m_owner._0024wgC(), battleActorFacilitie._0024wgC(), num3);
							m_owner._0024hAb();
						}
						m_owner._0024QAb(m_owner, battleActorFacilitie, 0, 0, _0024kNC(battleActorFacilitie));
						m_owner._0024hAb();
						flag = true;
						_0024Yt(battleActorFacilitie);
					}
				}
				else
				{
					DebugUtility._0024WDb("bufSummon fac error bufId:{0}", _0024wK());
				}
				m_owner._0024tAb(m_owner, ProcessType.ProcessType_SummonOnceEnd);
				_0024El()._0024Ngd();
			}
			if (flag)
			{
				return true;
			}
		}
		return false;
	}

	protected virtual bool _0024INC(BattleGrid p1)
	{
		if (_0024hNC() || p1._0024JH() == null)
		{
			return p1._0024oH() == null;
		}
		return false;
	}

	protected void _0024Zt(BattleActorFacilitie p1)
	{
		if (!_0024LNC())
		{
			return;
		}
		ActorSkillBase actionInitiatorActiveSkill = _0024El()._0024Wed().ActionInitiatorActiveSkill;
		if (actionInitiatorActiveSkill != null)
		{
			Grid2D? grid2D = actionInitiatorActiveSkill._0024seA();
			if (grid2D.HasValue)
			{
				p1._0024gGC(_0024aT(grid2D.Value));
			}
		}
	}

	protected BattleDir _0024aT(Grid2D p1)
	{
		if (p1.X == 0 && p1.Y > 0)
		{
			return BattleDir.BattleDir_Right;
		}
		if (p1.X == 0 && p1.Y < 0)
		{
			return BattleDir.BattleDir_Left;
		}
		if (p1.X > 0 && p1.Y == 0)
		{
			return BattleDir.BattleDir_Up;
		}
		if (p1.X < 0 && p1.Y == 0)
		{
			return BattleDir.BattleDir_Down;
		}
		return BattleDir.BattleDir_Up;
	}

	protected virtual int _0024jNC()
	{
		return 0;
	}

	protected int _0024AT()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected virtual int _0024JNC()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	protected int _0024bT()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	protected int _0024BT()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}

	protected virtual Grid2D? _0024kNC(BattleActorBase p1)
	{
		if (_0024mNC())
		{
			BattleActorChar battleActorChar = _0024bl();
			if (battleActorChar != null)
			{
				return battleActorChar._0024GGC();
			}
		}
		return m_owner._0024GGC();
	}

	protected virtual bool _0024KNC()
	{
		return false;
	}

	protected int _0024cT()
	{
		if (_0024KNC() && m_srcActorChar != null)
		{
			return m_srcActorChar._0024bGC();
		}
		return m_owner._0024bGC();
	}

	protected virtual bool _0024FNC()
	{
		return false;
	}

	protected virtual int _0024gNC()
	{
		return 0;
	}

	protected virtual bool _0024GNC()
	{
		return false;
	}

	protected virtual bool _0024hNC()
	{
		return false;
	}

	protected virtual bool _0024lNC()
	{
		return false;
	}

	protected virtual bool _0024LNC()
	{
		return false;
	}

	protected virtual bool _0024mNC()
	{
		return false;
	}

	protected virtual bool _0024MNC()
	{
		return false;
	}

	protected virtual bool _0024nNC()
	{
		return false;
	}

	protected virtual bool _0024NNC()
	{
		return true;
	}
}
