namespace BlackJack.ProjectU.Common.Components.Base;

public class TearlessGateBufPlayerBattleAssist : TearlessGateBufBase
{
	public TearlessGateBufPlayerBattleAssist(int p1, IGamePlayerTearlessGateEnv p2, ITearlessGateBufOwner p3)
		: base(p1, p2, p3)
	{
	}

	public int _0024ENc()
	{
		return Config.P1;
	}
}
