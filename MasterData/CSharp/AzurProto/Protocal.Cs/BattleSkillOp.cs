using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum BattleSkillOp
{
	[ProtoEnum(Name = "RELEASE")]
	Release = 1,
	[ProtoEnum(Name = "CHANGE_CD")]
	ChangeCd,
	[ProtoEnum(Name = "STOP")]
	Stop,
	[ProtoEnum(Name = "INTERUPT")]
	Interupt
}
