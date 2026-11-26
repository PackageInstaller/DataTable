using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum ElementSwapSource
{
	[ProtoEnum(Name = "ESS_DEFAULT")]
	EssDefault,
	[ProtoEnum(Name = "ESS_SERVER")]
	EssServer
}
