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

	protected override bool _0024jkC()
	{
		if (!base._0024jkC())
		{
			return false;
		}
		BattleGrid battleGrid = _0024GT();
		if (battleGrid == null)
		{
			return false;
		}
		if (!_0024gT())
		{
			return _0024KMC(battleGrid);
		}
		return _0024PMC().Count > 0;
	}

	protected override List<BattleGrid> _0024PMC()
	{
		BattleGrid battleGrid = _0024GT();
		if (battleGrid == null)
		{
			return EnumerableEmptyRefs.EmptyGrids;
		}
		if (!_0024gT() || _0024FT(battleGrid))
		{
			return new List<BattleGrid>(1) { battleGrid };
		}
		return _0024fT(battleGrid);
	}

	private List<BattleGrid> _0024fT(BattleGrid _1)
	{
		List<BattleGrid> destGrids = new List<BattleGrid>();
		BattleGrid[,] array = _0024El()._0024idd();
		Grid2D grid2D = _1._0024DH();
		GridUtility._0024ef(array, grid2D, _0024lMC(), (BattleGrid battleGrid) =>
		{
			if (battleGrid == null)
			{
				return false;
			}
			if (destGrids.Contains(battleGrid))
			{
				return false;
			}
			if (!_0024FT(battleGrid))
			{
				return false;
			}
			destGrids.Add(battleGrid);
			return true;
		});
		return destGrids;
	}

	private bool _0024FT(BattleGrid _1)
	{
		if (_1 == null)
		{
			return false;
		}
		ConfigDataFacilitieInfo configDataFacilitieInfo = ConfigDataLoader.Instance.GetConfigDataFacilitieInfo(_0024zt());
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
		IBattleCompMap battleCompMap = ((IBattleCompOwner)_0024El())._0024QCd();
		if (BattleCompActorContainer._0024ejA(BattleDir.BattleDir_Up, _1._0024DH(), configDataFacilitieInfo, configDataFacilitieStateInfo, battleCompMap, list, BattleActorSourceType.Summon, m_owner))
		{
			return _0024KMC(_1);
		}
		return false;
	}

	private bool _0024gT()
	{
		if (m_confInfo.FuncParams.Count > 7)
		{
			return m_confInfo.FuncParams.get_Item(7) > 0;
		}
		return false;
	}

	private BattleGrid _0024GT()
	{
		return _0024El()._0024Udd().ActiveSkill?._0024yeA();
	}

	protected override bool _0024KMC(BattleGrid _1)
	{
		BattleActorFacilitie battleActorFacilitie = _1._0024oH();
		ConfigDataFacilitieInfo configDataFacilitieInfo = ConfigDataLoader.Instance.GetConfigDataFacilitieInfo(_0024zt());
		if (battleActorFacilitie != null)
		{
			if (battleActorFacilitie._0024wBA(configDataFacilitieInfo))
			{
				if (!_0024hT())
				{
					return _1._0024JH() == null;
				}
				return true;
			}
			return false;
		}
		if (!_0024hT())
		{
			return _1._0024JH() == null;
		}
		return true;
	}

	protected override int _0024lMC()
	{
		return 1;
	}

	protected override int _0024qMC()
	{
		return 0;
	}

	protected bool _0024hT()
	{
		return Config.FuncParams.get_Item(1) == 1;
	}

	protected override Grid2D? _0024LMC(BattleActorBase _1)
	{
		int num = Config.FuncParams.get_Item(4);
		if (_1 == null)
		{
			return base._0024LMC(null);
		}
		Grid2D value = _1._0024lFC();
		switch (num)
		{
		case 1:
			value._0024XEb(value.X, value.Y - 1);
			break;
		case 2:
			value._0024XEb(value.X + 1, value.Y);
			break;
		case 3:
			value._0024XEb(value.X, value.Y + 1);
			break;
		case 4:
			value._0024XEb(value.X - 1, value.Y);
			break;
		}
		return value;
	}

	protected override bool _0024HMC()
	{
		if (m_confInfo.FuncParams.Count > 5)
		{
			return m_confInfo.FuncParams.get_Item(5) > 0;
		}
		return false;
	}

	protected override int _0024iMC()
	{
		if (m_confInfo.FuncParams.Count > 6)
		{
			return m_confInfo.FuncParams.get_Item(6);
		}
		return 0;
	}
}
