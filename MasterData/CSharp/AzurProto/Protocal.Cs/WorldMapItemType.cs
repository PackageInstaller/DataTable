using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum WorldMapItemType
{
	[ProtoEnum(Name = "WMIT_PRIVATE")]
	WmitPrivate,
	[ProtoEnum(Name = "WMIT_PUBLIC")]
	WmitPublic
}
