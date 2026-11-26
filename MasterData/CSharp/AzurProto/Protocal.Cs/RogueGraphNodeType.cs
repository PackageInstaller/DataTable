using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum RogueGraphNodeType
{
	[ProtoEnum(Name = "RGNT_NORMAL")]
	RgntNormal,
	[ProtoEnum(Name = "RGNT_BEGIN")]
	RgntBegin,
	[ProtoEnum(Name = "RGNT_END")]
	RgntEnd
}
