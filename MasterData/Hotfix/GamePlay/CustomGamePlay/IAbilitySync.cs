namespace CustomGamePlay;

public interface IAbilitySync
{
	FAbilityForceRepInfo GetAbilityForceRepInfo();

	void RefreshDataByForceRepInfo(ref FAbilityForceRepInfo repInfo);

	void ClientActiveAbilityByReceiveNotify(ref FAbilityActiveReasonParam reasonParam, ActorRemoteEvent_SendAbilityInfoNotify notify);

	void ClientTriggerAbilityFailedByReceiveNotify(ActorRemoteEvent_SendAbilityInfoNotify notify);

	void ClientCancelAbilityByReceiveNotify();

	void SendAbilityTriggerFailedToClient(FAbilityActiveReasonParam abilityActiveReasonParam, EAbilityTriggerResult failReason, bool isDebug = true);

	void NotifyAbilityTriggerToPeer(FAbilityActiveReasonParam abilityActiveReasonParam);

	void OtherClientHandlePhaseChangeNotify(ActorRemoteEvent_SendAbilityInfoNotify notify);
}
