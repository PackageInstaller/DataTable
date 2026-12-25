using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class LogicEventActorDead : LogicEvent
{
	[CompilerGenerated]
	private BattleActorChar _0024gK;

	[CompilerGenerated]
	private BattleActorChar _0024GK;

	[CompilerGenerated]
	private DamageSourceInfo _0024hK;

	public BattleActorChar Actor
	{
		[CompilerGenerated]
		get
		{
			return _0024gK;
		}
		[CompilerGenerated]
		private set
		{
			_0024gK = value;
		}
	}

	public BattleActorChar AttackActor
	{
		[CompilerGenerated]
		get
		{
			return _0024GK;
		}
		[CompilerGenerated]
		private set
		{
			_0024GK = value;
		}
	}

	public DamageSourceInfo DamageSourceInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024hK;
		}
		[CompilerGenerated]
		private set
		{
			_0024hK = value;
		}
	}

	public LogicEventActorDead(BattleActorChar p1, BattleActorChar p2, DamageSourceInfo p3)
	{
		m_eventCategory = LogicEventCategory.LogicEventCategory_SkillAndBattle;
		m_eventId = LogicEventIDDefine.LogicEventIDDefine_ActorDead;
		Actor = p1;
		AttackActor = p2;
		DamageSourceInfo = p3;
	}
}
