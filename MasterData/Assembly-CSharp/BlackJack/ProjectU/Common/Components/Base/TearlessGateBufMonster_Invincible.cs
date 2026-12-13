using System;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class TearlessGateBufMonster_Invincible : TearlessGateBufBase
{
	public TearlessGateBufMonster_Invincible(int _1, IGamePlayerTearlessGateEnv _1, ITearlessGateBufOwner _1)
		: base(_1, _1, _1)
	{
	}

	public bool _0024NMc(TearlessGateDamageInfo _1, TearlessGateMonster _1)
	{
		if (!_0024epe())
		{
			return false;
		}
		int num = _0024oMc();
		int num2 = (int)Math.Floor((float)(_1._0024Bnc().MaxHp * num) / 10000f);
		int hp = _1._0024Bnc().Hp;
		if (hp - _1.Damage < num2)
		{
			_1.Damage = Math.Max(0, hp - num2);
			_1._0024ymb(TearlessGateDamageResultFlag.TearlessGateDamageResultFlag_TriggerHpProtect);
			_0024AMc();
		}
		return true;
	}

	public int _0024oMc()
	{
		return _0024OMc() + (int)(long)m_env._0024iOe(PropertiesId.PropertiesId_TearlessGateInvincibleHpLockPercentAdd_NC);
	}

	private int _0024OMc()
	{
		return Config.P1;
	}
}
