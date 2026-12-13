using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.PathFinding;
using BlackJack.UtilityTools;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class BattleActorCompMoveable(IBattleActorCompOwner _1) : BattleActorCompBase(_1), IBattleActorCompMoveable, IBattleActorComp, ICommonActorComp, IBattleActorMoveable
{
	private struct CurActionFullMoveDistanceInfo
	{
		public int m_curActionFullMoveDistance;

		public int m_curActionActiveMoveDistance;

		public Grid2D m_oriGrid;

		public Grid2D m_beforeSkillGrid;

		public Grid2D m_lastCalcGrid;

		public bool m_clearDistance;

		public void _0024oW()
		{
			m_curActionFullMoveDistance = 0;
			m_curActionActiveMoveDistance = 0;
			m_oriGrid = Grid2D.Null;
			m_beforeSkillGrid = Grid2D.Null;
			m_lastCalcGrid = Grid2D.Null;
			m_clearDistance = false;
		}
	}

	private List<BattleGridInfo4Move> _0024cl = new List<BattleGridInfo4Move>();

	private List<BattleGridInfo4Move> _0024Cl = new List<BattleGridInfo4Move>();

	private HashSet<BattleGrid> _0024dl = new HashSet<BattleGrid>();

	protected IBattleActorCompPropertiesCalc m_compPropertiesCalc;

	protected IBattleActorCompCharCtx m_compCharCtx;

	protected IBattleActorCompPathFind m_compPathFind;

	protected IBattleActorCompGridCtx m_compGridCtx;

	protected IBattleActorCompBufContainer m_compBufContainer;

	protected new IBattleCompMap m_compMap;

	protected IBattleActorCompAction m_compAction;

	protected ICommonActorCompBasic m_compBasic;

	protected int m_movementPointCurr;

	protected int m_movementPointCost;

	protected int? m_movementPointCurrOfExtraMoveOrExtraAction;

	protected bool m_isMovementPointCurrOfExtraMoveOrExtraActionFromMax;

	private const int _0024Dl = 2000000;

	private int _0024el;

	protected int? m_cacheMovementPoint;

	private CurActionFullMoveDistanceInfo _0024El;

	protected BattleGrid m_targetGrid;

	private static readonly List<BufFuncType> _0024fl = new List<BufFuncType>
	{
		BufFuncType.BufFuncType_MovementLimit,
		BufFuncType.BufFuncType_MovementLimitToSpecialActor,
		BufFuncType.BufFuncType_MovementLimitBySpecialActor
	};

	private static readonly List<int> _0024Fl = new List<int> { 100108600, 100250600, 100140200, 100104700, 100106000, 100115300, 100115100 };

	protected IBattleActorCharCompOwner OwnerChar => (IBattleActorCharCompOwner)m_owner;

	public override bool _0024GIC()
	{
		if (!base._0024GIC())
		{
			return false;
		}
		return true;
	}

	public override bool _0024hIC()
	{
		if (!base._0024hIC())
		{
			return false;
		}
		m_compPropertiesCalc = OwnerChar._0024UNC();
		m_compCharCtx = OwnerChar._0024oNC();
		m_compPathFind = OwnerChar._0024VNC();
		m_compGridCtx = OwnerChar._0024vNC();
		m_compBufContainer = m_owner._0024WNC();
		m_compMap = ((IBattleCompOwner)((IBattleActorCharCompOwner)m_owner)._0024tNC())._0024OyC();
		m_compAction = OwnerChar._0024RNC();
		_0024el = ((IBattleCompOwner)m_owner._0024tNC())._0024nyC()._0024hzc().ID;
		m_compBasic = OwnerChar._0024Qcd();
		_0024fEC(null, "PostInit");
		_0024El._0024oW();
		return true;
	}

	public bool _0024CEC(BattleGrid _1)
	{
		foreach (ActorBufBase item in m_compBufContainer._0024YBC(_0024fl))
		{
			if (item is IActorBufMovementLimit actorBufMovementLimit && !actorBufMovementLimit._0024cHC(_1))
			{
				return false;
			}
		}
		if (((BattleActorChar)m_owner)._0024KfC() && !m_compMap._0024OZc().Contains(_1))
		{
			return false;
		}
		return true;
	}

	public int _0024dEC()
	{
		if (m_compCharCtx._0024dKC())
		{
			return 0;
		}
		if (m_movementPointCurrOfExtraMoveOrExtraAction.HasValue)
		{
			return m_movementPointCurrOfExtraMoveOrExtraAction.Value;
		}
		return m_movementPointCurr;
	}

	public int _0024DEC()
	{
		if (m_compCharCtx._0024dKC())
		{
			return 0;
		}
		return m_movementPointCurr;
	}

	public int _0024eEC()
	{
		if (m_compCharCtx._0024dKC())
		{
			return 0;
		}
		if (m_movementPointCurrOfExtraMoveOrExtraAction.HasValue)
		{
			return m_movementPointCurrOfExtraMoveOrExtraAction.Value;
		}
		if (m_cacheMovementPoint.HasValue)
		{
			return m_cacheMovementPoint.Value;
		}
		return _0024hlC();
	}

	public int _0024Tw()
	{
		if (m_compCharCtx._0024dKC())
		{
			return 0;
		}
		return _0024eW();
	}

	public List<BattleGridInfo4Move> _0024EEC()
	{
		return _0024XKC(null);
	}

	private List<BattleGridInfo4Move> _0024uw()
	{
		return _0024yKC();
	}

	public List<BattleGridInfo4Move> _0024XKC(Grid2D? _1)
	{
		return _0024Uw(_1, _0024dEC());
	}

	public List<BattleGridInfo4Move> _0024yKC()
	{
		return _0024Uw(null, _0024eEC());
	}

	private List<BattleGridInfo4Move> _0024Uw(Grid2D? _1, int _1, bool _1 = false)
	{
		Grid2D grid2D;
		if (_1.HasValue)
		{
			grid2D = _1.Value;
		}
		else
		{
			grid2D = ((m_compGridCtx._0024xbC() == null) ? m_compGridCtx._0024WbC()._0024dH() : m_compGridCtx._0024xbC()._0024dH());
		}
		_0024vw(grid2D, _1, _1, ref _0024cl);
		return _0024cl;
	}

	private void _0024vw(Grid2D _1, int _1, bool _1, ref List<BattleGridInfo4Move> _1)
	{
		_1.Clear();
		BattleGrid battleGrid = m_env._0024rad(_1);
		if (battleGrid == null)
		{
			return;
		}
		if (!_1 && _0024EW())
		{
			BattleGridInfo4Move item = new BattleGridInfo4Move
			{
				m_battleGrid = battleGrid,
				m_stayable = true
			};
			_1.Add(item);
			return;
		}
		List<BattleGrid> list = m_compPathFind._0024IKC(battleGrid, _1, (DJNode dJNode, DJLink dJLink) =>
		{
			BattleGrid to = ((BattleGrid.GridLink)dJLink).m_to;
			int num = 0;
			BattleActorChar battleActorChar = (BattleActorChar)m_owner;
			if (to._0024SH() != null && to._0024SH() != (BattleActorBase)m_owner)
			{
				if (!BattleTeamTypeRelationship._0024gyA(m_compBasicCtx._0024kbC(), to._0024SH()._0024kbC()))
				{
					if (!battleActorChar._0024JI())
					{
						return 2000000;
					}
					num = ((!battleActorChar._0024Ri()) ? 5 : (-3));
				}
				else
				{
					num = 2;
				}
			}
			if (!battleActorChar._0024CEC(to))
			{
				return 2000000;
			}
			if (_0024HEC(to) == int.MaxValue)
			{
				return 2000000;
			}
			if (_0024MW(to._0024TH()))
			{
				return 0;
			}
			int num2 = _0024mW(to._0024TH());
			if (num2 > 0 && battleActorChar._0024si())
			{
				num2 = 0;
			}
			int num3 = _0024HEC(to) + num + num2;
			return (num3 > 0) ? num3 : 0;
		});
		if (_0024ww())
		{
			foreach (KeyValuePair<BattleGrid, int> item3 in _0024Yw(_1, list, _1))
			{
				list.Add(item3.Key);
			}
		}
		foreach (BattleGrid item4 in list)
		{
			BattleGridInfo4Move item2 = new BattleGridInfo4Move
			{
				m_battleGrid = item4
			};
			if (item4._0024fH((BattleActorChar)m_owner))
			{
				item2.m_stayable = true;
			}
			_1.Add(item2);
		}
	}

	private bool _0024Vw()
	{
		return m_movementPointCurrOfExtraMoveOrExtraAction.HasValue;
	}

	private bool _0024ww()
	{
		if (m_movementPointCurrOfExtraMoveOrExtraAction.HasValue)
		{
			if (m_isMovementPointCurrOfExtraMoveOrExtraActionFromMax && m_movementPointCurrOfExtraMoveOrExtraAction.Value > 0)
			{
				return m_compBasic._0024ibC() == CareerType.CareerType_Rider;
			}
			return false;
		}
		return true;
	}

	private int _0024Ww()
	{
		int num = 0;
		foreach (ActorBufBase item in m_compBufContainer._0024WBC<ActorBufBase>(BufFuncType.BufFuncType_MoveableExtraGrid))
		{
			if (item._0024CgC() && item is ActorBufMoveableExtraGrid actorBufMoveableExtraGrid)
			{
				num += actorBufMoveableExtraGrid._0024GP();
			}
		}
		return num;
	}

	private bool _0024xw(BattleGrid _1, BattleGrid _1, List<BattleGrid> _1, out List<BattleGrid> _1, out int _1)
	{
		_1 = new List<BattleGrid>();
		_1 = 0;
		if (_1 == null || _1 == null)
		{
			return false;
		}
		Grid2D grid2D = _1._0024dH();
		Grid2D grid2D2 = _1._0024dH();
		if (Grid2D._0024ZEb(grid2D, grid2D2) || (grid2D.X != grid2D2.X && grid2D.Y != grid2D2.Y))
		{
			return false;
		}
		int num = Math.Sign(grid2D2.X - grid2D.X);
		int num2 = Math.Sign(grid2D2.Y - grid2D.Y);
		int num3 = Grid2D._0024YEb(grid2D, grid2D2);
		BattleGrid battleGrid = _1;
		_1.Add(_1);
		for (int i = 0; i < num3; i++)
		{
			Grid2D grid2D3 = battleGrid._0024dH();
			Grid2D grid2D4 = new Grid2D(grid2D3.X + num, grid2D3.Y + num2);
			BattleGrid battleGrid2 = m_env._0024rad(grid2D4);
			if (battleGrid2 == null || battleGrid.m_links == null)
			{
				_1.Clear();
				_1 = 0;
				return false;
			}
			BattleGrid.GridLink gridLink = null;
			foreach (DJLink link in battleGrid.m_links)
			{
				if (link is BattleGrid.GridLink gridLink2 && gridLink2.m_to == battleGrid2)
				{
					gridLink = gridLink2;
					break;
				}
			}
			if (gridLink == null)
			{
				_1.Clear();
				_1 = 0;
				return false;
			}
			if (_1 != null && _1.Count > 0 && !_1.Contains(battleGrid2))
			{
				_1.Clear();
				_1 = 0;
				return false;
			}
			int num4 = _0024HW(battleGrid, gridLink);
			if (num4 >= 2000000)
			{
				_1.Clear();
				_1 = 0;
				return false;
			}
			_1 += num4;
			battleGrid = battleGrid2;
			_1.Add(battleGrid2);
		}
		return battleGrid == _1;
	}

	private bool _0024Xw(BattleGrid _1, BattleGrid _1, int _1, List<BattleGrid> _1, out List<BattleGrid> _1, out int _1)
	{
		_1 = new List<BattleGrid>();
		_1 = 0;
		if (!_0024ww())
		{
			return false;
		}
		int num = _0024Ww();
		if (num <= 0 || !_0024xw(_1, _1, _1, out _1, out _1))
		{
			return false;
		}
		long num2 = (long)_1 + (long)num;
		if (_1 > _1)
		{
			return _1 <= num2;
		}
		return false;
	}

	private List<BattleGrid> _0024yw(BattleGrid _1, BattleGrid _1, int _1, Func<DJNode, DJLink, int> _1, List<BattleGrid> _1, out int _1)
	{
		Func<DJNode, DJLink, int> func = _1;
		if (_1 != null && _1.Count > 0)
		{
			func = (DJNode dJNode, DJLink dJLink) =>
			{
				BattleGrid to = ((BattleGrid.GridLink)dJLink).m_to;
				return (!_1.Contains(to) || !dJNode.m_links.Contains(dJLink)) ? int.MaxValue : _1(dJNode, dJLink);
			};
		}
		List<BattleGrid> list = m_compPathFind._0024kKC(_1, _1, func, out _1);
		if (list.Count > 0 && _1 <= _1)
		{
			return list;
		}
		if (_0024Xw(_1, _1, _1, _1, out var _2, out var _3))
		{
			_1 = _3;
			return _2;
		}
		return list;
	}

	private IEnumerable<KeyValuePair<BattleGrid, int>> _0024Yw(Grid2D _1, IEnumerable<BattleGrid> _1, int _1)
	{
		List<KeyValuePair<BattleGrid, int>> list = new List<KeyValuePair<BattleGrid, int>>();
		int num = _0024Ww();
		if (num <= 0)
		{
			return list;
		}
		BattleGrid battleGrid = m_env._0024rad(_1);
		if (battleGrid == null)
		{
			return list;
		}
		int num2 = _1 + num;
		foreach (BattleGrid item in ActorBufHelper._0024tp((BattleActorChar)m_owner, _1, _1, num))
		{
			if (_0024xw(battleGrid, item, null, out var _, out var _3) && _3 <= num2)
			{
				list.Add(new KeyValuePair<BattleGrid, int>(item, _3));
			}
		}
		if (_0024zw())
		{
			return _0024aW(list);
		}
		return list;
	}

	private bool _0024zw()
	{
		if (m_compBufContainer._0024yBC(_0024fl).Count > 0)
		{
			return true;
		}
		return ((BattleActorChar)m_owner)._0024KfC();
	}

	private IEnumerable<BattleGrid> _0024Zw(IEnumerable<BattleGrid> _1)
	{
		foreach (BattleGrid item in _1)
		{
			if (_0024CEC(item))
			{
				yield return item;
			}
		}
	}

	private IEnumerable<KeyValuePair<BattleGrid, int>> _0024aW(List<KeyValuePair<BattleGrid, int>> _1)
	{
		foreach (KeyValuePair<BattleGrid, int> item in _1)
		{
			if (_0024CEC(item.Key))
			{
				yield return item;
			}
		}
	}

	private IEnumerable<BattleGridInfo4Move> _0024AW()
	{
		_0024vw(m_compBasicCtx._0024pbC(), _0024dEC(), _1: false, ref _0024Cl);
		return _0024Cl;
	}

	public void _0024bW()
	{
		_0024Cl.Clear();
	}

	public IEnumerable<BattleGrid> _0024YKC(Grid2D? _1 = null)
	{
		_1 = _1 ?? new Grid2D?(m_compBasicCtx._0024pbC());
		BattleGrid battleGrid = m_env._0024rad(_1.Value);
		if (battleGrid == null)
		{
			return null;
		}
		List<BattleGrid> list = new List<BattleGrid>();
		if (_0024EW())
		{
			list.Add(battleGrid);
			return list;
		}
		foreach (BattleGrid item in m_compPathFind._0024IKC(battleGrid, _0024dEC(), (DJNode dJNode, DJLink dJLink) =>
		{
			BattleGrid to = ((BattleGrid.GridLink)dJLink).m_to;
			int num = 0;
			BattleActorChar battleActorChar = (BattleActorChar)m_owner;
			if (to._0024SH() != null && to._0024SH() != (BattleActorBase)m_owner)
			{
				if (!BattleTeamTypeRelationship._0024gyA(m_compBasicCtx._0024kbC(), to._0024SH()._0024kbC()))
				{
					if (!battleActorChar._0024JI())
					{
						return 2000000;
					}
					num = ((!battleActorChar._0024Ri()) ? 5 : (-3));
				}
				else
				{
					num = 2;
				}
			}
			if (!battleActorChar._0024CEC(to))
			{
				return 2000000;
			}
			if (_0024HEC(to) == int.MaxValue)
			{
				return 2000000;
			}
			if (_0024MW(to._0024TH()))
			{
				return 0;
			}
			int num2 = _0024mW(to._0024TH());
			if (num2 > 0 && battleActorChar._0024si())
			{
				num2 = 0;
			}
			int num3 = _0024HEC(to) + num + num2;
			return (num3 > 0) ? num3 : 0;
		}))
		{
			if (item._0024fH((BattleActorChar)m_owner))
			{
				list.Add(item);
			}
		}
		return list;
	}

	public IEnumerable<BattleGrid> _0024zKC(Grid2D? _1 = null)
	{
		_1 = _1 ?? new Grid2D?(m_compGridCtx._0024WbC()._0024dH());
		BattleGrid battleGrid = m_env._0024rad(_1.Value);
		if (battleGrid == null)
		{
			return null;
		}
		int num = 0;
		List<BattleGrid> list = null;
		if (m_compMap._0024NZc() == BattleFogVisualFieldRuleType.ByMaxMovepoint)
		{
			num = ((_0024dEC() > _0024eEC()) ? _0024dEC() : _0024eEC());
			num = ((num < 3000) ? 3000 : num);
		}
		else if (m_compMap._0024NZc() == BattleFogVisualFieldRuleType.FixByCareerType)
		{
			num = ((m_compBasic._0024ibC() == CareerType.CareerType_Assassin) ? 5000 : 3000);
		}
		else if (m_compMap._0024NZc() == BattleFogVisualFieldRuleType.ModifyByBuf)
		{
			num = 1000 + _0024fW();
			list = m_compBufContainer._0024SLC();
		}
		List<BattleGrid> list2 = m_compPathFind._0024IKC(battleGrid, num, (DJNode dJNode, DJLink dJLink) =>
		{
			_ = ((BattleGrid.GridLink)dJLink).m_to;
			int num2 = 0;
			_ = (BattleActorChar)m_owner;
			return 990 + num2;
		});
		if (list2.Count != 0)
		{
			if (list == null || list.Count == 0)
			{
				return list2;
			}
			{
				foreach (BattleGrid item in list)
				{
					if (!list2.Contains(item))
					{
						list2.Add(item);
					}
				}
				return list2;
			}
		}
		return EnumerableEmptyRefs.EmptyGridLst;
	}

	public IEnumerable<KeyValuePair<BattleGrid, int>> _0024ZKC(Grid2D? _1 = null)
	{
		_1 = _1 ?? new Grid2D?(m_compBasicCtx._0024pbC());
		BattleGrid battleGrid = m_env._0024rad(_1.Value);
		if (battleGrid == null)
		{
			return null;
		}
		if (_0024EW())
		{
			return new List<KeyValuePair<BattleGrid, int>>
			{
				new KeyValuePair<BattleGrid, int>(battleGrid, 0)
			};
		}
		List<KeyValuePair<BattleGrid, int>> list = m_compPathFind._0024jKC(battleGrid, _0024dEC(), (DJNode dJNode, DJLink dJLink) =>
		{
			BattleGrid to = ((BattleGrid.GridLink)dJLink).m_to;
			int num = 0;
			BattleActorChar battleActorChar = (BattleActorChar)m_owner;
			if (to._0024SH() != null && to._0024SH() != (BattleActorBase)m_owner)
			{
				if (!BattleTeamTypeRelationship._0024gyA(m_compBasicCtx._0024kbC(), to._0024SH()._0024kbC()))
				{
					if (!battleActorChar._0024JI())
					{
						return 2000000;
					}
					num = ((!battleActorChar._0024Ri()) ? 5 : (-3));
				}
				else
				{
					num = 2;
				}
			}
			if (!battleActorChar._0024CEC(to))
			{
				return 2000000;
			}
			if (_0024HEC(to) == int.MaxValue)
			{
				return 2000000;
			}
			if (_0024MW(to._0024TH()))
			{
				return 0;
			}
			int num2 = _0024mW(to._0024TH());
			if (num2 > 0 && battleActorChar._0024si())
			{
				num2 = 0;
			}
			int num3 = _0024HEC(to) + num + num2;
			return (num3 > 0) ? num3 : 0;
		});
		if (_0024ww())
		{
			IEnumerable<KeyValuePair<BattleGrid, int>> collection = _0024Yw(_1.Value, list.Select((KeyValuePair<BattleGrid, int> keyValuePair) => keyValuePair.Key), _0024dEC());
			list.AddRange(collection);
		}
		list.RemoveAll((KeyValuePair<BattleGrid, int> keyValuePair) => !keyValuePair.Key._0024fH((BattleActorChar)m_owner));
		return list;
	}

	public IEnumerable<KeyValuePair<BattleGrid, int>> _0024alC(Grid2D? _1 = null)
	{
		_1 = _1 ?? new Grid2D?(m_compBasicCtx._0024pbC());
		BattleGrid battleGrid = m_env._0024rad(_1.Value);
		if (battleGrid == null)
		{
			return null;
		}
		if (_0024EW())
		{
			return new List<KeyValuePair<BattleGrid, int>>
			{
				new KeyValuePair<BattleGrid, int>(battleGrid, 0)
			};
		}
		List<KeyValuePair<BattleGrid, int>> list = m_compPathFind._0024JKC(battleGrid, (DJNode dJNode, DJLink dJLink) =>
		{
			BattleGrid to = ((BattleGrid.GridLink)dJLink).m_to;
			int num = 0;
			BattleActorChar battleActorChar = (BattleActorChar)m_owner;
			if (to._0024SH() != null && to._0024SH() != (BattleActorBase)m_owner)
			{
				if (!BattleTeamTypeRelationship._0024gyA(m_compBasicCtx._0024kbC(), to._0024SH()._0024kbC()))
				{
					if (!battleActorChar._0024JI())
					{
						return 2000000;
					}
					num = ((!battleActorChar._0024Ri()) ? 5 : (-3));
				}
				else
				{
					num = 2;
				}
			}
			if (!battleActorChar._0024CEC(to))
			{
				return 2000000;
			}
			if (_0024HEC(to) == int.MaxValue)
			{
				return 2000000;
			}
			if (_0024MW(to._0024TH()))
			{
				return 0;
			}
			int num2 = _0024mW(to._0024TH());
			if (num2 > 0 && battleActorChar._0024si())
			{
				num2 = 0;
			}
			int num3 = _0024HEC(to) + num + num2;
			return (num3 > 0) ? num3 : 0;
		});
		list.RemoveAll((KeyValuePair<BattleGrid, int> keyValuePair) => !keyValuePair.Key._0024fH((BattleActorChar)m_owner));
		return list;
	}

	public IEnumerable<BattleGrid> _0024BW(Grid2D? _1 = null)
	{
		return null;
	}

	public IEnumerable<BattleGrid> _0024AlC(Grid2D _1, Grid2D _1)
	{
		int _2;
		return _0024blC(_1, _1, out _2);
	}

	public IEnumerable<BattleGrid> _0024blC(Grid2D _1, Grid2D _1, out int _1)
	{
		BattleGrid battleGrid = m_env._0024rad(_1);
		BattleGrid battleGrid2 = m_env._0024rad(_1);
		if (battleGrid == null || battleGrid2 == null)
		{
			_1 = 0;
			return EnumerableEmptyRefs.EmptyGridLst;
		}
		m_targetGrid = battleGrid2;
		List<BattleGrid> result = _0024yw(battleGrid, battleGrid2, _0024eEC(), (DJNode dJNode, DJLink dJLink) =>
		{
			BattleGrid to = ((BattleGrid.GridLink)dJLink).m_to;
			int num = 0;
			BattleActorChar battleActorChar = (BattleActorChar)m_owner;
			if (to._0024SH() != null && to._0024SH() != (BattleActorBase)m_owner)
			{
				if (!BattleTeamTypeRelationship._0024gyA(m_compBasicCtx._0024kbC(), to._0024SH()._0024kbC()))
				{
					if (!battleActorChar._0024JI())
					{
						return 2000000;
					}
					num = ((!battleActorChar._0024Ri()) ? 5 : (-3));
				}
				else
				{
					num = 2;
				}
			}
			if (!battleActorChar._0024CEC(to))
			{
				return 2000000;
			}
			if (_0024HEC(to) == int.MaxValue)
			{
				return 2000000;
			}
			if (_0024MW(to._0024TH()))
			{
				return 0;
			}
			int num2 = _0024mW(to._0024TH());
			if (num2 > 0 && battleActorChar._0024si())
			{
				num2 = 0;
			}
			int num3 = _0024HEC(to) + num + num2;
			return (num3 > 0) ? num3 : 0;
		}, null, out _1);
		m_targetGrid = null;
		return result;
	}

	public List<BattleGrid> _0024BlC(Grid2D _1, Grid2D _1, out int _1)
	{
		int num = m_env._0024YYC();
		ConfigDataBattleSceneAiFindPathVersionInfo configDataBattleSceneAiFindPathVersionInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneAiFindPathVersionInfo(num);
		if (configDataBattleSceneAiFindPathVersionInfo == null || configDataBattleSceneAiFindPathVersionInfo.AiFindPathVersion == 0)
		{
			return _0024cW(_1, _1, out _1, (List<BattleGrid> list, Grid2D grid2D) =>
			{
				bool result = false;
				List<BattleGridInfo4Move> source = _0024EEC();
				foreach (BattleGrid grid in list)
				{
					if (Grid2D._0024afb(grid._0024dH(), grid2D))
					{
						if (grid._0024fH(m_owner as BattleActorChar) && source.Any((BattleGridInfo4Move battleGridInfo4Move) => battleGridInfo4Move.m_stayable && battleGridInfo4Move.m_battleGrid == grid))
						{
							result = true;
						}
						else
						{
							_0024dl.Add(grid);
						}
					}
				}
				return result;
			});
		}
		return _0024cW(_1, _1, out _1, (List<BattleGrid> list, Grid2D grid2D) =>
		{
			bool result = false;
			List<BattleGridInfo4Move> source = _0024EEC();
			foreach (BattleGrid grid in list)
			{
				if (Grid2D._0024afb(grid._0024dH(), grid2D))
				{
					if (grid._0024FH(m_compCharCtx._0024AKC()) && source.Any((BattleGridInfo4Move battleGridInfo4Move) => battleGridInfo4Move.m_battleGrid == grid))
					{
						result = true;
					}
					else
					{
						_0024dl.Add(grid);
					}
				}
			}
			return result;
		});
	}

	private List<BattleGrid> _0024cW(Grid2D _1, Grid2D _1, out int _1, Func<List<BattleGrid>, Grid2D, bool> _1)
	{
		_0024dl.Clear();
		BattleGrid battleGrid = m_env._0024rad(_1);
		BattleGrid battleGrid2 = (m_targetGrid = m_env._0024rad(_1));
		if (_0024EW())
		{
			_1 = 0;
			return new List<BattleGrid> { battleGrid };
		}
		List<BattleGrid> list = _0024yw(battleGrid, battleGrid2, _0024dEC(), (DJNode dJNode, DJLink dJLink) =>
		{
			BattleGrid to = ((BattleGrid.GridLink)dJLink).m_to;
			int num = 0;
			BattleActorChar battleActorChar = (BattleActorChar)m_owner;
			if (to._0024SH() != null && to._0024SH() != (BattleActorBase)m_owner)
			{
				if (!BattleTeamTypeRelationship._0024gyA(m_compBasicCtx._0024kbC(), to._0024SH()._0024kbC()))
				{
					if (!battleActorChar._0024JI())
					{
						return 2000000;
					}
					num = ((!battleActorChar._0024Ri()) ? 5 : (-3));
				}
				else
				{
					num = 2;
				}
			}
			if (!battleActorChar._0024CEC(to))
			{
				return 2000000;
			}
			if (_0024HEC(to) == int.MaxValue)
			{
				return 2000000;
			}
			if (_0024MW(to._0024TH()))
			{
				return 0;
			}
			int num2 = _0024mW(to._0024TH());
			if (num2 > 0 && battleActorChar._0024si())
			{
				num2 = 0;
			}
			int num3 = _0024HEC(to) + num + num2;
			return (num3 > 0) ? num3 : 0;
		}, null, out _1);
		if (!_1(list, _1))
		{
			list = m_compPathFind._0024kKC(battleGrid, battleGrid2, (DJNode dJNode, DJLink dJLink) =>
			{
				BattleGrid to = ((BattleGrid.GridLink)dJLink).m_to;
				if (_0024dl.Contains(to))
				{
					return 2000000;
				}
				int num = 0;
				BattleActorChar battleActorChar = (BattleActorChar)m_owner;
				if (to._0024SH() != null && to._0024SH() != (BattleActorBase)m_owner)
				{
					if (!BattleTeamTypeRelationship._0024gyA(m_compBasicCtx._0024kbC(), to._0024SH()._0024kbC()) && to != m_targetGrid)
					{
						if (!battleActorChar._0024JI())
						{
							return 2000000;
						}
						num = ((!battleActorChar._0024Ri()) ? 5 : (-3));
					}
					if (BattleTeamTypeRelationship._0024gyA(m_compBasicCtx._0024kbC(), to._0024SH()._0024kbC()))
					{
						num = 2;
					}
				}
				if (!battleActorChar._0024CEC(to))
				{
					return 2000000;
				}
				if (_0024GW(to) == int.MaxValue)
				{
					return 2000000;
				}
				if (_0024MW(to._0024TH()))
				{
					return 0;
				}
				int num2 = _0024mW(to._0024TH());
				if (num2 > 0 && battleActorChar._0024si())
				{
					num2 = 0;
				}
				int num3 = _0024GW(to) + num + num2;
				return (num3 > 0) ? num3 : 0;
			}, out _1);
		}
		m_targetGrid = null;
		return list;
	}

	private bool _0024CW(List<BattleGrid> _1, Grid2D _1)
	{
		bool result = false;
		List<BattleGridInfo4Move> source = _0024EEC();
		foreach (BattleGrid grid in _1)
		{
			if (Grid2D._0024afb(grid._0024dH(), _1))
			{
				if (grid._0024fH(m_owner as BattleActorChar) && source.Any((BattleGridInfo4Move battleGridInfo4Move) => battleGridInfo4Move.m_stayable && battleGridInfo4Move.m_battleGrid == grid))
				{
					result = true;
				}
				else
				{
					_0024dl.Add(grid);
				}
			}
		}
		return result;
	}

	private bool _0024dW(List<BattleGrid> _1, Grid2D _1)
	{
		bool result = false;
		List<BattleGridInfo4Move> source = _0024EEC();
		foreach (BattleGrid grid in _1)
		{
			if (Grid2D._0024afb(grid._0024dH(), _1))
			{
				if (grid._0024FH(m_compCharCtx._0024AKC()) && source.Any((BattleGridInfo4Move battleGridInfo4Move) => battleGridInfo4Move.m_battleGrid == grid))
				{
					result = true;
				}
				else
				{
					_0024dl.Add(grid);
				}
			}
		}
		return result;
	}

	public void _0024clC(Grid2D _1)
	{
		m_env._0024dZC(m_owner as BattleActorChar, _1);
		m_env._0024QZA(m_owner as BattleActorBase, _1);
		m_env._0024bab();
	}

	public bool _0024iEC(int _1)
	{
		return _0024Fl.Contains(_1);
	}

	public void _0024fEC(int? _1 = null, string _1 = "")
	{
		if (!_1.HasValue)
		{
			m_cacheMovementPoint = null;
			m_movementPointCurr = _0024eEC();
		}
		else
		{
			m_movementPointCurr = _1.Value;
		}
		BattleActorChar battleActorChar = m_owner as BattleActorChar;
		if (_0024iEC(battleActorChar._0024QeC()) && battleActorChar._0024KbC() is BattleTeamPlayer battleTeamPlayer)
		{
			string text = battleTeamPlayer._0024IIA();
			int num = (m_movementPointCurrOfExtraMoveOrExtraAction.HasValue ? m_movementPointCurrOfExtraMoveOrExtraAction.Value : 0);
			DebugUtility._0024Odb("PROU-266695 ResetMovementPoint actorId:{0}, point:{1}, movePointCurr:{2}, movePointMax:{3}, playerCtx:{4} fromReason={5} extraMove={6}", battleActorChar._0024EbC(), _1, m_movementPointCurr, _0024eEC(), text, _1, num);
		}
	}

	public void _0024FEC()
	{
		m_cacheMovementPoint = _0024hlC();
	}

	public bool _0024gEC(Grid2D _1, bool _1 = true)
	{
		if (Grid2D._0024ZEb(m_compBasicCtx._0024pbC(), _1))
		{
			return true;
		}
		BattleGrid battleGrid = m_env._0024rad(_1);
		if (battleGrid == null)
		{
			return false;
		}
		if (_1 && !battleGrid._0024fH((BattleActorChar)m_owner))
		{
			return false;
		}
		m_env._0024dZC((BattleActorChar)m_owner, battleGrid._0024dH(), null, false, true);
		return false;
	}

	public int _0024GEC()
	{
		MovePassThroughInfo movePassThroughInfo = m_owner._0024tNC()._0024tYC();
		if (movePassThroughInfo == null || movePassThroughInfo.m_path.Count == 0 || movePassThroughInfo.m_actorId != m_compBasicCtx._0024EbC())
		{
			return 0;
		}
		return movePassThroughInfo.m_path.Count - 1;
	}

	public int _0024hEC()
	{
		return m_movementPointCost;
	}

	public void _0024ClC(int? _1 = null, bool _1 = false)
	{
		m_movementPointCurrOfExtraMoveOrExtraAction = _1;
		m_isMovementPointCurrOfExtraMoveOrExtraActionFromMax = _1.HasValue & _1;
	}

	public bool _0024dlC(Grid2D _1, bool _1, List<BattleGrid> _1 = null, int _1 = 0, int? _1 = null, bool _1 = false)
	{
		if (Grid2D._0024ZEb(m_compBasicCtx._0024pbC(), _1))
		{
			DebugUtility._0024Odb("Move failed, cur location:{0}, location:{1}, scene:{2}", m_compBasicCtx._0024pbC().ToString(), _1.ToString(), _0024el);
			return false;
		}
		BattleGrid battleGrid = m_env._0024rad(_1);
		if (battleGrid == null)
		{
			DebugUtility._0024Odb("Move failed, destGrid == null, location:{0}, scene:{1}", _1.ToString(), _0024el);
			return false;
		}
		if (!battleGrid._0024fH((BattleActorChar)m_owner))
		{
			DebugUtility._0024Odb("Move failed, destGrid can not stay, location:{0}, scene:{1}", _1.ToString(), _0024el);
			return false;
		}
		if (_1 & _1)
		{
			List<BattleGridInfo4Move> list = _0024uw();
			bool flag = false;
			foreach (BattleGridInfo4Move item in list)
			{
				if (item.m_battleGrid == battleGrid)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				DebugUtility._0024Odb("Move failed, with cost failed, cur location:{0}, location:{1}, movePoint:{2}, scene:{3}", m_compBasicCtx._0024pbC().ToString(), _1.ToString(), _0024dEC(), _0024el);
				return false;
			}
		}
		int num = (_1.HasValue ? _1.Value : _0024dEC());
		List<BattleGrid> list2 = _0024yw(m_compGridCtx._0024WbC(), battleGrid, num, (DJNode dJNode, DJLink dJLink) =>
		{
			BattleGrid to = ((BattleGrid.GridLink)dJLink).m_to;
			int num2 = 0;
			BattleActorChar battleActorChar2 = (BattleActorChar)m_owner;
			if (to._0024SH() != null && to._0024SH() != (BattleActorBase)m_owner)
			{
				if (!BattleTeamTypeRelationship._0024gyA(m_compBasicCtx._0024kbC(), to._0024SH()._0024kbC()))
				{
					if (!battleActorChar2._0024JI())
					{
						return 2000000;
					}
					num2 = ((!battleActorChar2._0024Ri()) ? 5 : (-3));
				}
				else
				{
					num2 = 2;
				}
			}
			if (!battleActorChar2._0024CEC(to))
			{
				return 2000000;
			}
			if (_0024HEC(to) == int.MaxValue)
			{
				return 2000000;
			}
			if (_0024MW(to._0024TH()))
			{
				return 0;
			}
			int num3 = _0024mW(to._0024TH());
			if (num3 > 0 && battleActorChar2._0024si())
			{
				num3 = 0;
			}
			int num4 = _0024HEC(to) + num2 + num3;
			return (num4 > 0) ? num4 : 0;
		}, _1, out var _2);
		if (list2.Count == 0)
		{
			DebugUtility._0024Odb("Move failed, no path, cur location:{0}, location:{1}, scene:{2}", m_compBasicCtx._0024pbC().ToString(), _1.ToString(), _0024el);
			return false;
		}
		if (_1)
		{
			_0024LW(_2);
			m_movementPointCost = _2;
		}
		if (_1 > 0)
		{
			m_movementPointCurr = (_1.HasValue ? _1.Value : _0024eEC());
			_0024LW(_1);
			m_movementPointCost = _1;
		}
		if (!_1 && _1 == 0)
		{
			m_movementPointCurr = (_1.HasValue ? _1.Value : _0024eEC());
		}
		_0024KW(list2);
		m_env._0024EAd(m_owner as BattleActorBase, list2);
		BattleActorChar battleActorChar = m_owner as BattleActorChar;
		if (_0024iEC(battleActorChar._0024QeC()) && battleActorChar._0024KbC() is BattleTeamPlayer battleTeamPlayer)
		{
			string text = battleTeamPlayer._0024IIA();
			DebugUtility._0024Odb("PROU-266695 Move actorId:{0}, path:{1}, playerCtx:{2}, realCost:{3}, movePointCurr:{4}, movePointCost:{5}, movePointMax:{6}, withCost:{7}", battleActorChar._0024EbC(), list2.ToString(','), text, _1, m_movementPointCurr, m_movementPointCost, _0024eEC(), _1);
		}
		return true;
	}

	public bool _0024DlC(Grid2D _1, bool _1, out List<BattleGrid> _1)
	{
		BattleGrid battleGrid = m_compGridCtx._0024xbC();
		_1 = new List<BattleGrid>();
		if (Grid2D._0024ZEb(battleGrid._0024dH(), _1))
		{
			DebugUtility._0024Odb("GetMovePath4FutureFromOrg failed, orgGrid location:{0}, location:{1}, scene:{2}, curGrid:{3}, orgGrid2:{4}", battleGrid._0024dH(), _1, _0024el, m_compGridCtx._0024WbC(), m_compGridCtx._0024XbC());
			return false;
		}
		BattleGrid battleGrid2 = m_env._0024rad(_1);
		if (battleGrid2 == null)
		{
			DebugUtility._0024Odb("GetMovePath4FutureFromOrg failed, destGrid == null, location:{0}, scene:{1}", _1.ToString(), _0024el);
			return false;
		}
		if (!battleGrid2._0024fH((BattleActorChar)m_owner))
		{
			DebugUtility._0024Odb("GetMovePath4FutureFromOrg failed, destGrid can not stay, location:{0}, scene:{1}", _1.ToString(), _0024el);
			return false;
		}
		_1 = _0024yw(battleGrid, battleGrid2, _0024eEC(), (DJNode dJNode, DJLink dJLink) =>
		{
			BattleGrid to = ((BattleGrid.GridLink)dJLink).m_to;
			int num = 0;
			BattleActorChar battleActorChar = (BattleActorChar)m_owner;
			if (to._0024SH() != null && to._0024SH() != (BattleActorBase)m_owner)
			{
				if (!BattleTeamTypeRelationship._0024gyA(m_compBasicCtx._0024kbC(), to._0024SH()._0024kbC()))
				{
					if (!battleActorChar._0024JI())
					{
						return 2000000;
					}
					num = ((!battleActorChar._0024Ri()) ? 5 : (-3));
				}
				else
				{
					num = 2;
				}
			}
			if (!battleActorChar._0024CEC(to))
			{
				return 2000000;
			}
			if (_0024HEC(to) == int.MaxValue)
			{
				return 2000000;
			}
			if (_0024MW(to._0024TH()))
			{
				return 0;
			}
			int num2 = _0024mW(to._0024TH());
			if (num2 > 0 && battleActorChar._0024si())
			{
				num2 = 0;
			}
			int num3 = _0024HEC(to) + num + num2;
			return (num3 > 0) ? num3 : 0;
		}, null, out var _);
		if (_1.Count == 0)
		{
			DebugUtility._0024Odb("GetMovePath4FutureFromOrg failed, no path, orgGrid location:{0}, location:{1}, scene:{2}", battleGrid._0024dH().ToString(), _1.ToString(), _0024el);
			return false;
		}
		return true;
	}

	private void _0024DW(BattleGrid _1)
	{
		BattleActorChar actorChar = _1._0024jH();
		if (actorChar == null)
		{
			return;
		}
		if (actorChar._0024LI())
		{
			throw new Exception("MoveCharToOtherPos exception: can not move giant");
		}
		List<BattleGrid> otherGridList = new List<BattleGrid>();
		Grid2D grid2D = new Grid2D(_1._0024dH().X, _1._0024dH().Y);
		GridUtility._0024Df(m_compMap._0024GZc(), grid2D, 1, (BattleGrid battleGrid2) =>
		{
			if (!otherGridList.Contains(battleGrid2) && battleGrid2 != actorChar._0024WbC() && actorChar._0024NI(battleGrid2))
			{
				otherGridList.Add(battleGrid2);
				return true;
			}
			return false;
		});
		if (otherGridList.Count == 0)
		{
			throw new Exception("MoveCharToOtherPos exception: no other grid");
		}
		BattleGrid battleGrid = otherGridList.get_Item(0);
		m_compMap._0024LZc(actorChar, battleGrid._0024dH(), null, true, false);
		actorChar._0024wZA(actorChar, battleGrid._0024dH(), _1: true, 0, 0);
		actorChar._0024nDC(actorChar);
	}

	public void _0024elC(IEnumerable<GridPosition> _1, IList<ActionProcess> _1, int _1, bool _1 = false)
	{
		List<BattleGrid> list = new List<BattleGrid>();
		foreach (GridPosition item in _1)
		{
			list.Add(m_env._0024nUc(item.X, item.Y));
		}
		if (_1)
		{
			BattleGrid battleGrid = list.Last();
			_0024DW(battleGrid);
		}
		_0024lW(list, _1, _1: false, _1);
		m_env._0024EAd(m_owner as BattleActorBase, list);
		m_compGridCtx._0024ybC();
		m_compGridCtx._0024zbC();
		m_compGridCtx._0024YbC();
	}

	public void _0024ElC(GridPosition _1, IList<ActionProcess> _1, int _1, bool _1 = false)
	{
		BattleGrid battleGrid = m_env._0024nUc(_1.X, _1.Y);
		List<BattleGrid> list = m_compPathFind._0024kKC(m_compGridCtx._0024WbC(), battleGrid, (DJNode dJNode, DJLink dJLink) =>
		{
			BattleGrid to = ((BattleGrid.GridLink)dJLink).m_to;
			int num = 0;
			BattleActorChar battleActorChar = (BattleActorChar)m_owner;
			if (to._0024SH() != null && to._0024SH() != (BattleActorBase)m_owner)
			{
				if (!BattleTeamTypeRelationship._0024gyA(m_compBasicCtx._0024kbC(), to._0024SH()._0024kbC()) && to != m_targetGrid)
				{
					if (!battleActorChar._0024JI())
					{
						return 2000000;
					}
					num = ((!battleActorChar._0024Ri()) ? 5 : (-3));
				}
				if (BattleTeamTypeRelationship._0024gyA(m_compBasicCtx._0024kbC(), to._0024SH()._0024kbC()))
				{
					num = 2;
				}
			}
			if (!battleActorChar._0024CEC(to))
			{
				return 2000000;
			}
			if (_0024HEC(to) == int.MaxValue)
			{
				return 2000000;
			}
			if (_0024MW(to._0024TH()))
			{
				return 0;
			}
			int num2 = _0024mW(to._0024TH());
			if (num2 > 0 && battleActorChar._0024si())
			{
				num2 = 0;
			}
			int num3 = _0024HEC(to) + num + num2;
			return (num3 > 0) ? num3 : 0;
		}, out var _);
		if (_1)
		{
			_0024DW(battleGrid);
		}
		_0024lW(list, _1, _1: false, _1);
		m_env._0024EAd(m_owner as BattleActorBase, list);
		m_compGridCtx._0024ybC();
		m_compGridCtx._0024zbC();
		m_compGridCtx._0024YbC();
		DebugUtility._0024Odb("BattleActorCompMoveable.PureMove, position:{0}, CurGrid:{1}, OrgGrid:{2}, OrgGrid2:{3}", _1.LogString(), m_compGridCtx._0024WbC(), m_compGridCtx._0024xbC(), m_compGridCtx._0024XbC());
	}

	public void _0024flC(GridPosition _1, IList<ActionProcess> _1, int _1, bool _1 = false)
	{
		BattleGrid battleGrid = m_env._0024nUc(_1.X, _1.Y);
		List<BattleGrid> list = m_compPathFind._0024kKC(m_compGridCtx._0024WbC(), battleGrid, (DJNode dJNode, DJLink dJLink) =>
		{
			BattleGrid to = ((BattleGrid.GridLink)dJLink).m_to;
			int num = 0;
			BattleActorChar battleActorChar = (BattleActorChar)m_owner;
			if (to._0024SH() != null && to._0024SH() != (BattleActorBase)m_owner)
			{
				if (!BattleTeamTypeRelationship._0024gyA(m_compBasicCtx._0024kbC(), to._0024SH()._0024kbC()) && to != m_targetGrid)
				{
					if (!battleActorChar._0024JI())
					{
						return 2000000;
					}
					num = ((!battleActorChar._0024Ri()) ? 5 : (-3));
				}
				if (BattleTeamTypeRelationship._0024gyA(m_compBasicCtx._0024kbC(), to._0024SH()._0024kbC()))
				{
					num = 2;
				}
			}
			if (!battleActorChar._0024CEC(to))
			{
				return 2000000;
			}
			if (_0024HEC(to) == int.MaxValue)
			{
				return 2000000;
			}
			if (_0024MW(to._0024TH()))
			{
				return 0;
			}
			int num2 = _0024mW(to._0024TH());
			if (num2 > 0 && battleActorChar._0024si())
			{
				num2 = 0;
			}
			int num3 = _0024HEC(to) + num + num2;
			return (num3 > 0) ? num3 : 0;
		}, out var _);
		if (_1)
		{
			_0024DW(battleGrid);
		}
		_0024lW(list, _1, _1: true, _1);
		m_env._0024EAd(m_owner as BattleActorBase, list);
		m_compGridCtx._0024ybC();
		m_compGridCtx._0024zbC();
		m_compGridCtx._0024YbC();
		DebugUtility._0024Odb("BattleActorCompMoveable.PureMove, position:{0}, CurGrid:{1}, OrgGrid:{2}, OrgGrid2:{3}", _1.LogString(), m_compGridCtx._0024WbC(), m_compGridCtx._0024xbC(), m_compGridCtx._0024XbC());
	}

	public void _0024FlC()
	{
		m_env._0024bab();
		m_env._0024qZA(m_owner as BattleActorBase);
		m_env._0024bab();
	}

	public int _0024IEC()
	{
		if (Grid2D._0024afb(_0024El.m_lastCalcGrid, Grid2D.Null))
		{
			Grid2D grid2D = m_compGridCtx._0024WbC()._0024dH();
			if (Grid2D._0024afb(_0024El.m_lastCalcGrid, grid2D))
			{
				int num = Grid2D._0024YEb(_0024El.m_lastCalcGrid, grid2D);
				_0024El.m_curActionFullMoveDistance += num;
				_0024El.m_lastCalcGrid = grid2D;
			}
		}
		return _0024El.m_curActionFullMoveDistance;
	}

	public int _0024jEC()
	{
		return _0024El.m_curActionActiveMoveDistance;
	}

	public void _0024glC()
	{
		if (_0024El.m_clearDistance)
		{
			_0024El._0024oW();
		}
		Grid2D grid2D = m_compGridCtx._0024WbC()._0024dH();
		_0024El.m_oriGrid = m_compGridCtx._0024xbC()._0024dH();
		_0024El.m_beforeSkillGrid = grid2D;
		_0024El.m_lastCalcGrid = grid2D;
		int num = _0024GEC();
		_0024El.m_curActionFullMoveDistance += num;
		_0024El.m_curActionActiveMoveDistance += num;
	}

	public void _0024GlC()
	{
		_0024El.m_clearDistance = !m_compBasicCtx._0024MbC();
		Grid2D grid2D = m_compGridCtx._0024WbC()._0024dH();
		if (Grid2D._0024afb(_0024El.m_lastCalcGrid, grid2D))
		{
			int num = Grid2D._0024YEb(_0024El.m_lastCalcGrid, grid2D);
			_0024El.m_curActionFullMoveDistance += num;
		}
	}

	public int _0024hlC()
	{
		return (int)(long)m_owner._0024rcd()._0024AbC();
	}

	public void _0024HlC()
	{
		m_movementPointCost = 0;
	}

	protected int _0024eW()
	{
		return (int)(long)m_owner._0024rcd()._0024bbC();
	}

	private bool _0024EW()
	{
		return m_compAction._0024qEC();
	}

	private int _0024fW()
	{
		return (int)(long)m_owner._0024Ocd()._0024ubC(PropertiesId.PropertiesId_ActorFogVisualFieldAdd);
	}

	public MoveType _0024FW()
	{
		MoveType moveType = m_compCharCtx._0024AKC();
		switch (moveType)
		{
		case MoveType.MoveType_Fly:
			if (m_compBufContainer._0024aLC())
			{
				return MoveType.MoveType_FlyJump;
			}
			return MoveType.MoveType_Fly;
		case MoveType.MoveType_FlyJump:
			return MoveType.MoveType_FlyJump;
		case MoveType.MoveType_Walk:
			if (m_compBufContainer._0024aLC())
			{
				return MoveType.MoveType_Jump;
			}
			if (m_compBufContainer._0024zlC())
			{
				return MoveType.MoveType_QingKuang;
			}
			break;
		}
		if (moveType == MoveType.MoveType_QingKuang)
		{
			if (m_compBufContainer._0024aLC())
			{
				return MoveType.MoveType_Jump;
			}
			if (m_compBufContainer._0024ZlC())
			{
				return MoveType.MoveType_Walk;
			}
		}
		return m_compCharCtx._0024AKC();
	}

	private GridType _0024gW(BattleGrid _1)
	{
		BattleActorFacilitie battleActorFacilitie = _1._0024EH();
		if (battleActorFacilitie != null)
		{
			foreach (ActorBufIgnoreFacility item in ((BattleActorChar)m_owner)._0024wBC<ActorBufIgnoreFacility>(BufFuncType.BufFuncType_IgnoreFacility))
			{
				if (item._0024Wp(battleActorFacilitie))
				{
					return _1._0024cH();
				}
			}
		}
		return _1._0024BH();
	}

	public int _0024HEC(BattleGrid _1)
	{
		ConfigDataBattleGridTypeInfo configDataBattleGridTypeInfo = ConfigDataLoader.Instance.GetConfigDataBattleGridTypeInfo((int)_0024gW(_1));
		MoveType moveType = _0024FW();
		int result = 0;
		switch (moveType)
		{
		case MoveType.MoveType_Fly:
			result = configDataBattleGridTypeInfo.FlyCost;
			break;
		case MoveType.MoveType_FlyJump:
			result = configDataBattleGridTypeInfo.FlyJumpCost;
			break;
		case MoveType.MoveType_Walk:
			result = configDataBattleGridTypeInfo.WalkCost;
			break;
		case MoveType.MoveType_QingKuang:
			result = configDataBattleGridTypeInfo.QingKungCost;
			break;
		case MoveType.MoveType_Jump:
			result = configDataBattleGridTypeInfo.JumpCost;
			break;
		}
		return result;
	}

	protected int _0024GW(BattleGrid _1)
	{
		ConfigDataBattleGridTypeInfo configDataBattleGridTypeInfo = ConfigDataLoader.Instance.GetConfigDataBattleGridTypeInfo((int)_0024gW(_1));
		MoveType moveType = MoveType.MoveType_Walk;
		if (m_compCharCtx._0024BKC())
		{
			moveType = MoveType.MoveType_Fly;
		}
		int result = 0;
		switch (moveType)
		{
		case MoveType.MoveType_Fly:
			result = configDataBattleGridTypeInfo.FlyCost;
			break;
		case MoveType.MoveType_Walk:
			result = configDataBattleGridTypeInfo.WalkCost;
			break;
		case MoveType.MoveType_QingKuang:
			result = configDataBattleGridTypeInfo.QingKungCost;
			break;
		case MoveType.MoveType_Jump:
			result = configDataBattleGridTypeInfo.JumpCost;
			break;
		}
		return result;
	}

	protected int _0024hW(BattleGrid _1)
	{
		ConfigDataBattleGridTypeInfo configDataBattleGridTypeInfo = ConfigDataLoader.Instance.GetConfigDataBattleGridTypeInfo((int)_0024gW(_1));
		MoveType moveType = MoveType.MoveType_Walk;
		if (m_compCharCtx._0024BKC())
		{
			moveType = MoveType.MoveType_Fly;
		}
		int result = 0;
		switch (moveType)
		{
		case MoveType.MoveType_Fly:
			result = configDataBattleGridTypeInfo.FlyCost;
			break;
		case MoveType.MoveType_Walk:
			result = configDataBattleGridTypeInfo.WalkCost;
			break;
		case MoveType.MoveType_QingKuang:
			result = configDataBattleGridTypeInfo.QingKungCost;
			break;
		case MoveType.MoveType_Jump:
			result = configDataBattleGridTypeInfo.JumpCost;
			break;
		}
		return result;
	}

	protected int _0024HW(DJNode _1, DJLink _1)
	{
		BattleGrid to = ((BattleGrid.GridLink)_1).m_to;
		int num = 0;
		BattleActorChar battleActorChar = (BattleActorChar)m_owner;
		if (to._0024SH() != null && to._0024SH() != (BattleActorBase)m_owner)
		{
			if (!BattleTeamTypeRelationship._0024gyA(m_compBasicCtx._0024kbC(), to._0024SH()._0024kbC()))
			{
				if (!battleActorChar._0024JI())
				{
					return 2000000;
				}
				num = ((!battleActorChar._0024Ri()) ? 5 : (-3));
			}
			else
			{
				num = 2;
			}
		}
		if (!battleActorChar._0024CEC(to))
		{
			return 2000000;
		}
		if (_0024HEC(to) == int.MaxValue)
		{
			return 2000000;
		}
		if (_0024MW(to._0024TH()))
		{
			return 0;
		}
		int num2 = _0024mW(to._0024TH());
		if (num2 > 0 && battleActorChar._0024si())
		{
			num2 = 0;
		}
		int num3 = _0024HEC(to) + num + num2;
		if (num3 <= 0)
		{
			return 0;
		}
		return num3;
	}

	protected int _0024iW(DJNode _1, DJLink _1)
	{
		BattleGrid to = ((BattleGrid.GridLink)_1).m_to;
		int num = 0;
		BattleActorChar battleActorChar = (BattleActorChar)m_owner;
		if (to._0024SH() != null && to._0024SH() != (BattleActorBase)m_owner)
		{
			if (!BattleTeamTypeRelationship._0024gyA(m_compBasicCtx._0024kbC(), to._0024SH()._0024kbC()) && to != m_targetGrid)
			{
				if (!battleActorChar._0024JI())
				{
					return 2000000;
				}
				num = ((!battleActorChar._0024Ri()) ? 5 : (-3));
			}
			if (BattleTeamTypeRelationship._0024gyA(m_compBasicCtx._0024kbC(), to._0024SH()._0024kbC()))
			{
				num = 2;
			}
		}
		if (!battleActorChar._0024CEC(to))
		{
			return 2000000;
		}
		if (_0024HEC(to) == int.MaxValue)
		{
			return 2000000;
		}
		if (_0024MW(to._0024TH()))
		{
			return 0;
		}
		int num2 = _0024mW(to._0024TH());
		if (num2 > 0 && battleActorChar._0024si())
		{
			num2 = 0;
		}
		int num3 = _0024HEC(to) + num + num2;
		if (num3 <= 0)
		{
			return 0;
		}
		return num3;
	}

	protected int _0024IW(DJNode _1, DJLink _1)
	{
		BattleGrid to = ((BattleGrid.GridLink)_1).m_to;
		if (_0024dl.Contains(to))
		{
			return 2000000;
		}
		int num = 0;
		BattleActorChar battleActorChar = (BattleActorChar)m_owner;
		if (to._0024SH() != null && to._0024SH() != (BattleActorBase)m_owner)
		{
			if (!BattleTeamTypeRelationship._0024gyA(m_compBasicCtx._0024kbC(), to._0024SH()._0024kbC()) && to != m_targetGrid)
			{
				if (!battleActorChar._0024JI())
				{
					return 2000000;
				}
				num = ((!battleActorChar._0024Ri()) ? 5 : (-3));
			}
			if (BattleTeamTypeRelationship._0024gyA(m_compBasicCtx._0024kbC(), to._0024SH()._0024kbC()))
			{
				num = 2;
			}
		}
		if (!battleActorChar._0024CEC(to))
		{
			return 2000000;
		}
		if (_0024GW(to) == int.MaxValue)
		{
			return 2000000;
		}
		if (_0024MW(to._0024TH()))
		{
			return 0;
		}
		int num2 = _0024mW(to._0024TH());
		if (num2 > 0 && battleActorChar._0024si())
		{
			num2 = 0;
		}
		int num3 = _0024GW(to) + num + num2;
		if (num3 <= 0)
		{
			return 0;
		}
		return num3;
	}

	protected int _0024jW(DJNode _1, DJLink _1)
	{
		return 0;
	}

	protected int _0024JW(DJNode _1, DJLink _1)
	{
		return 1;
	}

	protected int _0024kW(DJNode _1, DJLink _1)
	{
		_ = ((BattleGrid.GridLink)_1).m_to;
		int num = 0;
		_ = (BattleActorChar)m_owner;
		return 990 + num;
	}

	protected void _0024KW(IEnumerable<BattleGrid> _1, int _1 = 0)
	{
		((BattleActorBase)m_owner)._0024bab();
		ActionProcessMove actionProcessMove = ProcessFactory._0024pZA<ActionProcessMove>(ProcessType.ProcessType_Move);
		actionProcessMove.m_owner = (BattleActorBase)m_owner;
		actionProcessMove.m_path.AddRange(_1);
		actionProcessMove.m_moveType = _1;
		m_env._0024dZc(actionProcessMove);
		((BattleActorBase)m_owner)._0024bab();
	}

	protected void _0024lW(IEnumerable<BattleGrid> _1, IList<ActionProcess> _1, bool _1, int _1 = 0)
	{
		if (_1 != null)
		{
			ActionProcessMove actionProcessMove = ProcessFactory._0024pZA<ActionProcessMove>(ProcessType.ProcessType_Move);
			actionProcessMove.m_owner = (BattleActorBase)m_owner;
			actionProcessMove.m_path.AddRange(_1);
			actionProcessMove.m_isBack = _1;
			actionProcessMove.m_moveType = _1;
			_1.Add(actionProcessMove);
		}
	}

	protected void _0024LW(int _1)
	{
		int movementPointCurr = m_movementPointCurr;
		if (m_movementPointCurrOfExtraMoveOrExtraAction.HasValue)
		{
			m_movementPointCurr = m_movementPointCurrOfExtraMoveOrExtraAction.Value - _1;
		}
		else
		{
			m_movementPointCurr -= _1;
		}
		BattleActorChar battleActorChar = m_owner as BattleActorChar;
		if (_0024iEC(battleActorChar._0024QeC()) && battleActorChar._0024KbC() is BattleTeamPlayer battleTeamPlayer)
		{
			string text = battleTeamPlayer._0024IIA();
			DebugUtility._0024Odb("PROU-266695 DecMovementPoint actorId:{0}, oldValue:{1}, newValue:{2}, movePointMax:{3}, playerCtx:{4}", battleActorChar._0024EbC(), movementPointCurr, m_movementPointCurr, _0024eEC(), text);
		}
	}

	private int _0024mW(IEnumerable<ZocInfo> _1)
	{
		int num = 0;
		foreach (ZocInfo item in _1)
		{
			ConfigDataZocInfo configDataZocInfo = ConfigDataLoader.Instance.GetConfigDataZocInfo(item.m_zocCfgId);
			if (configDataZocInfo != null && configDataZocInfo.Type == ZocType.ZocType_CostMoreMovePoint && (configDataZocInfo.ValidTargetFilterId <= 0 || ActorBufTargetFilter._0024VT(item.m_zocSrcActor, (BattleActorBase)m_owner, configDataZocInfo.ValidTargetFilterId, item.m_zocSrcBuf)))
			{
				num += configDataZocInfo.CostAddForValidTarget;
			}
		}
		return MathUtility.Clamp(num, -1000, 2000);
	}

	private bool _0024MW(IEnumerable<ZocInfo> _1)
	{
		bool result = false;
		foreach (ZocInfo item in _1)
		{
			ConfigDataZocInfo configDataZocInfo = ConfigDataLoader.Instance.GetConfigDataZocInfo(item.m_zocCfgId);
			if (configDataZocInfo != null && configDataZocInfo.Type == ZocType.ZocType_CostNoMovePoint && (configDataZocInfo.ValidTargetFilterId <= 0 || ActorBufTargetFilter._0024VT(item.m_zocSrcActor, (BattleActorBase)m_owner, configDataZocInfo.ValidTargetFilterId, item.m_zocSrcBuf)))
			{
				result = true;
				break;
			}
		}
		return result;
	}
}
