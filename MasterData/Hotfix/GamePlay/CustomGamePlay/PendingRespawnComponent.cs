using CSnap.Core;
using CSnap.Math;

namespace CustomGamePlay;

[Game]
[Replication(EReplicationComponentType.AuthorityState, EReplicationCondition.AlwaysRep, true)]
[ComponentTypeQualifiers(EComponentTypeQualifiers.UseDirtyInfoFromEntityManager)]
public class PendingRespawnComponent : BaseComponent
{
	public uint KilledCommandFrame;

	public uint RespawnAtFrame;

	public uint RespawnCheckPosAtFrame;

	public uint DeadCameraAtFrame;

	public int RespawnHp = -1;

	public int RespawnArmor = -1;

	public int InvincibleBuffId;

	[DontSerialize]
	public int SkillID;

	public float3 Position;

	public float3 Rotation;

	[DontSerialize]
	public bool FromAutoRespawnHandler;

	[DontSerialize]
	public bool IsJumpPOIWithDead;

	[DontSerialize]
	public bool FreeRespawn;

	[DontSerialize]
	public bool AutoRespawn;

	[DontSerialize]
	public ERespawnType RespawnType;

	[DontSerialize]
	public uint RequestEntityID;

	[DontSerialize]
	public int BeforeRespawnCurrency;

	[DontSerialize]
	public int AfterRespawnCurrency;

	public override void OnReset()
	{
		SkillID = 0;
		InvincibleBuffId = 0;
		DeadCameraAtFrame = 0u;
		KilledCommandFrame = 0u;
		RespawnAtFrame = 0u;
		RespawnCheckPosAtFrame = 0u;
		RespawnHp = -1;
		RespawnArmor = -1;
		RespawnType = ERespawnType.None;
		IsJumpPOIWithDead = false;
		FreeRespawn = false;
		RequestEntityID = 0u;
		FromAutoRespawnHandler = false;
		Position = float3.zero;
		Rotation = float3.zero;
		AutoRespawn = false;
		BeforeRespawnCurrency = 0;
		AfterRespawnCurrency = 0;
	}
}
