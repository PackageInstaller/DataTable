using System;

namespace BlackJack.ProjectU.Common.Components.Base;

public class TearlessGateBufMonster_DamageProtect : TearlessGateBufBase
{
	public TearlessGateBufMonster_DamageProtect(int p1, IGamePlayerTearlessGateEnv p2, ITearlessGateBufOwner p3)
		: base(p1, p2, p3)
	{
	}

	public bool _0024Xnc(TearlessGateDamageInfo p1, TearlessGateMonster p2)
	{
		if (!_0024tqe())
		{
			return false;
		}
		p1.Damage = Math.Min(p1.Damage, _0024ync());
		p1._0024enb(TearlessGateDamageResultFlag.TearlessGateDamageResultFlag_TriggerDamageProtect);
		_0024Onc();
		return true;
	}

	private int _0024ync()
	{
		return Config.P1;
	}
}
