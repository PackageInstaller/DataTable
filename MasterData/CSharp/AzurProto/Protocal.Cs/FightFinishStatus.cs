using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum FightFinishStatus
{
	[ProtoEnum(Name = "FFS_Success")]
	FFSSuccess,
	[ProtoEnum(Name = "FFS_Fail")]
	FFSFail,
	[ProtoEnum(Name = "FFS_Escape")]
	FFSEscape,
	[ProtoEnum(Name = "FFS_Timeout")]
	FFSTimeout
}
