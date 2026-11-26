using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum ProductType
{
	[ProtoEnum(Name = "PT_Unkown2")]
	PTUnkown2 = 2,
	[ProtoEnum(Name = "PT_Cook")]
	PTCook = 3,
	[ProtoEnum(Name = "PT_Unkown6")]
	PTUnkown6 = 6,
	[ProtoEnum(Name = "PT_Unkown7")]
	PTUnkown7 = 7
}
