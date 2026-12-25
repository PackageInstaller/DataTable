using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum BattleDir
{
	[OriginalName("BattleDir_Up")]
	BattleDir_Up,
	[OriginalName("BattleDir_Right")]
	BattleDir_Right,
	[OriginalName("BattleDir_Down")]
	BattleDir_Down,
	[OriginalName("BattleDir_Left")]
	BattleDir_Left
}
