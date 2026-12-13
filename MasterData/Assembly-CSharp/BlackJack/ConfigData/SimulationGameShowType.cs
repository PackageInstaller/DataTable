using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum SimulationGameShowType
{
	[OriginalName("SimulationGameShowType_Unknow")]
	SimulationGameShowType_Unknow,
	[OriginalName("SimulationGameShowType_ActorNeedNum")]
	SimulationGameShowType_ActorNeedNum,
	[OriginalName("SimulationGameShowType_ActorGenderNum")]
	SimulationGameShowType_ActorGenderNum,
	[OriginalName("SimulationGameShowType_SpecialActor")]
	SimulationGameShowType_SpecialActor,
	[OriginalName("SimulationGameShowType_ActorTags")]
	SimulationGameShowType_ActorTags,
	[OriginalName("SimulationGameShowType_ActorNoTags")]
	SimulationGameShowType_ActorNoTags
}
