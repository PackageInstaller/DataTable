using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class LogicEventCooperateAttack : LogicEvent
{
	[CompilerGenerated]
	private BattleActorChar _0024MK;

	public BattleActorChar Actor
	{
		[CompilerGenerated]
		get
		{
			return _0024MK;
		}
		[CompilerGenerated]
		private set
		{
			_0024MK = value;
		}
	}

	public LogicEventCooperateAttack(BattleActorChar _1)
	{
		m_eventCategory = LogicEventCategory.LogicEventCategory_SkillAndBattle;
		m_eventId = LogicEventIDDefine.LogicEventIDDefine_CooperateAttack;
		Actor = _1;
	}
}
