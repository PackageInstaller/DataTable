using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum FoodBuffType
{
	[ProtoEnum(Name = "FBT_NO_COST_SATIETY")]
	FbtNoCostSatiety = 1,
	[ProtoEnum(Name = "FBT_SATIETY_RECOVER")]
	FbtSatietyRecover,
	[ProtoEnum(Name = "FBT_COLLECT_EFFICIENCY")]
	FbtCollectEfficiency,
	[ProtoEnum(Name = "FBT_CATCH_RATE")]
	FbtCatchRate
}
