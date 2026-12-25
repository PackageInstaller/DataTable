using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum TalismanTaskRestoreTiming
{
	[OriginalName("TalismanTaskRestoreTiming_None")]
	TalismanTaskRestoreTiming_None,
	[OriginalName("TalismanTaskRestoreTiming_NextBattleTurnStart")]
	TalismanTaskRestoreTiming_NextBattleTurnStart
}
