using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class LogicEventActorLeaveBattle : LogicEvent
{
	[CompilerGenerated]
	private BattleActorChar _0024rK;

	public BattleActorChar Actor
	{
		[CompilerGenerated]
		get
		{
			return _0024rK;
		}
		[CompilerGenerated]
		private set
		{
			_0024rK = value;
		}
	}

	public LogicEventActorLeaveBattle(BattleActorChar p1)
	{
		m_eventCategory = LogicEventCategory.LogicEventCategory_SkillAndBattle;
		m_eventId = LogicEventIDDefine.LogicEventIDDefine_ActorLeaveBattle;
		Actor = p1;
	}
}
