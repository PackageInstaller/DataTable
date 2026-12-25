using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class LogicEventDodge : LogicEvent
{
	[CompilerGenerated]
	private DamageInfo _0024PK;

	public DamageInfo DamageInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024PK;
		}
		[CompilerGenerated]
		private set
		{
			_0024PK = value;
		}
	}

	public LogicEventDodge(DamageInfo p1)
	{
		m_eventCategory = LogicEventCategory.LogicEventCategory_SkillAndBattle;
		m_eventId = LogicEventIDDefine.LogicEventIDDefine_Dodge;
		DamageInfo = p1._0024DYA();
	}
}
