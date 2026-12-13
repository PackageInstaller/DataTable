using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorBufSummonFacilitieInSkillVertexGrid : ActorBufSummonFacilitieInSkillEdgeGridBase
{
	public ActorBufSummonFacilitieInSkillVertexGrid(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override List<BattleGrid> _0024FMC(List<BattleGrid> _1, BattleGrid _1)
	{
		int num = 0;
		List<BattleGrid> list = new List<BattleGrid>();
		if (_1 != null)
		{
			m_centerGrid = _1._0024DH();
		}
		else
		{
			m_centerGrid = m_owner._0024lFC();
		}
		int minX = int.MaxValue;
		int maxX = int.MinValue;
		int minY = int.MaxValue;
		int maxY = int.MinValue;
		foreach (BattleGrid item in _1)
		{
			Grid2D grid2D = item._0024DH();
			if (grid2D.X > maxX)
			{
				maxX = grid2D.X;
			}
			if (grid2D.X < minX)
			{
				minX = grid2D.X;
			}
			if (grid2D.Y > maxY)
			{
				maxY = grid2D.Y;
			}
			if (grid2D.Y < minY)
			{
				minY = grid2D.Y;
			}
			int num2 = grid2D._0024cf(m_centerGrid);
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
		if (list.Count == _0024it())
		{
			list2.AddRange(list);
		}
		else
		{
			List<BattleGrid> list3 = _1.FindAll((BattleGrid battleGrid) => battleGrid._0024ueC() == minX);
			if (list3.Count > 1)
			{
				List<BattleGrid> collection = list3.FindAll((BattleGrid battleGrid) => battleGrid._0024UeC() == minY || battleGrid._0024UeC() == maxY);
				list2.AddRange(collection);
			}
			else
			{
				list2.AddRange(list3);
			}
			List<BattleGrid> list4 = _1.FindAll((BattleGrid battleGrid) => battleGrid._0024ueC() == maxX);
			if (list4.Count > 1)
			{
				List<BattleGrid> collection2 = list4.FindAll((BattleGrid battleGrid) => battleGrid._0024UeC() == minY || battleGrid._0024UeC() == maxY);
				list2.AddRange(collection2);
			}
			else
			{
				list2.AddRange(list4);
			}
			List<BattleGrid> list5 = _1.FindAll((BattleGrid battleGrid) => battleGrid._0024UeC() == minY);
			if (list5.Count > 1)
			{
				List<BattleGrid> collection3 = list5.FindAll((BattleGrid battleGrid) => battleGrid._0024ueC() == minX || battleGrid._0024ueC() == maxX);
				list2.AddRange(collection3);
			}
			else
			{
				list2.AddRange(list5);
			}
			List<BattleGrid> list6 = _1.FindAll((BattleGrid battleGrid) => battleGrid._0024UeC() == maxY);
			if (list6.Count > 1)
			{
				List<BattleGrid> collection4 = list6.FindAll((BattleGrid battleGrid) => battleGrid._0024ueC() == minX || battleGrid._0024ueC() == maxX);
				list2.AddRange(collection4);
			}
			else
			{
				list2.AddRange(list6);
			}
		}
		BattleGrid[,] array = _0024El()._0024idd();
		List<BattleGrid> finalList = new List<BattleGrid>();
		ConfigDataFacilitieInfo facInfo = ConfigDataLoader.Instance.GetConfigDataFacilitieInfo(_0024Et());
		IBattleCompMap map = ((IBattleCompOwner)_0024El())._0024QCd();
		foreach (BattleGrid item2 in list2.Distinct())
		{
			GridUtility._0024ef(array, item2._0024DH(), 1, (BattleGrid battleGrid) =>
			{
				if (battleGrid == null)
				{
					return false;
				}
				if (finalList.Contains(battleGrid))
				{
					return false;
				}
				if (!_0024Ft() && battleGrid._0024JH() != null)
				{
					return false;
				}
				if (!BattleCompActorContainer._0024ejA(BattleDir.BattleDir_Up, battleGrid._0024DH(), facInfo, null, map, null, BattleActorSourceType.Summon, m_owner))
				{
					return false;
				}
				finalList.Add(battleGrid);
				return true;
			});
		}
		return finalList;
	}

	protected override bool _0024GMC()
	{
		if (m_confInfo.FuncParams.Count > 3)
		{
			return m_confInfo.FuncParams.get_Item(3) > 0;
		}
		return false;
	}

	protected override int _0024hMC()
	{
		if (m_confInfo.FuncParams.Count > 4)
		{
			return m_confInfo.FuncParams.get_Item(4);
		}
		return 0;
	}

	protected int _0024it()
	{
		if (m_confInfo.FuncParams.Count > 5)
		{
			return m_confInfo.FuncParams.get_Item(5);
		}
		return 0;
	}
}
