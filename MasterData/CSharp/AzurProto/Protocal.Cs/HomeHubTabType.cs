using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum HomeHubTabType
{
	[ProtoEnum(Name = "HHTT_PRODUCT")]
	HhttProduct = 1,
	[ProtoEnum(Name = "HHTT_AUTO_WORK")]
	HhttAutoWork,
	[ProtoEnum(Name = "HHTT_RANCH")]
	HhttRanch,
	[ProtoEnum(Name = "HHTT_COLLECT")]
	HhttCollect
}
