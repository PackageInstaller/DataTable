using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum BattleAutoPlayType
{
	[OriginalName("BattleAutoPlayType_Normal")]
	BattleAutoPlayType_Normal,
	[OriginalName("BattleAutoPlayType_Disable")]
	BattleAutoPlayType_Disable,
	[OriginalName("BattleAutoPlayType_TipsTrasureBox")]
	BattleAutoPlayType_TipsTrasureBox,
	[OriginalName("BattleAutoPlayType_TipsHradLevel")]
	BattleAutoPlayType_TipsHradLevel,
	[OriginalName("BattleAutoPlayType_TipsSpecialLevel")]
	BattleAutoPlayType_TipsSpecialLevel
}
