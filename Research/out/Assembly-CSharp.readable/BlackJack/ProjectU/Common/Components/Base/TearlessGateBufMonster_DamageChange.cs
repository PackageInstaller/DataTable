using System;

namespace BlackJack.ProjectU.Common.Components.Base;

public class TearlessGateBufMonster_DamageChange : TearlessGateBufBase
{
	public TearlessGateBufMonster_DamageChange(int p1, IGamePlayerTearlessGateEnv p2, ITearlessGateBufOwner p3)
		: base(p1, p2, p3)
	{
	}

	public bool _0024Wnc(TearlessGateDamageInfo p1, TearlessGateMonster p2)
	{
		if (!_0024tqe())
		{
			return false;
		}
		p1.Damage = Math.Max(0, p1.Damage + _0024xnc());
		_0024Onc();
		return true;
	}

	private int _0024xnc()
	{
		return Config.P1;
	}
}
