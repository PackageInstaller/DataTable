using System;

namespace BlackJack.ProjectU.Common.Components.Base;

public class TearlessGateBufMonster_DamageProtect : TearlessGateBufBase
{
	public TearlessGateBufMonster_DamageProtect(int _1, IGamePlayerTearlessGateEnv _1, ITearlessGateBufOwner _1)
		: base(_1, _1, _1)
	{
	}

	public bool _0024kkc(TearlessGateDamageInfo _1, TearlessGateMonster _1)
	{
		if (!_0024sIe())
		{
			return false;
		}
		_1.Damage = Math.Min(_1.Damage, _0024Kkc());
		_1._0024Umb(TearlessGateDamageResultFlag.TearlessGateDamageResultFlag_TriggerDamageProtect);
		_0024bkc();
		return true;
	}

	private int _0024Kkc()
	{
		return Config.P1;
	}
}
