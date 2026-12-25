using System;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class TearlessGateBufMonster_Invincible : TearlessGateBufBase
{
	public TearlessGateBufMonster_Invincible(int p1, IGamePlayerTearlessGateEnv p2, ITearlessGateBufOwner p3)
		: base(p1, p2, p3)
	{
	}

	public bool _0024BNc(TearlessGateDamageInfo p1, TearlessGateMonster p2)
	{
		if (!_0024tqe())
		{
			return false;
		}
		int num = _0024cNc();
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

	public int _0024cNc()
	{
		return _0024CNc() + (int)(long)m_env._0024xPe(PropertiesId.PropertiesId_TearlessGateInvincibleHpLockPercentAdd_NC);
	}

	private int _0024CNc()
	{
		return Config.P1;
	}
}
