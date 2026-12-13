using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum ClimbTowerChooseEffectType
{
	[OriginalName("ClimbTowerChooseEffectType_Text")]
	ClimbTowerChooseEffectType_Text,
	[OriginalName("ClimbTowerChooseEffectType_DelCurrency")]
	ClimbTowerChooseEffectType_DelCurrency,
	[OriginalName("ClimbTowerChooseEffectType_ReviveCharacter")]
	ClimbTowerChooseEffectType_ReviveCharacter
}
