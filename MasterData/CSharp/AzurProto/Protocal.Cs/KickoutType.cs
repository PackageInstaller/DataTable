using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum KickoutType
{
	[ProtoEnum(Name = "ban")]
	Ban,
	[ProtoEnum(Name = "kick")]
	Kick
}
