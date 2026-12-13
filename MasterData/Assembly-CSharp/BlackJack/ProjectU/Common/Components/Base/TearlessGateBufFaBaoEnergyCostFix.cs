namespace BlackJack.ProjectU.Common.Components.Base;

public class TearlessGateBufFaBaoEnergyCostFix : TearlessGateBufBase
{
	public TearlessGateBufFaBaoEnergyCostFix(int _1, IGamePlayerTearlessGateEnv _1, ITearlessGateBufOwner _1)
		: base(_1, _1, _1)
	{
	}

	public void _0024dMc(ref int _1)
	{
		if (_0024epe())
		{
			_1 += _0024DMc();
		}
	}

	public int _0024DMc()
	{
		return Config.P1;
	}
}
