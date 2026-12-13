using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public static class ActorBufHelper
{
	public static void _0024Op(this ActorBufBase _1, int _1, IEnumerable<Grid2D> _1, bool _1, bool _1)
	{
		if (_1 == null || !_1.Any())
		{
			return;
		}
		BattleActorBase _2 = null;
		BattleActorChar battleActorChar = _1._0024al();
		battleActorChar._0024Cab();
		battleActorChar._0024Oab(battleActorChar, ProcessType.ProcessType_SummonGroupStart);
		BattleActorChar battleActorChar2 = battleActorChar;
		if (_1 && _1._0024bl() != null)
		{
			battleActorChar2 = _1._0024bl();
		}
		BattleActorChar battleActorChar3 = null;
		battleActorChar3 = ((!_1 || _1._0024bl() == null) ? battleActorChar : _1._0024bl());
		foreach (Grid2D item in _1)
		{
			battleActorChar._0024Oab(battleActorChar, ProcessType.ProcessType_SummonOnceStart);
			if (_1._0024El()._0024Efd(_1, (int)battleActorChar2._0024gFC(), battleActorChar2._0024FFC(), item.m_x, item.m_y, 0, out _2, out var _, battleActorChar3))
			{
				if (_2 is BattleActorGroundBuf battleActorGroundBuf)
				{
					battleActorGroundBuf._0024dcA(battleActorChar3._0024AFC());
				}
				battleActorChar._0024mab(battleActorChar, _2, 0, 0, battleActorChar._0024lFC());
			}
			battleActorChar._0024Oab(battleActorChar, ProcessType.ProcessType_SummonOnceEnd);
		}
		battleActorChar._0024Oab(battleActorChar, ProcessType.ProcessType_SummonGroupEnd);
		battleActorChar._0024Cab();
		_1._0024El()._0024Lfd();
	}

	public static void _0024pp(this ActorBufBase _1, int _1, IEnumerable<Grid2D> _1, bool _1)
	{
		_1._0024Op(_1, _1, _1, _1: false);
	}

	public static void _0024Pp(this ActorBufBase _1, int _1, IEnumerable<BattleActorBase> _1, bool _1)
	{
		IEnumerable<Grid2D> enumerable = _0024Qp(_1);
		_1._0024pp(_1, enumerable, _1);
	}

	public static void _0024qp(this ActorBufBase _1, int _1, IEnumerable<BattleGrid> _1, bool _1)
	{
		IEnumerable<Grid2D> enumerable = _0024rp(_1);
		_1._0024pp(_1, enumerable, _1);
	}

	private static IEnumerable<Grid2D> _0024Qp(IEnumerable<BattleActorBase> _1)
	{
		foreach (BattleActorBase item in _1)
		{
			yield return item._0024lFC();
		}
	}

	private static IEnumerable<Grid2D> _0024rp(IEnumerable<BattleGrid> _1)
	{
		foreach (BattleGrid item in _1)
		{
			yield return item._0024DH();
		}
	}

	public static List<List<BattleGrid>> _0024Rp(IEnumerable<BattleGrid> _1)
	{
		List<List<BattleGrid>> list = new List<List<BattleGrid>>();
		if (_1 == null)
		{
			return list;
		}
		Dictionary<int, BattleGrid> dictionary = new Dictionary<int, BattleGrid>();
		foreach (BattleGrid item in _1)
		{
			if (item != null)
			{
				int key = item._0024DH()._0024yEb();
				if (!dictionary.ContainsKey(key))
				{
					dictionary.Add(key, item);
				}
			}
		}
		HashSet<int> hashSet = new HashSet<int>();
		Queue<BattleGrid> queue = new Queue<BattleGrid>();
		foreach (KeyValuePair<int, BattleGrid> item2 in dictionary)
		{
			if (hashSet.Contains(item2.Key))
			{
				continue;
			}
			List<BattleGrid> list2 = new List<BattleGrid>();
			hashSet.Add(item2.Key);
			queue.Enqueue(item2.Value);
			while (queue.Count > 0)
			{
				BattleGrid battleGrid = queue.Dequeue();
				list2.Add(battleGrid);
				foreach (Grid2D item3 in _0024sp(battleGrid._0024DH()))
				{
					int num = item3._0024yEb();
					if (dictionary.TryGetValue(num, out var value) && !hashSet.Contains(num))
					{
						hashSet.Add(num);
						queue.Enqueue(value);
					}
				}
			}
			list.Add(list2);
		}
		return list;
	}

	private static IEnumerable<Grid2D> _0024sp(Grid2D _1)
	{
		yield return new Grid2D(_1.X - 1, _1.Y);
		yield return new Grid2D(_1.X + 1, _1.Y);
		yield return new Grid2D(_1.X, _1.Y - 1);
		yield return new Grid2D(_1.X, _1.Y + 1);
	}

	public static int _0024Sp(int _1, int _1)
	{
		Dictionary<int, int> actorBufRankInfo = ConfigDataLoader.Instance.GetActorBufRankInfo(_1);
		if (actorBufRankInfo == null)
		{
			return _1;
		}
		int val = actorBufRankInfo.Count - 1;
		int num = -1;
		foreach (KeyValuePair<int, int> item in actorBufRankInfo)
		{
			if (item.Value == _1)
			{
				num = item.Key;
				break;
			}
		}
		if (num == -1)
		{
			return _1;
		}
		int val2 = num + _1;
		val2 = Math.Max(0, Math.Min(val, val2));
		return actorBufRankInfo.get_Item(val2);
	}

	public static IEnumerable<BattleGrid> _0024tp(BattleActorChar _1, Grid2D _1, IEnumerable<BattleGrid> _1, int _1)
	{
		BattleDir[] array = (BattleDir[])Enum.GetValues(typeof(BattleDir));
		foreach (BattleDir battleDir in array)
		{
			foreach (BattleGrid item in _0024up(_1, _1, _1, battleDir, _1))
			{
				yield return item;
			}
		}
	}

	public static IEnumerable<BattleGrid> _0024Tp(BattleActorChar _1, Grid2D _1, IEnumerable<KeyValuePair<BattleGrid, int>> _1, int _1)
	{
		return _0024tp(_1, _1, _1.Select((KeyValuePair<BattleGrid, int> keyValuePair) => keyValuePair.Key), _1);
	}

	private static IEnumerable<BattleGrid> _0024up(BattleActorChar _1, Grid2D _1, IEnumerable<BattleGrid> _1, BattleDir _1, int _1)
	{
		int num = 0;
		int num2 = 0;
		foreach (BattleGrid item in _1)
		{
			Grid2D grid2D = item._0024DH();
			if (Grid2D._0024Hfb(_1, grid2D) == _1)
			{
				if (_1._0024DjC(item) == int.MaxValue)
				{
					yield break;
				}
				num2++;
				int num3 = Grid2D._0024afb(_1, grid2D);
				if (num3 > num)
				{
					num = num3;
				}
			}
		}
		if (num2 != num)
		{
			yield break;
		}
		int num4 = _1;
		IBattleActorEnv battleActorEnv = ((IBattleActorCompOwner)_1)._0024qsC();
		int num5 = 1;
		while (num4 > 0)
		{
			Grid2D grid2D2 = Grid2D.Null;
			int num6 = num + num5;
			switch (_1)
			{
			case BattleDir.BattleDir_Up:
				grid2D2 = new Grid2D(_1.X, _1.Y + num6);
				break;
			case BattleDir.BattleDir_Down:
				grid2D2 = new Grid2D(_1.X, _1.Y - num6);
				break;
			case BattleDir.BattleDir_Left:
				grid2D2 = new Grid2D(_1.X - num6, _1.Y);
				break;
			case BattleDir.BattleDir_Right:
				grid2D2 = new Grid2D(_1.X + num6, _1.Y);
				break;
			}
			BattleGrid battleGrid = battleActorEnv._0024tEd(grid2D2);
			if (battleGrid == null)
			{
				break;
			}
			int num7 = _1._0024DjC(battleGrid);
			if (num7 == int.MaxValue || num7 > num4)
			{
				break;
			}
			BattleActorChar battleActorChar = battleGrid._0024JH();
			if (battleActorChar != null && !BattleTeamTypeRelationship._0024hyA(_1, battleActorChar) && !_1._0024JI())
			{
				break;
			}
			num4 -= num7;
			yield return battleGrid;
			num5++;
		}
	}
}
