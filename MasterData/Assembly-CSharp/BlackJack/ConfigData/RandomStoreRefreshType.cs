using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum RandomStoreRefreshType
{
	[OriginalName("RandomStoreRefreshType_None")]
	RandomStoreRefreshType_None,
	[OriginalName("RandomStoreRefreshType_Period")]
	RandomStoreRefreshType_Period,
	[OriginalName("RandomStoreRefreshType_FixedTime")]
	RandomStoreRefreshType_FixedTime
}
