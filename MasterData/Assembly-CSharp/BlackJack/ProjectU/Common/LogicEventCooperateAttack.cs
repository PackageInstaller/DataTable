using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class LogicEventCooperateAttack : LogicEvent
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

	public LogicEventCooperateAttack(BattleActorChar p1)
	{
		m_eventCategory = LogicEventCategory.LogicEventCategory_SkillAndBattle;
		m_eventId = LogicEventIDDefine.LogicEventIDDefine_CooperateAttack;
		Actor = p1;
	}
}
