using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum PlayerSexType
{
	[ProtoEnum(Name = "PST_MALE")]
	PstMale = 1,
	[ProtoEnum(Name = "PST_FEMALE")]
	PstFemale
}
