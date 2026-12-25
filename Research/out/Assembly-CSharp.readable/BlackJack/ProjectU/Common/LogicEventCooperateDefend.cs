using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class LogicEventCooperateDefend : LogicEvent
{
	[CompilerGenerated]
	private BattleActorChar _0024NK;

	public BattleActorChar Actor
	{
		[CompilerGenerated]
		get
		{
			return _0024NK;
		}
		[CompilerGenerated]
		private set
		{
			_0024NK = value;
		}
	}

	public LogicEventCooperateDefend(BattleActorChar p1)
	{
		m_eventCategory = LogicEventCategory.LogicEventCategory_SkillAndBattle;
		m_eventId = LogicEventIDDefine.LogicEventIDDefine_CooperateDefend;
		Actor = p1;
	}
}
