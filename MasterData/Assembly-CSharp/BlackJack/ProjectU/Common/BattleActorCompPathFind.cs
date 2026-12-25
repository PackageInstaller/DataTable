using System;
using System.Collections.Generic;
using BlackJack.PathFinding;

namespace BlackJack.ProjectU.Common;

public class BattleActorCompPathFind(IBattleActorCompOwner p1) : BattleActorCompBase(p1), IBattleActorCompPathFind, IBattleActorComp, ICommonActorComp, IBattleActorPathFind
{
	protected class PathFindingCtx
	{
		public BattleGrid m_from;

		public Func<DJNode, DJLink, int> m_costCalc;

		public object m_dijkstraFindingCtx;

		public long _0024Hw()
		{
			return m_from.GetHashCode() << 32 + m_costCalc.GetHashCode();
		}

		public static long _0024iw(BattleGrid p1, Func<DJNode, DJLink, int> p2)
		{
			return p1.GetHashCode() << 32 + p2.GetHashCode();
		}
	}

	protected Dictionary<long, PathFindingCtx> m_pathFindingCtxDict = new Dictionary<long, PathFindingCtx>();

	public List<BattleGrid> _0024DqC(BattleGrid p1, int p2, Func<DJNode, DJLink, int> p3)
	{
		PathFindingCtx pathFindingCtx = _0024hw(p1, p3, p2);
		Dijkstra dijkstra = m_env._0024UFd();
		List<DJNode> list = dijkstra.FindNodesWithinCost(pathFindingCtx.m_dijkstraFindingCtx, p2);
		dijkstra.EndPathFinding(pathFindingCtx.m_dijkstraFindingCtx);
		List<BattleGrid> list2 = new List<BattleGrid>();
		foreach (DJNode item in list)
		{
			list2.Add(item as BattleGrid);
		}
		return list2;
	}

	public List<KeyValuePair<BattleGrid, int>> _0024eqC(BattleGrid p1, int p2, Func<DJNode, DJLink, int> p3)
	{
		PathFindingCtx pathFindingCtx = _0024hw(p1, p3, p2);
		Dijkstra dijkstra = m_env._0024UFd();
		List<KeyValuePair<DJNode, int>> list = dijkstra.FindNodeWithinCostWithExInfo(pathFindingCtx.m_dijkstraFindingCtx, p2);
		List<KeyValuePair<BattleGrid, int>> list2 = new List<KeyValuePair<BattleGrid, int>>();
		foreach (KeyValuePair<DJNode, int> item in list)
		{
			list2.Add(new KeyValuePair<BattleGrid, int>((BattleGrid)item.Key, item.Value));
		}
		dijkstra.EndPathFinding(pathFindingCtx.m_dijkstraFindingCtx);
		return list2;
	}

	public List<KeyValuePair<BattleGrid, int>> _0024EqC(BattleGrid p1, Func<DJNode, DJLink, int> p2)
	{
		PathFindingCtx pathFindingCtx = _0024hw(p1, p2, int.MaxValue);
		Dijkstra dijkstra = m_env._0024UFd();
		List<KeyValuePair<DJNode, int>> list = dijkstra.FindNodeWithinCostWithExInfo(pathFindingCtx.m_dijkstraFindingCtx, int.MaxValue);
		List<KeyValuePair<BattleGrid, int>> list2 = new List<KeyValuePair<BattleGrid, int>>();
		foreach (KeyValuePair<DJNode, int> item in list)
		{
			list2.Add(new KeyValuePair<BattleGrid, int>((BattleGrid)item.Key, item.Value));
		}
		dijkstra.EndPathFinding(pathFindingCtx.m_dijkstraFindingCtx);
		return list2;
	}

	public List<BattleGrid> _0024fqC(BattleGrid p1, BattleGrid p2, Func<DJNode, DJLink, int> p3, out int p4)
	{
		p4 = 0;
		PathFindingCtx pathFindingCtx = _0024hw(p1, p3, 0);
		Dijkstra dijkstra = m_env._0024UFd();
		List<DJNode> list = dijkstra.FindPath(pathFindingCtx.m_dijkstraFindingCtx, p2, out p4);
		dijkstra.EndPathFinding(pathFindingCtx.m_dijkstraFindingCtx);
		if (list == null)
		{
			return EnumerableEmptyRefs.EmptyGridLst;
		}
		List<BattleGrid> list2 = new List<BattleGrid>();
		foreach (DJNode item in list)
		{
			list2.Add(item as BattleGrid);
		}
		return list2;
	}

	protected PathFindingCtx _0024hw(BattleGrid p1, Func<DJNode, DJLink, int> p2, int p3)
	{
		m_pathFindingCtxDict.Clear();
		long key = PathFindingCtx._0024iw(p1, p2);
		if (m_pathFindingCtxDict.TryGetValue(key, out var value))
		{
			return value;
		}
		Dijkstra dijkstra = m_env._0024UFd();
		value = new PathFindingCtx
		{
			m_from = p1,
			m_costCalc = p2,
			m_dijkstraFindingCtx = dijkstra.BeginPathFinding(p1.m_id, p2, p3, null)
		};
		m_pathFindingCtxDict.set_Item(key, value);
		return value;
	}
}
