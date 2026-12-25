using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum SystemPushType
{
	[OriginalName("SystemPushType_InvalidEnum")]
	SystemPushType_InvalidEnum,
	[OriginalName("SystemPushType_EnergyFull")]
	SystemPushType_EnergyFull,
	[OriginalName("SystemPushType_DelegateMissionCompleted")]
	SystemPushType_DelegateMissionCompleted,
	[OriginalName("SystemPushType_FoodEnergy")]
	SystemPushType_FoodEnergy,
	[OriginalName("SystemPushType_GuildOptionalMission")]
	SystemPushType_GuildOptionalMission,
	[OriginalName("SystemPushType_PeakArenaPlayOff")]
	SystemPushType_PeakArenaPlayOff,
	[OriginalName("SystemPushType_Max")]
	SystemPushType_Max
}
