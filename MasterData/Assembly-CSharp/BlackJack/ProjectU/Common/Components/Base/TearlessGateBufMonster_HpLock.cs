using System;

namespace BlackJack.ProjectU.Common.Components.Base;

public class TearlessGateBufMonster_HpLock : TearlessGateBufBase
{
	public TearlessGateBufMonster_HpLock(int _1, IGamePlayerTearlessGateEnv _1, ITearlessGateBufOwner _1)
		: base(_1, _1, _1)
	{
	}

	public bool _0024nkc(TearlessGateDamageInfo _1, TearlessGateMonster _1)
	{
		if (!_0024sIe())
		{
			return false;
		}
		int num = _0024Nkc();
		int num2 = (int)Math.Floor((float)(_1._0024cKc().MaxHp * num) / 10000f);
		int hp = _1._0024cKc().Hp;
		if (hp - _1.Damage < num2)
		{
			_1.Damage = Math.Max(0, hp - num2);
			_1._0024Umb(TearlessGateDamageResultFlag.TearlessGateDamageResultFlag_TriggerHpProtect);
			_0024bkc();
		}
		return true;
	}

	public int _0024Nkc()
	{
		return Config.P1;
	}
}
