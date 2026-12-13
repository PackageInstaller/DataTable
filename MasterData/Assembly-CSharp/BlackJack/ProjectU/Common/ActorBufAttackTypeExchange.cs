using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufAttackTypeExchange : ActorBufBase
{
	public ActorBufAttackTypeExchange(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	public SkillDamageType? _0024HK(SkillDamageType _1)
	{
		if (m_confInfo.FuncParams.get_Item(0) == (int)_1 && _0024zkC())
		{
			return (SkillDamageType)m_confInfo.FuncParams.get_Item(1);
		}
		return null;
	}
}
