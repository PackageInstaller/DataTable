using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum LockBattleDir
{
	[OriginalName("LockBattleDir_None")]
	LockBattleDir_None,
	[OriginalName("LockBattleDir_PositiveX")]
	LockBattleDir_PositiveX,
	[OriginalName("LockBattleDir_PositiveY")]
	LockBattleDir_PositiveY,
	[OriginalName("LockBattleDir_NegativeX")]
	LockBattleDir_NegativeX,
	[OriginalName("LockBattleDir_NegativeY")]
	LockBattleDir_NegativeY
}
