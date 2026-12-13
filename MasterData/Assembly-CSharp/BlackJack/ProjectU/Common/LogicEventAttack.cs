using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class LogicEventAttack : LogicEvent
{
	[CompilerGenerated]
	private AttackStage _0024HK;

	[CompilerGenerated]
	private BattleActorChar _0024iK;

	public AttackStage AttackStage
	{
		[CompilerGenerated]
		get
		{
			return _0024HK;
		}
		[CompilerGenerated]
		private set
		{
			_0024HK = value;
		}
	}

	public BattleActorChar TargetActor
	{
		[CompilerGenerated]
		get
		{
			return _0024iK;
		}
		[CompilerGenerated]
		private set
		{
			_0024iK = value;
		}
	}

	public LogicEventAttack(AttackStage _1, BattleActorChar _1)
	{
		m_eventCategory = LogicEventCategory.LogicEventCategory_Skill;
		m_eventId = LogicEventIDDefine.LogicEventIDDefine_Attack;
		AttackStage = _1;
		TargetActor = _1;
	}
}
