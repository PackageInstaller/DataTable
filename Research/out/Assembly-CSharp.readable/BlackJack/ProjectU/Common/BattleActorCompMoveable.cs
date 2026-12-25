using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.PathFinding;
using BlackJack.UtilityTools;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class BattleActorCompMoveable(IBattleActorCompOwner p1) : BattleActorCompBase(p1), IBattleActorCompMoveable, IBattleActorComp, ICommonActorComp, IBattleActorMoveable
{
	private struct CurActionFullMoveDistanceInfo
	{
		public int m_curActionFullMoveDistance;

		public int m_curActionActiveMoveDistance;

		public Grid2D m_oriGrid;

		public Grid2D m_beforeSkillGrid;

		public Grid2D m_lastCalcGrid;

		public bool m_clearDistance;

		public void _0024pW()
		{
			m_curActionFullMoveDistance = 0;
			m_curActionActiveMoveDistance = 0;
			m_oriGrid = Grid2D.Null;
			m_beforeSkillGrid = Grid2D.Null;
			m_lastCalcGrid = Grid2D.Null;
			m_clearDistance = false;
		}
	}

	private List<BattleGridInfo4Move> _0024Cl = new List<BattleGridInfo4Move>();

	private List<BattleGridInfo4Move> _0024dl = new List<BattleGridInfo4Move>();

	private HashSet<BattleGrid> _0024Dl = new HashSet<BattleGrid>();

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

	private const int _0024el = 2000000;

	private int _0024El;

	protected int? m_cacheMovementPoint;

	private CurActionFullMoveDistanceInfo _0024fl;

	protected BattleGrid m_targetGrid;

	private static readonly List<BufFuncType> _0024Fl = new List<BufFuncType>
	{
		BufFuncType.BufFuncType_MovementLimit,
		BufFuncType.BufFuncType_MovementLimitToSpecialActor,
		BufFuncType.BufFuncType_MovementLimitBySpecialActor
	};

	private static readonly List<int> _0024gl = new List<int> { 100108600, 100250600, 100140200, 100104700, 100106000, 100115300, 100115100 };

	protected IBattleActorCharCompOwner OwnerChar => (IBattleActorCharCompOwner)m_owner;

	public override bool _0024BoC()
	{
		if (!base._0024BoC())
		{
			return false;
		}
		return true;
	}

	public override bool _0024coC()
	{
		if (!base._0024coC())
		{
			return false;
		}
		m_compPropertiesCalc = OwnerChar._0024qtC();
		m_compCharCtx = OwnerChar._0024JtC();
		m_compPathFind = OwnerChar._0024rtC();
		m_compGridCtx = OwnerChar._0024QtC();
		m_compBufContainer = m_owner._0024stC();
		m_compMap = ((IBattleCompOwner)((IBattleActorCharCompOwner)m_owner)._0024OtC())._0024SDd();
		m_compAction = OwnerChar._0024ntC();
		_0024El = ((IBattleCompOwner)m_owner._0024OtC())._0024rDd()._0024yeC().ID;
		m_compBasic = OwnerChar._0024UHd();
		_0024xJC(null, "PostInit");
		_0024fl._0024pW();
		return true;
	}

	public bool _0024UJC(BattleGrid p1)
	{
		foreach (ActorBufBase item in m_compBufContainer._0024qhC(_0024Fl))
		{
			if (item is IActorBufMovementLimit actorBufMovementLimit && !actorBufMovementLimit._0024wMC(p1))
			{
				return false;
			}
		}
		if (((BattleActorChar)m_owner)._0024EKC() && !m_compMap._0024FfC().Contains(p1))
		{
			return false;
		}
		return true;
	}

	public int _0024vJC()
	{
		if (m_compCharCtx._0024yPC())
		{
			return 0;
		}
		if (m_movementPointCurrOfExtraMoveOrExtraAction.HasValue)
		{
			return m_movementPointCurrOfExtraMoveOrExtraAction.Value;
		}
		return m_movementPointCurr;
	}

	public int _0024VJC()
	{
		if (m_compCharCtx._0024yPC())
		{
			return 0;
		}
		return m_movementPointCurr;
	}

	public int _0024wJC()
	{
		if (m_compCharCtx._0024yPC())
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
		return _0024cQC();
	}

	public int _0024Uw()
	{
		if (m_compCharCtx._0024yPC())
		{
			return 0;
		}
		return _0024fW();
	}

	public List<BattleGridInfo4Move> _0024WJC()
	{
		return _0024SqC(null);
	}

	private List<BattleGridInfo4Move> _0024vw()
	{
		return _0024tqC();
	}

	public List<BattleGridInfo4Move> _0024SqC(Grid2D? p1)
	{
		return _0024Vw(p1, _0024vJC());
	}

	public List<BattleGridInfo4Move> _0024tqC()
	{
		return _0024Vw(null, _0024wJC());
	}

	private List<BattleGridInfo4Move> _0024Vw(Grid2D? p1, int p2, bool p3 = false)
	{
		Grid2D p4;
		if (p1.HasValue)
		{
			p4 = p1.Value;
		}
		else
		{
			p4 = ((m_compGridCtx._0024OGC() == null) ? m_compGridCtx._0024oGC()._0024DH() : m_compGridCtx._0024OGC()._0024DH());
		}
		_0024ww(p4, p2, p3, ref _0024Cl);
		return _0024Cl;
	}

	private void _0024ww(Grid2D p1, int p2, bool p3, ref List<BattleGridInfo4Move> p4)
	{
		p4.Clear();
		BattleGrid battleGrid = m_env._0024vFd(p1);
		if (battleGrid == null)
		{
			return;
		}
		if (!p3 && _0024FW())
		{
			BattleGridInfo4Move item = new BattleGridInfo4Move
			{
				m_battleGrid = battleGrid,
				m_stayable = true
			};
			p4.Add(item);
			return;
		}
		List<BattleGrid> list = m_compPathFind._0024DqC(battleGrid, p2, (DJNode dJNode, DJLink dJLink) =>
		{
			BattleGrid to = ((BattleGrid.GridLink)dJLink).m_to;
			int num = 0;
			BattleActorChar battleActorChar = (BattleActorChar)m_owner;
			if (to._0024tH() != null && to._0024tH() != (BattleActorBase)m_owner)
			{
				if (!BattleTeamTypeRelationship._0024BYA(m_compBasicCtx._0024BGC(), to._0024tH()._0024BGC()))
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
			if (!battleActorChar._0024UJC(to))
			{
				return 2000000;
			}
			if (_0024ZJC(to) == int.MaxValue)
			{
				return 2000000;
			}
			if (_0024NW(to._0024uH()))
			{
				return 0;
			}
			int num2 = _0024nW(to._0024uH());
			if (num2 > 0 && battleActorChar._0024si())
			{
				num2 = 0;
			}
			int num3 = _0024ZJC(to) + num + num2;
			return (num3 > 0) ? num3 : 0;
		});
		if (_0024xw())
		{
			foreach (KeyValuePair<BattleGrid, int> item3 in _0024Zw(p1, list, p2))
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
			p4.Add(item2);
		}
	}

	private bool _0024Ww()
	{
		return m_movementPointCurrOfExtraMoveOrExtraAction.HasValue;
	}

	private bool _0024xw()
	{
		if (m_movementPointCurrOfExtraMoveOrExtraAction.HasValue)
		{
			if (m_isMovementPointCurrOfExtraMoveOrExtraActionFromMax && m_movementPointCurrOfExtraMoveOrExtraAction.Value > 0)
			{
				return m_compBasic._0024ZgC() == CareerType.CareerType_Rider;
			}
			return false;
		}
		return true;
	}

	private int _0024Xw()
	{
		int num = 0;
		foreach (ActorBufBase item in m_compBufContainer._0024ohC<ActorBufBase>(BufFuncType.BufFuncType_MoveableExtraGrid))
		{
			if (item._0024WlC() && item is ActorBufMoveableExtraGrid actorBufMoveableExtraGrid)
			{
				num += actorBufMoveableExtraGrid._0024GP();
			}
		}
		return num;
	}

	private bool _0024yw(BattleGrid p1, BattleGrid p2, List<BattleGrid> p3, out List<BattleGrid> p4, out int p5)
	{
		p4 = new List<BattleGrid>();
		p5 = 0;
		if (p1 == null || p2 == null)
		{
			return false;
		}
		Grid2D p6 = p1._0024DH();
		Grid2D p7 = p2._0024DH();
		if (Grid2D._0024hFb(p6, p7) || (p6.X != p7.X && p6.Y != p7.Y))
		{
			return false;
		}
		int num = Math.Sign(p7.X - p6.X);
		int num2 = Math.Sign(p7.Y - p6.Y);
		int num3 = Grid2D._0024gFb(p6, p7);
		BattleGrid battleGrid = p1;
		p4.Add(p1);
		for (int i = 0; i < num3; i++)
		{
			Grid2D grid2D = battleGrid._0024DH();
			Grid2D p8 = new Grid2D(grid2D.X + num, grid2D.Y + num2);
			BattleGrid battleGrid2 = m_env._0024vFd(p8);
			if (battleGrid2 == null || battleGrid.m_links == null)
			{
				p4.Clear();
				p5 = 0;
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
				p4.Clear();
				p5 = 0;
				return false;
			}
			if (p3 != null && p3.Count > 0 && !p3.Contains(battleGrid2))
			{
				p4.Clear();
				p5 = 0;
				return false;
			}
			int num4 = _0024IW(battleGrid, gridLink);
			if (num4 >= 2000000)
			{
				p4.Clear();
				p5 = 0;
				return false;
			}
			p5 += num4;
			battleGrid = battleGrid2;
			p4.Add(battleGrid2);
		}
		return battleGrid == p2;
	}

	private bool _0024Yw(BattleGrid p1, BattleGrid p2, int p3, List<BattleGrid> p4, out List<BattleGrid> p5, out int p6)
	{
		p5 = new List<BattleGrid>();
		p6 = 0;
		if (!_0024xw())
		{
			return false;
		}
		int num = _0024Xw();
		if (num <= 0 || !_0024yw(p1, p2, p4, out p5, out p6))
		{
			return false;
		}
		long num2 = (long)p3 + (long)num;
		if (p6 > p3)
		{
			return p6 <= num2;
		}
		return false;
	}

	private List<BattleGrid> _0024zw(BattleGrid p1, BattleGrid p2, int p3, Func<DJNode, DJLink, int> p4, List<BattleGrid> p5, out int p6)
	{
		Func<DJNode, DJLink, int> p7 = p4;
		if (p5 != null && p5.Count > 0)
		{
			p7 = (DJNode dJNode, DJLink dJLink) =>
			{
				BattleGrid to = ((BattleGrid.GridLink)dJLink).m_to;
				return (!p5.Contains(to) || !dJNode.m_links.Contains(dJLink)) ? int.MaxValue : p4(dJNode, dJLink);
			};
		}
		List<BattleGrid> list = m_compPathFind._0024fqC(p1, p2, p7, out p6);
		if (list.Count > 0 && p6 <= p3)
		{
			return list;
		}
		if (_0024Yw(p1, p2, p3, p5, out var p8, out var p9))
		{
			p6 = p9;
			return p8;
		}
		return list;
	}

	private IEnumerable<KeyValuePair<BattleGrid, int>> _0024Zw(Grid2D p1, IEnumerable<BattleGrid> p2, int p3)
	{
		List<KeyValuePair<BattleGrid, int>> list = new List<KeyValuePair<BattleGrid, int>>();
		int num = _0024Xw();
		if (num <= 0)
		{
			return list;
		}
		BattleGrid battleGrid = m_env._0024vFd(p1);
		if (battleGrid == null)
		{
			return list;
		}
		int num2 = p3 + num;
		foreach (BattleGrid item in ActorBufHelper._0024tp((BattleActorChar)m_owner, p1, p2, num))
		{
			if (_0024yw(battleGrid, item, null, out var _, out var p5) && p5 <= num2)
			{
				list.Add(new KeyValuePair<BattleGrid, int>(item, p5));
			}
		}
		if (_0024aW())
		{
			return _0024bW(list);
		}
		return list;
	}

	private bool _0024aW()
	{
		if (m_compBufContainer._0024PhC(_0024Fl).Count > 0)
		{
			return true;
		}
		return ((BattleActorChar)m_owner)._0024EKC();
	}

	private IEnumerable<BattleGrid> _0024AW(IEnumerable<BattleGrid> p1)
	{
		foreach (BattleGrid item in p1)
		{
			if (_0024UJC(item))
			{
				yield return item;
			}
		}
	}

	private IEnumerable<KeyValuePair<BattleGrid, int>> _0024bW(List<KeyValuePair<BattleGrid, int>> p1)
	{
		foreach (KeyValuePair<BattleGrid, int> item in p1)
		{
			if (_0024UJC(item.Key))
			{
				yield return item;
			}
		}
	}

	private IEnumerable<BattleGridInfo4Move> _0024BW()
	{
		_0024ww(m_compBasicCtx._0024GGC(), _0024vJC(), p3: false, ref _0024dl);
		return _0024dl;
	}

	public void _0024cW()
	{
		_0024dl.Clear();
	}

	public IEnumerable<BattleGrid> _0024TqC(Grid2D? p1 = null)
	{
		p1 = p1 ?? new Grid2D?(m_compBasicCtx._0024GGC());
		BattleGrid battleGrid = m_env._0024vFd(p1.Value);
		if (battleGrid == null)
		{
			return null;
		}
		List<BattleGrid> list = new List<BattleGrid>();
		if (_0024FW())
		{
			list.Add(battleGrid);
			return list;
		}
		foreach (BattleGrid item in m_compPathFind._0024DqC(battleGrid, _0024vJC(), (DJNode dJNode, DJLink dJLink) =>
		{
			BattleGrid to = ((BattleGrid.GridLink)dJLink).m_to;
			int num = 0;
			BattleActorChar battleActorChar = (BattleActorChar)m_owner;
			if (to._0024tH() != null && to._0024tH() != (BattleActorBase)m_owner)
			{
				if (!BattleTeamTypeRelationship._0024BYA(m_compBasicCtx._0024BGC(), to._0024tH()._0024BGC()))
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
			if (!battleActorChar._0024UJC(to))
			{
				return 2000000;
			}
			if (_0024ZJC(to) == int.MaxValue)
			{
				return 2000000;
			}
			if (_0024NW(to._0024uH()))
			{
				return 0;
			}
			int num2 = _0024nW(to._0024uH());
			if (num2 > 0 && battleActorChar._0024si())
			{
				num2 = 0;
			}
			int num3 = _0024ZJC(to) + num + num2;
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

	public IEnumerable<BattleGrid> _0024uqC(Grid2D? p1 = null)
	{
		p1 = p1 ?? new Grid2D?(m_compGridCtx._0024oGC()._0024DH());
		BattleGrid battleGrid = m_env._0024vFd(p1.Value);
		if (battleGrid == null)
		{
			return null;
		}
		int p2 = 0;
		List<BattleGrid> list = null;
		if (m_compMap._0024EfC() == BattleFogVisualFieldRuleType.ByMaxMovepoint)
		{
			p2 = ((_0024vJC() > _0024wJC()) ? _0024vJC() : _0024wJC());
			p2 = ((p2 < 3000) ? 3000 : p2);
		}
		else if (m_compMap._0024EfC() == BattleFogVisualFieldRuleType.FixByCareerType)
		{
			p2 = ((m_compBasic._0024ZgC() == CareerType.CareerType_Assassin) ? 5000 : 3000);
		}
		else if (m_compMap._0024EfC() == BattleFogVisualFieldRuleType.ModifyByBuf)
		{
			p2 = 1000 + _0024gW();
			list = m_compBufContainer._0024NrC();
		}
		List<BattleGrid> list2 = m_compPathFind._0024DqC(battleGrid, p2, (DJNode dJNode, DJLink dJLink) =>
		{
			_ = ((BattleGrid.GridLink)dJLink).m_to;
			int num = 0;
			_ = (BattleActorChar)m_owner;
			return 990 + num;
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

	public IEnumerable<KeyValuePair<BattleGrid, int>> _0024UqC(Grid2D? p1 = null)
	{
		p1 = p1 ?? new Grid2D?(m_compBasicCtx._0024GGC());
		BattleGrid battleGrid = m_env._0024vFd(p1.Value);
		if (battleGrid == null)
		{
			return null;
		}
		if (_0024FW())
		{
			return new List<KeyValuePair<BattleGrid, int>>
			{
				new KeyValuePair<BattleGrid, int>(battleGrid, 0)
			};
		}
		List<KeyValuePair<BattleGrid, int>> list = m_compPathFind._0024eqC(battleGrid, _0024vJC(), (DJNode dJNode, DJLink dJLink) =>
		{
			BattleGrid to = ((BattleGrid.GridLink)dJLink).m_to;
			int num = 0;
			BattleActorChar battleActorChar = (BattleActorChar)m_owner;
			if (to._0024tH() != null && to._0024tH() != (BattleActorBase)m_owner)
			{
				if (!BattleTeamTypeRelationship._0024BYA(m_compBasicCtx._0024BGC(), to._0024tH()._0024BGC()))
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
			if (!battleActorChar._0024UJC(to))
			{
				return 2000000;
			}
			if (_0024ZJC(to) == int.MaxValue)
			{
				return 2000000;
			}
			if (_0024NW(to._0024uH()))
			{
				return 0;
			}
			int num2 = _0024nW(to._0024uH());
			if (num2 > 0 && battleActorChar._0024si())
			{
				num2 = 0;
			}
			int num3 = _0024ZJC(to) + num + num2;
			return (num3 > 0) ? num3 : 0;
		});
		if (_0024xw())
		{
			IEnumerable<KeyValuePair<BattleGrid, int>> collection = _0024Zw(p1.Value, list.Select((KeyValuePair<BattleGrid, int> keyValuePair) => keyValuePair.Key), _0024vJC());
			list.AddRange(collection);
		}
		list.RemoveAll((KeyValuePair<BattleGrid, int> keyValuePair) => !keyValuePair.Key._0024FH((BattleActorChar)m_owner));
		return list;
	}

	public IEnumerable<KeyValuePair<BattleGrid, int>> _0024vqC(Grid2D? p1 = null)
	{
		p1 = p1 ?? new Grid2D?(m_compBasicCtx._0024GGC());
		BattleGrid battleGrid = m_env._0024vFd(p1.Value);
		if (battleGrid == null)
		{
			return null;
		}
		if (_0024FW())
		{
			return new List<KeyValuePair<BattleGrid, int>>
			{
				new KeyValuePair<BattleGrid, int>(battleGrid, 0)
			};
		}
		List<KeyValuePair<BattleGrid, int>> list = m_compPathFind._0024EqC(battleGrid, (DJNode dJNode, DJLink dJLink) =>
		{
			BattleGrid to = ((BattleGrid.GridLink)dJLink).m_to;
			int num = 0;
			BattleActorChar battleActorChar = (BattleActorChar)m_owner;
			if (to._0024tH() != null && to._0024tH() != (BattleActorBase)m_owner)
			{
				if (!BattleTeamTypeRelationship._0024BYA(m_compBasicCtx._0024BGC(), to._0024tH()._0024BGC()))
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
			if (!battleActorChar._0024UJC(to))
			{
				return 2000000;
			}
			if (_0024ZJC(to) == int.MaxValue)
			{
				return 2000000;
			}
			if (_0024NW(to._0024uH()))
			{
				return 0;
			}
			int num2 = _0024nW(to._0024uH());
			if (num2 > 0 && battleActorChar._0024si())
			{
				num2 = 0;
			}
			int num3 = _0024ZJC(to) + num + num2;
			return (num3 > 0) ? num3 : 0;
		});
		list.RemoveAll((KeyValuePair<BattleGrid, int> keyValuePair) => !keyValuePair.Key._0024FH((BattleActorChar)m_owner));
		return list;
	}

	public IEnumerable<BattleGrid> _0024CW(Grid2D? p1 = null)
	{
		return null;
	}

	public IEnumerable<BattleGrid> _0024VqC(Grid2D p1, Grid2D p2)
	{
		int p3;
		return _0024wqC(p1, p2, out p3);
	}

	public IEnumerable<BattleGrid> _0024wqC(Grid2D p1, Grid2D p2, out int p3)
	{
		BattleGrid battleGrid = m_env._0024vFd(p1);
		BattleGrid battleGrid2 = m_env._0024vFd(p2);
		if (battleGrid == null || battleGrid2 == null)
		{
			p3 = 0;
			return EnumerableEmptyRefs.EmptyGridLst;
		}
		m_targetGrid = battleGrid2;
		List<BattleGrid> result = _0024zw(battleGrid, battleGrid2, _0024wJC(), (DJNode dJNode, DJLink dJLink) =>
		{
			BattleGrid to = ((BattleGrid.GridLink)dJLink).m_to;
			int num = 0;
			BattleActorChar battleActorChar = (BattleActorChar)m_owner;
			if (to._0024tH() != null && to._0024tH() != (BattleActorBase)m_owner)
			{
				if (!BattleTeamTypeRelationship._0024BYA(m_compBasicCtx._0024BGC(), to._0024tH()._0024BGC()))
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
			if (!battleActorChar._0024UJC(to))
			{
				return 2000000;
			}
			if (_0024ZJC(to) == int.MaxValue)
			{
				return 2000000;
			}
			if (_0024NW(to._0024uH()))
			{
				return 0;
			}
			int num2 = _0024nW(to._0024uH());
			if (num2 > 0 && battleActorChar._0024si())
			{
				num2 = 0;
			}
			int num3 = _0024ZJC(to) + num + num2;
			return (num3 > 0) ? num3 : 0;
		}, null, out p3);
		m_targetGrid = null;
		return result;
	}

	public List<BattleGrid> _0024WqC(Grid2D p1, Grid2D p2, out int p3)
	{
		int p4 = m_env._0024CEd();
		ConfigDataBattleSceneAiFindPathVersionInfo configDataBattleSceneAiFindPathVersionInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneAiFindPathVersionInfo(p4);
		if (configDataBattleSceneAiFindPathVersionInfo == null || configDataBattleSceneAiFindPathVersionInfo.AiFindPathVersion == 0)
		{
			return _0024dW(p1, p2, out p3, (List<BattleGrid> list, Grid2D p5) =>
			{
				bool result = false;
				List<BattleGridInfo4Move> source = _0024WJC();
				foreach (BattleGrid grid in list)
				{
					if (Grid2D._0024HFb(grid._0024DH(), p5))
					{
						if (grid._0024FH(m_owner as BattleActorChar) && source.Any((BattleGridInfo4Move battleGridInfo4Move) => battleGridInfo4Move.m_stayable && battleGridInfo4Move.m_battleGrid == grid))
						{
							result = true;
						}
						else
						{
							_0024Dl.Add(grid);
						}
					}
				}
				return result;
			});
		}
		return _0024dW(p1, p2, out p3, (List<BattleGrid> list, Grid2D p5) =>
		{
			bool result = false;
			List<BattleGridInfo4Move> source = _0024WJC();
			foreach (BattleGrid grid in list)
			{
				if (Grid2D._0024HFb(grid._0024DH(), p5))
				{
					if (grid._0024gH(m_compCharCtx._0024VPC()) && source.Any((BattleGridInfo4Move battleGridInfo4Move) => battleGridInfo4Move.m_battleGrid == grid))
					{
						result = true;
					}
					else
					{
						_0024Dl.Add(grid);
					}
				}
			}
			return result;
		});
	}

	private List<BattleGrid> _0024dW(Grid2D p1, Grid2D p2, out int p3, Func<List<BattleGrid>, Grid2D, bool> p4)
	{
		_0024Dl.Clear();
		BattleGrid battleGrid = m_env._0024vFd(p1);
		BattleGrid p5 = (m_targetGrid = m_env._0024vFd(p2));
		if (_0024FW())
		{
			p3 = 0;
			return new List<BattleGrid> { battleGrid };
		}
		List<BattleGrid> list = _0024zw(battleGrid, p5, _0024vJC(), (DJNode dJNode, DJLink dJLink) =>
		{
			BattleGrid to = ((BattleGrid.GridLink)dJLink).m_to;
			int num = 0;
			BattleActorChar battleActorChar = (BattleActorChar)m_owner;
			if (to._0024tH() != null && to._0024tH() != (BattleActorBase)m_owner)
			{
				if (!BattleTeamTypeRelationship._0024BYA(m_compBasicCtx._0024BGC(), to._0024tH()._0024BGC()))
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
			if (!battleActorChar._0024UJC(to))
			{
				return 2000000;
			}
			if (_0024ZJC(to) == int.MaxValue)
			{
				return 2000000;
			}
			if (_0024NW(to._0024uH()))
			{
				return 0;
			}
			int num2 = _0024nW(to._0024uH());
			if (num2 > 0 && battleActorChar._0024si())
			{
				num2 = 0;
			}
			int num3 = _0024ZJC(to) + num + num2;
			return (num3 > 0) ? num3 : 0;
		}, null, out p3);
		if (!p4(list, p1))
		{
			list = m_compPathFind._0024fqC(battleGrid, p5, (DJNode dJNode, DJLink dJLink) =>
			{
				BattleGrid to = ((BattleGrid.GridLink)dJLink).m_to;
				if (_0024Dl.Contains(to))
				{
					return 2000000;
				}
				int num = 0;
				BattleActorChar battleActorChar = (BattleActorChar)m_owner;
				if (to._0024tH() != null && to._0024tH() != (BattleActorBase)m_owner)
				{
					if (!BattleTeamTypeRelationship._0024BYA(m_compBasicCtx._0024BGC(), to._0024tH()._0024BGC()) && to != m_targetGrid)
					{
						if (!battleActorChar._0024JI())
						{
							return 2000000;
						}
						num = ((!battleActorChar._0024Ri()) ? 5 : (-3));
					}
					if (BattleTeamTypeRelationship._0024BYA(m_compBasicCtx._0024BGC(), to._0024tH()._0024BGC()))
					{
						num = 2;
					}
				}
				if (!battleActorChar._0024UJC(to))
				{
					return 2000000;
				}
				if (_0024HW(to) == int.MaxValue)
				{
					return 2000000;
				}
				if (_0024NW(to._0024uH()))
				{
					return 0;
				}
				int num2 = _0024nW(to._0024uH());
				if (num2 > 0 && battleActorChar._0024si())
				{
					num2 = 0;
				}
				int num3 = _0024HW(to) + num + num2;
				return (num3 > 0) ? num3 : 0;
			}, out p3);
		}
		m_targetGrid = null;
		return list;
	}

	private bool _0024DW(List<BattleGrid> p1, Grid2D p2)
	{
		bool result = false;
		List<BattleGridInfo4Move> source = _0024WJC();
		foreach (BattleGrid grid in p1)
		{
			if (Grid2D._0024HFb(grid._0024DH(), p2))
			{
				if (grid._0024FH(m_owner as BattleActorChar) && source.Any((BattleGridInfo4Move battleGridInfo4Move) => battleGridInfo4Move.m_stayable && battleGridInfo4Move.m_battleGrid == grid))
				{
					result = true;
				}
				else
				{
					_0024Dl.Add(grid);
				}
			}
		}
		return result;
	}

	private bool _0024eW(List<BattleGrid> p1, Grid2D p2)
	{
		bool result = false;
		List<BattleGridInfo4Move> source = _0024WJC();
		foreach (BattleGrid grid in p1)
		{
			if (Grid2D._0024HFb(grid._0024DH(), p2))
			{
				if (grid._0024gH(m_compCharCtx._0024VPC()) && source.Any((BattleGridInfo4Move battleGridInfo4Move) => battleGridInfo4Move.m_battleGrid == grid))
				{
					result = true;
				}
				else
				{
					_0024Dl.Add(grid);
				}
			}
		}
		return result;
	}

	public void _0024xqC(Grid2D p1)
	{
		m_env._0024hfd(m_owner as BattleActorChar, p1);
		m_env._0024Wab(m_owner as BattleActorBase, p1);
		m_env._0024hAb();
	}

	public bool _0024akC(int p1)
	{
		return _0024gl.Contains(p1);
	}

	public void _0024xJC(int? p1 = null, string p2 = "")
	{
		if (!p1.HasValue)
		{
			m_cacheMovementPoint = null;
			m_movementPointCurr = _0024wJC();
		}
		else
		{
			m_movementPointCurr = p1.Value;
		}
		BattleActorChar battleActorChar = m_owner as BattleActorChar;
		if (_0024akC(battleActorChar._0024IJC()) && battleActorChar._0024cGC() is BattleTeamPlayer battleTeamPlayer)
		{
			string text = battleTeamPlayer._0024uIA();
			int num = (m_movementPointCurrOfExtraMoveOrExtraAction.HasValue ? m_movementPointCurrOfExtraMoveOrExtraAction.Value : 0);
			DebugUtility._0024VDb("PROU-266695 ResetMovementPoint actorId:{0}, point:{1}, movePointCurr:{2}, movePointMax:{3}, playerCtx:{4} fromReason={5} extraMove={6}", battleActorChar._0024wgC(), p1, m_movementPointCurr, _0024wJC(), text, p2, num);
		}
	}

	public void _0024XJC()
	{
		m_cacheMovementPoint = _0024cQC();
	}

	public bool _0024yJC(Grid2D p1, bool p2 = true)
	{
		if (Grid2D._0024hFb(m_compBasicCtx._0024GGC(), p1))
		{
			return true;
		}
		BattleGrid battleGrid = m_env._0024vFd(p1);
		if (battleGrid == null)
		{
			return false;
		}
		if (p2 && !battleGrid._0024FH((BattleActorChar)m_owner))
		{
			return false;
		}
		m_env._0024hfd((BattleActorChar)m_owner, battleGrid._0024DH(), null, p4: false, p5: true);
		return false;
	}

	public int _0024YJC()
	{
		MovePassThroughInfo movePassThroughInfo = m_owner._0024OtC()._0024xed();
		if (movePassThroughInfo == null || movePassThroughInfo.m_path.Count == 0 || movePassThroughInfo.m_actorId != m_compBasicCtx._0024wgC())
		{
			return 0;
		}
		return movePassThroughInfo.m_path.Count - 1;
	}

	public int _0024zJC()
	{
		return m_movementPointCost;
	}

	public void _0024XqC(int? p1 = null, bool p2 = false)
	{
		m_movementPointCurrOfExtraMoveOrExtraAction = p1;
		m_isMovementPointCurrOfExtraMoveOrExtraActionFromMax = p1.HasValue & p2;
	}

	public bool _0024yqC(Grid2D p1, bool p2, List<BattleGrid> p3 = null, int p4 = 0, int? p5 = null, bool p6 = false)
	{
		if (Grid2D._0024hFb(m_compBasicCtx._0024GGC(), p1))
		{
			DebugUtility._0024VDb("Move failed, cur location:{0}, location:{1}, scene:{2}", m_compBasicCtx._0024GGC().ToString(), p1.ToString(), _0024El);
			return false;
		}
		BattleGrid battleGrid = m_env._0024vFd(p1);
		if (battleGrid == null)
		{
			DebugUtility._0024VDb("Move failed, destGrid == null, location:{0}, scene:{1}", p1.ToString(), _0024El);
			return false;
		}
		if (!battleGrid._0024FH((BattleActorChar)m_owner))
		{
			DebugUtility._0024VDb("Move failed, destGrid can not stay, location:{0}, scene:{1}", p1.ToString(), _0024El);
			return false;
		}
		if (p2 & p6)
		{
			List<BattleGridInfo4Move> list = _0024vw();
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
				DebugUtility._0024VDb("Move failed, with cost failed, cur location:{0}, location:{1}, movePoint:{2}, scene:{3}", m_compBasicCtx._0024GGC().ToString(), p1.ToString(), _0024vJC(), _0024El);
				return false;
			}
		}
		int p7 = (p5.HasValue ? p5.Value : _0024vJC());
		List<BattleGrid> list2 = _0024zw(m_compGridCtx._0024oGC(), battleGrid, p7, (DJNode dJNode, DJLink dJLink) =>
		{
			BattleGrid to = ((BattleGrid.GridLink)dJLink).m_to;
			int num = 0;
			BattleActorChar battleActorChar2 = (BattleActorChar)m_owner;
			if (to._0024tH() != null && to._0024tH() != (BattleActorBase)m_owner)
			{
				if (!BattleTeamTypeRelationship._0024BYA(m_compBasicCtx._0024BGC(), to._0024tH()._0024BGC()))
				{
					if (!battleActorChar2._0024JI())
					{
						return 2000000;
					}
					num = ((!battleActorChar2._0024Ri()) ? 5 : (-3));
				}
				else
				{
					num = 2;
				}
			}
			if (!battleActorChar2._0024UJC(to))
			{
				return 2000000;
			}
			if (_0024ZJC(to) == int.MaxValue)
			{
				return 2000000;
			}
			if (_0024NW(to._0024uH()))
			{
				return 0;
			}
			int num2 = _0024nW(to._0024uH());
			if (num2 > 0 && battleActorChar2._0024si())
			{
				num2 = 0;
			}
			int num3 = _0024ZJC(to) + num + num2;
			return (num3 > 0) ? num3 : 0;
		}, p3, out var p8);
		if (list2.Count == 0)
		{
			DebugUtility._0024VDb("Move failed, no path, cur location:{0}, location:{1}, scene:{2}", m_compBasicCtx._0024GGC().ToString(), p1.ToString(), _0024El);
			return false;
		}
		if (p2)
		{
			_0024MW(p8);
			m_movementPointCost = p8;
		}
		if (p4 > 0)
		{
			m_movementPointCurr = (p5.HasValue ? p5.Value : _0024wJC());
			_0024MW(p4);
			m_movementPointCost = p4;
		}
		if (!p2 && p4 == 0)
		{
			m_movementPointCurr = (p5.HasValue ? p5.Value : _0024wJC());
		}
		_0024LW(list2);
		m_env._0024Igd(m_owner as BattleActorBase, list2);
		BattleActorChar battleActorChar = m_owner as BattleActorChar;
		if (_0024akC(battleActorChar._0024IJC()) && battleActorChar._0024cGC() is BattleTeamPlayer battleTeamPlayer)
		{
			string text = battleTeamPlayer._0024uIA();
			DebugUtility._0024VDb("PROU-266695 Move actorId:{0}, path:{1}, playerCtx:{2}, realCost:{3}, movePointCurr:{4}, movePointCost:{5}, movePointMax:{6}, withCost:{7}", battleActorChar._0024wgC(), list2.ToString(','), text, p4, m_movementPointCurr, m_movementPointCost, _0024wJC(), p2);
		}
		return true;
	}

	public bool _0024YqC(Grid2D p1, bool p2, out List<BattleGrid> p3)
	{
		BattleGrid battleGrid = m_compGridCtx._0024OGC();
		p3 = new List<BattleGrid>();
		if (Grid2D._0024hFb(battleGrid._0024DH(), p1))
		{
			DebugUtility._0024VDb("GetMovePath4FutureFromOrg failed, orgGrid location:{0}, location:{1}, scene:{2}, curGrid:{3}, orgGrid2:{4}", battleGrid._0024DH(), p1, _0024El, m_compGridCtx._0024oGC(), m_compGridCtx._0024pGC());
			return false;
		}
		BattleGrid battleGrid2 = m_env._0024vFd(p1);
		if (battleGrid2 == null)
		{
			DebugUtility._0024VDb("GetMovePath4FutureFromOrg failed, destGrid == null, location:{0}, scene:{1}", p1.ToString(), _0024El);
			return false;
		}
		if (!battleGrid2._0024FH((BattleActorChar)m_owner))
		{
			DebugUtility._0024VDb("GetMovePath4FutureFromOrg failed, destGrid can not stay, location:{0}, scene:{1}", p1.ToString(), _0024El);
			return false;
		}
		p3 = _0024zw(battleGrid, battleGrid2, _0024wJC(), (DJNode dJNode, DJLink dJLink) =>
		{
			BattleGrid to = ((BattleGrid.GridLink)dJLink).m_to;
			int num = 0;
			BattleActorChar battleActorChar = (BattleActorChar)m_owner;
			if (to._0024tH() != null && to._0024tH() != (BattleActorBase)m_owner)
			{
				if (!BattleTeamTypeRelationship._0024BYA(m_compBasicCtx._0024BGC(), to._0024tH()._0024BGC()))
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
			if (!battleActorChar._0024UJC(to))
			{
				return 2000000;
			}
			if (_0024ZJC(to) == int.MaxValue)
			{
				return 2000000;
			}
			if (_0024NW(to._0024uH()))
			{
				return 0;
			}
			int num2 = _0024nW(to._0024uH());
			if (num2 > 0 && battleActorChar._0024si())
			{
				num2 = 0;
			}
			int num3 = _0024ZJC(to) + num + num2;
			return (num3 > 0) ? num3 : 0;
		}, null, out var _);
		if (p3.Count == 0)
		{
			DebugUtility._0024VDb("GetMovePath4FutureFromOrg failed, no path, orgGrid location:{0}, location:{1}, scene:{2}", battleGrid._0024DH().ToString(), p1.ToString(), _0024El);
			return false;
		}
		return true;
	}

	private void _0024EW(BattleGrid p1)
	{
		BattleActorChar actorChar = p1._0024JH();
		if (actorChar == null)
		{
			return;
		}
		if (actorChar._0024LI())
		{
			throw new Exception("MoveCharToOtherPos exception: can not move giant");
		}
		List<BattleGrid> otherGridList = new List<BattleGrid>();
		Grid2D p2 = new Grid2D(p1._0024DH().X, p1._0024DH().Y);
		GridUtility._0024ef(m_compMap._0024XEC(), p2, 1, (BattleGrid battleGrid2) =>
		{
			if (!otherGridList.Contains(battleGrid2) && battleGrid2 != actorChar._0024oGC() && actorChar._0024NI(battleGrid2))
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
		m_compMap._0024CfC(actorChar, battleGrid._0024DH(), null, p4: true);
		actorChar._0024cAb(actorChar, battleGrid._0024DH(), p4: true, 0, 0);
		actorChar._0024EjC(actorChar);
	}

	public void _0024zqC(IEnumerable<GridPosition> p1, IList<ActionProcess> p2, int p3, bool p4 = false)
	{
		List<BattleGrid> list = new List<BattleGrid>();
		foreach (GridPosition item in p1)
		{
			list.Add(m_env._0024eaC(item.X, item.Y));
		}
		if (p4)
		{
			BattleGrid p5 = list.Last();
			_0024EW(p5);
		}
		_0024mW(list, p2, p3: false, p3);
		m_env._0024Igd(m_owner as BattleActorBase, list);
		m_compGridCtx._0024PGC();
		m_compGridCtx._0024QGC();
		m_compGridCtx._0024qGC();
	}

	public void _0024ZqC(GridPosition p1, IList<ActionProcess> p2, int p3, bool p4 = false)
	{
		BattleGrid battleGrid = m_env._0024eaC(p1.X, p1.Y);
		List<BattleGrid> list = m_compPathFind._0024fqC(m_compGridCtx._0024oGC(), battleGrid, (DJNode dJNode, DJLink dJLink) =>
		{
			BattleGrid to = ((BattleGrid.GridLink)dJLink).m_to;
			int num = 0;
			BattleActorChar battleActorChar = (BattleActorChar)m_owner;
			if (to._0024tH() != null && to._0024tH() != (BattleActorBase)m_owner)
			{
				if (!BattleTeamTypeRelationship._0024BYA(m_compBasicCtx._0024BGC(), to._0024tH()._0024BGC()) && to != m_targetGrid)
				{
					if (!battleActorChar._0024JI())
					{
						return 2000000;
					}
					num = ((!battleActorChar._0024Ri()) ? 5 : (-3));
				}
				if (BattleTeamTypeRelationship._0024BYA(m_compBasicCtx._0024BGC(), to._0024tH()._0024BGC()))
				{
					num = 2;
				}
			}
			if (!battleActorChar._0024UJC(to))
			{
				return 2000000;
			}
			if (_0024ZJC(to) == int.MaxValue)
			{
				return 2000000;
			}
			if (_0024NW(to._0024uH()))
			{
				return 0;
			}
			int num2 = _0024nW(to._0024uH());
			if (num2 > 0 && battleActorChar._0024si())
			{
				num2 = 0;
			}
			int num3 = _0024ZJC(to) + num + num2;
			return (num3 > 0) ? num3 : 0;
		}, out var _);
		if (p4)
		{
			_0024EW(battleGrid);
		}
		_0024mW(list, p2, p3: false, p3);
		m_env._0024Igd(m_owner as BattleActorBase, list);
		m_compGridCtx._0024PGC();
		m_compGridCtx._0024QGC();
		m_compGridCtx._0024qGC();
		DebugUtility._0024VDb("BattleActorCompMoveable.PureMove, position:{0}, CurGrid:{1}, OrgGrid:{2}, OrgGrid2:{3}", p1.LogString(), m_compGridCtx._0024oGC(), m_compGridCtx._0024OGC(), m_compGridCtx._0024pGC());
	}

	public void _0024aQC(GridPosition p1, IList<ActionProcess> p2, int p3, bool p4 = false)
	{
		BattleGrid battleGrid = m_env._0024eaC(p1.X, p1.Y);
		List<BattleGrid> list = m_compPathFind._0024fqC(m_compGridCtx._0024oGC(), battleGrid, (DJNode dJNode, DJLink dJLink) =>
		{
			BattleGrid to = ((BattleGrid.GridLink)dJLink).m_to;
			int num = 0;
			BattleActorChar battleActorChar = (BattleActorChar)m_owner;
			if (to._0024tH() != null && to._0024tH() != (BattleActorBase)m_owner)
			{
				if (!BattleTeamTypeRelationship._0024BYA(m_compBasicCtx._0024BGC(), to._0024tH()._0024BGC()) && to != m_targetGrid)
				{
					if (!battleActorChar._0024JI())
					{
						return 2000000;
					}
					num = ((!battleActorChar._0024Ri()) ? 5 : (-3));
				}
				if (BattleTeamTypeRelationship._0024BYA(m_compBasicCtx._0024BGC(), to._0024tH()._0024BGC()))
				{
					num = 2;
				}
			}
			if (!battleActorChar._0024UJC(to))
			{
				return 2000000;
			}
			if (_0024ZJC(to) == int.MaxValue)
			{
				return 2000000;
			}
			if (_0024NW(to._0024uH()))
			{
				return 0;
			}
			int num2 = _0024nW(to._0024uH());
			if (num2 > 0 && battleActorChar._0024si())
			{
				num2 = 0;
			}
			int num3 = _0024ZJC(to) + num + num2;
			return (num3 > 0) ? num3 : 0;
		}, out var _);
		if (p4)
		{
			_0024EW(battleGrid);
		}
		_0024mW(list, p2, p3: true, p3);
		m_env._0024Igd(m_owner as BattleActorBase, list);
		m_compGridCtx._0024PGC();
		m_compGridCtx._0024QGC();
		m_compGridCtx._0024qGC();
		DebugUtility._0024VDb("BattleActorCompMoveable.PureMove, position:{0}, CurGrid:{1}, OrgGrid:{2}, OrgGrid2:{3}", p1.LogString(), m_compGridCtx._0024oGC(), m_compGridCtx._0024OGC(), m_compGridCtx._0024pGC());
	}

	public void _0024AQC()
	{
		m_env._0024hAb();
		m_env._0024wab(m_owner as BattleActorBase);
		m_env._0024hAb();
	}

	public int _0024AkC()
	{
		if (Grid2D._0024HFb(_0024fl.m_lastCalcGrid, Grid2D.Null))
		{
			Grid2D grid2D = m_compGridCtx._0024oGC()._0024DH();
			if (Grid2D._0024HFb(_0024fl.m_lastCalcGrid, grid2D))
			{
				int num = Grid2D._0024gFb(_0024fl.m_lastCalcGrid, grid2D);
				_0024fl.m_curActionFullMoveDistance += num;
				_0024fl.m_lastCalcGrid = grid2D;
			}
		}
		return _0024fl.m_curActionFullMoveDistance;
	}

	public int _0024bkC()
	{
		return _0024fl.m_curActionActiveMoveDistance;
	}

	public void _0024bQC()
	{
		if (_0024fl.m_clearDistance)
		{
			_0024fl._0024pW();
		}
		Grid2D grid2D = m_compGridCtx._0024oGC()._0024DH();
		_0024fl.m_oriGrid = m_compGridCtx._0024OGC()._0024DH();
		_0024fl.m_beforeSkillGrid = grid2D;
		_0024fl.m_lastCalcGrid = grid2D;
		int num = _0024YJC();
		_0024fl.m_curActionFullMoveDistance += num;
		_0024fl.m_curActionActiveMoveDistance += num;
	}

	public void _0024BQC()
	{
		_0024fl.m_clearDistance = !m_compBasicCtx._0024eGC();
		Grid2D p = m_compGridCtx._0024oGC()._0024DH();
		if (Grid2D._0024HFb(_0024fl.m_lastCalcGrid, p))
		{
			int num = Grid2D._0024gFb(_0024fl.m_lastCalcGrid, p);
			_0024fl.m_curActionFullMoveDistance += num;
		}
	}

	public int _0024cQC()
	{
		return (int)(long)m_owner._0024vHd()._0024sgC();
	}

	public void _0024CQC()
	{
		m_movementPointCost = 0;
	}

	protected int _0024fW()
	{
		return (int)(long)m_owner._0024vHd()._0024SgC();
	}

	private bool _0024FW()
	{
		return m_compAction._0024ikC();
	}

	private int _0024gW()
	{
		return (int)(long)m_owner._0024SHd()._0024LGC(PropertiesId.PropertiesId_ActorFogVisualFieldAdd);
	}

	public MoveType _0024GW()
	{
		MoveType moveType = m_compCharCtx._0024VPC();
		switch (moveType)
		{
		case MoveType.MoveType_Fly:
			if (m_compBufContainer._0024vQC())
			{
				return MoveType.MoveType_FlyJump;
			}
			return MoveType.MoveType_Fly;
		case MoveType.MoveType_FlyJump:
			return MoveType.MoveType_FlyJump;
		case MoveType.MoveType_Walk:
			if (m_compBufContainer._0024vQC())
			{
				return MoveType.MoveType_Jump;
			}
			if (m_compBufContainer._0024uQC())
			{
				return MoveType.MoveType_QingKuang;
			}
			break;
		}
		if (moveType == MoveType.MoveType_QingKuang)
		{
			if (m_compBufContainer._0024vQC())
			{
				return MoveType.MoveType_Jump;
			}
			if (m_compBufContainer._0024UQC())
			{
				return MoveType.MoveType_Walk;
			}
		}
		return m_compCharCtx._0024VPC();
	}

	private GridType _0024hW(BattleGrid p1)
	{
		BattleActorFacilitie battleActorFacilitie = p1._0024fH();
		if (battleActorFacilitie != null)
		{
			foreach (ActorBufIgnoreFacility item in ((BattleActorChar)m_owner)._0024NhC<ActorBufIgnoreFacility>(BufFuncType.BufFuncType_IgnoreFacility))
			{
				if (item._0024Wp(battleActorFacilitie))
				{
					return p1._0024CH();
				}
			}
		}
		return p1._0024cH();
	}

	public int _0024ZJC(BattleGrid p1)
	{
		ConfigDataBattleGridTypeInfo configDataBattleGridTypeInfo = ConfigDataLoader.Instance.GetConfigDataBattleGridTypeInfo((int)_0024hW(p1));
		MoveType moveType = _0024GW();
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

	protected int _0024HW(BattleGrid p1)
	{
		ConfigDataBattleGridTypeInfo configDataBattleGridTypeInfo = ConfigDataLoader.Instance.GetConfigDataBattleGridTypeInfo((int)_0024hW(p1));
		MoveType moveType = MoveType.MoveType_Walk;
		if (m_compCharCtx._0024WPC())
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

	protected int _0024iW(BattleGrid p1)
	{
		ConfigDataBattleGridTypeInfo configDataBattleGridTypeInfo = ConfigDataLoader.Instance.GetConfigDataBattleGridTypeInfo((int)_0024hW(p1));
		MoveType moveType = MoveType.MoveType_Walk;
		if (m_compCharCtx._0024WPC())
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

	protected int _0024IW(DJNode p1, DJLink p2)
	{
		BattleGrid to = ((BattleGrid.GridLink)p2).m_to;
		int num = 0;
		BattleActorChar battleActorChar = (BattleActorChar)m_owner;
		if (to._0024tH() != null && to._0024tH() != (BattleActorBase)m_owner)
		{
			if (!BattleTeamTypeRelationship._0024BYA(m_compBasicCtx._0024BGC(), to._0024tH()._0024BGC()))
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
		if (!battleActorChar._0024UJC(to))
		{
			return 2000000;
		}
		if (_0024ZJC(to) == int.MaxValue)
		{
			return 2000000;
		}
		if (_0024NW(to._0024uH()))
		{
			return 0;
		}
		int num2 = _0024nW(to._0024uH());
		if (num2 > 0 && battleActorChar._0024si())
		{
			num2 = 0;
		}
		int num3 = _0024ZJC(to) + num + num2;
		if (num3 <= 0)
		{
			return 0;
		}
		return num3;
	}

	protected int _0024jW(DJNode p1, DJLink p2)
	{
		BattleGrid to = ((BattleGrid.GridLink)p2).m_to;
		int num = 0;
		BattleActorChar battleActorChar = (BattleActorChar)m_owner;
		if (to._0024tH() != null && to._0024tH() != (BattleActorBase)m_owner)
		{
			if (!BattleTeamTypeRelationship._0024BYA(m_compBasicCtx._0024BGC(), to._0024tH()._0024BGC()) && to != m_targetGrid)
			{
				if (!battleActorChar._0024JI())
				{
					return 2000000;
				}
				num = ((!battleActorChar._0024Ri()) ? 5 : (-3));
			}
			if (BattleTeamTypeRelationship._0024BYA(m_compBasicCtx._0024BGC(), to._0024tH()._0024BGC()))
			{
				num = 2;
			}
		}
		if (!battleActorChar._0024UJC(to))
		{
			return 2000000;
		}
		if (_0024ZJC(to) == int.MaxValue)
		{
			return 2000000;
		}
		if (_0024NW(to._0024uH()))
		{
			return 0;
		}
		int num2 = _0024nW(to._0024uH());
		if (num2 > 0 && battleActorChar._0024si())
		{
			num2 = 0;
		}
		int num3 = _0024ZJC(to) + num + num2;
		if (num3 <= 0)
		{
			return 0;
		}
		return num3;
	}

	protected int _0024JW(DJNode p1, DJLink p2)
	{
		BattleGrid to = ((BattleGrid.GridLink)p2).m_to;
		if (_0024Dl.Contains(to))
		{
			return 2000000;
		}
		int num = 0;
		BattleActorChar battleActorChar = (BattleActorChar)m_owner;
		if (to._0024tH() != null && to._0024tH() != (BattleActorBase)m_owner)
		{
			if (!BattleTeamTypeRelationship._0024BYA(m_compBasicCtx._0024BGC(), to._0024tH()._0024BGC()) && to != m_targetGrid)
			{
				if (!battleActorChar._0024JI())
				{
					return 2000000;
				}
				num = ((!battleActorChar._0024Ri()) ? 5 : (-3));
			}
			if (BattleTeamTypeRelationship._0024BYA(m_compBasicCtx._0024BGC(), to._0024tH()._0024BGC()))
			{
				num = 2;
			}
		}
		if (!battleActorChar._0024UJC(to))
		{
			return 2000000;
		}
		if (_0024HW(to) == int.MaxValue)
		{
			return 2000000;
		}
		if (_0024NW(to._0024uH()))
		{
			return 0;
		}
		int num2 = _0024nW(to._0024uH());
		if (num2 > 0 && battleActorChar._0024si())
		{
			num2 = 0;
		}
		int num3 = _0024HW(to) + num + num2;
		if (num3 <= 0)
		{
			return 0;
		}
		return num3;
	}

	protected int _0024kW(DJNode p1, DJLink p2)
	{
		return 0;
	}

	protected int _0024KW(DJNode p1, DJLink p2)
	{
		return 1;
	}

	protected int _0024lW(DJNode p1, DJLink p2)
	{
		_ = ((BattleGrid.GridLink)p2).m_to;
		int num = 0;
		_ = (BattleActorChar)m_owner;
		return 990 + num;
	}

	protected void _0024LW(IEnumerable<BattleGrid> p1, int p2 = 0)
	{
		((BattleActorBase)m_owner)._0024hAb();
		ActionProcessMove actionProcessMove = ProcessFactory._0024vab<ActionProcessMove>(ProcessType.ProcessType_Move);
		actionProcessMove.m_owner = (BattleActorBase)m_owner;
		actionProcessMove.m_path.AddRange(p1);
		actionProcessMove.m_moveType = p2;
		m_env._0024uEC(actionProcessMove);
		((BattleActorBase)m_owner)._0024hAb();
	}

	protected void _0024mW(IEnumerable<BattleGrid> p1, IList<ActionProcess> p2, bool p3, int p4 = 0)
	{
		if (p2 != null)
		{
			ActionProcessMove actionProcessMove = ProcessFactory._0024vab<ActionProcessMove>(ProcessType.ProcessType_Move);
			actionProcessMove.m_owner = (BattleActorBase)m_owner;
			actionProcessMove.m_path.AddRange(p1);
			actionProcessMove.m_isBack = p3;
			actionProcessMove.m_moveType = p4;
			p2.Add(actionProcessMove);
		}
	}

	protected void _0024MW(int p1)
	{
		int movementPointCurr = m_movementPointCurr;
		if (m_movementPointCurrOfExtraMoveOrExtraAction.HasValue)
		{
			m_movementPointCurr = m_movementPointCurrOfExtraMoveOrExtraAction.Value - p1;
		}
		else
		{
			m_movementPointCurr -= p1;
		}
		BattleActorChar battleActorChar = m_owner as BattleActorChar;
		if (_0024akC(battleActorChar._0024IJC()) && battleActorChar._0024cGC() is BattleTeamPlayer battleTeamPlayer)
		{
			string text = battleTeamPlayer._0024uIA();
			DebugUtility._0024VDb("PROU-266695 DecMovementPoint actorId:{0}, oldValue:{1}, newValue:{2}, movePointMax:{3}, playerCtx:{4}", battleActorChar._0024wgC(), movementPointCurr, m_movementPointCurr, _0024wJC(), text);
		}
	}

	private int _0024nW(IEnumerable<ZocInfo> p1)
	{
		int num = 0;
		foreach (ZocInfo item in p1)
		{
			ConfigDataZocInfo configDataZocInfo = ConfigDataLoader.Instance.GetConfigDataZocInfo(item.m_zocCfgId);
			if (configDataZocInfo != null && configDataZocInfo.Type == ZocType.ZocType_CostMoreMovePoint && (configDataZocInfo.ValidTargetFilterId <= 0 || ActorBufTargetFilter._0024vx(item.m_zocSrcActor, (BattleActorBase)m_owner, configDataZocInfo.ValidTargetFilterId, item.m_zocSrcBuf)))
			{
				num += configDataZocInfo.CostAddForValidTarget;
			}
		}
		return MathUtility.Clamp(num, -1000, 2000);
	}

	private bool _0024NW(IEnumerable<ZocInfo> p1)
	{
		bool result = false;
		foreach (ZocInfo item in p1)
		{
			ConfigDataZocInfo configDataZocInfo = ConfigDataLoader.Instance.GetConfigDataZocInfo(item.m_zocCfgId);
			if (configDataZocInfo != null && configDataZocInfo.Type == ZocType.ZocType_CostNoMovePoint && (configDataZocInfo.ValidTargetFilterId <= 0 || ActorBufTargetFilter._0024vx(item.m_zocSrcActor, (BattleActorBase)m_owner, configDataZocInfo.ValidTargetFilterId, item.m_zocSrcBuf)))
			{
				result = true;
				break;
			}
		}
		return result;
	}
}
