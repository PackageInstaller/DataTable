namespace BlackJack.ProjectU.Common.Components.Base;

public class TearlessGateBufFaBaoEnergyCostFix : TearlessGateBufBase
{
	public TearlessGateBufFaBaoEnergyCostFix(int p1, IGamePlayerTearlessGateEnv p2, ITearlessGateBufOwner p3)
		: base(p1, p2, p3)
	{
	}

	public void _0024rnc(ref int p1)
	{
		if (_0024tqe())
		{
			p1 += _0024Rnc();
		}
	}

	public int _0024Rnc()
	{
		return Config.P1;
	}
}
