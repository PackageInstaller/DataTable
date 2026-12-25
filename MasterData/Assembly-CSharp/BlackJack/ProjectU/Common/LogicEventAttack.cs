using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class LogicEventAttack : LogicEvent
{
	[CompilerGenerated]
	private AttackStage _0024iK;

	[CompilerGenerated]
	private BattleActorChar _0024IK;

	public AttackStage AttackStage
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

	public BattleActorChar TargetActor
	{
		[CompilerGenerated]
		get
		{
			return _0024IK;
		}
		[CompilerGenerated]
		private set
		{
			_0024IK = value;
		}
	}

	public LogicEventAttack(AttackStage p1, BattleActorChar p2)
	{
		m_eventCategory = LogicEventCategory.LogicEventCategory_Skill;
		m_eventId = LogicEventIDDefine.LogicEventIDDefine_Attack;
		AttackStage = p1;
		TargetActor = p2;
	}
}
