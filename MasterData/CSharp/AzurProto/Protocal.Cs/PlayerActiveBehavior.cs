using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum PlayerActiveBehavior
{
	[ProtoEnum(Name = "PAB_FALL")]
	PabFall = 1,
	[ProtoEnum(Name = "PAB_REVIVE_LAST_POINT")]
	PabReviveLastPoint,
	[ProtoEnum(Name = "PAB_NEAR_TRANS_POINT")]
	PabNearTransPoint
}
