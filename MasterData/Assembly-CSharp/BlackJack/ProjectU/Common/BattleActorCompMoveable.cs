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

		public void _0024NW()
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

	public override bool _0024dnC()
	{
		if (!base._0024dnC())
		{
			return false;
		}
		return true;
	}

	public override bool _0024DnC()
	{
		if (!base._0024DnC())
		{
			return false;
		}
		m_compPropertiesCalc = OwnerChar._0024RsC();
		m_compCharCtx = OwnerChar._0024lsC();
		m_compPathFind = OwnerChar._0024SsC();
		m_compGridCtx = OwnerChar._0024ssC();
		m_compBufContainer = m_owner._0024TsC();
		m_compMap = ((IBattleCompOwner)((IBattleActorCharCompOwner)m_owner)._0024qsC())._0024QCd();
		m_compAction = OwnerChar._0024OsC();
		_0024el = ((IBattleCompOwner)m_owner._0024qsC())._0024pCd()._0024dDC().ID;
		m_compBasic = OwnerChar._0024SGd();
		_0024bjC(null, "PostInit");
		_0024El._0024NW();
		return true;
	}

	public bool _0024YIC(BattleGrid _1)
	{
		foreach (ActorBufBase item in m_compBufContainer._0024ugC(_0024fl))
		{
			if (item is IActorBufMovementLimit actorBufMovementLimit && !actorBufMovementLimit._0024YLC(_1))
			{
				return false;
			}
		}
		if (((BattleActorChar)m_owner)._0024hJC() && !m_compMap._0024keC().Contains(_1))
		{
			return false;
		}
		return true;
	}

	public int _0024zIC()
	{
		if (m_compCharCtx._0024ZOC())
		{
			return 0;
		}
		if (m_movementPointCurrOfExtraMoveOrExtraAction.HasValue)
		{
			return m_movementPointCurrOfExtraMoveOrExtraAction.Value;
		}
		return m_movementPointCurr;
	}

	public int _0024ZIC()
	{
		if (m_compCharCtx._0024ZOC())
		{
			return 0;
		}
		return m_movementPointCurr;
	}

	public int _0024ajC()
	{
		if (m_compCharCtx._0024ZOC())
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
		return _0024DPC();
	}

	public int _0024tw()
	{
		if (m_compCharCtx._0024ZOC())
		{
			return 0;
		}
		return _0024DW();
	}

	public List<BattleGridInfo4Move> _0024AjC()
	{
		return _0024upC(null);
	}

	private List<BattleGridInfo4Move> _0024Tw()
	{
		return _0024UpC();
	}

	public List<BattleGridInfo4Move> _0024upC(Grid2D? _1)
	{
		return _0024uw(_1, _0024zIC());
	}

	public List<BattleGridInfo4Move> _0024UpC()
	{
		return _0024uw(null, _0024ajC());
	}

	private List<BattleGridInfo4Move> _0024uw(Grid2D? _1, int _1, bool _1 = false)
	{
		Grid2D grid2D;
		if (_1.HasValue)
		{
			grid2D = _1.Value;
		}
		else
		{
			grid2D = ((m_compGridCtx._0024tFC() == null) ? m_compGridCtx._0024SFC()._0024DH() : m_compGridCtx._0024tFC()._0024DH());
		}
		_0024Uw(grid2D, _1, _1, ref _0024cl);
		return _0024cl;
	}

	private void _0024Uw(Grid2D _1, int _1, bool _1, ref List<BattleGridInfo4Move> _1)
	{
		_1.Clear();
		BattleGrid battleGrid = m_env._0024tEd(_1);
		if (battleGrid == null)
		{
			return;
		}
		if (!_1 && _0024eW())
		{
			BattleGridInfo4Move item = new BattleGridInfo4Move
			{
				m_battleGrid = battleGrid,
				m_stayable = true
			};
			_1.Add(item);
			return;
		}
		List<BattleGrid> list = m_compPathFind._0024fpC(battleGrid, _1, (DJNode dJNode, DJLink dJLink) =>
		{
			BattleGrid to = ((BattleGrid.GridLink)dJLink).m_to;
			int num = 0;
			BattleActorChar battleActorChar = (BattleActorChar)m_owner;
			if (to._0024tH() != null && to._0024tH() != (BattleActorBase)m_owner)
			{
				if (!BattleTeamTypeRelationship._0024HyA(m_compBasicCtx._0024gFC(), to._0024tH()._0024gFC()))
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
			if (!battleActorChar._0024YIC(to))
			{
				return 2000000;
			}
			if (_0024DjC(to) == int.MaxValue)
			{
				return 2000000;
			}
			if (_0024mW(to._0024uH()))
			{
				return 0;
			}
			int num2 = _0024LW(to._0024uH());
			if (num2 > 0 && battleActorChar._0024si())
			{
				num2 = 0;
			}
			int num3 = _0024DjC(to) + num + num2;
			return (num3 > 0) ? num3 : 0;
		});
		if (_0024Vw())
		{
			foreach (KeyValuePair<BattleGrid, int> item3 in _0024yw(_1, list, _1))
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
			if (item4._0024FH((BattleActorChar)m_owner))
			{
				item2.m_stayable = true;
			}
			_1.Add(item2);
		}
	}

	private bool _0024vw()
	{
		return m_movementPointCurrOfExtraMoveOrExtraAction.HasValue;
	}

	private bool _0024Vw()
	{
		if (m_movementPointCurrOfExtraMoveOrExtraAction.HasValue)
		{
			if (m_isMovementPointCurrOfExtraMoveOrExtraActionFromMax && m_movementPointCurrOfExtraMoveOrExtraAction.Value > 0)
			{
				return m_compBasic._0024eFC() == CareerType.CareerType_Rider;
			}
			return false;
		}
		return true;
	}

	private int _0024ww()
	{
		int num = 0;
		foreach (ActorBufBase item in m_compBufContainer._0024sgC<ActorBufBase>(BufFuncType.BufFuncType_MoveableExtraGrid))
		{
			if (item._0024zkC() && item is ActorBufMoveableExtraGrid actorBufMoveableExtraGrid)
			{
				num += actorBufMoveableExtraGrid._0024GP();
			}
		}
		return num;
	}

	private bool _0024Ww(BattleGrid _1, BattleGrid _1, List<BattleGrid> _1, out List<BattleGrid> _1, out int _1)
	{
		_1 = new List<BattleGrid>();
		_1 = 0;
		if (_1 == null || _1 == null)
		{
			return false;
		}
		Grid2D grid2D = _1._0024DH();
		Grid2D grid2D2 = _1._0024DH();
		if (Grid2D._0024bfb(grid2D, grid2D2) || (grid2D.X != grid2D2.X && grid2D.Y != grid2D2.Y))
		{
			return false;
		}
		int num = Math.Sign(grid2D2.X - grid2D.X);
		int num2 = Math.Sign(grid2D2.Y - grid2D.Y);
		int num3 = Grid2D._0024afb(grid2D, grid2D2);
		BattleGrid battleGrid = _1;
		_1.Add(_1);
		for (int i = 0; i < num3; i++)
		{
			Grid2D grid2D3 = battleGrid._0024DH();
			Grid2D grid2D4 = new Grid2D(grid2D3.X + num, grid2D3.Y + num2);
			BattleGrid battleGrid2 = m_env._0024tEd(grid2D4);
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
			int num4 = _0024hW(battleGrid, gridLink);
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

	private bool _0024xw(BattleGrid _1, BattleGrid _1, int _1, List<BattleGrid> _1, out List<BattleGrid> _1, out int _1)
	{
		_1 = new List<BattleGrid>();
		_1 = 0;
		if (!_0024Vw())
		{
			return false;
		}
		int num = _0024ww();
		if (num <= 0 || !_0024Ww(_1, _1, _1, out _1, out _1))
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

	private List<BattleGrid> _0024Xw(BattleGrid _1, BattleGrid _1, int _1, Func<DJNode, DJLink, int> _1, List<BattleGrid> _1, out int _1)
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
		List<BattleGrid> list = m_compPathFind._0024GpC(_1, _1, func, out _1);
		if (list.Count > 0 && _1 <= _1)
		{
			return list;
		}
		if (_0024xw(_1, _1, _1, _1, out var _2, out var _3))
		{
			_1 = _3;
			return _2;
		}
		return list;
	}

	private IEnumerable<KeyValuePair<BattleGrid, int>> _0024yw(Grid2D _1, IEnumerable<BattleGrid> _1, int _1)
	{
		List<KeyValuePair<BattleGrid, int>> list = new List<KeyValuePair<BattleGrid, int>>();
		int num = _0024ww();
		if (num <= 0)
		{
			return list;
		}
		BattleGrid battleGrid = m_env._0024tEd(_1);
		if (battleGrid == null)
		{
			return list;
		}
		int num2 = _1 + num;
		foreach (BattleGrid item in ActorBufHelper._0024tp((BattleActorChar)m_owner, _1, _1, num))
		{
			if (_0024Ww(battleGrid, item, null, out var _, out var _3) && _3 <= num2)
			{
				list.Add(new KeyValuePair<BattleGrid, int>(item, _3));
			}
		}
		if (_0024Yw())
		{
			return _0024Zw(list);
		}
		return list;
	}

	private bool _0024Yw()
	{
		if (m_compBufContainer._0024TgC(_0024fl).Count > 0)
		{
			return true;
		}
		return ((BattleActorChar)m_owner)._0024hJC();
	}

	private IEnumerable<BattleGrid> _0024zw(IEnumerable<BattleGrid> _1)
	{
		foreach (BattleGrid item in _1)
		{
			if (_0024YIC(item))
			{
				yield return item;
			}
		}
	}

	private IEnumerable<KeyValuePair<BattleGrid, int>> _0024Zw(List<KeyValuePair<BattleGrid, int>> _1)
	{
		foreach (KeyValuePair<BattleGrid, int> item in _1)
		{
			if (_0024YIC(item.Key))
			{
				yield return item;
			}
		}
	}

	private IEnumerable<BattleGridInfo4Move> _0024aW()
	{
		_0024Uw(m_compBasicCtx._0024lFC(), _0024zIC(), _1: false, ref _0024Cl);
		return _0024Cl;
	}

	public void _0024AW()
	{
		_0024Cl.Clear();
	}

	public IEnumerable<BattleGrid> _0024vpC(Grid2D? _1 = null)
	{
		_1 = _1 ?? new Grid2D?(m_compBasicCtx._0024lFC());
		BattleGrid battleGrid = m_env._0024tEd(_1.Value);
		if (battleGrid == null)
		{
			return null;
		}
		List<BattleGrid> list = new List<BattleGrid>();
		if (_0024eW())
		{
			list.Add(battleGrid);
			return list;
		}
		foreach (BattleGrid item in m_compPathFind._0024fpC(battleGrid, _0024zIC(), (DJNode dJNode, DJLink dJLink) =>
		{
			BattleGrid to = ((BattleGrid.GridLink)dJLink).m_to;
			int num = 0;
			BattleActorChar battleActorChar = (BattleActorChar)m_owner;
			if (to._0024tH() != null && to._0024tH() != (BattleActorBase)m_owner)
			{
				if (!BattleTeamTypeRelationship._0024HyA(m_compBasicCtx._0024gFC(), to._0024tH()._0024gFC()))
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
			if (!battleActorChar._0024YIC(to))
			{
				return 2000000;
			}
			if (_0024DjC(to) == int.MaxValue)
			{
				return 2000000;
			}
			if (_0024mW(to._0024uH()))
			{
				return 0;
			}
			int num2 = _0024LW(to._0024uH());
			if (num2 > 0 && battleActorChar._0024si())
			{
				num2 = 0;
			}
			int num3 = _0024DjC(to) + num + num2;
			return (num3 > 0) ? num3 : 0;
		}))
		{
			if (item._0024FH((BattleActorChar)m_owner))
			{
				list.Add(item);
			}
		}
		return list;
	}

	public IEnumerable<BattleGrid> _0024VpC(Grid2D? _1 = null)
	{
		_1 = _1 ?? new Grid2D?(m_compGridCtx._0024SFC()._0024DH());
		BattleGrid battleGrid = m_env._0024tEd(_1.Value);
		if (battleGrid == null)
		{
			return null;
		}
		int num = 0;
		List<BattleGrid> list = null;
		if (m_compMap._0024jeC() == BattleFogVisualFieldRuleType.ByMaxMovepoint)
		{
			num = ((_0024zIC() > _0024ajC()) ? _0024zIC() : _0024ajC());
			num = ((num < 3000) ? 3000 : num);
		}
		else if (m_compMap._0024jeC() == BattleFogVisualFieldRuleType.FixByCareerType)
		{
			num = ((m_compBasic._0024eFC() == CareerType.CareerType_Assassin) ? 5000 : 3000);
		}
		else if (m_compMap._0024jeC() == BattleFogVisualFieldRuleType.ModifyByBuf)
		{
			num = 1000 + _0024EW();
			list = m_compBufContainer._0024pqC();
		}
		List<BattleGrid> list2 = m_compPathFind._0024fpC(battleGrid, num, (DJNode dJNode, DJLink dJLink) =>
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

	public IEnumerable<KeyValuePair<BattleGrid, int>> _0024wpC(Grid2D? _1 = null)
	{
		_1 = _1 ?? new Grid2D?(m_compBasicCtx._0024lFC());
		BattleGrid battleGrid = m_env._0024tEd(_1.Value);
		if (battleGrid == null)
		{
			return null;
		}
		if (_0024eW())
		{
			return new List<KeyValuePair<BattleGrid, int>>
			{
				new KeyValuePair<BattleGrid, int>(battleGrid, 0)
			};
		}
		List<KeyValuePair<BattleGrid, int>> list = m_compPathFind._0024FpC(battleGrid, _0024zIC(), (DJNode dJNode, DJLink dJLink) =>
		{
			BattleGrid to = ((BattleGrid.GridLink)dJLink).m_to;
			int num = 0;
			BattleActorChar battleActorChar = (BattleActorChar)m_owner;
			if (to._0024tH() != null && to._0024tH() != (BattleActorBase)m_owner)
			{
				if (!BattleTeamTypeRelationship._0024HyA(m_compBasicCtx._0024gFC(), to._0024tH()._0024gFC()))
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
			if (!battleActorChar._0024YIC(to))
			{
				return 2000000;
			}
			if (_0024DjC(to) == int.MaxValue)
			{
				return 2000000;
			}
			if (_0024mW(to._0024uH()))
			{
				return 0;
			}
			int num2 = _0024LW(to._0024uH());
			if (num2 > 0 && battleActorChar._0024si())
			{
				num2 = 0;
			}
			int num3 = _0024DjC(to) + num + num2;
			return (num3 > 0) ? num3 : 0;
		});
		if (_0024Vw())
		{
			IEnumerable<KeyValuePair<BattleGrid, int>> collection = _0024yw(_1.Value, list.Select((KeyValuePair<BattleGrid, int> keyValuePair) => keyValuePair.Key), _0024zIC());
			list.AddRange(collection);
		}
		list.RemoveAll((KeyValuePair<BattleGrid, int> keyValuePair) => !keyValuePair.Key._0024FH((BattleActorChar)m_owner));
		return list;
	}

	public IEnumerable<KeyValuePair<BattleGrid, int>> _0024WpC(Grid2D? _1 = null)
	{
		_1 = _1 ?? new Grid2D?(m_compBasicCtx._0024lFC());
		BattleGrid battleGrid = m_env._0024tEd(_1.Value);
		if (battleGrid == null)
		{
			return null;
		}
		if (_0024eW())
		{
			return new List<KeyValuePair<BattleGrid, int>>
			{
				new KeyValuePair<BattleGrid, int>(battleGrid, 0)
			};
		}
		List<KeyValuePair<BattleGrid, int>> list = m_compPathFind._0024gpC(battleGrid, (DJNode dJNode, DJLink dJLink) =>
		{
			BattleGrid to = ((BattleGrid.GridLink)dJLink).m_to;
			int num = 0;
			BattleActorChar battleActorChar = (BattleActorChar)m_owner;
			if (to._0024tH() != null && to._0024tH() != (BattleActorBase)m_owner)
			{
				if (!BattleTeamTypeRelationship._0024HyA(m_compBasicCtx._0024gFC(), to._0024tH()._0024gFC()))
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
			if (!battleActorChar._0024YIC(to))
			{
				return 2000000;
			}
			if (_0024DjC(to) == int.MaxValue)
			{
				return 2000000;
			}
			if (_0024mW(to._0024uH()))
			{
				return 0;
			}
			int num2 = _0024LW(to._0024uH());
			if (num2 > 0 && battleActorChar._0024si())
			{
				num2 = 0;
			}
			int num3 = _0024DjC(to) + num + num2;
			return (num3 > 0) ? num3 : 0;
		});
		list.RemoveAll((KeyValuePair<BattleGrid, int> keyValuePair) => !keyValuePair.Key._0024FH((BattleActorChar)m_owner));
		return list;
	}

	public IEnumerable<BattleGrid> _0024bW(Grid2D? _1 = null)
	{
		return null;
	}

	public IEnumerable<BattleGrid> _0024xpC(Grid2D _1, Grid2D _1)
	{
		int _2;
		return _0024XpC(_1, _1, out _2);
	}

	public IEnumerable<BattleGrid> _0024XpC(Grid2D _1, Grid2D _1, out int _1)
	{
		BattleGrid battleGrid = m_env._0024tEd(_1);
		BattleGrid battleGrid2 = m_env._0024tEd(_1);
		if (battleGrid == null || battleGrid2 == null)
		{
			_1 = 0;
			return EnumerableEmptyRefs.EmptyGridLst;
		}
		m_targetGrid = battleGrid2;
		List<BattleGrid> result = _0024Xw(battleGrid, battleGrid2, _0024ajC(), (DJNode dJNode, DJLink dJLink) =>
		{
			BattleGrid to = ((BattleGrid.GridLink)dJLink).m_to;
			int num = 0;
			BattleActorChar battleActorChar = (BattleActorChar)m_owner;
			if (to._0024tH() != null && to._0024tH() != (BattleActorBase)m_owner)
			{
				if (!BattleTeamTypeRelationship._0024HyA(m_compBasicCtx._0024gFC(), to._0024tH()._0024gFC()))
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
			if (!battleActorChar._0024YIC(to))
			{
				return 2000000;
			}
			if (_0024DjC(to) == int.MaxValue)
			{
				return 2000000;
			}
			if (_0024mW(to._0024uH()))
			{
				return 0;
			}
			int num2 = _0024LW(to._0024uH());
			if (num2 > 0 && battleActorChar._0024si())
			{
				num2 = 0;
			}
			int num3 = _0024DjC(to) + num + num2;
			return (num3 > 0) ? num3 : 0;
		}, null, out _1);
		m_targetGrid = null;
		return result;
	}

	public List<BattleGrid> _0024ypC(Grid2D _1, Grid2D _1, out int _1)
	{
		int num = m_env._0024ADd();
		ConfigDataBattleSceneAiFindPathVersionInfo configDataBattleSceneAiFindPathVersionInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneAiFindPathVersionInfo(num);
		if (configDataBattleSceneAiFindPathVersionInfo == null || configDataBattleSceneAiFindPathVersionInfo.AiFindPathVersion == 0)
		{
			return _0024BW(_1, _1, out _1, (List<BattleGrid> list, Grid2D grid2D) =>
			{
				bool result = false;
				List<BattleGridInfo4Move> source = _0024AjC();
				foreach (BattleGrid grid in list)
				{
					if (Grid2D._0024Bfb(grid._0024DH(), grid2D))
					{
						if (grid._0024FH(m_owner as BattleActorChar) && source.Any((BattleGridInfo4Move battleGridInfo4Move) => battleGridInfo4Move.m_stayable && battleGridInfo4Move.m_battleGrid == grid))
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
		return _0024BW(_1, _1, out _1, (List<BattleGrid> list, Grid2D grid2D) =>
		{
			bool result = false;
			List<BattleGridInfo4Move> source = _0024AjC();
			foreach (BattleGrid grid in list)
			{
				if (Grid2D._0024Bfb(grid._0024DH(), grid2D))
				{
					if (grid._0024gH(m_compCharCtx._0024xOC()) && source.Any((BattleGridInfo4Move battleGridInfo4Move) => battleGridInfo4Move.m_battleGrid == grid))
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

	private List<BattleGrid> _0024BW(Grid2D _1, Grid2D _1, out int _1, Func<List<BattleGrid>, Grid2D, bool> _1)
	{
		_0024dl.Clear();
		BattleGrid battleGrid = m_env._0024tEd(_1);
		BattleGrid battleGrid2 = (m_targetGrid = m_env._0024tEd(_1));
		if (_0024eW())
		{
			_1 = 0;
			return new List<BattleGrid> { battleGrid };
		}
		List<BattleGrid> list = _0024Xw(battleGrid, battleGrid2, _0024zIC(), (DJNode dJNode, DJLink dJLink) =>
		{
			BattleGrid to = ((BattleGrid.GridLink)dJLink).m_to;
			int num = 0;
			BattleActorChar battleActorChar = (BattleActorChar)m_owner;
			if (to._0024tH() != null && to._0024tH() != (BattleActorBase)m_owner)
			{
				if (!BattleTeamTypeRelationship._0024HyA(m_compBasicCtx._0024gFC(), to._0024tH()._0024gFC()))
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
			if (!battleActorChar._0024YIC(to))
			{
				return 2000000;
			}
			if (_0024DjC(to) == int.MaxValue)
			{
				return 2000000;
			}
			if (_0024mW(to._0024uH()))
			{
				return 0;
			}
			int num2 = _0024LW(to._0024uH());
			if (num2 > 0 && battleActorChar._0024si())
			{
				num2 = 0;
			}
			int num3 = _0024DjC(to) + num + num2;
			return (num3 > 0) ? num3 : 0;
		}, null, out _1);
		if (!_1(list, _1))
		{
			list = m_compPathFind._0024GpC(battleGrid, battleGrid2, (DJNode dJNode, DJLink dJLink) =>
			{
				BattleGrid to = ((BattleGrid.GridLink)dJLink).m_to;
				if (_0024dl.Contains(to))
				{
					return 2000000;
				}
				int num = 0;
				BattleActorChar battleActorChar = (BattleActorChar)m_owner;
				if (to._0024tH() != null && to._0024tH() != (BattleActorBase)m_owner)
				{
					if (!BattleTeamTypeRelationship._0024HyA(m_compBasicCtx._0024gFC(), to._0024tH()._0024gFC()) && to != m_targetGrid)
					{
						if (!battleActorChar._0024JI())
						{
							return 2000000;
						}
						num = ((!battleActorChar._0024Ri()) ? 5 : (-3));
					}
					if (BattleTeamTypeRelationship._0024HyA(m_compBasicCtx._0024gFC(), to._0024tH()._0024gFC()))
					{
						num = 2;
					}
				}
				if (!battleActorChar._0024YIC(to))
				{
					return 2000000;
				}
				if (_0024gW(to) == int.MaxValue)
				{
					return 2000000;
				}
				if (_0024mW(to._0024uH()))
				{
					return 0;
				}
				int num2 = _0024LW(to._0024uH());
				if (num2 > 0 && battleActorChar._0024si())
				{
					num2 = 0;
				}
				int num3 = _0024gW(to) + num + num2;
				return (num3 > 0) ? num3 : 0;
			}, out _1);
		}
		m_targetGrid = null;
		return list;
	}

	private bool _0024cW(List<BattleGrid> _1, Grid2D _1)
	{
		bool result = false;
		List<BattleGridInfo4Move> source = _0024AjC();
		foreach (BattleGrid grid in _1)
		{
			if (Grid2D._0024Bfb(grid._0024DH(), _1))
			{
				if (grid._0024FH(m_owner as BattleActorChar) && source.Any((BattleGridInfo4Move battleGridInfo4Move) => battleGridInfo4Move.m_stayable && battleGridInfo4Move.m_battleGrid == grid))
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

	private bool _0024CW(List<BattleGrid> _1, Grid2D _1)
	{
		bool result = false;
		List<BattleGridInfo4Move> source = _0024AjC();
		foreach (BattleGrid grid in _1)
		{
			if (Grid2D._0024Bfb(grid._0024DH(), _1))
			{
				if (grid._0024gH(m_compCharCtx._0024xOC()) && source.Any((BattleGridInfo4Move battleGridInfo4Move) => battleGridInfo4Move.m_battleGrid == grid))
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

	public void _0024YpC(Grid2D _1)
	{
		m_env._0024fed(m_owner as BattleActorChar, _1);
		m_env._0024sZA(m_owner as BattleActorBase, _1);
		m_env._0024Cab();
	}

	public bool _0024ejC(int _1)
	{
		return _0024Fl.Contains(_1);
	}

	public void _0024bjC(int? _1 = null, string _1 = "")
	{
		if (!_1.HasValue)
		{
			m_cacheMovementPoint = null;
			m_movementPointCurr = _0024ajC();
		}
		else
		{
			m_movementPointCurr = _1.Value;
		}
		BattleActorChar battleActorChar = m_owner as BattleActorChar;
		if (_0024ejC(battleActorChar._0024MIC()) && battleActorChar._0024GFC() is BattleTeamPlayer battleTeamPlayer)
		{
			string text = battleTeamPlayer._0024EIA();
			int num = (m_movementPointCurrOfExtraMoveOrExtraAction.HasValue ? m_movementPointCurrOfExtraMoveOrExtraAction.Value : 0);
			DebugUtility._0024qdb("PROU-266695 ResetMovementPoint actorId:{0}, point:{1}, movePointCurr:{2}, movePointMax:{3}, playerCtx:{4} fromReason={5} extraMove={6}", battleActorChar._0024AFC(), _1, m_movementPointCurr, _0024ajC(), text, _1, num);
		}
	}

	public void _0024BjC()
	{
		m_cacheMovementPoint = _0024DPC();
	}

	public bool _0024cjC(Grid2D _1, bool _1 = true)
	{
		if (Grid2D._0024bfb(m_compBasicCtx._0024lFC(), _1))
		{
			return true;
		}
		BattleGrid battleGrid = m_env._0024tEd(_1);
		if (battleGrid == null)
		{
			return false;
		}
		if (_1 && !battleGrid._0024FH((BattleActorChar)m_owner))
		{
			return false;
		}
		m_env._0024fed((BattleActorChar)m_owner, battleGrid._0024DH(), null, false, true);
		return false;
	}

	public int _0024CjC()
	{
		MovePassThroughInfo movePassThroughInfo = m_owner._0024qsC()._0024vdd();
		if (movePassThroughInfo == null || movePassThroughInfo.m_path.Count == 0 || movePassThroughInfo.m_actorId != m_compBasicCtx._0024AFC())
		{
			return 0;
		}
		return movePassThroughInfo.m_path.Count - 1;
	}

	public int _0024djC()
	{
		return m_movementPointCost;
	}

	public void _0024zpC(int? _1 = null, bool _1 = false)
	{
		m_movementPointCurrOfExtraMoveOrExtraAction = _1;
		m_isMovementPointCurrOfExtraMoveOrExtraActionFromMax = _1.HasValue & _1;
	}

	public bool _0024ZpC(Grid2D _1, bool _1, List<BattleGrid> _1 = null, int _1 = 0, int? _1 = null, bool _1 = false)
	{
		if (Grid2D._0024bfb(m_compBasicCtx._0024lFC(), _1))
		{
			DebugUtility._0024qdb("Move failed, cur location:{0}, location:{1}, scene:{2}", m_compBasicCtx._0024lFC().ToString(), _1.ToString(), _0024el);
			return false;
		}
		BattleGrid battleGrid = m_env._0024tEd(_1);
		if (battleGrid == null)
		{
			DebugUtility._0024qdb("Move failed, destGrid == null, location:{0}, scene:{1}", _1.ToString(), _0024el);
			return false;
		}
		if (!battleGrid._0024FH((BattleActorChar)m_owner))
		{
			DebugUtility._0024qdb("Move failed, destGrid can not stay, location:{0}, scene:{1}", _1.ToString(), _0024el);
			return false;
		}
		if (_1 & _1)
		{
			List<BattleGridInfo4Move> list = _0024Tw();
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
				DebugUtility._0024qdb("Move failed, with cost failed, cur location:{0}, location:{1}, movePoint:{2}, scene:{3}", m_compBasicCtx._0024lFC().ToString(), _1.ToString(), _0024zIC(), _0024el);
				return false;
			}
		}
		int num = (_1.HasValue ? _1.Value : _0024zIC());
		List<BattleGrid> list2 = _0024Xw(m_compGridCtx._0024SFC(), battleGrid, num, (DJNode dJNode, DJLink dJLink) =>
		{
			BattleGrid to = ((BattleGrid.GridLink)dJLink).m_to;
			int num2 = 0;
			BattleActorChar battleActorChar2 = (BattleActorChar)m_owner;
			if (to._0024tH() != null && to._0024tH() != (BattleActorBase)m_owner)
			{
				if (!BattleTeamTypeRelationship._0024HyA(m_compBasicCtx._0024gFC(), to._0024tH()._0024gFC()))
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
			if (!battleActorChar2._0024YIC(to))
			{
				return 2000000;
			}
			if (_0024DjC(to) == int.MaxValue)
			{
				return 2000000;
			}
			if (_0024mW(to._0024uH()))
			{
				return 0;
			}
			int num3 = _0024LW(to._0024uH());
			if (num3 > 0 && battleActorChar2._0024si())
			{
				num3 = 0;
			}
			int num4 = _0024DjC(to) + num2 + num3;
			return (num4 > 0) ? num4 : 0;
		}, _1, out var _2);
		if (list2.Count == 0)
		{
			DebugUtility._0024qdb("Move failed, no path, cur location:{0}, location:{1}, scene:{2}", m_compBasicCtx._0024lFC().ToString(), _1.ToString(), _0024el);
			return false;
		}
		if (_1)
		{
			_0024lW(_2);
			m_movementPointCost = _2;
		}
		if (_1 > 0)
		{
			m_movementPointCurr = (_1.HasValue ? _1.Value : _0024ajC());
			_0024lW(_1);
			m_movementPointCost = _1;
		}
		if (!_1 && _1 == 0)
		{
			m_movementPointCurr = (_1.HasValue ? _1.Value : _0024ajC());
		}
		_0024kW(list2);
		m_env._0024Gfd(m_owner as BattleActorBase, list2);
		BattleActorChar battleActorChar = m_owner as BattleActorChar;
		if (_0024ejC(battleActorChar._0024MIC()) && battleActorChar._0024GFC() is BattleTeamPlayer battleTeamPlayer)
		{
			string text = battleTeamPlayer._0024EIA();
			DebugUtility._0024qdb("PROU-266695 Move actorId:{0}, path:{1}, playerCtx:{2}, realCost:{3}, movePointCurr:{4}, movePointCost:{5}, movePointMax:{6}, withCost:{7}", battleActorChar._0024AFC(), list2.ToString(','), text, _1, m_movementPointCurr, m_movementPointCost, _0024ajC(), _1);
		}
		return true;
	}

	public bool _0024aPC(Grid2D _1, bool _1, out List<BattleGrid> _1)
	{
		BattleGrid battleGrid = m_compGridCtx._0024tFC();
		_1 = new List<BattleGrid>();
		if (Grid2D._0024bfb(battleGrid._0024DH(), _1))
		{
			DebugUtility._0024qdb("GetMovePath4FutureFromOrg failed, orgGrid location:{0}, location:{1}, scene:{2}, curGrid:{3}, orgGrid2:{4}", battleGrid._0024DH(), _1, _0024el, m_compGridCtx._0024SFC(), m_compGridCtx._0024TFC());
			return false;
		}
		BattleGrid battleGrid2 = m_env._0024tEd(_1);
		if (battleGrid2 == null)
		{
			DebugUtility._0024qdb("GetMovePath4FutureFromOrg failed, destGrid == null, location:{0}, scene:{1}", _1.ToString(), _0024el);
			return false;
		}
		if (!battleGrid2._0024FH((BattleActorChar)m_owner))
		{
			DebugUtility._0024qdb("GetMovePath4FutureFromOrg failed, destGrid can not stay, location:{0}, scene:{1}", _1.ToString(), _0024el);
			return false;
		}
		_1 = _0024Xw(battleGrid, battleGrid2, _0024ajC(), (DJNode dJNode, DJLink dJLink) =>
		{
			BattleGrid to = ((BattleGrid.GridLink)dJLink).m_to;
			int num = 0;
			BattleActorChar battleActorChar = (BattleActorChar)m_owner;
			if (to._0024tH() != null && to._0024tH() != (BattleActorBase)m_owner)
			{
				if (!BattleTeamTypeRelationship._0024HyA(m_compBasicCtx._0024gFC(), to._0024tH()._0024gFC()))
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
			if (!battleActorChar._0024YIC(to))
			{
				return 2000000;
			}
			if (_0024DjC(to) == int.MaxValue)
			{
				return 2000000;
			}
			if (_0024mW(to._0024uH()))
			{
				return 0;
			}
			int num2 = _0024LW(to._0024uH());
			if (num2 > 0 && battleActorChar._0024si())
			{
				num2 = 0;
			}
			int num3 = _0024DjC(to) + num + num2;
			return (num3 > 0) ? num3 : 0;
		}, null, out var _);
		if (_1.Count == 0)
		{
			DebugUtility._0024qdb("GetMovePath4FutureFromOrg failed, no path, orgGrid location:{0}, location:{1}, scene:{2}", battleGrid._0024DH().ToString(), _1.ToString(), _0024el);
			return false;
		}
		return true;
	}

	private void _0024dW(BattleGrid _1)
	{
		BattleActorChar actorChar = _1._0024JH();
		if (actorChar == null)
		{
			return;
		}
		if (actorChar._0024LI())
		{
			throw new Exception("MoveCharToOtherPos exception: can not move giant");
		}
		List<BattleGrid> otherGridList = new List<BattleGrid>();
		Grid2D grid2D = new Grid2D(_1._0024DH().X, _1._0024DH().Y);
		GridUtility._0024ef(m_compMap._0024ceC(), grid2D, 1, (BattleGrid battleGrid2) =>
		{
			if (!otherGridList.Contains(battleGrid2) && battleGrid2 != actorChar._0024SFC() && actorChar._0024NI(battleGrid2))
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
		m_compMap._0024heC(actorChar, battleGrid._0024DH(), null, true, false);
		actorChar._0024XZA(actorChar, battleGrid._0024DH(), _1: true, 0, 0);
		actorChar._0024IiC(actorChar);
	}

	public void _0024APC(IEnumerable<GridPosition> _1, IList<ActionProcess> _1, int _1, bool _1 = false)
	{
		List<BattleGrid> list = new List<BattleGrid>();
		foreach (GridPosition item in _1)
		{
			list.Add(m_env._0024jzc(item.X, item.Y));
		}
		if (_1)
		{
			BattleGrid battleGrid = list.Last();
			_0024dW(battleGrid);
		}
		_0024KW(list, _1, _1: false, _1);
		m_env._0024Gfd(m_owner as BattleActorBase, list);
		m_compGridCtx._0024uFC();
		m_compGridCtx._0024vFC();
		m_compGridCtx._0024UFC();
	}

	public void _0024bPC(GridPosition _1, IList<ActionProcess> _1, int _1, bool _1 = false)
	{
		BattleGrid battleGrid = m_env._0024jzc(_1.X, _1.Y);
		List<BattleGrid> list = m_compPathFind._0024GpC(m_compGridCtx._0024SFC(), battleGrid, (DJNode dJNode, DJLink dJLink) =>
		{
			BattleGrid to = ((BattleGrid.GridLink)dJLink).m_to;
			int num = 0;
			BattleActorChar battleActorChar = (BattleActorChar)m_owner;
			if (to._0024tH() != null && to._0024tH() != (BattleActorBase)m_owner)
			{
				if (!BattleTeamTypeRelationship._0024HyA(m_compBasicCtx._0024gFC(), to._0024tH()._0024gFC()) && to != m_targetGrid)
				{
					if (!battleActorChar._0024JI())
					{
						return 2000000;
					}
					num = ((!battleActorChar._0024Ri()) ? 5 : (-3));
				}
				if (BattleTeamTypeRelationship._0024HyA(m_compBasicCtx._0024gFC(), to._0024tH()._0024gFC()))
				{
					num = 2;
				}
			}
			if (!battleActorChar._0024YIC(to))
			{
				return 2000000;
			}
			if (_0024DjC(to) == int.MaxValue)
			{
				return 2000000;
			}
			if (_0024mW(to._0024uH()))
			{
				return 0;
			}
			int num2 = _0024LW(to._0024uH());
			if (num2 > 0 && battleActorChar._0024si())
			{
				num2 = 0;
			}
			int num3 = _0024DjC(to) + num + num2;
			return (num3 > 0) ? num3 : 0;
		}, out var _);
		if (_1)
		{
			_0024dW(battleGrid);
		}
		_0024KW(list, _1, _1: false, _1);
		m_env._0024Gfd(m_owner as BattleActorBase, list);
		m_compGridCtx._0024uFC();
		m_compGridCtx._0024vFC();
		m_compGridCtx._0024UFC();
		DebugUtility._0024qdb("BattleActorCompMoveable.PureMove, position:{0}, CurGrid:{1}, OrgGrid:{2}, OrgGrid2:{3}", _1.LogString(), m_compGridCtx._0024SFC(), m_compGridCtx._0024tFC(), m_compGridCtx._0024TFC());
	}

	public void _0024BPC(GridPosition _1, IList<ActionProcess> _1, int _1, bool _1 = false)
	{
		BattleGrid battleGrid = m_env._0024jzc(_1.X, _1.Y);
		List<BattleGrid> list = m_compPathFind._0024GpC(m_compGridCtx._0024SFC(), battleGrid, (DJNode dJNode, DJLink dJLink) =>
		{
			BattleGrid to = ((BattleGrid.GridLink)dJLink).m_to;
			int num = 0;
			BattleActorChar battleActorChar = (BattleActorChar)m_owner;
			if (to._0024tH() != null && to._0024tH() != (BattleActorBase)m_owner)
			{
				if (!BattleTeamTypeRelationship._0024HyA(m_compBasicCtx._0024gFC(), to._0024tH()._0024gFC()) && to != m_targetGrid)
				{
					if (!battleActorChar._0024JI())
					{
						return 2000000;
					}
					num = ((!battleActorChar._0024Ri()) ? 5 : (-3));
				}
				if (BattleTeamTypeRelationship._0024HyA(m_compBasicCtx._0024gFC(), to._0024tH()._0024gFC()))
				{
					num = 2;
				}
			}
			if (!battleActorChar._0024YIC(to))
			{
				return 2000000;
			}
			if (_0024DjC(to) == int.MaxValue)
			{
				return 2000000;
			}
			if (_0024mW(to._0024uH()))
			{
				return 0;
			}
			int num2 = _0024LW(to._0024uH());
			if (num2 > 0 && battleActorChar._0024si())
			{
				num2 = 0;
			}
			int num3 = _0024DjC(to) + num + num2;
			return (num3 > 0) ? num3 : 0;
		}, out var _);
		if (_1)
		{
			_0024dW(battleGrid);
		}
		_0024KW(list, _1, _1: true, _1);
		m_env._0024Gfd(m_owner as BattleActorBase, list);
		m_compGridCtx._0024uFC();
		m_compGridCtx._0024vFC();
		m_compGridCtx._0024UFC();
		DebugUtility._0024qdb("BattleActorCompMoveable.PureMove, position:{0}, CurGrid:{1}, OrgGrid:{2}, OrgGrid2:{3}", _1.LogString(), m_compGridCtx._0024SFC(), m_compGridCtx._0024tFC(), m_compGridCtx._0024TFC());
	}

	public void _0024cPC()
	{
		m_env._0024Cab();
		m_env._0024RZA(m_owner as BattleActorBase);
		m_env._0024Cab();
	}

	public int _0024EjC()
	{
		if (Grid2D._0024Bfb(_0024El.m_lastCalcGrid, Grid2D.Null))
		{
			Grid2D grid2D = m_compGridCtx._0024SFC()._0024DH();
			if (Grid2D._0024Bfb(_0024El.m_lastCalcGrid, grid2D))
			{
				int num = Grid2D._0024afb(_0024El.m_lastCalcGrid, grid2D);
				_0024El.m_curActionFullMoveDistance += num;
				_0024El.m_lastCalcGrid = grid2D;
			}
		}
		return _0024El.m_curActionFullMoveDistance;
	}

	public int _0024fjC()
	{
		return _0024El.m_curActionActiveMoveDistance;
	}

	public void _0024CPC()
	{
		if (_0024El.m_clearDistance)
		{
			_0024El._0024NW();
		}
		Grid2D grid2D = m_compGridCtx._0024SFC()._0024DH();
		_0024El.m_oriGrid = m_compGridCtx._0024tFC()._0024DH();
		_0024El.m_beforeSkillGrid = grid2D;
		_0024El.m_lastCalcGrid = grid2D;
		int num = _0024CjC();
		_0024El.m_curActionFullMoveDistance += num;
		_0024El.m_curActionActiveMoveDistance += num;
	}

	public void _0024dPC()
	{
		_0024El.m_clearDistance = !m_compBasicCtx._0024IFC();
		Grid2D grid2D = m_compGridCtx._0024SFC()._0024DH();
		if (Grid2D._0024Bfb(_0024El.m_lastCalcGrid, grid2D))
		{
			int num = Grid2D._0024afb(_0024El.m_lastCalcGrid, grid2D);
			_0024El.m_curActionFullMoveDistance += num;
		}
	}

	public int _0024DPC()
	{
		return (int)(long)m_owner._0024tGd()._0024WfC();
	}

	public void _0024ePC()
	{
		m_movementPointCost = 0;
	}

	protected int _0024DW()
	{
		return (int)(long)m_owner._0024tGd()._0024xfC();
	}

	private bool _0024eW()
	{
		return m_compAction._0024mjC();
	}

	private int _0024EW()
	{
		return (int)(long)m_owner._0024QGd()._0024qFC(PropertiesId.PropertiesId_ActorFogVisualFieldAdd);
	}

	public MoveType _0024fW()
	{
		MoveType moveType = m_compCharCtx._0024xOC();
		switch (moveType)
		{
		case MoveType.MoveType_Fly:
			if (m_compBufContainer._0024WPC())
			{
				return MoveType.MoveType_FlyJump;
			}
			return MoveType.MoveType_Fly;
		case MoveType.MoveType_FlyJump:
			return MoveType.MoveType_FlyJump;
		case MoveType.MoveType_Walk:
			if (m_compBufContainer._0024WPC())
			{
				return MoveType.MoveType_Jump;
			}
			if (m_compBufContainer._0024VPC())
			{
				return MoveType.MoveType_QingKuang;
			}
			break;
		}
		if (moveType == MoveType.MoveType_QingKuang)
		{
			if (m_compBufContainer._0024WPC())
			{
				return MoveType.MoveType_Jump;
			}
			if (m_compBufContainer._0024wPC())
			{
				return MoveType.MoveType_Walk;
			}
		}
		return m_compCharCtx._0024xOC();
	}

	private GridType _0024FW(BattleGrid _1)
	{
		BattleActorFacilitie battleActorFacilitie = _1._0024fH();
		if (battleActorFacilitie != null)
		{
			foreach (ActorBufIgnoreFacility item in ((BattleActorChar)m_owner)._0024RgC<ActorBufIgnoreFacility>(BufFuncType.BufFuncType_IgnoreFacility))
			{
				if (item._0024Wp(battleActorFacilitie))
				{
					return _1._0024CH();
				}
			}
		}
		return _1._0024cH();
	}

	public int _0024DjC(BattleGrid _1)
	{
		ConfigDataBattleGridTypeInfo configDataBattleGridTypeInfo = ConfigDataLoader.Instance.GetConfigDataBattleGridTypeInfo((int)_0024FW(_1));
		MoveType moveType = _0024fW();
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

	protected int _0024gW(BattleGrid _1)
	{
		ConfigDataBattleGridTypeInfo configDataBattleGridTypeInfo = ConfigDataLoader.Instance.GetConfigDataBattleGridTypeInfo((int)_0024FW(_1));
		MoveType moveType = MoveType.MoveType_Walk;
		if (m_compCharCtx._0024yOC())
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

	protected int _0024GW(BattleGrid _1)
	{
		ConfigDataBattleGridTypeInfo configDataBattleGridTypeInfo = ConfigDataLoader.Instance.GetConfigDataBattleGridTypeInfo((int)_0024FW(_1));
		MoveType moveType = MoveType.MoveType_Walk;
		if (m_compCharCtx._0024yOC())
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

	protected int _0024hW(DJNode _1, DJLink _1)
	{
		BattleGrid to = ((BattleGrid.GridLink)_1).m_to;
		int num = 0;
		BattleActorChar battleActorChar = (BattleActorChar)m_owner;
		if (to._0024tH() != null && to._0024tH() != (BattleActorBase)m_owner)
		{
			if (!BattleTeamTypeRelationship._0024HyA(m_compBasicCtx._0024gFC(), to._0024tH()._0024gFC()))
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
		if (!battleActorChar._0024YIC(to))
		{
			return 2000000;
		}
		if (_0024DjC(to) == int.MaxValue)
		{
			return 2000000;
		}
		if (_0024mW(to._0024uH()))
		{
			return 0;
		}
		int num2 = _0024LW(to._0024uH());
		if (num2 > 0 && battleActorChar._0024si())
		{
			num2 = 0;
		}
		int num3 = _0024DjC(to) + num + num2;
		if (num3 <= 0)
		{
			return 0;
		}
		return num3;
	}

	protected int _0024HW(DJNode _1, DJLink _1)
	{
		BattleGrid to = ((BattleGrid.GridLink)_1).m_to;
		int num = 0;
		BattleActorChar battleActorChar = (BattleActorChar)m_owner;
		if (to._0024tH() != null && to._0024tH() != (BattleActorBase)m_owner)
		{
			if (!BattleTeamTypeRelationship._0024HyA(m_compBasicCtx._0024gFC(), to._0024tH()._0024gFC()) && to != m_targetGrid)
			{
				if (!battleActorChar._0024JI())
				{
					return 2000000;
				}
				num = ((!battleActorChar._0024Ri()) ? 5 : (-3));
			}
			if (BattleTeamTypeRelationship._0024HyA(m_compBasicCtx._0024gFC(), to._0024tH()._0024gFC()))
			{
				num = 2;
			}
		}
		if (!battleActorChar._0024YIC(to))
		{
			return 2000000;
		}
		if (_0024DjC(to) == int.MaxValue)
		{
			return 2000000;
		}
		if (_0024mW(to._0024uH()))
		{
			return 0;
		}
		int num2 = _0024LW(to._0024uH());
		if (num2 > 0 && battleActorChar._0024si())
		{
			num2 = 0;
		}
		int num3 = _0024DjC(to) + num + num2;
		if (num3 <= 0)
		{
			return 0;
		}
		return num3;
	}

	protected int _0024iW(DJNode _1, DJLink _1)
	{
		BattleGrid to = ((BattleGrid.GridLink)_1).m_to;
		if (_0024dl.Contains(to))
		{
			return 2000000;
		}
		int num = 0;
		BattleActorChar battleActorChar = (BattleActorChar)m_owner;
		if (to._0024tH() != null && to._0024tH() != (BattleActorBase)m_owner)
		{
			if (!BattleTeamTypeRelationship._0024HyA(m_compBasicCtx._0024gFC(), to._0024tH()._0024gFC()) && to != m_targetGrid)
			{
				if (!battleActorChar._0024JI())
				{
					return 2000000;
				}
				num = ((!battleActorChar._0024Ri()) ? 5 : (-3));
			}
			if (BattleTeamTypeRelationship._0024HyA(m_compBasicCtx._0024gFC(), to._0024tH()._0024gFC()))
			{
				num = 2;
			}
		}
		if (!battleActorChar._0024YIC(to))
		{
			return 2000000;
		}
		if (_0024gW(to) == int.MaxValue)
		{
			return 2000000;
		}
		if (_0024mW(to._0024uH()))
		{
			return 0;
		}
		int num2 = _0024LW(to._0024uH());
		if (num2 > 0 && battleActorChar._0024si())
		{
			num2 = 0;
		}
		int num3 = _0024gW(to) + num + num2;
		if (num3 <= 0)
		{
			return 0;
		}
		return num3;
	}

	protected int _0024IW(DJNode _1, DJLink _1)
	{
		return 0;
	}

	protected int _0024jW(DJNode _1, DJLink _1)
	{
		return 1;
	}

	protected int _0024JW(DJNode _1, DJLink _1)
	{
		_ = ((BattleGrid.GridLink)_1).m_to;
		int num = 0;
		_ = (BattleActorChar)m_owner;
		return 990 + num;
	}

	protected void _0024kW(IEnumerable<BattleGrid> _1, int _1 = 0)
	{
		((BattleActorBase)m_owner)._0024Cab();
		ActionProcessMove actionProcessMove = ProcessFactory._0024QZA<ActionProcessMove>(ProcessType.ProcessType_Move);
		actionProcessMove.m_owner = (BattleActorBase)m_owner;
		actionProcessMove.m_path.AddRange(_1);
		actionProcessMove.m_moveType = _1;
		m_env._0024YDC(actionProcessMove);
		((BattleActorBase)m_owner)._0024Cab();
	}

	protected void _0024KW(IEnumerable<BattleGrid> _1, IList<ActionProcess> _1, bool _1, int _1 = 0)
	{
		if (_1 != null)
		{
			ActionProcessMove actionProcessMove = ProcessFactory._0024QZA<ActionProcessMove>(ProcessType.ProcessType_Move);
			actionProcessMove.m_owner = (BattleActorBase)m_owner;
			actionProcessMove.m_path.AddRange(_1);
			actionProcessMove.m_isBack = _1;
			actionProcessMove.m_moveType = _1;
			_1.Add(actionProcessMove);
		}
	}

	protected void _0024lW(int _1)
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
		if (_0024ejC(battleActorChar._0024MIC()) && battleActorChar._0024GFC() is BattleTeamPlayer battleTeamPlayer)
		{
			string text = battleTeamPlayer._0024EIA();
			DebugUtility._0024qdb("PROU-266695 DecMovementPoint actorId:{0}, oldValue:{1}, newValue:{2}, movePointMax:{3}, playerCtx:{4}", battleActorChar._0024AFC(), movementPointCurr, m_movementPointCurr, _0024ajC(), text);
		}
	}

	private int _0024LW(IEnumerable<ZocInfo> _1)
	{
		int num = 0;
		foreach (ZocInfo item in _1)
		{
			ConfigDataZocInfo configDataZocInfo = ConfigDataLoader.Instance.GetConfigDataZocInfo(item.m_zocCfgId);
			if (configDataZocInfo != null && configDataZocInfo.Type == ZocType.ZocType_CostMoreMovePoint && (configDataZocInfo.ValidTargetFilterId <= 0 || ActorBufTargetFilter._0024vT(item.m_zocSrcActor, (BattleActorBase)m_owner, configDataZocInfo.ValidTargetFilterId, item.m_zocSrcBuf)))
			{
				num += configDataZocInfo.CostAddForValidTarget;
			}
		}
		return MathUtility.Clamp(num, -1000, 2000);
	}

	private bool _0024mW(IEnumerable<ZocInfo> _1)
	{
		bool result = false;
		foreach (ZocInfo item in _1)
		{
			ConfigDataZocInfo configDataZocInfo = ConfigDataLoader.Instance.GetConfigDataZocInfo(item.m_zocCfgId);
			if (configDataZocInfo != null && configDataZocInfo.Type == ZocType.ZocType_CostNoMovePoint && (configDataZocInfo.ValidTargetFilterId <= 0 || ActorBufTargetFilter._0024vT(item.m_zocSrcActor, (BattleActorBase)m_owner, configDataZocInfo.ValidTargetFilterId, item.m_zocSrcBuf)))
			{
				result = true;
				break;
			}
		}
		return result;
	}
}
