using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum PlatformType
{
	[ProtoEnum(Name = "PFT_PC")]
	PftPc = 0,
	[ProtoEnum(Name = "PFT_Andriod")]
	PFTAndriod = 1,
	[ProtoEnum(Name = "PFT_IOS")]
	PftIos = 2,
	[ProtoEnum(Name = "PFT_PS5")]
	PftPs5 = 3,
	[ProtoEnum(Name = "PFT_HARMONY")]
	PftHarmony = 4,
	[ProtoEnum(Name = "PFT_Web")]
	PFTWeb = 100
}
