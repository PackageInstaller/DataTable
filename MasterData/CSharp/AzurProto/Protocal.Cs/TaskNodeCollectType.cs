using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum TaskNodeCollectType
{
	[ProtoEnum(Name = "TNCT_ALL")]
	TnctAll,
	[ProtoEnum(Name = "TNCT_SOME")]
	TnctSome
}
