using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class TearlessGateBufMonsterBattleAssist : TearlessGateBufBase
{
	public TearlessGateBufMonsterBattleAssist(int _1, IGamePlayerTearlessGateEnv _1, ITearlessGateBufOwner _1)
		: base(_1, _1, _1)
	{
	}

	public bool _0024hkc(TearlessGateMonster _1)
	{
		if (!_0024sIe())
		{
			return false;
		}
		int num = _0024ikc();
		Grid2D grid2D = _1._0024Kie();
		Grid2D grid2D2 = _0024akc();
		return num switch
		{
			1 => Grid2D._0024ZEb(grid2D, grid2D2), 
			2 => Grid2D._0024afb(grid2D, grid2D2), 
			3 => true, 
			4 => _1._0024cKc().MonsterId == _0024Ikc(), 
			5 => ConfigDataLoader.Instance.GetConfigDataTearlessGateMonsterGroupInfo(_0024Ikc())?.BattleEvents.Contains(_1._0024cKc().MonsterId) ?? false, 
			_ => false, 
		};
	}

	public int _0024Hkc()
	{
		return Config.P1;
	}

	private int _0024ikc()
	{
		return Config.P2;
	}

	private int _0024Ikc()
	{
		return Config.P3;
	}
}
