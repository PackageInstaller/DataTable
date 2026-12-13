using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class LogicEventCooperateDefend : LogicEvent
{
	[CompilerGenerated]
	private BattleActorChar _0024nK;

	public BattleActorChar Actor
	{
		[CompilerGenerated]
		get
		{
			return _0024nK;
		}
		[CompilerGenerated]
		private set
		{
			_0024nK = value;
		}
	}

	public LogicEventCooperateDefend(BattleActorChar _1)
	{
		m_eventCategory = LogicEventCategory.LogicEventCategory_SkillAndBattle;
		m_eventId = LogicEventIDDefine.LogicEventIDDefine_CooperateDefend;
		Actor = _1;
	}
}
