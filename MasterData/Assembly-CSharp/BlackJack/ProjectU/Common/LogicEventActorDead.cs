using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class LogicEventActorDead : LogicEvent
{
	[CompilerGenerated]
	private BattleActorChar _0024FK;

	[CompilerGenerated]
	private BattleActorChar _0024gK;

	[CompilerGenerated]
	private DamageSourceInfo _0024GK;

	public BattleActorChar Actor
	{
		[CompilerGenerated]
		get
		{
			return _0024FK;
		}
		[CompilerGenerated]
		private set
		{
			_0024FK = value;
		}
	}

	public BattleActorChar AttackActor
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

	public DamageSourceInfo DamageSourceInfo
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

	public LogicEventActorDead(BattleActorChar _1, BattleActorChar _1, DamageSourceInfo _1)
	{
		m_eventCategory = LogicEventCategory.LogicEventCategory_SkillAndBattle;
		m_eventId = LogicEventIDDefine.LogicEventIDDefine_ActorDead;
		Actor = _1;
		AttackActor = _1;
		DamageSourceInfo = _1;
	}
}
