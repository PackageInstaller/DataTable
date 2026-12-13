using BlackJack.ConfigData;
using FixMath.NET;
using ProjectU.LogicBase.Common;

namespace BlackJack.ProjectU.Common;

public class ActorBufDamageBySelf : ActorBufDamageBySelfBase
{
	public ActorBufDamageBySelf(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
		int num = _0024an();
		if (num > 0)
		{
			m_skillDamageFactorProvider._0024XGA(SkillDamageFactorType.SkillDamageFactorType_DestLostHp, num);
		}
	}

	protected override int _0024YKC()
	{
		if (m_confInfo.FuncParams.Count > 16 && m_confInfo.FuncParams.get_Item(16) > 0)
		{
			return (int)(long)(new Fix64(m_owner.GetCurrHp()) * (new Fix64(m_confInfo.FuncParams.get_Item(16)) / Formula.Fix64_10000));
		}
		return base._0024YKC();
	}

	private int _0024an()
	{
		if (m_confInfo.FuncParams.Count > 17 && m_confInfo.FuncParams.get_Item(17) > 0)
		{
			return m_confInfo.FuncParams.get_Item(17);
		}
		return 0;
	}
}
