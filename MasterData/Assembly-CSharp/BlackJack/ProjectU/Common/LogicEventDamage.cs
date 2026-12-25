using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class LogicEventDamage : LogicEvent
{
	[CompilerGenerated]
	private DamageInfo _0024jK;

	public DamageInfo DamageInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024jK;
		}
		[CompilerGenerated]
		private set
		{
			_0024jK = value;
		}
	}

	public LogicEventDamage(DamageInfo p1)
	{
		m_eventCategory = LogicEventCategory.LogicEventCategory_SkillAndBattle;
		m_eventId = LogicEventIDDefine.LogicEventIDDefine_Damage;
		DamageInfo = p1;
	}
}
