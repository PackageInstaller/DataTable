using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum ClimbTowerEventChooseCondType
{
	[OriginalName("ClimbTowerEventChooseCondType_None")]
	ClimbTowerEventChooseCondType_None,
	[OriginalName("ClimbTowerEventChooseCondType_TreasureCard")]
	ClimbTowerEventChooseCondType_TreasureCard,
	[OriginalName("ClimbTowerEventChooseCondType_Currency")]
	ClimbTowerEventChooseCondType_Currency,
	[OriginalName("ClimbTowerEventChooseCondType_EventCompleted")]
	ClimbTowerEventChooseCondType_EventCompleted
}
