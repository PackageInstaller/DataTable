using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum PetHandElementType
{
	[ProtoEnum(Name = "PHET_SINGLE")]
	PhetSingle = 5009,
	[ProtoEnum(Name = "PHET_ALL")]
	PhetAll
}
