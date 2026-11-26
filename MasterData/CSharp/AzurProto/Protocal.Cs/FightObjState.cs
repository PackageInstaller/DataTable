using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum FightObjState
{
	[ProtoEnum(Name = "FOS_Normal")]
	FOSNormal = 1,
	[ProtoEnum(Name = "FOS_Fight")]
	FOSFight,
	[ProtoEnum(Name = "FOS_Reset")]
	FOSReset
}
