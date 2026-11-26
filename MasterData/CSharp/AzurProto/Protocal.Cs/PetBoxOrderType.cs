using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum PetBoxOrderType
{
	[ProtoEnum(Name = "PBOT_NONE")]
	PbotNone,
	[ProtoEnum(Name = "PBOT_GRADE")]
	PbotGrade,
	[ProtoEnum(Name = "PBOT_LEVEL")]
	PbotLevel,
	[ProtoEnum(Name = "PBOT_MAIN_ELEMENT")]
	PbotMainElement,
	[ProtoEnum(Name = "PBOT_GROWTH_STAGE")]
	PbotGrowthStage,
	[ProtoEnum(Name = "PBOT_TALENT_GRADE")]
	PbotTalentGrade
}
