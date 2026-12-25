using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum DelegateQualityType
{
	[OriginalName("DelegateQualityType_None")]
	DelegateQualityType_None,
	[OriginalName("DelegateQualityType_N")]
	DelegateQualityType_N,
	[OriginalName("DelegateQualityType_R")]
	DelegateQualityType_R,
	[OriginalName("DelegateQualityType_SR")]
	DelegateQualityType_SR,
	[OriginalName("DelegateQualityType_SSR")]
	DelegateQualityType_SSR,
	[OriginalName("DelegateQualityType_Active")]
	DelegateQualityType_Active
}
