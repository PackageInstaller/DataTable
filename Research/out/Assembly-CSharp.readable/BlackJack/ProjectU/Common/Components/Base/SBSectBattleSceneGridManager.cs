using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common.Components.Base;

public class SBSectBattleSceneGridManager : IGridEnv<SBSectBattleGrid>
{
	private readonly IEnumerable<SBSectBattleGrid> _0024npb;

	private readonly ListPool<SBSectBattleGrid> _0024Npb;

	public SBSectBattleSceneGridManager(int p1, ListPool<SBSectBattleGrid> p2)
	{
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(p1);
		ConfigDataBattleMapInfo configDataBattleMapInfo = ConfigDataBattleMapLoader.Instance.GetConfigDataBattleMapInfo(configDataBattleSceneInfo.BattleMapId);
		_0024npb = configDataBattleMapInfo.Grids.Select((BattleGridInfo p3) => new SBSectBattleGrid(p3));
		_0024Npb = p2;
	}

	public SBSectBattleGrid _0024eaC(int p1, int p2)
	{
		foreach (SBSectBattleGrid item in _0024npb)
		{
			if (item._0024PfC() == p1 && item._0024qfC() == p2)
			{
				return item;
			}
		}
		return null;
	}

	public IEnumerable<SBSectBattleGrid> _0024EaC()
	{
		return _0024npb;
	}

	public ListPool<SBSectBattleGrid> _0024faC()
	{
		return _0024Npb;
	}
}
