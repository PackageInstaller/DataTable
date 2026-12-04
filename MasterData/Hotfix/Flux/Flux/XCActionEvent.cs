using System;
using CSnap.Core;
using CustomGamePlay;
using FluxEnum;

namespace Flux;

[Serializable]
public class XCActionEvent : XCEvent
{
	public EActionType ActionType;

	public override void OnTrigger(float timeSinceTrigger, XCEventsRunnerContext context)
	{
		base.OnTrigger(timeSinceTrigger, context);
		if (ActionType == EActionType.Suicide && (skillOwner.OwnerWorld.IsRunningDedicatedServer() || skillOwner.OwnerWorld.IsStandalone))
		{
			skillOwner.OwnerEntity.GetComponent<BaseCombatActorComponent, Game>().BaseCombatActor.KillActorImmediately(EntityDeathType.Suicide);
		}
	}
}
