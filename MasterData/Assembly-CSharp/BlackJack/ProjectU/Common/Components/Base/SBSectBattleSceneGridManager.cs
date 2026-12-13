using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common.Components.Base;

public class SBSectBattleSceneGridManager : IGridEnv<SBSectBattleGrid>
{
	private readonly IEnumerable<SBSectBattleGrid> _0024pmb;

	private readonly ListPool<SBSectBattleGrid> _0024Pmb;

	public SBSectBattleSceneGridManager(int _1, ListPool<SBSectBattleGrid> _1)
	{
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(_1);
		ConfigDataBattleMapInfo configDataBattleMapInfo = ConfigDataBattleMapLoader.Instance.GetConfigDataBattleMapInfo(configDataBattleSceneInfo.BattleMapId);
		_0024pmb = configDataBattleMapInfo.Grids.Select((BattleGridInfo battleGridInfo) => new SBSectBattleGrid(battleGridInfo));
		_0024Pmb = _1;
	}

	public SBSectBattleGrid _0024nUc(int _1, int _1)
	{
		foreach (SBSectBattleGrid item in _0024pmb)
		{
			if (item._0024YZc() == _1 && item._0024zZc() == _1)
			{
				return item;
			}
		}
		return null;
	}

	public IEnumerable<SBSectBattleGrid> _0024NUc()
	{
		return _0024pmb;
	}

	public ListPool<SBSectBattleGrid> _0024oUc()
	{
		return _0024Pmb;
	}
}
