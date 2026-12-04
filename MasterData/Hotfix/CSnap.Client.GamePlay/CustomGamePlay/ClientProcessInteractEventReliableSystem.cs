using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public class ClientProcessInteractEventReliableSystem : ClientProcessReliableMsgBaseSystem<InteractEventReliable>
{
	protected override bool ProcessSingleReliableMsg(InteractEventReliable notify)
	{
		Entity entity = GetWorld().GetEntity(notify.InteractEntityId);
		if (entity == null)
		{
			return false;
		}
		CombatActorInteract combatActor = PawnUtil.GetCombatActor<CombatActorInteract>(entity);
		if (combatActor == null)
		{
			return false;
		}
		switch (notify.EventType)
		{
		case EInteractHanlingEventNotifyType.Triggered:
			combatActor.OnSetMultiHandleTrigger(notify.CollectorEntityId, notify.TeamId, notify.CurrentProcess, notify.CurrentHandleList, notify.LastHandleTime);
			combatActor.TrigHandle(notify.CollectorEntityId, notify.HandlingStateId, notify.Time);
			break;
		case EInteractHanlingEventNotifyType.Interrupt:
			combatActor.OnSetMultiHandleInterrupt(notify.CollectorEntityId, notify.TeamId, notify.CurrentProcess, notify.CurrentHandleList, notify.LastHandleTime);
			combatActor.InterruptHandle(notify.CollectorEntityId, notify.HandlingStateId, notify.Time, 0f);
			break;
		case EInteractHanlingEventNotifyType.Succeed:
			combatActor.OnSetMultiHandleData(notify.CollectorEntityId, new VersionList<InteractMultiHandleData>());
			combatActor.HandleSucceed(notify.CollectorEntityId, notify.HandlingStateId, notify.Time);
			break;
		}
		return true;
	}
}
