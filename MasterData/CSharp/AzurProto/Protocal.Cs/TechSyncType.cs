using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum TechSyncType
{
	[ProtoEnum(Name = "TST_EXP")]
	TstExp = 1
}
