using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufDamage2Heal : ActorBufBase
{
	public ActorBufDamage2Heal(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected SkillDamageType _0024LM()
	{
		return (SkillDamageType)m_confInfo.FuncParams.get_Item(0);
	}

	public int _0024mM()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	public int _0024MM()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	public bool _0024nM(DamageInfo _1)
	{
		if (_0024zkC())
		{
			if (_1 == null)
			{
				return _0024LM() == SkillDamageType.SkillDamageType_Absolute;
			}
			if (_0024LM() == _1.SkillDamageType)
			{
				if (_1.m_sourceInfo == null || _1.m_sourceInfo.m_srcType != DamageSourceType.Buff)
				{
					return false;
				}
				ConfigDataActorBufInfo configDataActorBufInfo = ConfigDataLoader.Instance.GetConfigDataActorBufInfo(_1.m_sourceInfo.m_srcParam1);
				if (configDataActorBufInfo == null)
				{
					return false;
				}
				ConfigDataBufCategorySetInfo configDataBufCategorySetInfo = ConfigDataLoader.Instance.GetConfigDataBufCategorySetInfo(_0024MM());
				if (configDataBufCategorySetInfo == null)
				{
					return false;
				}
				return configDataActorBufInfo.IsSubsetOfCategory(configDataBufCategorySetInfo.Categories);
			}
		}
		return false;
	}
}
