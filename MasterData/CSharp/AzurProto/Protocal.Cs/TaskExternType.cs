using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum TaskExternType
{
	[ProtoEnum(Name = "TTT_ACTIVITY")]
	TttActivity = 1
}
