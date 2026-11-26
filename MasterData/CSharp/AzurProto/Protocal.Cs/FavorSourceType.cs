using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum FavorSourceType
{
	[ProtoEnum(Name = "FST_BATTLE")]
	FstBattle = 1,
	[ProtoEnum(Name = "FST_FOOD")]
	FstFood,
	[ProtoEnum(Name = "FST_FRUIT")]
	FstFruit,
	[ProtoEnum(Name = "FST_CARESS")]
	FstCaress
}
