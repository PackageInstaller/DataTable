using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum WorldLastMapType
{
	[ProtoEnum(Name = "WLT_Watching")]
	WLTWatching = 1,
	[ProtoEnum(Name = "WLT_BigWorld")]
	WLTBigWorld,
	[ProtoEnum(Name = "WLT_HomeScene")]
	WLTHomeScene
}
