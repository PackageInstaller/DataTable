namespace BlackJack.ProjectU.Common.Components.Base;

public class TearlessGateBufBattleCostFatigueFix : TearlessGateBufBase
{
	public TearlessGateBufBattleCostFatigueFix(int _1, IGamePlayerTearlessGateEnv _1, ITearlessGateBufOwner _1)
		: base(_1, _1, _1)
	{
	}

	public void _0024gkc(ref int _1)
	{
		if (_0024sIe())
		{
			_1 += _0024Gkc();
		}
	}

	public int _0024Gkc()
	{
		return Config.P1;
	}
}
