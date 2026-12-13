using System.Collections.Generic;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufSummonFacilityOnGridSelect : ActorBufSummonFacilityBySelf
{
	protected ActorBufSummonFacilityOnGridSelect(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override bool _0024MFC()
	{
		if (!base._0024MFC())
		{
			return false;
		}
		BattleGrid battleGrid = _0024hT();
		if (battleGrid == null)
		{
			return false;
		}
		if (!_0024GT())
		{
			return _0024oiC(battleGrid);
		}
		return _0024tiC().Count > 0;
	}

	protected override List<BattleGrid> _0024tiC()
	{
		BattleGrid battleGrid = _0024hT();
		if (battleGrid == null)
		{
			return EnumerableEmptyRefs.EmptyGrids;
		}
		if (!_0024GT() || _0024gT(battleGrid))
		{
			return new List<BattleGrid>(1) { battleGrid };
		}
		return _0024FT(battleGrid);
	}

	private List<BattleGrid> _0024FT(BattleGrid _1)
	{
		List<BattleGrid> destGrids = new List<BattleGrid>();
		BattleGrid[,] array = _0024El()._0024gYC();
		Grid2D grid2D = _1._0024dH();
		GridUtility._0024Df(array, grid2D, _0024OiC(), (BattleGrid battleGrid) =>
		{
			if (battleGrid == null)
			{
				return false;
			}
			if (destGrids.Contains(battleGrid))
			{
				return false;
			}
			if (!_0024gT(battleGrid))
			{
				return false;
			}
			destGrids.Add(battleGrid);
			return true;
		});
		return destGrids;
	}

	private bool _0024gT(BattleGrid _1)
	{
		if (_1 == null)
		{
			return false;
		}
		ConfigDataFacilitieInfo configDataFacilitieInfo = ConfigDataLoader.Instance.GetConfigDataFacilitieInfo(_0024Zt());
		if (configDataFacilitieInfo == null || configDataFacilitieInfo.States.Count == 0)
		{
			return false;
		}
		ConfigDataFacilitieStateInfo configDataFacilitieStateInfo = ConfigDataLoader.Instance.GetConfigDataFacilitieStateInfo(configDataFacilitieInfo.States.get_Item(0));
		if (configDataFacilitieStateInfo == null)
		{
			return false;
		}
		List<BattleGrid> list = new List<BattleGrid>();
		IBattleCompMap battleCompMap = ((IBattleCompOwner)_0024El())._0024OyC();
		if (BattleCompActorContainer._0024ZIA(BattleDir.BattleDir_Up, _1._0024dH(), configDataFacilitieInfo, configDataFacilitieStateInfo, battleCompMap, list, BattleActorSourceType.Summon, m_owner))
		{
			return _0024oiC(_1);
		}
		return false;
	}

	private bool _0024GT()
	{
		if (m_confInfo.FuncParams.Count > 7)
		{
			return m_confInfo.FuncParams.get_Item(7) > 0;
		}
		return false;
	}

	private BattleGrid _0024hT()
	{
		return _0024El()._0024SYC().ActiveSkill?._0024aEA();
	}

	protected override bool _0024oiC(BattleGrid _1)
	{
		BattleActorFacilitie battleActorFacilitie = _1._0024NH();
		ConfigDataFacilitieInfo configDataFacilitieInfo = ConfigDataLoader.Instance.GetConfigDataFacilitieInfo(_0024Zt());
		if (battleActorFacilitie != null)
		{
			if (battleActorFacilitie._0024YBA(configDataFacilitieInfo))
			{
				if (!_0024HT())
				{
					return _1._0024jH() == null;
				}
				return true;
			}
			return false;
		}
		if (!_0024HT())
		{
			return _1._0024jH() == null;
		}
		return true;
	}

	protected override int _0024OiC()
	{
		return 1;
	}

	protected override int _0024TiC()
	{
		return 0;
	}

	protected bool _0024HT()
	{
		return Config.FuncParams.get_Item(1) == 1;
	}

	protected override Grid2D? _0024piC(BattleActorBase _1)
	{
		int num = Config.FuncParams.get_Item(4);
		if (_1 == null)
		{
			return base._0024piC(null);
		}
		Grid2D value = _1._0024pbC();
		switch (num)
		{
		case 1:
			value._0024wEb(value.X, value.Y - 1);
			break;
		case 2:
			value._0024wEb(value.X + 1, value.Y);
			break;
		case 3:
			value._0024wEb(value.X, value.Y + 1);
			break;
		case 4:
			value._0024wEb(value.X - 1, value.Y);
			break;
		}
		return value;
	}

	protected override bool _0024liC()
	{
		if (m_confInfo.FuncParams.Count > 5)
		{
			return m_confInfo.FuncParams.get_Item(5) > 0;
		}
		return false;
	}

	protected override int _0024LiC()
	{
		if (m_confInfo.FuncParams.Count > 6)
		{
			return m_confInfo.FuncParams.get_Item(6);
		}
		return 0;
	}
}
