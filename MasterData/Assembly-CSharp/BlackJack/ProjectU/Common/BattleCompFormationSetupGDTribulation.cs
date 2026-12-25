using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleCompFormationSetupGDTribulation : BattleCompFormationSetup4SinglePlayer
{
	private readonly int _0024Vs;

	private readonly int _0024ws;

	public BattleCompFormationSetupGDTribulation(IBattleCompOwner p1, List<PlayerTeamBattleFormationInfo> p2, uint p3, int p4, int p5)
		: base(p1, p2, p3)
	{
		_0024Vs = p4;
		_0024ws = p5;
	}

	protected override bool _0024kYC(int p1, BattleGrid p2, out int p3)
	{
		if (_0024GNA(out var p4))
		{
			bool flag = p1 == _0024ws;
			bool flag2 = Grid2D._0024hFb(p2._0024DH(), p4);
			if (flag != flag2)
			{
				p3 = 15293;
				return false;
			}
		}
		p3 = 0;
		return true;
	}

	public override bool _0024TYC(ControllerId p1, out int p2)
	{
		if (!base._0024TYC(p1, out p2))
		{
			return false;
		}
		if (!_0024GNA(out var p3))
		{
			p2 = 0;
			return true;
		}
		BattleGrid battleGrid = m_compMap._0024wEC(p3);
		if (battleGrid == null)
		{
			p2 = 1014;
			return false;
		}
		BattleActorChar battleActorChar = battleGrid._0024JH();
		if (battleActorChar == null || battleActorChar._0024IJC() != _0024ws)
		{
			p2 = 15293;
			return false;
		}
		p2 = 0;
		return true;
	}

	private bool _0024GNA(out Grid2D p1)
	{
		p1 = Grid2D.Null;
		if (_0024ws <= 0)
		{
			return false;
		}
		ConfigDataGDTribulationLevelInfo configDataGDTribulationLevelInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationLevelInfo(_0024Vs);
		List<ConfActorPose> list = _0024hYC();
		if (configDataGDTribulationLevelInfo == null || list == null || configDataGDTribulationLevelInfo.LeaderFormationPos < 0 || configDataGDTribulationLevelInfo.LeaderFormationPos >= list.Count)
		{
			return false;
		}
		ConfActorPose confActorPose = list.get_Item(configDataGDTribulationLevelInfo.LeaderFormationPos);
		p1 = new Grid2D(confActorPose.X, confActorPose.Y);
		return true;
	}
}
