using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum ClimbTowerEventShow
{
	[OriginalName("ClimbTowerEventShow_Unknow")]
	ClimbTowerEventShow_Unknow,
	[OriginalName("ClimbTowerEventShow_Icon")]
	ClimbTowerEventShow_Icon,
	[OriginalName("ClimbTowerEventShow_Unkown")]
	ClimbTowerEventShow_Unkown,
	[OriginalName("ClimbTowerEventShow_Boss")]
	ClimbTowerEventShow_Boss,
	[OriginalName("ClimbTowerEventShow_Door")]
	ClimbTowerEventShow_Door,
	[OriginalName("ClimbTowerEventShow_Shop")]
	ClimbTowerEventShow_Shop
}
