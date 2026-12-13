using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufCooperateAttack : ActorBufCooperateBase
{
	public int SkillId => m_confInfo.FuncParams.get_Item(1);

	public bool ToTarget => m_confInfo.FuncParams.get_Item(2) != 0;

	public int Priority
	{
		get
		{
			if (m_confInfo.FuncParams.Count > 4)
			{
				return m_confInfo.FuncParams.get_Item(4);
			}
			if (m_confInfo.FuncParams.Count < 4)
			{
				return 0;
			}
			return m_confInfo.FuncParams.get_Item(3);
		}
	}

	public CooperateAttackEffect Effect
	{
		get
		{
			if (m_confInfo.FuncParams.Count < 4)
			{
				return CooperateAttackEffect.CooperateAttackEffect_Enhance2Friend;
			}
			return (CooperateAttackEffect)m_confInfo.FuncParams.get_Item(3);
		}
	}

	public ActorBufCooperateAttack(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected sealed override void _0024LFC()
	{
	}

	public bool _0024Vm()
	{
		if (Effect != CooperateAttackEffect.CooperateAttackEffect_Enhance2Friend && Effect != CooperateAttackEffect.CooperateAttackEffect_EnhanceAndAttack)
		{
			return Effect == CooperateAttackEffect.CooperateAttackEffect_Enhance2FriendAfterSkill;
		}
		return true;
	}

	public bool _0024wm()
	{
		if (Effect != CooperateAttackEffect.CooperateAttackEffect_Hit2Enemy && Effect != CooperateAttackEffect.CooperateAttackEffect_Weak2Enemy)
		{
			return Effect == CooperateAttackEffect.CooperateAttackEffect_EnhanceAndAttack;
		}
		return true;
	}

	public bool _0024Wm()
	{
		if (Effect != CooperateAttackEffect.CooperateAttackEffect_Enhance2Friend && Effect != CooperateAttackEffect.CooperateAttackEffect_Weak2Enemy)
		{
			return Effect == CooperateAttackEffect.CooperateAttackEffect_EnhanceAndAttack;
		}
		return true;
	}

	public bool _0024xm()
	{
		if (Effect != CooperateAttackEffect.CooperateAttackEffect_Hit2Enemy && Effect != CooperateAttackEffect.CooperateAttackEffect_EnhanceAndAttack)
		{
			return Effect == CooperateAttackEffect.CooperateAttackEffect_Enhance2FriendAfterSkill;
		}
		return true;
	}
}
