using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class TearlessGateBufMonsterBattleAssist : TearlessGateBufBase
{
	public TearlessGateBufMonsterBattleAssist(int p1, IGamePlayerTearlessGateEnv p2, ITearlessGateBufOwner p3)
		: base(p1, p2, p3)
	{
	}

	public bool _0024Unc(TearlessGateMonster p1)
	{
		if (!_0024tqe())
		{
			return false;
		}
		int num = _0024Vnc();
		Grid2D p2 = p1._0024LPe();
		Grid2D p3 = _0024Nnc();
		return num switch
		{
			1 => Grid2D._0024hFb(p2, p3), 
			2 => Grid2D._0024HFb(p2, p3), 
			3 => true, 
			4 => p1._0024PNc().MonsterId == _0024wnc(), 
			5 => ConfigDataLoader.Instance.GetConfigDataTearlessGateMonsterGroupInfo(_0024wnc())?.BattleEvents.Contains(p1._0024PNc().MonsterId) ?? false, 
			_ => false, 
		};
	}

	public int _0024vnc()
	{
		return Config.P1;
	}

	private int _0024Vnc()
	{
		return Config.P2;
	}

	private int _0024wnc()
	{
		return Config.P3;
	}
}
