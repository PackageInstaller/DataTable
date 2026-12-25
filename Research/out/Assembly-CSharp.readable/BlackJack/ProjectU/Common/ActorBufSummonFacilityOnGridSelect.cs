using System.Collections.Generic;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufSummonFacilityOnGridSelect : ActorBufSummonFacilityBySelf
{
	protected ActorBufSummonFacilityOnGridSelect(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override bool _0024GlC()
	{
		if (!base._0024GlC())
		{
			return false;
		}
		BattleGrid battleGrid = _0024iT();
		if (battleGrid == null)
		{
			return false;
		}
		if (!_0024HT())
		{
			return _0024INC(battleGrid);
		}
		return _0024oNC().Count > 0;
	}

	protected override List<BattleGrid> _0024oNC()
	{
		BattleGrid battleGrid = _0024iT();
		if (battleGrid == null)
		{
			return EnumerableEmptyRefs.EmptyGrids;
		}
		if (!_0024HT() || _0024hT(battleGrid))
		{
			return new List<BattleGrid>(1) { battleGrid };
		}
		return _0024GT(battleGrid);
	}

	private List<BattleGrid> _0024GT(BattleGrid p1)
	{
		List<BattleGrid> destGrids = new List<BattleGrid>();
		BattleGrid[,] p2 = _0024El()._0024ked();
		Grid2D p3 = p1._0024DH();
		GridUtility._0024ef(p2, p3, _0024JNC(), (BattleGrid battleGrid) =>
		{
			if (battleGrid == null)
			{
				return false;
			}
			if (destGrids.Contains(battleGrid))
			{
				return false;
			}
			if (!_0024hT(battleGrid))
			{
				return false;
			}
			destGrids.Add(battleGrid);
			return true;
		});
		return destGrids;
	}

	private bool _0024hT(BattleGrid p1)
	{
		if (p1 == null)
		{
			return false;
		}
		ConfigDataFacilitieInfo configDataFacilitieInfo = ConfigDataLoader.Instance.GetConfigDataFacilitieInfo(_0024AT());
		if (configDataFacilitieInfo == null || configDataFacilitieInfo.States.Count == 0)
		{
			return false;
		}
		ConfigDataFacilitieStateInfo configDataFacilitieStateInfo = ConfigDataLoader.Instance.GetConfigDataFacilitieStateInfo(configDataFacilitieInfo.States.get_Item(0));
		if (configDataFacilitieStateInfo == null)
		{
			return false;
		}
		List<BattleGrid> p2 = new List<BattleGrid>();
		IBattleCompMap p3 = ((IBattleCompOwner)_0024El())._0024SDd();
		if (BattleCompActorContainer._0024ujA(BattleDir.BattleDir_Up, p1._0024DH(), configDataFacilitieInfo, configDataFacilitieStateInfo, p3, p2, BattleActorSourceType.Summon, m_owner))
		{
			return _0024INC(p1);
		}
		return false;
	}

	private bool _0024HT()
	{
		if (m_confInfo.FuncParams.Count > 7)
		{
			return m_confInfo.FuncParams.get_Item(7) > 0;
		}
		return false;
	}

	private BattleGrid _0024iT()
	{
		return _0024El()._0024Wed().ActiveSkill?._0024CEA();
	}

	protected override bool _0024INC(BattleGrid p1)
	{
		BattleActorFacilitie battleActorFacilitie = p1._0024oH();
		ConfigDataFacilitieInfo configDataFacilitieInfo = ConfigDataLoader.Instance.GetConfigDataFacilitieInfo(_0024AT());
		if (battleActorFacilitie != null)
		{
			if (battleActorFacilitie._0024bcA(configDataFacilitieInfo))
			{
				if (!_0024IT())
				{
					return p1._0024JH() == null;
				}
				return true;
			}
			return false;
		}
		if (!_0024IT())
		{
			return p1._0024JH() == null;
		}
		return true;
	}

	protected override int _0024JNC()
	{
		return 1;
	}

	protected override int _0024ONC()
	{
		return 0;
	}

	protected bool _0024IT()
	{
		return Config.FuncParams.get_Item(1) == 1;
	}

	protected override Grid2D? _0024kNC(BattleActorBase p1)
	{
		int num = Config.FuncParams.get_Item(4);
		if (p1 == null)
		{
			return base._0024kNC(null);
		}
		Grid2D value = p1._0024GGC();
		switch (num)
		{
		case 1:
			value._0024DFb(value.X, value.Y - 1);
			break;
		case 2:
			value._0024DFb(value.X + 1, value.Y);
			break;
		case 3:
			value._0024DFb(value.X, value.Y + 1);
			break;
		case 4:
			value._0024DFb(value.X - 1, value.Y);
			break;
		}
		return value;
	}

	protected override bool _0024FNC()
	{
		if (m_confInfo.FuncParams.Count > 5)
		{
			return m_confInfo.FuncParams.get_Item(5) > 0;
		}
		return false;
	}

	protected override int _0024gNC()
	{
		if (m_confInfo.FuncParams.Count > 6)
		{
			return m_confInfo.FuncParams.get_Item(6);
		}
		return 0;
	}
}
