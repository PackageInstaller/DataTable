using CSnap.Core;

namespace CustomGamePlay;

[Singleton]
[ResetSingleton]
[Replication(EReplicationComponentType.AuthorityState, EReplicationCondition.AlwaysRep, true)]
[ComponentTypeQualifiers(EComponentTypeQualifiers.UseDirtyInfoFromEntityManager)]
public class PayloadOverTimeComponent : BaseComponent
{
	public float FirstTriggerTime;

	public float CurTriggerTime;

	public float CurTotalTime;

	public float ForceEndTime;

	public override void OnReset()
	{
		FirstTriggerTime = 0f;
		CurTriggerTime = 0f;
		CurTotalTime = 0f;
		ForceEndTime = 0f;
	}
}
