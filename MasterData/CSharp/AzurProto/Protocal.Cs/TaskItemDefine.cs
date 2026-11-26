using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum TaskItemDefine
{
	[ProtoEnum(Name = "TID_MAX_NUM")]
	TidMaxNum = 99
}
