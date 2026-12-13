using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum TalismanTaskProgressScope
{
	[OriginalName("TalismanTaskProgressScope_Unknow")]
	TalismanTaskProgressScope_Unknow,
	[OriginalName("TalismanTaskProgressScope_OneAction")]
	TalismanTaskProgressScope_OneAction,
	[OriginalName("TalismanTaskProgressScope_BattleTurn")]
	TalismanTaskProgressScope_BattleTurn,
	[OriginalName("TalismanTaskProgressScope_Battle")]
	TalismanTaskProgressScope_Battle
}
