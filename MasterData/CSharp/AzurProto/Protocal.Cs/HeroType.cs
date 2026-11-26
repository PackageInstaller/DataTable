using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum HeroType
{
	[ProtoEnum(Name = "HT_NORMAL")]
	HtNormal,
	[ProtoEnum(Name = "HT_MAIN")]
	HtMain,
	[ProtoEnum(Name = "HT_TRIAL")]
	HtTrial
}
