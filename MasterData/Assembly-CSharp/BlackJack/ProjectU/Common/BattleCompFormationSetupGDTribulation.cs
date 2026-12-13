using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleCompFormationSetupGDTribulation : BattleCompFormationSetup4SinglePlayer
{
	private readonly int _0024Hs;

	private readonly int _0024is;

	public BattleCompFormationSetupGDTribulation(IBattleCompOwner _1, List<PlayerTeamBattleFormationInfo> _1, uint _1, int _1, int _1)
		: base(_1, _1, _1)
	{
		_0024Hs = _1;
		_0024is = _1;
	}

	protected override bool _0024htC(int _1, BattleGrid _1, out int _1)
	{
		if (_0024mnA(out var _2))
		{
			bool flag = _1 == _0024is;
			bool flag2 = Grid2D._0024ZEb(_1._0024dH(), _2);
			if (flag != flag2)
			{
				_1 = 15293;
				return false;
			}
		}
		_1 = 0;
		return true;
	}

	public override bool _0024QtC(ControllerId _1, out int _1)
	{
		if (!base._0024QtC(_1, out _1))
		{
			return false;
		}
		if (!_0024mnA(out var _2))
		{
			_1 = 0;
			return true;
		}
		BattleGrid battleGrid = m_compMap._0024fZc(_2);
		if (battleGrid == null)
		{
			_1 = 1014;
			return false;
		}
		BattleActorChar battleActorChar = battleGrid._0024jH();
		if (battleActorChar == null || battleActorChar._0024QeC() != _0024is)
		{
			_1 = 15293;
			return false;
		}
		_1 = 0;
		return true;
	}

	private bool _0024mnA(out Grid2D _1)
	{
		_1 = Grid2D.Null;
		if (_0024is <= 0)
		{
			return false;
		}
		ConfigDataGDTribulationLevelInfo configDataGDTribulationLevelInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationLevelInfo(_0024Hs);
		List<ConfActorPose> list = _0024etC();
		if (configDataGDTribulationLevelInfo == null || list == null || configDataGDTribulationLevelInfo.LeaderFormationPos < 0 || configDataGDTribulationLevelInfo.LeaderFormationPos >= list.Count)
		{
			return false;
		}
		ConfActorPose confActorPose = list.get_Item(configDataGDTribulationLevelInfo.LeaderFormationPos);
		_1 = new Grid2D(confActorPose.X, confActorPose.Y);
		return true;
	}
}
