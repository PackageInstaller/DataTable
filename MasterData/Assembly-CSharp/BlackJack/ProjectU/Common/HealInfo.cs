using System;
using System.Collections.Generic;
using System.Text;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.Common;

public class HealInfo
{
	[Flags]
	public enum HealFlag
	{
		Normal = 0,
		Critical = 1,
		Immune = 2,
		ShareHp = 4
	}

	public BattleActorChar m_srcActor;

	public BattleActorChar m_destActor;

	public bool m_isHealSelf;

	public int m_showHeal;

	public int m_heal;

	public int m_overHeal;

	public int m_showShieldHeal;

	public int m_shieldHeal;

	public HealFlag m_flag;

	public bool m_isFromActiveSkill;

	public List<DamageInfo> m_reverseHealInfo = new List<DamageInfo>(2);

	public HealInfo()
	{
		m_showShieldHeal = -1;
	}

	public HealInfo(BattleActorChar _1, BattleActorChar _1, bool _1, int _1, int _1, int _1, int _1, HealFlag _1, bool _1)
	{
		m_srcActor = _1;
		m_destActor = _1;
		m_isHealSelf = _1;
		m_heal = _1;
		m_shieldHeal = _1;
		m_showHeal = _1;
		m_showShieldHeal = _1;
		m_flag = _1;
		m_isFromActiveSkill = _1;
	}

	public HealInfo _0024jyA()
	{
		return new HealInfo(m_srcActor, m_destActor, m_isHealSelf, m_heal, m_shieldHeal, m_showHeal, m_showShieldHeal, m_flag, m_isFromActiveSkill);
	}

	public bool _0024JyA()
	{
		if (m_overHeal > 0)
		{
			return m_reverseHealInfo.Count == 0;
		}
		return false;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = StrExt.GetStringBuilder();
		if (m_srcActor != null)
		{
			stringBuilder.AppendFormat(" src actor:{0}", m_srcActor._0024EbC());
		}
		if (m_destActor != null)
		{
			stringBuilder.AppendFormat(" dest actor:{0}", m_destActor._0024EbC());
		}
		stringBuilder.AppendFormat(" heal:{0} overHeal:{1} Flag:{2} m_shieldHeal:{3}", m_heal, m_overHeal, m_flag, m_shieldHeal);
		return stringBuilder.ToString();
	}
}
