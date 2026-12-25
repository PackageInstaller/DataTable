using BlackJack.ConfigData;
using FixMath.NET;
using ProjectU.LogicBase.Common;

namespace BlackJack.ProjectU.Common;

public class ActorBufDamageBySelf : ActorBufDamageBySelfBase
{
	public ActorBufDamageBySelf(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
		int num = _0024an();
		if (num > 0)
		{
			m_skillDamageFactorProvider._0024mhA(SkillDamageFactorType.SkillDamageFactorType_DestLostHp, num);
		}
	}

	protected override int _0024wLC()
	{
		if (m_confInfo.FuncParams.Count > 16 && m_confInfo.FuncParams.get_Item(16) > 0)
		{
			return (int)(long)(new Fix64(m_owner.GetCurrHp()) * (new Fix64(m_confInfo.FuncParams.get_Item(16)) / Formula.Fix64_10000));
		}
		return base._0024wLC();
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
