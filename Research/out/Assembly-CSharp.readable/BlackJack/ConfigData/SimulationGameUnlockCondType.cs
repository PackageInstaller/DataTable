using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum SimulationGameUnlockCondType
{
	[OriginalName("SimulationGameUnlockCondType_Unknow")]
	SimulationGameUnlockCondType_Unknow,
	[OriginalName("SimulationGameUnlockCondType_FameLevel")]
	SimulationGameUnlockCondType_FameLevel,
	[OriginalName("SimulationGameUnlockCondType_FamePoints")]
	SimulationGameUnlockCondType_FamePoints,
	[OriginalName("SimulationGameUnlockCondType_TuneTitleShow")]
	SimulationGameUnlockCondType_TuneTitleShow,
	[OriginalName("SimulationGameUnlockCondType_UnrealSeaLevelFinish")]
	SimulationGameUnlockCondType_UnrealSeaLevelFinish
}
