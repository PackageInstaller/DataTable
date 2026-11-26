using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum StationEventType
{
	[ProtoEnum(Name = "SET_COLLECT")]
	SetCollect = 1,
	[ProtoEnum(Name = "SET_HOME_PRODUCT")]
	SetHomeProduct,
	[ProtoEnum(Name = "SET_HOME_FIELD")]
	SetHomeField,
	[ProtoEnum(Name = "SET_HOME_RANCH")]
	SetHomeRanch
}
