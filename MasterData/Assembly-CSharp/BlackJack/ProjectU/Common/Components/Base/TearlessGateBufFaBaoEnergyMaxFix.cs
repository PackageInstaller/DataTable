namespace BlackJack.ProjectU.Common.Components.Base;

public class TearlessGateBufFaBaoEnergyMaxFix : TearlessGateBufBase
{
	public TearlessGateBufFaBaoEnergyMaxFix(int p1, IGamePlayerTearlessGateEnv p2, ITearlessGateBufOwner p3)
		: base(p1, p2, p3)
	{
	}

	public void _0024snc(ref int p1)
	{
		if (_0024tqe())
		{
			p1 += _0024Snc();
		}
	}

	public int _0024Snc()
	{
		return Config.P1;
	}
}
