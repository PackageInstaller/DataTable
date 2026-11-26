using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum EUpDown
{
	[ProtoEnum(Name = "EUD_None")]
	EUDNone,
	[ProtoEnum(Name = "EUD_Up")]
	EUDUp,
	[ProtoEnum(Name = "EUD_Down")]
	EUDDown
}
