using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum BattleEntityOp
{
	[ProtoEnum(Name = "ADD")]
	Add = 1,
	[ProtoEnum(Name = "DEAD")]
	Dead,
	[ProtoEnum(Name = "DEL")]
	Del
}
