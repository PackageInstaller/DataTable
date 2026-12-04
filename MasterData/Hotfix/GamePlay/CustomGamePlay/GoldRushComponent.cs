using CSnap.Core;

namespace CustomGamePlay;

[Singleton]
[Replication(EReplicationComponentType.AuthorityState, EReplicationCondition.AlwaysRep, true)]
[ComponentTypeQualifiers(EComponentTypeQualifiers.UseDirtyInfoFromEntityManager)]
public class GoldRushComponent : BaseComponent
{
	public uint ParticipantEntityId;

	[DontSerialize]
	public int CurrentScore;

	public int CurrentState;

	public uint UploadCompletionFrame;

	public uint UploadStartFrame;

	public override void OnReset()
	{
		ParticipantEntityId = 0u;
		CurrentScore = 0;
		CurrentState = 0;
		UploadStartFrame = 0u;
		UploadCompletionFrame = 0u;
	}
}
