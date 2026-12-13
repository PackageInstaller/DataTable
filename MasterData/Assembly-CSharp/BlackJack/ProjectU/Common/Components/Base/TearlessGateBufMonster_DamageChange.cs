using System;

namespace BlackJack.ProjectU.Common.Components.Base;

public class TearlessGateBufMonster_DamageChange : TearlessGateBufBase
{
	public TearlessGateBufMonster_DamageChange(int _1, IGamePlayerTearlessGateEnv _1, ITearlessGateBufOwner _1)
		: base(_1, _1, _1)
	{
	}

	public bool _0024IMc(TearlessGateDamageInfo _1, TearlessGateMonster _1)
	{
		if (!_0024epe())
		{
			return false;
		}
		_1.Damage = Math.Max(0, _1.Damage + _0024jMc());
		_0024AMc();
		return true;
	}

	private int _0024jMc()
	{
		return Config.P1;
	}
}
