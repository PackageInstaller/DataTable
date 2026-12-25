using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum SimulationGameTechEffectType
{
	[OriginalName("SimulationGameTechEffectType_Unknow")]
	SimulationGameTechEffectType_Unknow,
	[OriginalName("SimulationGameTechEffectType_TuneTitleFameRate")]
	SimulationGameTechEffectType_TuneTitleFameRate,
	[OriginalName("SimulationGameTechEffectType_FameGiftRate")]
	SimulationGameTechEffectType_FameGiftRate,
	[OriginalName("SimulationGameTechEffectType_FameActorTagRate")]
	SimulationGameTechEffectType_FameActorTagRate,
	[OriginalName("SimulationGameTechEffectType_FameGiftTimeInc")]
	SimulationGameTechEffectType_FameGiftTimeInc
}
