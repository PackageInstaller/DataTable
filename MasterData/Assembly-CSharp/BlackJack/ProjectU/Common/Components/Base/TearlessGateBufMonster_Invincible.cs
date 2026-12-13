using System;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class TearlessGateBufMonster_Invincible : TearlessGateBufBase
{
	public TearlessGateBufMonster_Invincible(int _1, IGamePlayerTearlessGateEnv _1, ITearlessGateBufOwner _1)
		: base(_1, _1, _1)
	{
	}

	public bool _0024okc(TearlessGateDamageInfo _1, TearlessGateMonster _1)
	{
		if (!_0024sIe())
		{
			return false;
		}
		int num = _0024Okc();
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

	public int _0024Okc()
	{
		return _0024pkc() + (int)(long)m_env._0024wie(PropertiesId.PropertiesId_TearlessGateInvincibleHpLockPercentAdd_NC);
	}

	private int _0024pkc()
	{
		return Config.P1;
	}
}
