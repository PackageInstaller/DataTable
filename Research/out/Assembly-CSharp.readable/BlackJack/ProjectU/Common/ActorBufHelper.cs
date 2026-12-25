using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public static class ActorBufHelper
{
	public static void _0024Op(this ActorBufBase p1, int p2, IEnumerable<Grid2D> p3, bool p4, bool p5)
	{
		if (p3 == null || !p3.Any())
		{
			return;
		}
		BattleActorBase p6 = null;
		BattleActorChar battleActorChar = p1._0024al();
		battleActorChar._0024hAb();
		battleActorChar._0024tAb(battleActorChar, ProcessType.ProcessType_SummonGroupStart);
		BattleActorChar battleActorChar2 = battleActorChar;
		if (p5 && p1._0024bl() != null)
		{
			battleActorChar2 = p1._0024bl();
		}
		BattleActorChar battleActorChar3 = null;
		battleActorChar3 = ((!p4 || p1._0024bl() == null) ? battleActorChar : p1._0024bl());
		foreach (Grid2D item in p3)
		{
			battleActorChar._0024tAb(battleActorChar, ProcessType.ProcessType_SummonOnceStart);
			if (p1._0024El()._0024Ggd(p2, (int)battleActorChar2._0024BGC(), battleActorChar2._0024bGC(), item.m_x, item.m_y, 0, out p6, out var _, battleActorChar3))
			{
				if (p6 is BattleActorGroundBuf battleActorGroundBuf)
				{
					battleActorGroundBuf._0024icA(battleActorChar3._0024wgC());
				}
				battleActorChar._0024QAb(battleActorChar, p6, 0, 0, battleActorChar._0024GGC());
			}
			battleActorChar._0024tAb(battleActorChar, ProcessType.ProcessType_SummonOnceEnd);
		}
		battleActorChar._0024tAb(battleActorChar, ProcessType.ProcessType_SummonGroupEnd);
		battleActorChar._0024hAb();
		p1._0024El()._0024Ngd();
	}

	public static void _0024pp(this ActorBufBase p1, int p2, IEnumerable<Grid2D> p3, bool p4)
	{
		p1._0024Op(p2, p3, p4, p5: false);
	}

	public static void _0024Pp(this ActorBufBase p1, int p2, IEnumerable<BattleActorBase> p3, bool p4)
	{
		IEnumerable<Grid2D> p5 = _0024Qp(p3);
		p1._0024pp(p2, p5, p4);
	}

	public static void _0024qp(this ActorBufBase p1, int p2, IEnumerable<BattleGrid> p3, bool p4)
	{
		IEnumerable<Grid2D> p5 = _0024rp(p3);
		p1._0024pp(p2, p5, p4);
	}

	private static IEnumerable<Grid2D> _0024Qp(IEnumerable<BattleActorBase> p1)
	{
		foreach (BattleActorBase item in p1)
		{
			yield return item._0024GGC();
		}
	}

	private static IEnumerable<Grid2D> _0024rp(IEnumerable<BattleGrid> p1)
	{
		foreach (BattleGrid item in p1)
		{
			yield return item._0024DH();
		}
	}

	public static List<List<BattleGrid>> _0024Rp(IEnumerable<BattleGrid> p1)
	{
		List<List<BattleGrid>> list = new List<List<BattleGrid>>();
		if (p1 == null)
		{
			return list;
		}
		Dictionary<int, BattleGrid> dictionary = new Dictionary<int, BattleGrid>();
		foreach (BattleGrid item in p1)
		{
			if (item != null)
			{
				int key = item._0024DH()._0024eFb();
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
					int num = item3._0024eFb();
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

	private static IEnumerable<Grid2D> _0024sp(Grid2D p1)
	{
		yield return new Grid2D(p1.X - 1, p1.Y);
		yield return new Grid2D(p1.X + 1, p1.Y);
		yield return new Grid2D(p1.X, p1.Y - 1);
		yield return new Grid2D(p1.X, p1.Y + 1);
	}

	public static int _0024Sp(int p1, int p2)
	{
		Dictionary<int, int> actorBufRankInfo = ConfigDataLoader.Instance.GetActorBufRankInfo(p1);
		if (actorBufRankInfo == null)
		{
			return p1;
		}
		int val = actorBufRankInfo.Count - 1;
		int num = -1;
		foreach (KeyValuePair<int, int> item in actorBufRankInfo)
		{
			if (item.Value == p1)
			{
				num = item.Key;
				break;
			}
		}
		if (num == -1)
		{
			return p1;
		}
		int val2 = num + p2;
		val2 = Math.Max(0, Math.Min(val, val2));
		return actorBufRankInfo.get_Item(val2);
	}

	public static IEnumerable<BattleGrid> _0024tp(BattleActorChar p1, Grid2D p2, IEnumerable<BattleGrid> p3, int p4)
	{
		BattleDir[] array = (BattleDir[])Enum.GetValues(typeof(BattleDir));
		foreach (BattleDir p5 in array)
		{
			foreach (BattleGrid item in _0024up(p1, p2, p3, p5, p4))
			{
				yield return item;
			}
		}
	}

	public static IEnumerable<BattleGrid> _0024Tp(BattleActorChar p1, Grid2D p2, IEnumerable<KeyValuePair<BattleGrid, int>> p3, int p4)
	{
		return _0024tp(p1, p2, p3.Select((KeyValuePair<BattleGrid, int> keyValuePair) => keyValuePair.Key), p4);
	}

	private static IEnumerable<BattleGrid> _0024up(BattleActorChar p1, Grid2D p2, IEnumerable<BattleGrid> p3, BattleDir p4, int p5)
	{
		int num = 0;
		int num2 = 0;
		foreach (BattleGrid item in p3)
		{
			Grid2D p6 = item._0024DH();
			if (Grid2D._0024NFb(p2, p6) == p4)
			{
				if (p1._0024ZJC(item) == int.MaxValue)
				{
					yield break;
				}
				num2++;
				int num3 = Grid2D._0024gFb(p2, p6);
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
		int num4 = p5;
		IBattleActorEnv battleActorEnv = ((IBattleActorCompOwner)p1)._0024OtC();
		int num5 = 1;
		while (num4 > 0)
		{
			Grid2D p7 = Grid2D.Null;
			int num6 = num + num5;
			switch (p4)
			{
			case BattleDir.BattleDir_Up:
				p7 = new Grid2D(p2.X, p2.Y + num6);
				break;
			case BattleDir.BattleDir_Down:
				p7 = new Grid2D(p2.X, p2.Y - num6);
				break;
			case BattleDir.BattleDir_Left:
				p7 = new Grid2D(p2.X - num6, p2.Y);
				break;
			case BattleDir.BattleDir_Right:
				p7 = new Grid2D(p2.X + num6, p2.Y);
				break;
			}
			BattleGrid battleGrid = battleActorEnv._0024vFd(p7);
			if (battleGrid == null)
			{
				break;
			}
			int num7 = p1._0024ZJC(battleGrid);
			if (num7 == int.MaxValue || num7 > num4)
			{
				break;
			}
			BattleActorChar battleActorChar = battleGrid._0024JH();
			if (battleActorChar != null && !BattleTeamTypeRelationship._0024bYA(p1, battleActorChar) && !p1._0024JI())
			{
				break;
			}
			num4 -= num7;
			yield return battleGrid;
			num5++;
		}
	}
}
