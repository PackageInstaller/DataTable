using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class LogicEventHeal : LogicEvent
{
	[CompilerGenerated]
	private HealInfo _0024kK;

	public HealInfo HealInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024kK;
		}
		[CompilerGenerated]
		private set
		{
			_0024kK = value;
		}
	}

	public LogicEventHeal(HealInfo p1)
	{
		m_eventCategory = LogicEventCategory.LogicEventCategory_SkillAndBattle;
		m_eventId = LogicEventIDDefine.LogicEventIDDefine_Heal;
		HealInfo = p1._0024EYA();
	}
}
