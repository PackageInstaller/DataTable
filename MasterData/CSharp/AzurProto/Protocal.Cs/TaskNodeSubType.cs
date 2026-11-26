using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum TaskNodeSubType
{
	[ProtoEnum(Name = "TNST_TASK")]
	TnstTask = 3010,
	[ProtoEnum(Name = "TNST_LEVEL")]
	TnstLevel = 3020,
	[ProtoEnum(Name = "TNST_HAS_ITEM")]
	TnstHasItem = 2030
}
