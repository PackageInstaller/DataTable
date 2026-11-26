using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum BattleType
{
	[ProtoEnum(Name = "BT_SINGLE")]
	BtSingle,
	[ProtoEnum(Name = "BT_TEAM")]
	BtTeam
}
