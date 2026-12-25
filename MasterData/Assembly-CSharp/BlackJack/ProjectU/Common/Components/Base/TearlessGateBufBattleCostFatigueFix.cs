namespace BlackJack.ProjectU.Common.Components.Base;

public class TearlessGateBufBattleCostFatigueFix : TearlessGateBufBase
{
	public TearlessGateBufBattleCostFatigueFix(int p1, IGamePlayerTearlessGateEnv p2, ITearlessGateBufOwner p3)
		: base(p1, p2, p3)
	{
	}

	public void _0024Tnc(ref int p1)
	{
		if (_0024tqe())
		{
			p1 += _0024unc();
		}
	}

	public int _0024unc()
	{
		return Config.P1;
	}
}
