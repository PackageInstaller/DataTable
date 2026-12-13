using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class TearlessGateBufMonsterBattleAssist : TearlessGateBufBase
{
	public TearlessGateBufMonsterBattleAssist(int _1, IGamePlayerTearlessGateEnv _1, ITearlessGateBufOwner _1)
		: base(_1, _1, _1)
	{
	}

	public bool _0024GMc(TearlessGateMonster _1)
	{
		if (!_0024epe())
		{
			return false;
		}
		int num = _0024HMc();
		Grid2D grid2D = _1._0024Woe();
		Grid2D grid2D2 = _0024Zmc();
		return num switch
		{
			1 => Grid2D._0024bfb(grid2D, grid2D2), 
			2 => Grid2D._0024Bfb(grid2D, grid2D2), 
			3 => true, 
			4 => _1._0024Bnc().MonsterId == _0024iMc(), 
			5 => ConfigDataLoader.Instance.GetConfigDataTearlessGateMonsterGroupInfo(_0024iMc())?.BattleEvents.Contains(_1._0024Bnc().MonsterId) ?? false, 
			_ => false, 
		};
	}

	public int _0024hMc()
	{
		return Config.P1;
	}

	private int _0024HMc()
	{
		return Config.P2;
	}

	private int _0024iMc()
	{
		return Config.P3;
	}
}
