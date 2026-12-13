using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class LogicEventHeal : LogicEvent
{
	[CompilerGenerated]
	private HealInfo _0024JK;

	public HealInfo HealInfo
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

	public LogicEventHeal(HealInfo _1)
	{
		m_eventCategory = LogicEventCategory.LogicEventCategory_SkillAndBattle;
		m_eventId = LogicEventIDDefine.LogicEventIDDefine_Heal;
		HealInfo = _1._0024jyA();
	}
}
