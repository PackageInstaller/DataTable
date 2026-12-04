using CSnap.Core;

namespace CustomGamePlay;

[Game]
[Replication(EReplicationComponentType.AuthorityState, EReplicationCondition.AlwaysRep, true)]
public class PlayerWaitRespawnComponent : BaseComponent
{
	public uint DeadCameraAtFrame;

	public uint WaitRespawnPhaseAtFrame;

	public uint RespawnAtFrame;

	public uint RescueStartFrame;

	public uint RescueEndFrame;

	public override void OnReset()
	{
		DeadCameraAtFrame = 0u;
		WaitRespawnPhaseAtFrame = 0u;
		RescueStartFrame = 0u;
		RescueEndFrame = 0u;
	}
}
