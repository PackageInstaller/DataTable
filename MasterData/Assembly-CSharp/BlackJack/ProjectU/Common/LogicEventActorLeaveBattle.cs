using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class LogicEventActorLeaveBattle : LogicEvent
{
	[CompilerGenerated]
	private BattleActorChar _0024QK;

	public BattleActorChar Actor
	{
		[CompilerGenerated]
		get
		{
			return _0024QK;
		}
		[CompilerGenerated]
		private set
		{
			_0024QK = value;
		}
	}

	public LogicEventActorLeaveBattle(BattleActorChar _1)
	{
		m_eventCategory = LogicEventCategory.LogicEventCategory_SkillAndBattle;
		m_eventId = LogicEventIDDefine.LogicEventIDDefine_ActorLeaveBattle;
		Actor = _1;
	}
}
