using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum ClimbTowerEventType
{
	[OriginalName("ClimbTowerEventType_None")]
	ClimbTowerEventType_None,
	[OriginalName("ClimbTowerEventType_Battle")]
	ClimbTowerEventType_Battle,
	[OriginalName("ClimbTowerEventType_TreasureCardStore")]
	ClimbTowerEventType_TreasureCardStore,
	[OriginalName("ClimbTowerEventType_Dialog")]
	ClimbTowerEventType_Dialog,
	[OriginalName("ClimbTowerEventType_TreaureBox")]
	ClimbTowerEventType_TreaureBox,
	[OriginalName("ClimbTowerEventType_TreasureCardDrop")]
	ClimbTowerEventType_TreasureCardDrop,
	[OriginalName("ClimbTowerEventType_Choose")]
	ClimbTowerEventType_Choose
}
