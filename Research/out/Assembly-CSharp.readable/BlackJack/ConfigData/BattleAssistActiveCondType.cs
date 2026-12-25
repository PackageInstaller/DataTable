using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum BattleAssistActiveCondType
{
	[OriginalName("BattleAssistActiveCondType_Unknow")]
	BattleAssistActiveCondType_Unknow,
	[OriginalName("BattleAssistActiveCondType_Career")]
	BattleAssistActiveCondType_Career,
	[OriginalName("BattleAssistActiveCondType_Sign")]
	BattleAssistActiveCondType_Sign,
	[OriginalName("BattleAssistActiveCondType_Gender")]
	BattleAssistActiveCondType_Gender,
	[OriginalName("BattleAssistActiveCondType_SpecifiedCharacter")]
	BattleAssistActiveCondType_SpecifiedCharacter,
	[OriginalName("BattleAssistActiveCondType_EyeCharacter")]
	BattleAssistActiveCondType_EyeCharacter,
	[OriginalName("BattleAssistActiveCondType_CombineOr")]
	BattleAssistActiveCondType_CombineOr
}
