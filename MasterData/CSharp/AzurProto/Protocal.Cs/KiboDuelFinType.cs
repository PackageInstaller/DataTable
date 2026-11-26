using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum KiboDuelFinType
{
	[ProtoEnum(Name = "KIBO_DUEL_FIN_INVALID")]
	KiboDuelFinInvalid,
	[ProtoEnum(Name = "KIBO_DUEL_FIN_CAMP1_WIN")]
	KiboDuelFinCamp1Win,
	[ProtoEnum(Name = "KIBO_DUEL_FIN_CAMP2_WIN")]
	KiboDuelFinCamp2Win,
	[ProtoEnum(Name = "KIBO_DUEL_FIN_DRAW")]
	KiboDuelFinDraw
}
