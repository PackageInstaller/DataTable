using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufDamage2Heal : ActorBufBase
{
	public ActorBufDamage2Heal(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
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

	public bool _0024nM(DamageInfo p1)
	{
		if (_0024WlC())
		{
			if (p1 == null)
			{
				return _0024LM() == SkillDamageType.SkillDamageType_Absolute;
			}
			if (_0024LM() == p1.SkillDamageType)
			{
				if (p1.m_sourceInfo == null || p1.m_sourceInfo.m_srcType != DamageSourceType.Buff)
				{
					return false;
				}
				ConfigDataActorBufInfo configDataActorBufInfo = ConfigDataLoader.Instance.GetConfigDataActorBufInfo(p1.m_sourceInfo.m_srcParam1);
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
