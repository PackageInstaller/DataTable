using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum WorldMapTransportType
{
	[ProtoEnum(Name = "WMTT_MINIMAP")]
	WmttMinimap,
	[ProtoEnum(Name = "WMTT_TRANSDOOR")]
	WmttTransdoor
}
