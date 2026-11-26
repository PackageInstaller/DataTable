using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum GrowUpEndStateType
{
	[ProtoEnum(Name = "GROWUP_END_INVALID")]
	GrowupEndInvalid,
	[ProtoEnum(Name = "GROWUP_END_COMPLETE")]
	GrowupEndComplete,
	[ProtoEnum(Name = "GROWUP_END_UNCOMPLETE")]
	GrowupEndUncomplete,
	[ProtoEnum(Name = "GROWUP_END_UNLOCK")]
	GrowupEndUnlock
}
