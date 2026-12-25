using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum HeroLevelAction
{
	[OriginalName("HeroLevelAction_Unknow")]
	HeroLevelAction_Unknow,
	[OriginalName("HeroLevelAction_Get")]
	HeroLevelAction_Get,
	[OriginalName("HeroLevelAction_LevelUp")]
	HeroLevelAction_LevelUp,
	[OriginalName("HeroLevelAction_StarUp")]
	HeroLevelAction_StarUp
}
