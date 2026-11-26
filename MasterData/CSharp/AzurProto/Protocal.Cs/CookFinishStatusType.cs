using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum CookFinishStatusType
{
	[ProtoEnum(Name = "CFST_NORMAL")]
	CfstNormal,
	[ProtoEnum(Name = "CFST_PERFECT")]
	CfstPerfect,
	[ProtoEnum(Name = "CFST_FAIL")]
	CfstFail,
	[ProtoEnum(Name = "CFST_COUNT")]
	CfstCount
}
