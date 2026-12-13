using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleCompFormationSetupGDTribulation : BattleCompFormationSetup4SinglePlayer
{
	private readonly int _0024Ls;

	private readonly int _0024ms;

	public BattleCompFormationSetupGDTribulation(IBattleCompOwner _1, List<PlayerTeamBattleFormationInfo> _1, uint _1, int _1, int _1)
		: base(_1, _1, _1)
	{
		_0024Ls = _1;
		_0024ms = _1;
	}

	protected override bool _0024JXC(int _1, BattleGrid _1, out int _1)
	{
		if (_0024QnA(out var _2))
		{
			bool flag = _1 == _0024ms;
			bool flag2 = Grid2D._0024bfb(_1._0024DH(), _2);
			if (flag != flag2)
			{
				_1 = 15293;
				return false;
			}
		}
		_1 = 0;
		return true;
	}

	public override bool _0024tXC(ControllerId _1, out int _1)
	{
		if (!base._0024tXC(_1, out _1))
		{
			return false;
		}
		if (!_0024QnA(out var _2))
		{
			_1 = 0;
			return true;
		}
		BattleGrid battleGrid = m_compMap._0024AeC(_2);
		if (battleGrid == null)
		{
			_1 = 1014;
			return false;
		}
		BattleActorChar battleActorChar = battleGrid._0024JH();
		if (battleActorChar == null || battleActorChar._0024MIC() != _0024ms)
		{
			_1 = 15293;
			return false;
		}
		_1 = 0;
		return true;
	}

	private bool _0024QnA(out Grid2D _1)
	{
		_1 = Grid2D.Null;
		if (_0024ms <= 0)
		{
			return false;
		}
		ConfigDataGDTribulationLevelInfo configDataGDTribulationLevelInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationLevelInfo(_0024Ls);
		List<ConfActorPose> list = _0024GXC();
		if (configDataGDTribulationLevelInfo == null || list == null || configDataGDTribulationLevelInfo.LeaderFormationPos < 0 || configDataGDTribulationLevelInfo.LeaderFormationPos >= list.Count)
		{
			return false;
		}
		ConfActorPose confActorPose = list.get_Item(configDataGDTribulationLevelInfo.LeaderFormationPos);
		_1 = new Grid2D(confActorPose.X, confActorPose.Y);
		return true;
	}
}
