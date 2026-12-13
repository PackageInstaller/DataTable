using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class LogicEventDamage : LogicEvent
{
	[CompilerGenerated]
	private DamageInfo _0024IK;

	public DamageInfo DamageInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024IK;
		}
		[CompilerGenerated]
		private set
		{
			_0024IK = value;
		}
	}

	public LogicEventDamage(DamageInfo _1)
	{
		m_eventCategory = LogicEventCategory.LogicEventCategory_SkillAndBattle;
		m_eventId = LogicEventIDDefine.LogicEventIDDefine_Damage;
		DamageInfo = _1;
	}
}
