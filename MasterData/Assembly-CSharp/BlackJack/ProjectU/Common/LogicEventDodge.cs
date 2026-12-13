using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class LogicEventDodge : LogicEvent
{
	[CompilerGenerated]
	private DamageInfo _0024pK;

	public DamageInfo DamageInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024pK;
		}
		[CompilerGenerated]
		private set
		{
			_0024pK = value;
		}
	}

	public LogicEventDodge(DamageInfo _1)
	{
		m_eventCategory = LogicEventCategory.LogicEventCategory_SkillAndBattle;
		m_eventId = LogicEventIDDefine.LogicEventIDDefine_Dodge;
		DamageInfo = _1._0024iyA();
	}
}
