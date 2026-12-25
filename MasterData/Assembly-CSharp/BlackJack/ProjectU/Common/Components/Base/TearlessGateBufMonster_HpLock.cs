using System;

namespace BlackJack.ProjectU.Common.Components.Base;

public class TearlessGateBufMonster_HpLock : TearlessGateBufBase
{
	public TearlessGateBufMonster_HpLock(int p1, IGamePlayerTearlessGateEnv p2, ITearlessGateBufOwner p3)
		: base(p1, p2, p3)
	{
	}

	public bool _0024ANc(TearlessGateDamageInfo p1, TearlessGateMonster p2)
	{
		if (!_0024tqe())
		{
			return false;
		}
		int num = _0024bNc();
		int num2 = (int)Math.Floor((float)(p2._0024PNc().MaxHp * num) / 10000f);
		int hp = p2._0024PNc().Hp;
		if (hp - p1.Damage < num2)
		{
			p1.Damage = Math.Max(0, hp - num2);
			p1._0024enb(TearlessGateDamageResultFlag.TearlessGateDamageResultFlag_TriggerHpProtect);
			_0024Onc();
		}
		return true;
	}

	public int _0024bNc()
	{
		return Config.P1;
	}
}
