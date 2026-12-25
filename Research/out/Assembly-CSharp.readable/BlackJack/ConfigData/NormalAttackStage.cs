using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum NormalAttackStage
{
	[OriginalName("NormalAttackStage_Unknow")]
	NormalAttackStage_Unknow,
	[OriginalName("NormalAttackStage_One")]
	NormalAttackStage_One,
	[OriginalName("NormalAttackStage_Double")]
	NormalAttackStage_Double,
	[OriginalName("NormalAttackStage_Fightback")]
	NormalAttackStage_Fightback,
	[OriginalName("NormalAttackStage_ChasingStrike")]
	NormalAttackStage_ChasingStrike
}
