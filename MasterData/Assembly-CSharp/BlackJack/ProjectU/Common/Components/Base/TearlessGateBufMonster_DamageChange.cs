using System;

namespace BlackJack.ProjectU.Common.Components.Base;

public class TearlessGateBufMonster_DamageChange : TearlessGateBufBase
{
	public TearlessGateBufMonster_DamageChange(int _1, IGamePlayerTearlessGateEnv _1, ITearlessGateBufOwner _1)
		: base(_1, _1, _1)
	{
	}

	public bool _0024jkc(TearlessGateDamageInfo _1, TearlessGateMonster _1)
	{
		if (!_0024sIe())
		{
			return false;
		}
		_1.Damage = Math.Max(0, _1.Damage + _0024Jkc());
		_0024bkc();
		return true;
	}

	private int _0024Jkc()
	{
		return Config.P1;
	}
}
