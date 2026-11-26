using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum TrialHeroType
{
	[ProtoEnum(Name = "THT_MAIN")]
	ThtMain = 1,
	[ProtoEnum(Name = "THT_NORMAL")]
	ThtNormal
}
