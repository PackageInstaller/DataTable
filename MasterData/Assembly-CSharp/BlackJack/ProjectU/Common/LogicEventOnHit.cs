using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class LogicEventOnHit : LogicEvent
{
	[CompilerGenerated]
	private DamageInfo _0024JK;

	public DamageInfo DamageInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024JK;
		}
		[CompilerGenerated]
		private set
		{
			_0024JK = value;
		}
	}

	public LogicEventOnHit(DamageInfo p1)
	{
		m_eventCategory = LogicEventCategory.LogicEventCategory_SkillAndBattle;
		m_eventId = LogicEventIDDefine.LogicEventIDDefine_OnHit;
		DamageInfo = p1._0024DYA();
	}
}
