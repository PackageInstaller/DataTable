using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common.Components.Base;

public class SBSectBattleSceneGridManager : IGridEnv<SBSectBattleGrid>
{
	private readonly IEnumerable<SBSectBattleGrid> _0024POb;

	private readonly ListPool<SBSectBattleGrid> _0024qOb;

	public SBSectBattleSceneGridManager(int _1, ListPool<SBSectBattleGrid> _1)
	{
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(_1);
		ConfigDataBattleMapInfo configDataBattleMapInfo = ConfigDataBattleMapLoader.Instance.GetConfigDataBattleMapInfo(configDataBattleSceneInfo.BattleMapId);
		_0024POb = configDataBattleMapInfo.Grids.Select((BattleGridInfo battleGridInfo) => new SBSectBattleGrid(battleGridInfo));
		_0024qOb = _1;
	}

	public SBSectBattleGrid _0024jzc(int _1, int _1)
	{
		foreach (SBSectBattleGrid item in _0024POb)
		{
			if (item._0024ueC() == _1 && item._0024UeC() == _1)
			{
				return item;
			}
		}
		return null;
	}

	public IEnumerable<SBSectBattleGrid> _0024Jzc()
	{
		return _0024POb;
	}

	public ListPool<SBSectBattleGrid> _0024kzc()
	{
		return _0024qOb;
	}
}
