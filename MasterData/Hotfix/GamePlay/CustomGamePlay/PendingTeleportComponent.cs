using CSnap.Core;
using CSnap.Math;

namespace CustomGamePlay;

[Game]
[Replication(EReplicationComponentType.AuthorityState, EReplicationCondition.AlwaysRep, true)]
[ComponentTypeQualifiers(EComponentTypeQualifiers.UseDirtyInfoFromEntityManager)]
public class PendingTeleportComponent : BaseComponent
{
	public uint TeleportUIStartCommandFrame;

	public uint TeleportLogicPosStartCommandFrame;

	public uint TeleportEndCommandFrame;

	public bool TeleportUITriggered;

	public bool TeleportLogicTriggered;

	public int InvincibleBuffId;

	public bool IsImmediatelyOrGM;

	public int IsNoUIType;

	public float3 Position;

	public float3 Rotation;

	public override void OnReset()
	{
		InvincibleBuffId = 0;
		TeleportUIStartCommandFrame = 0u;
		TeleportLogicPosStartCommandFrame = 0u;
		TeleportEndCommandFrame = 0u;
		Position = float3.zero;
		Rotation = float3.zero;
		TeleportUITriggered = false;
		TeleportLogicTriggered = false;
		IsNoUIType = 0;
	}
}
