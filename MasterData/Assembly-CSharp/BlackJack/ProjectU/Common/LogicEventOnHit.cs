using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class LogicEventOnHit : LogicEvent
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

	public LogicEventOnHit(DamageInfo _1)
	{
		m_eventCategory = LogicEventCategory.LogicEventCategory_SkillAndBattle;
		m_eventId = LogicEventIDDefine.LogicEventIDDefine_OnHit;
		DamageInfo = _1._0024iyA();
	}
}
