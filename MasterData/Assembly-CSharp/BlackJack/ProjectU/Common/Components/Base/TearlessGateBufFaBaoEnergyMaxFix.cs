namespace BlackJack.ProjectU.Common.Components.Base;

public class TearlessGateBufFaBaoEnergyMaxFix : TearlessGateBufBase
{
	public TearlessGateBufFaBaoEnergyMaxFix(int _1, IGamePlayerTearlessGateEnv _1, ITearlessGateBufOwner _1)
		: base(_1, _1, _1)
	{
	}

	public void _0024Ekc(ref int _1)
	{
		if (_0024sIe())
		{
			_1 += _0024fkc();
		}
	}

	public int _0024fkc()
	{
		return Config.P1;
	}
}
