using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum HomePetAutoWorkType
{
	[ProtoEnum(Name = "HPAWT_WATER")]
	HpawtWater = 1,
	[ProtoEnum(Name = "HPAWT_HARVEST")]
	HpawtHarvest,
	[ProtoEnum(Name = "HPAWT_PLANT")]
	HpawtPlant,
	[ProtoEnum(Name = "HRANCH_WORK")]
	HranchWork,
	[ProtoEnum(Name = "HRANCH_HARVEST")]
	HranchHarvest
}
