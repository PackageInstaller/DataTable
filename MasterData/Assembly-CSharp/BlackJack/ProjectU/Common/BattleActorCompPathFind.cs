using System;
using System.Collections.Generic;
using BlackJack.PathFinding;

namespace BlackJack.ProjectU.Common;

public class BattleActorCompPathFind(IBattleActorCompOwner _1) : BattleActorCompBase(_1), IBattleActorCompPathFind, IBattleActorComp, ICommonActorComp, IBattleActorPathFind
{
	protected class PathFindingCtx
	{
		public BattleGrid m_from;

		public Func<DJNode, DJLink, int> m_costCalc;

		public object m_dijkstraFindingCtx;

		public long _0024Gw()
		{
			return m_from.GetHashCode() << 32 + m_costCalc.GetHashCode();
		}

		public static long _0024hw(BattleGrid _1, Func<DJNode, DJLink, int> _1)
		{
			return _1.GetHashCode() << 32 + _1.GetHashCode();
		}
	}

	protected Dictionary<long, PathFindingCtx> m_pathFindingCtxDict = new Dictionary<long, PathFindingCtx>();

	public List<BattleGrid> _0024IKC(BattleGrid _1, int _1, Func<DJNode, DJLink, int> _1)
	{
		PathFindingCtx pathFindingCtx = _0024gw(_1, _1, _1);
		Dijkstra dijkstra = m_env._0024Qad();
		List<DJNode> list = dijkstra.FindNodesWithinCost(pathFindingCtx.m_dijkstraFindingCtx, _1);
		dijkstra.EndPathFinding(pathFindingCtx.m_dijkstraFindingCtx);
		List<BattleGrid> list2 = new List<BattleGrid>();
		foreach (DJNode item in list)
		{
			list2.Add(item as BattleGrid);
		}
		return list2;
	}

	public List<KeyValuePair<BattleGrid, int>> _0024jKC(BattleGrid _1, int _1, Func<DJNode, DJLink, int> _1)
	{
		PathFindingCtx pathFindingCtx = _0024gw(_1, _1, _1);
		Dijkstra dijkstra = m_env._0024Qad();
		List<KeyValuePair<DJNode, int>> list = dijkstra.FindNodeWithinCostWithExInfo(pathFindingCtx.m_dijkstraFindingCtx, _1);
		List<KeyValuePair<BattleGrid, int>> list2 = new List<KeyValuePair<BattleGrid, int>>();
		foreach (KeyValuePair<DJNode, int> item in list)
		{
			list2.Add(new KeyValuePair<BattleGrid, int>((BattleGrid)item.Key, item.Value));
		}
		dijkstra.EndPathFinding(pathFindingCtx.m_dijkstraFindingCtx);
		return list2;
	}

	public List<KeyValuePair<BattleGrid, int>> _0024JKC(BattleGrid _1, Func<DJNode, DJLink, int> _1)
	{
		PathFindingCtx pathFindingCtx = _0024gw(_1, _1, int.MaxValue);
		Dijkstra dijkstra = m_env._0024Qad();
		List<KeyValuePair<DJNode, int>> list = dijkstra.FindNodeWithinCostWithExInfo(pathFindingCtx.m_dijkstraFindingCtx, int.MaxValue);
		List<KeyValuePair<BattleGrid, int>> list2 = new List<KeyValuePair<BattleGrid, int>>();
		foreach (KeyValuePair<DJNode, int> item in list)
		{
			list2.Add(new KeyValuePair<BattleGrid, int>((BattleGrid)item.Key, item.Value));
		}
		dijkstra.EndPathFinding(pathFindingCtx.m_dijkstraFindingCtx);
		return list2;
	}

	public List<BattleGrid> _0024kKC(BattleGrid _1, BattleGrid _1, Func<DJNode, DJLink, int> _1, out int _1)
	{
		_1 = 0;
		PathFindingCtx pathFindingCtx = _0024gw(_1, _1, 0);
		Dijkstra dijkstra = m_env._0024Qad();
		List<DJNode> list = dijkstra.FindPath(pathFindingCtx.m_dijkstraFindingCtx, _1, out _1);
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

	protected PathFindingCtx _0024gw(BattleGrid _1, Func<DJNode, DJLink, int> _1, int _1)
	{
		m_pathFindingCtxDict.Clear();
		long key = PathFindingCtx._0024hw(_1, _1);
		if (m_pathFindingCtxDict.TryGetValue(key, out var value))
		{
			return value;
		}
		Dijkstra dijkstra = m_env._0024Qad();
		value = new PathFindingCtx
		{
			m_from = _1,
			m_costCalc = _1,
			m_dijkstraFindingCtx = dijkstra.BeginPathFinding(_1.m_id, _1, _1, null)
		};
		m_pathFindingCtxDict.set_Item(key, value);
		return value;
	}
}
