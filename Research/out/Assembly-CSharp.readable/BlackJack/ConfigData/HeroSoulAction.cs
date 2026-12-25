using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum HeroSoulAction
{
	[OriginalName("HeroSoulAction_Unknow")]
	HeroSoulAction_Unknow,
	[OriginalName("HeroSoulAction_Inlay")]
	HeroSoulAction_Inlay,
	[OriginalName("HeroSoulAction_TakeDown")]
	HeroSoulAction_TakeDown
}
