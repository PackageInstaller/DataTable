using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum EnumBanType
{
	[ProtoEnum(Name = "CHAT")]
	Chat = 1,
	[ProtoEnum(Name = "REPORT")]
	Report
}
