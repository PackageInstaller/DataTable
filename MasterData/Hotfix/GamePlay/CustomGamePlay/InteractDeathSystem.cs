using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public class InteractDeathSystem : ExecuteSystemBase<Game>
{
	public InteractDeathSystem()
		: base((IMatcher)null)
	{
		m_Matcher = Matcher.AllOfTags(17, 1009).NoneOfTags(18);
	}

	protected override void Execute(Entity entity)
	{
		entity.AddTag(18);
		PawnUtil.GetCombatActor<CombatActorInteract>(entity).ExcuteDeath(_forceDestroy: false);
	}
}
