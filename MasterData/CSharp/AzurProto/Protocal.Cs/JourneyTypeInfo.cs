using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum JourneyTypeInfo
{
	[ProtoEnum(Name = "JTI_group")]
	JTIgroup = 1,
	[ProtoEnum(Name = "JTI_task")]
	JTItask = 2,
	[ProtoEnum(Name = "JTI_target")]
	JTItarget = 3,
	[ProtoEnum(Name = "JTI_rec_page")]
	JTIrecpage = 999
}
