using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorBufSummonFacilitieInSkillVertexGrid : ActorBufSummonFacilitieInSkillEdgeGridBase
{
	public ActorBufSummonFacilitieInSkillVertexGrid(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override List<BattleGrid> _0024dNC(List<BattleGrid> p1, BattleGrid p2)
	{
		int num = 0;
		List<BattleGrid> list = new List<BattleGrid>();
		if (p2 != null)
		{
			m_centerGrid = p2._0024DH();
		}
		else
		{
			m_centerGrid = m_owner._0024GGC();
		}
		int minX = int.MaxValue;
		int maxX = int.MinValue;
		int minY = int.MaxValue;
		int maxY = int.MinValue;
		foreach (BattleGrid item in p1)
		{
			Grid2D p3 = item._0024DH();
			if (p3.X > maxX)
			{
				maxX = p3.X;
			}
			if (p3.X < minX)
			{
				minX = p3.X;
			}
			if (p3.Y > maxY)
			{
				maxY = p3.Y;
			}
			if (p3.Y < minY)
			{
				minY = p3.Y;
			}
			int num2 = p3._0024cf(m_centerGrid);
			if (num2 > num)
			{
				num = num2;
				list.Clear();
			}
			if (num2 == num)
			{
				list.Add(item);
			}
		}
		List<BattleGrid> list2 = new List<BattleGrid>();
		bool flag = _0024Jt() == 4;
		if (flag)
		{
			list2 = _0024jt(p1);
		}
		else if (list.Count == _0024Jt())
		{
			list2.AddRange(list);
		}
		else
		{
			List<BattleGrid> list3 = p1.FindAll((BattleGrid battleGrid2) => battleGrid2._0024PfC() == minX);
			if (list3.Count > 1)
			{
				List<BattleGrid> collection = list3.FindAll((BattleGrid battleGrid2) => battleGrid2._0024qfC() == minY || battleGrid2._0024qfC() == maxY);
				list2.AddRange(collection);
			}
			else
			{
				list2.AddRange(list3);
			}
			List<BattleGrid> list4 = p1.FindAll((BattleGrid battleGrid2) => battleGrid2._0024PfC() == maxX);
			if (list4.Count > 1)
			{
				List<BattleGrid> collection2 = list4.FindAll((BattleGrid battleGrid2) => battleGrid2._0024qfC() == minY || battleGrid2._0024qfC() == maxY);
				list2.AddRange(collection2);
			}
			else
			{
				list2.AddRange(list4);
			}
			List<BattleGrid> list5 = p1.FindAll((BattleGrid battleGrid2) => battleGrid2._0024qfC() == minY);
			if (list5.Count > 1)
			{
				List<BattleGrid> collection3 = list5.FindAll((BattleGrid battleGrid2) => battleGrid2._0024PfC() == minX || battleGrid2._0024PfC() == maxX);
				list2.AddRange(collection3);
			}
			else
			{
				list2.AddRange(list5);
			}
			List<BattleGrid> list6 = p1.FindAll((BattleGrid battleGrid2) => battleGrid2._0024qfC() == maxY);
			if (list6.Count > 1)
			{
				List<BattleGrid> collection4 = list6.FindAll((BattleGrid battleGrid2) => battleGrid2._0024PfC() == minX || battleGrid2._0024PfC() == maxX);
				list2.AddRange(collection4);
			}
			else
			{
				list2.AddRange(list6);
			}
		}
		BattleGrid[,] p4 = _0024El()._0024ked();
		List<BattleGrid> finalList = new List<BattleGrid>();
		IBattleCompMap map = ((IBattleCompOwner)_0024El())._0024SDd();
		if (!flag)
		{
			list2 = list2.Distinct().ToList();
		}
		for (int num3 = 0; num3 < list2.Count; num3++)
		{
			BattleGrid battleGrid = list2.get_Item(num3);
			if (battleGrid == null)
			{
				finalList.Add(null);
				continue;
			}
			ConfigDataFacilitieInfo facInfo = ConfigDataLoader.Instance.GetConfigDataFacilitieInfo(_0024eNC(num3));
			int count = finalList.Count;
			GridUtility._0024ef(p4, battleGrid._0024DH(), 1, (BattleGrid battleGrid2) =>
			{
				if (battleGrid2 == null)
				{
					return false;
				}
				if (finalList.Contains(battleGrid2))
				{
					return false;
				}
				if (!_0024Gt() && battleGrid2._0024JH() != null)
				{
					return false;
				}
				if (!BattleCompActorContainer._0024ujA(BattleDir.BattleDir_Up, battleGrid2._0024DH(), facInfo, null, map, null, BattleActorSourceType.Summon, m_owner))
				{
					return false;
				}
				finalList.Add(battleGrid2);
				return true;
			});
			if (flag && finalList.Count == count)
			{
				finalList.Add(null);
			}
		}
		return finalList;
	}

	private List<BattleGrid> _0024jt(List<BattleGrid> p1)
	{
		List<BattleGrid> list = new List<BattleGrid>();
		if (p1.Count == 0)
		{
			return list;
		}
		BattleGrid battleGrid = p1.get_Item(0);
		BattleGrid battleGrid2 = battleGrid;
		BattleGrid battleGrid3 = battleGrid;
		BattleGrid battleGrid4 = battleGrid;
		foreach (BattleGrid item in p1)
		{
			int num = item._0024PfC();
			int num2 = item._0024qfC();
			if (num2 < battleGrid._0024qfC() || (num2 == battleGrid._0024qfC() && num < battleGrid._0024PfC()))
			{
				battleGrid = item;
			}
			if (num < battleGrid2._0024PfC() || (num == battleGrid2._0024PfC() && num2 > battleGrid2._0024qfC()))
			{
				battleGrid2 = item;
			}
			if (num > battleGrid3._0024PfC() || (num == battleGrid3._0024PfC() && num2 < battleGrid3._0024qfC()))
			{
				battleGrid3 = item;
			}
			if (num2 > battleGrid4._0024qfC() || (num2 == battleGrid4._0024qfC() && num > battleGrid4._0024PfC()))
			{
				battleGrid4 = item;
			}
		}
		list.Add(battleGrid);
		list.Add(battleGrid2);
		list.Add(battleGrid3);
		list.Add(battleGrid4);
		for (int num3 = list.Count - 1; num3 > 0; num3--)
		{
			if (list.IndexOf(list.get_Item(num3)) < num3)
			{
				list.set_Item(num3, (BattleGrid)null);
			}
		}
		return list;
	}

	protected override int _0024eNC(int p1)
	{
		if (_0024Jt() == 4 && m_confInfo.FuncParams.Count == 10 && p1 >= 0 && p1 < 4)
		{
			int num = m_confInfo.FuncParams.get_Item(6 + p1);
			if (num > 0)
			{
				return num;
			}
		}
		return _0024Ft();
	}

	protected override bool _0024ENC()
	{
		if (m_confInfo.FuncParams.Count > 3)
		{
			return m_confInfo.FuncParams.get_Item(3) > 0;
		}
		return false;
	}

	protected override int _0024fNC()
	{
		if (m_confInfo.FuncParams.Count > 4)
		{
			return m_confInfo.FuncParams.get_Item(4);
		}
		return 0;
	}

	protected int _0024Jt()
	{
		if (m_confInfo.FuncParams.Count > 5)
		{
			return m_confInfo.FuncParams.get_Item(5);
		}
		return 0;
	}
}
